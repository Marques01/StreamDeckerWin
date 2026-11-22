namespace UI.Services.Interfaces
{
    internal interface IVolumeService : IDisposable
    {
        /// <summary>Percentual atual do volume (0-100).</summary>
        int Percent { get; }

        /// <summary>Define o volume do sistema.</summary>
        /// <param name="percent">Percentual do volume (0-100).</param>
        void SetVolume(int percent);
    }
}
