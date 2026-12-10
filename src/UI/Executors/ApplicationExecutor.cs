using System.Diagnostics;
using UI.Executors.Interfaces;
using UI.Models;

namespace UI.Executors
{
    public class ApplicationExecutor : IShortcutExecutor
    {
        public ShortcutType Type => ShortcutType.Application;

        public void Execute(DeviceShortcutModel shortcut)
        {
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = shortcut.Value,
                UseShellExecute = true
            });
        }
    }
}
