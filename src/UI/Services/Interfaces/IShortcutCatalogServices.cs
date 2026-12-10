using UI.Models;

namespace UI.Services.Interfaces
{
    public interface IShortcutCatalogServices
    {
        Task<IEnumerable<DeviceShortcutModel>> GetShortcutsAsync();

    }
}
