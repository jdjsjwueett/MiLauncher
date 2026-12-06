using System;
using System.IO;

namespace MiLauncher.Services
{
    public class MinecraftDirectoryService
    {
        public string GetMinecraftDirectory()
        {
            string documents = Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData);

            string directory = Path.Combine(
                documents,
                "MiLauncher",
                "Minecraft");

            Directory.CreateDirectory(directory);

            return directory;
        }

        public string GetVersionsDirectory()
        {
            string path = Path.Combine(
                GetMinecraftDirectory(),
                "versions");

            Directory.CreateDirectory(path);

            return path;
        }

        public string GetModsDirectory()
        {
            string path = Path.Combine(
                GetMinecraftDirectory(),
                "mods");

            Directory.CreateDirectory(path);

            return path;
        }

        public string GetResourcePacksDirectory()
        {
            string path = Path.Combine(
                GetMinecraftDirectory(),
                "resourcepacks");

            Directory.CreateDirectory(path);

            return path;
        }
    }
}
