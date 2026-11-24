using UI.Dto.Interfaces;

namespace UI.Dto
{
    public sealed record IdentifyMessage : IMessage
    {
        public string Type => "identify";
    }

}
