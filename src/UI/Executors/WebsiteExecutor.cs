using System.Diagnostics;
using UI.Executors.Interfaces;
using UI.Models;

namespace UI.Executors
{
    public class WebsiteExecutor : IShortcutExecutor
    {
        public ShortcutType Type => ShortcutType.Website;

        public void Execute(DeviceShortcutModel shortcut)
        {
            if (!Uri.TryCreate(shortcut.Value, UriKind.Absolute, out var uri))
                throw new ArgumentException("URL inválida.");

            if (uri.Scheme != Uri.UriSchemeHttp &&
                uri.Scheme != Uri.UriSchemeHttps)
            {
                throw new ArgumentException("Protocolo inválido.");
            }

            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = uri.AbsoluteUri,
                UseShellExecute = true
            });
        }
    }
}
