using System.IO.Ports;
using System.Text.Json;
using UI.ConnectionHub.Interfaces;
using UI.Dto.Interfaces;

namespace UI.ConnectionHub;

public sealed class SerialDeviceConnection : IDeviceConnection
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly SerialPort _serial;

    public SerialDeviceConnection(SerialPort serial)
    {
        if(serial is null)
            throw new ArgumentNullException(nameof(serial));

        _serial = serial;
    }

    public string PortName => _serial.PortName;

    public void Send(IMessage message)
    {
        // GetType() garante que as propriedades do tipo concreto sejam serializadas.
        string json = JsonSerializer.Serialize(message, message.GetType(), JsonOptions);

        _serial.WriteLine(json);

        Console.WriteLine($"Enviado: {json}");
    }

    public void Dispose() => _serial.Dispose();
}
