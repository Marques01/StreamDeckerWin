using System.Diagnostics;
using System.Runtime.Versioning;
using UI.ConnectionHub;
using UI.ConnectionHub.Interfaces;
using UI.Dto.Interfaces;
using UI.Executors;
using UI.Executors.Interfaces;
using UI.Factories;
using UI.Factories.Interfaces;
using UI.Models;
using UI.Providers;
using UI.Providers.Interfaces;
using UI.Services;
using UI.Services.Interfaces;

namespace UI.Components.Pages
{
    [SupportedOSPlatform("windows")]
    public partial class Home
    {
        private PeriodicTimer _timer = new(TimeSpan.FromMilliseconds(400));
        private CancellationTokenSource _cancellationTOkenSource = new();
        private DateTime now = DateTime.Now;

        private int _baundRate = default;
        private string _deviceComPort = string.Empty;
        private bool _isConnected = false;

        private readonly IShortcutServices _shortcutServices = new ShortcutServices();

        private readonly IDeviceFinder _deviceFinder = new Esp32DeviceFinder();

    


        private DeviceKeyModal? _modal;
        private IEnumerable<DeviceShortcutModel> _shortcuts = Enumerable.Empty<DeviceShortcutModel>();

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await Media.InitializeAsync();

                _ = RefreshLoopAsync(_cancellationTOkenSource.Token);

                SearchForDevice();

                var deviceConnection = _deviceFinder.Find();

                if (deviceConnection is null)
                    return;


                await _shortcutServices.LoadAsync();
                _shortcuts = _shortcutServices.GetShortcuts();

                _ = ReadMessagesAsync(deviceConnection, _cancellationTOkenSource.Token);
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
                while (await _timer!.WaitForNextTickAsync(cancellationToken))
                {
                    Metrics.Update();
                    await Media.UpdateAsync();
                    now = DateTime.Now;

                    await InvokeAsync(StateHasChanged);
                }

                //await Task.Delay(50);
            }
            catch (OperationCanceledException)
            {
                // Encerramento normal
            }
        }

        private void OnVolumeChanged(int value) => Volume.SetVolume(value);

        private void SearchForDevice()
        {
            using IDeviceConnection? obj = _deviceFinder.Find();

            if (obj is null)
            {
                Console.WriteLine("Nenhum dispositivo encontrado.");
                return;
            }

            var serialDeviceConnection = obj as SerialDeviceConnection;

            if (serialDeviceConnection is null)
                return;

            // Limpa o buffer assim que conectar
            //serialDeviceConnection.ClearBuffer();

            IMessageProvider message = new ClockMessageProvider();
            IMessage messageData = message.CreateMessage();

            serialDeviceConnection.Send(messageData);

            _deviceComPort = serialDeviceConnection.PortName;
            _baundRate = serialDeviceConnection.BaudRate;
            _isConnected = true;
        }

        private async Task ReadMessagesAsync(IDeviceConnection deviceConnection, CancellationToken cancellationToken)
        {
            var buttonStates = new Dictionary<string, bool>();

            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    string message = deviceConnection.ReadMessage().Trim();

                    if (!string.IsNullOrEmpty(message))
                    {
                        string[] values = message.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (values.Length >= 3)
                        {
                            string buttonIdentifier = values[1].Replace(":", "");
                            bool pressed = values.Last() == "ON";

                            buttonStates.TryGetValue(buttonIdentifier, out bool wasPressed);

                            buttonStates[buttonIdentifier] = pressed;

                            if (pressed && !wasPressed)
                            {
                                try
                                {
                                    var shortcut = _shortcutServices.GetByButton(buttonIdentifier);

                                    if (shortcut is null)
                                        continue;


                                    var executor = _shortcutFactory.Create(shortcut.Type);
                                    executor.Execute(shortcut);

                                    Console.WriteLine($"Atalho executado: {shortcut.Name}");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Erro ao executar atalho: {ex.Message}");
                                }

                                Console.WriteLine($"Botão acionado: {buttonIdentifier}");
                            }

                            Console.WriteLine($"Mensagem recebida: {message}");
                        }
                    }

                    await Task.Delay(30, cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                // Encerramento normal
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
            _shortcuts = _shortcutServices.GetShortcuts();

            var shortCutsUpdated = _shortcutServices.GetShortcuts().ToList();
            _shortcuts = shortCutsUpdated;            

            await InvokeAsync(StateHasChanged);
        }
    }
}