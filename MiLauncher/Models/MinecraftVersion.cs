namespace MiLauncher.Models
{
    public class MinecraftVersion
    {
        public string Id { get; set; } = "";

        public string Type { get; set; } = "release";

        public string Url { get; set; } = "";

        public string ReleaseTime { get; set; } = "";

        public bool Installed { get; set; } = false;

        public override string ToString()
        {
            return Id;
        }
    }
}
