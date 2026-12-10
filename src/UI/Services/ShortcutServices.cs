using System.Text.Json;
using System.Text.Json.Serialization;
using UI.Models;
using UI.Services.Interfaces;

namespace UI.Services
{
    public class ShortcutServices : IShortcutServices
    {
        private readonly string _filePath;

        private IEnumerable<DeviceShortcutModel> _shortcuts = Enumerable.Empty<DeviceShortcutModel>();

        private bool _initialized;

        private readonly JsonSerializerOptions _options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public ShortcutServices()
        {
            _filePath = Path.Combine(Directory.GetCurrentDirectory(),
                "wwwroot",
                "profiles",
                "userSettings.json");
        }

        public async Task LoadAsync()
        {
            try
            {
                await LoadInternalAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar os atalhos: {ex.Message}");
            }
        }

        private async Task LoadInternalAsync()
        {
            if (_initialized)
                return;

            if (File.Exists(_filePath))
            {
                using var streamReader = new StreamReader(_filePath);
                string json = await streamReader.ReadToEndAsync();

                //string json = await File.ReadAllTextAsync(_filePath);

                _shortcuts = JsonSerializer.Deserialize<List<DeviceShortcutModel>>(json, _options) ?? new List<DeviceShortcutModel>();
            }

            _initialized = true;
        }

        public IReadOnlyList<DeviceShortcutModel> GetShortcuts()
        {
            return _shortcuts.Select(Clone).ToList();
        }

        public DeviceShortcutModel? GetByButton(string buttonIdentifier)
        {
            var shortcut = _shortcuts.FirstOrDefault(x => x.ButtonIdentifier == buttonIdentifier);

            return shortcut is null ? null : Clone(shortcut);
        }

        public async Task SaveAsync(DeviceShortcutModel shortcut)
        {
            try
            {
                await LoadInternalAsync();

                var shortcuts = _shortcuts.ToList();

                var index = shortcuts.FindIndex(x =>
                    x.ButtonIdentifier == shortcut.ButtonIdentifier);

                var updatedShortcut = Clone(shortcut);

                if (index >= 0)
                {
                    shortcuts[index] = updatedShortcut;
                }
                else
                {
                    shortcuts.Add(updatedShortcut);
                }

                string json = JsonSerializer.Serialize(shortcuts, _options);

                await WriteNewJsonContentAsync(json);
                MoveFile(_filePath + ".tmp", _filePath);

                _shortcuts = shortcuts;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar o atalho: {ex.Message}");
            }
        }

        private static DeviceShortcutModel Clone(DeviceShortcutModel shortcut)
        {
            return new DeviceShortcutModel
            {
                ButtonIdentifier = shortcut.ButtonIdentifier,
                Name = shortcut.Name,
                Icon = shortcut.Icon,
                Color = shortcut.Color,
                Type = shortcut.Type,
                Value = shortcut.Value
            };
        }

        private async Task WriteNewJsonContentAsync(string json)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
                string temporaryPath = _filePath + ".tmp";
                using var streamWrite = new StreamWriter(temporaryPath, false);
                await streamWrite.WriteAsync(json);
                //File.Move(temporaryPath, _filePath, overwrite: true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao escrever o arquivo JSON: {ex.Message}");
            }
        }

        private void MoveFile(string sourcePath, string destinationPath)
        {
            try
            {
                File.Move(sourcePath, destinationPath, overwrite: true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao mover o arquivo: {ex.Message}");
            }
        }
    }
}
