namespace MiLauncher.Models
{
    public class PlayerProfile
    {
        public string Nickname { get; set; } = "";

        public string Uuid { get; set; } = "";

        public bool IsMicrosoftAccount { get; set; } = false;

        public string AccountType { get; set; } = "Offline";
    }
}
