using System.Runtime.Versioning;

namespace UI.Components.Pages
{
    [SupportedOSPlatform("windows")]
    public partial class Home
    {
        private PeriodicTimer? timer;
        private CancellationTokenSource? cts;
        private DateTime now = DateTime.Now;

        protected override async Task OnInitializedAsync()
        {
            cts = new CancellationTokenSource();
            timer = new PeriodicTimer(TimeSpan.FromMilliseconds(400));

            await Media.InitializeAsync();

            _ = RefreshLoopAsync(cts.Token);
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
    }
}