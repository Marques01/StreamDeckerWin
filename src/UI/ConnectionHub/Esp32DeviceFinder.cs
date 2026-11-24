using System.IO.Ports;
using System.Text.Json;
using UI.ConnectionHub.Interfaces;
using UI.Dto;

namespace UI.ConnectionHub;

public sealed class Esp32DeviceFinder : IDeviceFinder
{
    private const string ExpectedName = "StreamDeckESP32";
    private const int BaudRate = 115200;

    public IDeviceConnection? Find()
    {
        string[] ports = SerialPort.GetPortNames();

        if (ports.Length == 0)
        {
            Console.WriteLine("Nenhuma porta COM encontrada.");
            return null;
        }

        foreach (string portName in ports)
        {
            Console.WriteLine($"Procurando dispositivo em {portName}...");

            var serial = new SerialPort(portName, BaudRate)
            {
                NewLine = "\n",
                ReadTimeout = 300,
                WriteTimeout = 1000,
                DtrEnable = false,
                RtsEnable = false
            };

            try
            {
                serial.Open();

                // O ESP32 pode reiniciar ao abrir a porta.
                Thread.Sleep(1800);
                serial.DiscardInBuffer();

                var serialDeviceConnection = new SerialDeviceConnection(serial);
                serialDeviceConnection.Send(new IdentifyMessage());

                bool deviceFound = WaitForIdentification(serial);

                if (deviceFound)
                    return serialDeviceConnection;

                Console.WriteLine($"Nenhum Stream Deck identificado em {portName}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Não foi possível utilizar {portName}: {ex.Message}");
            }

            serial.Dispose();
        }

        return null;
    }

    private bool WaitForIdentification(SerialPort serial)
    {
        DateTime timeout = DateTime.Now.AddSeconds(3);

        while (DateTime.Now < timeout)
        {
            try
            {
                string response = serial.ReadLine();

                using JsonDocument document = JsonDocument.Parse(response);
                JsonElement root = document.RootElement;

                string? type = root.TryGetProperty("type", out JsonElement typeElement)
                    ? typeElement.GetString() : null;

                string? name = root.TryGetProperty("name", out JsonElement nameElement)
                    ? nameElement.GetString() : null;

                if (type == "device" && name == ExpectedName)
                    return true;
            }
            catch (TimeoutException) { /* continua aguardando */ }
            catch (JsonException) { /* ignora respostas que não sejam JSON */ }
        }

        return false;
    }
}
