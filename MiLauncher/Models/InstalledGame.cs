namespace MiLauncher.Models
{
    public class InstalledGame
    {
        public string Version { get; set; } = "";

        public string GameDirectory { get; set; } = "";

        public string JavaPath { get; set; } = "";

        public string ModLoader { get; set; } = "Vanilla";

        public bool IsInstalled { get; set; }

        public string DisplayName =>
            $"{Version} ({ModLoader})";
    }
}
