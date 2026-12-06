using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiLauncher.Services
{
    public class MinecraftVersionService
    {
        private const string ManifestUrl =
            "https://piston-meta.mojang.com/mc/game/version_manifest_v2.json";

        private static readonly HttpClient Http = new HttpClient();

        public async Task<List<string>> GetVersionsAsync()
        {
            var result = new List<string>();

            string json = await Http.GetStringAsync(ManifestUrl);

            using JsonDocument document = JsonDocument.Parse(json);

            JsonElement versions =
                document.RootElement.GetProperty("versions");

            foreach (JsonElement version in versions.EnumerateArray())
            {
                string type = version.GetProperty("type").GetString() ?? "";

                if (type == "release")
                {
                    string id = version.GetProperty("id").GetString() ?? "";

                    if (!string.IsNullOrWhiteSpace(id))
                    {
                        result.Add(id);
                    }
                }
            }

            return result;
        }
    }
}
