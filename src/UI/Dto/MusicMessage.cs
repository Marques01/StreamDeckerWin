using UI.Dto.Interfaces;

namespace UI.Dto
{
    public sealed record MusicMessage(string Title, string Artist, int Volume, bool Playing) : IMessage
    {
        public string Type => "music";
    }

}
