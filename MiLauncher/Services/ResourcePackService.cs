using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace MiLauncher.Services
{
    public class ResourcePackService
    {
        private readonly MinecraftDirectoryService directories = new();

        public List<string> GetInstalledPacks()
        {
            string path = directories.GetResourcePacksDirectory();

            return Directory.GetFiles(path)
                .Where(file =>
                    file.EndsWith(".zip", System.StringComparison.OrdinalIgnoreCase))
                .Select(Path.GetFileName)
                .Where(name => name != null)
                .Cast<string>()
                .ToList();
        }

        public void OpenResourcePacksFolder()
        {
            string path = directories.GetResourcePacksDirectory();

            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
        }
    }
}
