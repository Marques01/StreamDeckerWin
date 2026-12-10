namespace UI.Models
{
    public class DeviceShortcutModel
    {
        public string ButtonIdentifier { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Icon { get; set; } = "bi-grid";

        public string Color { get; set; } = "#ffffff";

        public ShortcutType Type { get; set; }

        public string Value { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;
    }

    public enum ShortcutType
    {
        Application,
        Website,
        Command,
        System
    }
}

