using NAudio.CoreAudioApi;
using System;
using System.Runtime.InteropServices;
using UI.Services.Interfaces;

namespace UI.Services
{
    /// <summary>Controla o volume mestre do Windows.</summary>
    public sealed class VolumeService : IVolumeService
    {
        private MMDeviceEnumerator? enumerator;
        private MMDevice? device;

        public int Percent { get; private set; }

        public VolumeService()
        {
            if (!OperatingSystem.IsWindows())
                return;

            try
            {
                enumerator = new MMDeviceEnumerator();
                device = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);

                Percent = Math.Clamp(
                    (int)Math.Round(device.AudioEndpointVolume.MasterVolumeLevelScalar * 100),
                    0,
                    100);
            }
            catch (COMException)
            {
                Percent = 0;
            }
        }

        public void SetVolume(int percent)
        {
            Percent = Math.Clamp(percent, 0, 100);

            if (device is not null)
                device.AudioEndpointVolume.MasterVolumeLevelScalar = Percent / 100f;
        }

        public void Dispose()
        {
            device?.Dispose();
            enumerator?.Dispose();
        }
    }

}

