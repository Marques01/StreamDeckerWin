using System.Text.Json;
using System.Text.Json.Serialization;
using UI.Models;
using UI.Services.Interfaces;

namespace UI.Services
{
    public class ShortcutCatalogServices : IShortcutCatalogServices
    {
        private const string FileName = "shortcut-catalog.json";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };


        public async Task<IEnumerable<DeviceShortcutModel>> GetShortcutsAsync()
        {
            try
            {
                using var stream = await FileSystem.OpenAppPackageFileAsync(FileName);

                return await JsonSerializer.DeserializeAsync<List<DeviceShortcutModel>>(stream, JsonOptions) 
                    ?? new List<DeviceShortcutModel>();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
