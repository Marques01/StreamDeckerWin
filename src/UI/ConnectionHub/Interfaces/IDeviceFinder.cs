namespace UI.ConnectionHub.Interfaces;

public interface IDeviceFinder
{
    /// <summary>Procura o dispositivo e retorna a conexão, ou null se não encontrar.</summary>
    IDeviceConnection? Find();
}
