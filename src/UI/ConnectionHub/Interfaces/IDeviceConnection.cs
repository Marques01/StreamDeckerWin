using UI.Dto.Interfaces;

namespace UI.ConnectionHub.Interfaces;

public interface IDeviceConnection : IDisposable
{
    string PortName { get; }
    void Send(IMessage message);
}
