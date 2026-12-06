using System;
using System.IO;
using System.Text.Json;
using MiLauncher.Models;

namespace MiLauncher.Services
{
    public class SettingsService
    {
        private readonly string settingsPath =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MiLauncher",
                "settings.json");

        public LauncherSettings Load()
        {
            try
            {
                if (!File.Exists(settingsPath))
                    return new LauncherSettings();

                string json = File.ReadAllText(settingsPath);

                return JsonSerializer.Deserialize<LauncherSettings>(json)
                       ?? new LauncherSettings();
            }
            catch
            {
                return new LauncherSettings();
            }
        }

        public void Save(LauncherSettings settings)
        {
            string? directory = Path.GetDirectoryName(settingsPath);

            if (directory != null)
                Directory.CreateDirectory(directory);

            string json = JsonSerializer.Serialize(
                settings,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(settingsPath, json);
        }
    }
}
