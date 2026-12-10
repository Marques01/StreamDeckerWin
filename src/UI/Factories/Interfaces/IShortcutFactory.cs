using UI.Executors.Interfaces;
using UI.Models;

namespace UI.Factories.Interfaces
{
    public interface IShortcutFactory
    {
        IShortcutExecutor Create(ShortcutType type);
    }
}
