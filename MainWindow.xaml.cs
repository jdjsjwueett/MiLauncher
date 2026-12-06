using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace MiLauncher;

public partial class MainWindow : Window
{
    private readonly string _settingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "MiLauncher", "settings.json");

    public MainWindow()
    {
        InitializeComponent();
        VersionBox.ItemsSource = new[] { "1.21.11", "1.21.10", "1.21.9", "1.21.8", "1.21.4", "1.20.1" };
        VersionBox.SelectedIndex = 0;
        RamBox.ItemsSource = new[] { "2", "3", "4", "6", "8", "10", "12" };
        RamBox.SelectedItem = "4";
        LoadSettings();
    }

    private void LoadSettings()
    {
        try
        {
            if (!File.Exists(_settingsPath)) return;
            var data = JsonSerializer.Deserialize<LauncherSettings>(File.ReadAllText(_settingsPath));
            if (data is null) return;
            NicknameBox.Text = data.Nickname;
            VersionBox.SelectedItem = data.Version;
            RamBox.SelectedItem = data.Ram;
            LowParticlesBox.IsChecked = data.LowParticles;
            FastGraphicsBox.IsChecked = data.FastGraphics;
            LowEntitiesBox.IsChecked = data.LowEntities;
        }
        catch { StatusText.Text = "Не удалось прочитать настройки"; }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!);
            var data = new LauncherSettings
            {
                Nickname = NicknameBox.Text.Trim(),
                Version = VersionBox.SelectedItem?.ToString() ?? "1.21.11",
                Ram = RamBox.SelectedItem?.ToString() ?? "4",
                LowParticles = LowParticlesBox.IsChecked == true,
                FastGraphics = FastGraphicsBox.IsChecked == true,
                LowEntities = LowEntitiesBox.IsChecked == true
            };
            File.WriteAllText(_settingsPath, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
            StatusText.Text = "Настройки сохранены";
        }
        catch (Exception ex) { StatusText.Text = "Ошибка: " + ex.Message; }
    }

    private sealed class LauncherSettings
    {
        public string Nickname { get; set; } = "Player";
        public string Version { get; set; } = "1.21.11";
        public string Ram { get; set; } = "4";
        public bool LowParticles { get; set; }
        public bool FastGraphics { get; set; }
        public bool LowEntities { get; set; }
    }
}
