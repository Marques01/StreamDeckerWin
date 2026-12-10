using System.Diagnostics;
using UI.Executors.Interfaces;
using UI.Models;

namespace UI.Executors
{
    public class CommandExecutor : IShortcutExecutor
    {
        public ShortcutType Type => ShortcutType.Command;

        public void Execute(DeviceShortcutModel shortcut)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                UseShellExecute = false,
                CreateNoWindow = true
            };

            startInfo.ArgumentList.Add("/d");
            startInfo.ArgumentList.Add("/c");
            startInfo.ArgumentList.Add(shortcut.Value);

            using var process = Process.Start(startInfo);
        }
    }
}
