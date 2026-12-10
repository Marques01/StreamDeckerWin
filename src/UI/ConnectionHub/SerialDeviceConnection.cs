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
    private DateTime _lastReadTime = DateTime.MinValue;
    private readonly TimeSpan _readThrottle = TimeSpan.FromMilliseconds(100); // Ajuste conforme necessário

    public event EventHandler<string>? MessageReceived;

    public bool IsConnected
    {
        get
        {
            try
            {
                return _serial.IsOpen &&
                    SerialPort.GetPortNames().Contains(_serial.PortName, StringComparer.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
    }

    public SerialDeviceConnection(SerialPort serial)
    {
        if (serial is null)
            throw new ArgumentNullException(nameof(serial));

        _serial = serial;

        //_serial.DataReceived += OnDataReceived;
    }

    private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        try
        {
            string? message = _serial.ReadLine();
            if (!string.IsNullOrEmpty(message))
            {
                Console.WriteLine($"Recebido: {message}");
                MessageReceived?.Invoke(this, message);
            }
        }
        catch (TimeoutException) { }
    }

    public string PortName => _serial.PortName;

    public int BaudRate => _serial.BaudRate;

    public void Send(IMessage message)
    {
        // GetType() garante que as propriedades do tipo concreto sejam serializadas.
        string json = JsonSerializer.Serialize(message, message.GetType(), JsonOptions);

        _serial.WriteLine(json);

        Console.WriteLine($"Enviado: {json}");
    }

    // Dispose também precisa desinscrever do evento
    public void Dispose()
    {
        _serial.DataReceived -= OnDataReceived;
        _serial.Dispose();
    }

    public string ReadMessage()
    {
        // Verifica se o tempo mínimo decorrido
        if (DateTime.UtcNow - _lastReadTime < _readThrottle)
            return string.Empty;

        try
        {
            if (_serial.BytesToRead == 0)
                return string.Empty;

            string message = _serial.ReadLine();
            _lastReadTime = DateTime.UtcNow;

            Console.WriteLine($"Recebido: {message}");
            return message;
        }
        catch (TimeoutException)
        {
            return string.Empty;
        }
    }

    public void ClearBuffer()
    {
        try
        {
            if (_serial.IsOpen)
            {
                _serial.DiscardInBuffer();
                _serial.DiscardOutBuffer();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao limpar buffer: {ex.Message}");
        }
    }
}
