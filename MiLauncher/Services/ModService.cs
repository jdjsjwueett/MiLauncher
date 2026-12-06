using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MiLauncher.Services
{
    public class ModService
    {
        private readonly MinecraftDirectoryService directories = new();

        public List<string> GetInstalledMods()
        {
            string path = Path.Combine(
                directories.GetMinecraftDirectory(),
                "mods");

            Directory.CreateDirectory(path);

            return Directory.GetFiles(path, "*.jar")
                .Select(Path.GetFileName)
                .Where(name => name != null)
                .Cast<string>()
                .ToList();
        }

        public void OpenModsFolder()
        {
            string path = directories.GetModsDirectory();

            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true
                });
        }
    }
}
