using System.Runtime.Versioning;
using UI.ConnectionHub;
using UI.ConnectionHub.Interfaces;
using UI.Dto.Interfaces;
using UI.Models;
using UI.Providers;
using UI.Providers.Interfaces;
using UI.Services;
using UI.Services.Interfaces;

namespace UI.Components.Pages
{
    [SupportedOSPlatform("windows")]
    public partial class Home : IAsyncDisposable
    {
        private readonly PeriodicTimer _timer = new(TimeSpan.FromMilliseconds(400));
        private readonly CancellationTokenSource _cancellationTOkenSource = new();

        private CancellationTokenSource? _serialCancellationTokenSource;

        private Task? _refreshTask;
        private Task? _readMessagesTask;

        private DateTime now = DateTime.Now;

        private int _baundRate = default;
        private string _deviceComPort = string.Empty;
        private bool _isConnected;
        private bool _isReconnecting;
        private bool _disposed;

        private readonly IShortcutServices _shortcutServices = new ShortcutServices();
        private readonly IDeviceFinder _deviceFinder = new Esp32DeviceFinder();

        private readonly SemaphoreSlim _connectionLock = new(1, 1);

        private IDeviceConnection? _deviceConnection;

        private DateTime _lastConnectionCheck = DateTime.MinValue;
        private readonly TimeSpan _connectionCheckInterval = TimeSpan.FromSeconds(2);

        private readonly TimeSpan _buttonDebounce = TimeSpan.FromMilliseconds(500);

        private DeviceKeyModal? _modal;
        private IEnumerable<DeviceShortcutModel> _shortcuts = Enumerable.Empty<DeviceShortcutModel>();

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await Media.InitializeAsync();
                await GetShortcutsAsync();

                if (_disposed)
                    return;

                _refreshTask = RefreshLoopAsync(_cancellationTOkenSource.Token);

                await TryReconnectAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        private async Task RefreshLoopAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (await _timer.WaitForNextTickAsync(cancellationToken))
                {
                    Metrics.Update();

                    await Media.UpdateAsync();

                    now = DateTime.Now;

                    CheckDeviceConnection();

                    if (!_disposed)
                        await InvokeAsync(StateHasChanged);
                }
            }
            catch (OperationCanceledException)
            {
                // Encerramento normal
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao atualizar dashboard: {ex.Message}");
            }
        }

        private void OnVolumeChanged(int value) => Volume.SetVolume(value);

        private async Task SearchForDeviceAsync()
        {
            ResetConnectionStatus();

            var deviceConnection = await Task.Run(() => _deviceFinder.Find());

            if (_disposed)
            {
                deviceConnection?.Dispose();
                return;
            }

            if (deviceConnection is not SerialDeviceConnection serialDeviceConnection)
            {
                deviceConnection?.Dispose();

                Console.WriteLine("Nenhum dispositivo encontrado.");
                return;
            }

            try
            {
                IMessageProvider message = new ClockMessageProvider();
                IMessage messageData = message.CreateMessage();

                serialDeviceConnection.Send(messageData);

                _deviceConnection = serialDeviceConnection;
                _deviceComPort = serialDeviceConnection.PortName;
                _baundRate = serialDeviceConnection.BaudRate;
                _isConnected = true;

                _lastConnectionCheck = DateTime.UtcNow;

                _serialCancellationTokenSource = new CancellationTokenSource();

                var cancellationToken = _serialCancellationTokenSource.Token;

                _readMessagesTask = Task.Run(() => ReadMessagesAsync(serialDeviceConnection, cancellationToken));

                Console.WriteLine($"ACM Hub conectado em {_deviceComPort}.");
            }
            catch (Exception ex)
            {
                serialDeviceConnection.Dispose();

                _serialCancellationTokenSource?.Dispose();
                _serialCancellationTokenSource = null;

                _deviceConnection = null;

                ResetConnectionStatus();

                Console.WriteLine($"Erro ao conectar: {ex.Message}");
            }
        }

        private void CheckDeviceConnection()
        {
            if (_disposed || _isReconnecting || !_isConnected)
                return;

            if (DateTime.UtcNow - _lastConnectionCheck < _connectionCheckInterval)
                return;

            _lastConnectionCheck = DateTime.UtcNow;

            if (_deviceConnection?.IsConnected != true)
            {
                ResetConnectionStatus();

                _serialCancellationTokenSource?.Cancel();

                Console.WriteLine("ACM Hub desconectado.");
            }
        }

        private void ResetConnectionStatus()
        {
            _isConnected = false;
            _deviceComPort = string.Empty;
            _baundRate = 0;
            _shortcuts = Enumerable.Empty<DeviceShortcutModel>();
        }

        private async Task ReadMessagesAsync(IDeviceConnection deviceConnection, CancellationToken cancellationToken)
        {
            var buttonStates = new Dictionary<string, bool>();
            var lastButtonPress = new Dictionary<string, DateTime>();

            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    string message = deviceConnection.ReadMessage().Trim();

                    if (!string.IsNullOrEmpty(message))
                        ProcessMessage(message, buttonStates, lastButtonPress);

                    await Task.Delay(30, cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                // Encerramento normal
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Conexão interrompida: {ex.Message}");
            }
            finally
            {
                await ReleaseConnectionAsync(deviceConnection);
            }
        }

        private void ProcessMessage(string message, Dictionary<string, bool> buttonStates, Dictionary<string, DateTime> lastButtonPress)
        {
            string[] values = message.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (values.Length < 3)
                return;

            string buttonIdentifier = values[1].Replace(":", "");
            string buttonStatus = values.Last();

            if (buttonStatus != "ON" && buttonStatus != "OFF")
                return;

            bool pressed = buttonStatus == "ON";

            buttonStates.TryGetValue(buttonIdentifier, out bool wasPressed);

            buttonStates[buttonIdentifier] = pressed;

            if (!pressed || wasPressed)
                return;

            if (!CanExecuteButton(buttonIdentifier, lastButtonPress))
                return;

            ExecuteShortcut(buttonIdentifier);
        }

        private void ExecuteShortcut(string buttonIdentifier)
        {
            try
            {
                var shortcut = _shortcutServices.GetByButton(buttonIdentifier);

                if (shortcut is null)
                    return;

                var executor = _shortcutFactory.Create(shortcut.Type);

                executor.Execute(shortcut);

                Console.WriteLine($"Atalho executado: {shortcut.Name}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao executar atalho: {ex.Message}");
            }
        }

        private bool CanExecuteButton(string buttonIdentifier, Dictionary<string, DateTime> lastButtonPress)
        {
            DateTime currentTime = DateTime.UtcNow;

            if (lastButtonPress.TryGetValue(buttonIdentifier, out DateTime lastPress))
            {
                if (currentTime - lastPress < _buttonDebounce)
                    return false;
            }

            lastButtonPress[buttonIdentifier] = currentTime;

            return true;
        }

        private async Task ReleaseConnectionAsync(IDeviceConnection deviceConnection)
        {
            try
            {
                deviceConnection.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao liberar conexão: {ex.Message}");
            }

            if (_disposed)
                return;

            await InvokeAsync(() =>
            {
                if (!ReferenceEquals(_deviceConnection, deviceConnection))
                    return;

                _deviceConnection = null;

                ResetConnectionStatus();

                StateHasChanged();
            });
        }

        private async Task StopReadingAsync()
        {
            try
            {
                _serialCancellationTokenSource?.Cancel();

                if (_readMessagesTask is not null)
                    await _readMessagesTask;
            }
            catch (OperationCanceledException)
            {
                // Encerramento normal
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao encerrar leitura serial: {ex.Message}");
            }
            finally
            {
                _serialCancellationTokenSource?.Dispose();

                _serialCancellationTokenSource = null;
                _readMessagesTask = null;
                _deviceConnection = null;

                ResetConnectionStatus();
            }
        }

        private void ConfigureButton(string buttonIdentifier)
        {
            var shortcut = _shortcutServices.GetByButton(buttonIdentifier);

            shortcut ??= new DeviceShortcutModel
            {
                ButtonIdentifier = buttonIdentifier,
                Name = string.Empty,
                Icon = "bi-grid",
                Color = "#a578e8",
                Type = ShortcutType.Application,
                Value = string.Empty
            };

            _modal?.LoadShortcut(shortcut);
        }

        private async Task SaveShortcutAsync(DeviceShortcutModel shortcut)
        {
            await _shortcutServices.SaveAsync(shortcut);

            _shortcuts = _shortcutServices.GetShortcuts().ToList();

            await InvokeAsync(StateHasChanged);
        }

        private async Task GetShortcutsAsync()
        {
            await _shortcutServices.LoadAsync();

            _shortcuts = _shortcutServices.GetShortcuts();
        }

        private async Task TryReconnectAsync()
        {
            if (_disposed || _isReconnecting || _isConnected)
                return;

            if (!await _connectionLock.WaitAsync(0))
                return;

            try
            {
                if (_disposed)
                    return;

                _isReconnecting = true;

                await StopReadingAsync();
                await SearchForDeviceAsync();

                await GetShortcutsAsync();
            }
            catch (Exception ex)
            {
                ResetConnectionStatus();

                Console.WriteLine($"Erro ao reconectar: {ex.Message}");
            }
            finally
            {
                _isReconnecting = false;

                _connectionLock.Release();

                if (!_disposed)
                    await InvokeAsync(StateHasChanged);
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_disposed)
                return;

            _disposed = true;

            _cancellationTOkenSource.Cancel();

            _timer.Dispose();

            await _connectionLock.WaitAsync();

            try
            {
                await StopReadingAsync();

                if (_refreshTask is not null)
                    await _refreshTask;
            }
            finally
            {
                _cancellationTOkenSource.Dispose();

                _connectionLock.Release();
                _connectionLock.Dispose();
            }
        }
    }
}