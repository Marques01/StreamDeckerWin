using UI.Models;

namespace UI.Services.Interfaces
{
    public interface IShortcutServices
    {
        Task LoadAsync();

        IReadOnlyList<DeviceShortcutModel> GetShortcuts();

        DeviceShortcutModel? GetByButton(string buttonIdentifier);

        Task SaveAsync(DeviceShortcutModel shortcut);
    }
}
