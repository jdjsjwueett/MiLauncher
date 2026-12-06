using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace MiLauncher.Services
{
    public class ForgeService
    {
        private static readonly HttpClient Client = new HttpClient();

        public async Task DownloadInstallerAsync(
            string minecraftVersion,
            string destination)
        {
            if (string.IsNullOrWhiteSpace(minecraftVersion))
                throw new ArgumentException("Не указана версия Minecraft.");

            Directory.CreateDirectory(
                Path.GetDirectoryName(destination)!);

            string url =
                $"https://files.minecraftforge.net/net/minecraftforge/forge/{minecraftVersion}/forge-{minecraftVersion}-installer.jar";

            using var response = await Client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            await using var file = File.Create(destination);
            await response.Content.CopyToAsync(file);
        }
    }
}
