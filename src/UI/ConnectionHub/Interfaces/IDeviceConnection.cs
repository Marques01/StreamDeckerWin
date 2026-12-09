using UI.Dto.Interfaces;

namespace UI.ConnectionHub.Interfaces;

public interface IDeviceConnection : IDisposable
{
    string PortName { get; }

    int BaudRate { get; }

    void Send(IMessage message);

    string ReadMessage();
}
