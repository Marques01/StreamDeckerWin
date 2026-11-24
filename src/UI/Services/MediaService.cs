using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UI.Services.Interfaces;

namespace UI.Services
{
    public sealed class MediaService : IMediaServices
    {
        public string Artist { get; private set; } = "Nenhuma música";
        public string Title { get; private set; } = "Nenhuma música em reprodução";
        public bool IsPlaying { get; private set; }

#if WINDOWS
    private Windows.Media.Control.GlobalSystemMediaTransportControlsSessionManager? manager;
    private Windows.Media.Control.GlobalSystemMediaTransportControlsSession? session;
#endif

        public async Task InitializeAsync()
        {
#if WINDOWS
        try
        {
            manager = await Windows.Media.Control
                .GlobalSystemMediaTransportControlsSessionManager
                .RequestAsync();

            await UpdateAsync();
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or COMException)
        {
            manager = null;
        }
#else
            await Task.CompletedTask;
#endif
        }

        public async Task UpdateAsync()
        {
#if WINDOWS
        if (manager is null)
            return;

        session = manager.GetCurrentSession();

        if (session is null)
        {
            Artist = "Nenhuma música";
            Title = "Nenhuma música em reprodução";
            IsPlaying = false;
            return;
        }

        var properties = await session.TryGetMediaPropertiesAsync();
        var playback = session.GetPlaybackInfo();

        Artist = string.IsNullOrWhiteSpace(properties.Artist) ? "Artista desconhecido" : properties.Artist;
        Title = string.IsNullOrWhiteSpace(properties.Title) ? "Faixa desconhecida" : properties.Title;

        IsPlaying = playback.PlaybackStatus ==
            Windows.Media.Control.GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
#else
            await Task.CompletedTask;
#endif
        }

        public async Task TogglePlaybackAsync()
        {
#if WINDOWS
        if (session is not null)
            await session.TryTogglePlayPauseAsync();
#else
            await Task.CompletedTask;
#endif
        }

        public async Task PreviousAsync()
        {
#if WINDOWS
        if (session is not null)
            await session.TrySkipPreviousAsync();
#else
            await Task.CompletedTask;
#endif
        }

        public async Task NextAsync()
        {
#if WINDOWS
        if (session is not null)
            await session.TrySkipNextAsync();
#else
            await Task.CompletedTask;
#endif
        }
    }
}
