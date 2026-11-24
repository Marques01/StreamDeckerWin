using UI.Dto;
using UI.Dto.Interfaces;
using UI.Providers.Interfaces;

namespace UI.Providers;

public sealed class ClockMessageProvider : IMessageProvider
{
    public IMessage CreateMessage() => new ClockMessage(DateTime.Now.ToString("HH:mm:ss"));
}
