using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace MiLauncher.Services
{
    public class FabricService
    {
        private static readonly HttpClient Client = new HttpClient();

        public async Task DownloadInstallerAsync(string destination)
        {
            Directory.CreateDirectory(
                Path.GetDirectoryName(destination)!);

            string url =
                "https://meta.fabricmc.net/v2/versions/installer";

            using var response = await Client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            using var document =
                System.Text.Json.JsonDocument.Parse(json);

            string version = document.RootElement[0]
                .GetProperty("url").GetString() ?? "";

            if (string.IsNullOrWhiteSpace(version))
                throw new Exception("Не удалось получить установщик Fabric.");

            using var installer = await Client.GetAsync(version);
            installer.EnsureSuccessStatusCode();

            await using var file = File.Create(destination);
            await installer.Content.CopyToAsync(file);
        }
    }
}
