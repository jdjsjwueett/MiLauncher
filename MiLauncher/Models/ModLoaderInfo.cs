namespace MiLauncher.Models
{
    public class ModLoaderInfo
    {
        public string Name { get; set; } = "";

        public string Version { get; set; } = "";

        public string MinecraftVersion { get; set; } = "";

        public bool IsInstalled { get; set; }

        public string DisplayName =>
            $"{Name} {Version} ({MinecraftVersion})";
    }
}
