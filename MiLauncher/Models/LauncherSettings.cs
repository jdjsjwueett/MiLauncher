namespace MiLauncher.Models
{
    public class LauncherSettings
    {
        public string Nickname { get; set; } = "";

        public string MinecraftVersion { get; set; } = "1.21.11";

        public string GameDirectory { get; set; } = "Minecraft";

        public int RamMb { get; set; } = 4096;

        public bool UseFabric { get; set; } = false;

        public bool UseForge { get; set; } = false;

        public bool OptimizeGame { get; set; } = true;
    }
}
