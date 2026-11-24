using UI.Dto.Interfaces;

namespace UI.Dto
{
    public sealed record SystemClientMessage(int Cpu, int Ram, int Disk) : IMessage
    {
        public string Type => "system";
    }
}
