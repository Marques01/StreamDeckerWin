using System.ComponentModel;
using System.Diagnostics;
using UI.Executors.Interfaces;
using UI.Models;

namespace UI.Executors
{
    public class CommandShortcutExecutor : IShortcutExecutor
    {
        public ShortcutType Type => ShortcutType.Command;

        public void Execute(DeviceShortcutModel shortcut)
        {
            if (string.IsNullOrEmpty(shortcut.Value))
                return;

            try
            {
                OpenWindowsTerminal(shortcut.Value);
            }
            catch (Win32Exception)
            {
                OpenCommandPrompt(shortcut.Value);
            }
        }

        private void OpenWindowsTerminal(string command)
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = "wt.exe",
                UseShellExecute = true
            };

            processInfo.ArgumentList.Add("new-tab");
            processInfo.ArgumentList.Add("cmd.exe");
            processInfo.ArgumentList.Add("/k");
            processInfo.ArgumentList.Add(command);

            Process.Start(processInfo);
        }

        private void OpenCommandPrompt(string command)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/k {command}",
                UseShellExecute = true
            });
        }
    }
}
