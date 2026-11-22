namespace UI.Services.Interfaces
{
    // <summary>Interface para controle de mídia do Windows.</summary>
    internal interface IMediaServices
    {
        /// <summary>Artista da música em reprodução.</summary>
        string Artist { get; }

        /// <summary>Título da música em reprodução.</summary>
        string Title { get; }

        /// <summary>Indica se a mídia está sendo reproduzida.</summary>
        bool IsPlaying { get; }

        /// <summary>Inicializa o serviço de mídia.</summary>
        Task InitializeAsync();

        /// <summary>Atualiza as informações de mídia atual.</summary>
        Task UpdateAsync();

        /// <summary>Alterna entre reprodução e pausa.</summary>
        Task TogglePlaybackAsync();

        /// <summary>Vai para a faixa anterior.</summary>
        Task PreviousAsync();

        /// <summary>Vai para a próxima faixa.</summary>
        Task NextAsync();
    }
}
