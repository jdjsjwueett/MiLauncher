using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace MiLauncher.Services
{
    public class DownloadService
    {
        private static readonly HttpClient Client = new HttpClient();

        public async Task DownloadFileAsync(
            string url,
            string destination,
            IProgress<double>? progress = null)
        {
            Directory.CreateDirectory(
                Path.GetDirectoryName(destination)!);

            using var response = await Client.GetAsync(
                url,
                HttpCompletionOption.ResponseHeadersRead);

            response.EnsureSuccessStatusCode();

            long total = response.Content.Headers.ContentLength ?? -1;

            await using var input =
                await response.Content.ReadAsStreamAsync();

            await using var output = new FileStream(
                destination,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None);

            byte[] buffer = new byte[81920];
            long downloaded = 0;
            int read;

            while ((read = await input.ReadAsync(buffer)) > 0)
            {
                await output.WriteAsync(buffer.AsMemory(0, read));

                downloaded += read;

                if (total > 0)
                {
                    progress?.Report(
                        (double)downloaded / total * 100);
                }
            }

            progress?.Report(100);
        }
    }
}
