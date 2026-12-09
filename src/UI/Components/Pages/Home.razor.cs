using System.Diagnostics;
using System.Runtime.Versioning;
using UI.ConnectionHub;
using UI.ConnectionHub.Interfaces;
using UI.Dto.Interfaces;
using UI.Providers;
using UI.Providers.Interfaces;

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

        private readonly IDeviceFinder _deviceFinder = new Esp32DeviceFinder();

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
                                switch (buttonIdentifier)
                                {
                                    case "B14":
                                        OpenDefaultBrowser("https://www.youtube.com/");
                                        break;

                                    case "B25":
                                        OpenDefaultBrowser("https://www.outlook.com/");
                                        break;

                                    case "B27":
                                        OpenSteam();
                                        break;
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

        private void OpenDefaultBrowser(string url)
        {
            try
            {
                // Tenta abrir o navegador padrão usando o comando "start" no Windows
                Process.Start(new ProcessStartInfo("cmd", $"/c start {url}") { CreateNoWindow = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao abrir o navegador: {ex.Message}");
            }
        }

        private void OpenSteam()
        {
            try
            {
                // Tenta abrir o Steam usando o comando "start" no Windows
                Process.Start(new ProcessStartInfo("cmd", "/c start steam://open/main") { CreateNoWindow = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao abrir o Steam: {ex.Message}");
            }
        }
    }
}