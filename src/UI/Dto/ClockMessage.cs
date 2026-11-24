using UI.Dto.Interfaces;

namespace UI.Dto
{
    public sealed record ClockMessage(string Time) : IMessage
    {
        public string Type => "clock";
    }
}
