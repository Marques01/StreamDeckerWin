using UI.Models;

namespace UI.Executors.Interfaces
{
    public interface IShortcutExecutor
    {
        ShortcutType Type { get; }

        void Execute(DeviceShortcutModel shortcut);
    }
}
