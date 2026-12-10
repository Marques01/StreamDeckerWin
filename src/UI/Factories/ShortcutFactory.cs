using UI.Executors.Interfaces;
using UI.Factories.Interfaces;
using UI.Models;

namespace UI.Factories
{
    public class ShortcutFactory : IShortcutFactory
    {
        private readonly Dictionary<ShortcutType, IShortcutExecutor> _executors;

        public ShortcutFactory(IEnumerable<IShortcutExecutor> executors)
        {
            _executors = executors.ToDictionary(x => x.Type);
        }

        public IShortcutExecutor Create(ShortcutType type)
        {
            if (_executors.TryGetValue(type, out var executor))
                return executor;

            throw new NotSupportedException($"Tipo de atalho não suportado: {type}");
        }
    }
}
