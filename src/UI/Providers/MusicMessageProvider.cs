using UI.Dto;
using UI.Dto.Interfaces;
using UI.Providers.Interfaces;

namespace UI.Providers;

/// <summary>Dados fixos por enquanto; depois pode ler do Spotify, Windows Media etc.</summary>
public sealed class MusicMessageProvider : IMessageProvider
{
    public IMessage CreateMessage() => new MusicMessage(Title: "Anna", Artist: "Stone Sour", Volume: 65, Playing: true);
}
