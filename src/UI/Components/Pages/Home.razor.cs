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
        private PeriodicTimer? timer;
        private CancellationTokenSource? cts;
        private DateTime now = DateTime.Now;

        private readonly IDeviceFinder _deviceFinder = new Esp32DeviceFinder();

        protected override async Task OnInitializedAsync()
        {
            try
            {
                cts = new CancellationTokenSource();
                timer = new PeriodicTimer(TimeSpan.FromMilliseconds(400));

                await Media.InitializeAsync();

                _ = RefreshLoopAsync(cts.Token);

                SearchForDevice();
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
                while (await timer!.WaitForNextTickAsync(cancellationToken))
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
            IDeviceConnection? obj = _deviceFinder.Find();

            if (obj is null)
            {
                Console.WriteLine("Nenhum dispositivo encontrado.");
                return;
            }

            var serialDeviceConnection = obj as SerialDeviceConnection;

            if (serialDeviceConnection is null)
                return;

            IMessageProvider message = new ClockMessageProvider();
            IMessage messageData = message.CreateMessage();


            serialDeviceConnection.Send(messageData);

        }
    }
}