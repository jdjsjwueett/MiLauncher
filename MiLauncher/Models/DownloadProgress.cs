namespace MiLauncher.Models
{
    public class DownloadProgress
    {
        public string FileName { get; set; } = "";

        public long TotalBytes { get; set; }

        public long DownloadedBytes { get; set; }

        public double Percentage
        {
            get
            {
                if (TotalBytes <= 0)
                    return 0;

                return (double)DownloadedBytes / TotalBytes * 100;
            }
        }

        public bool IsCompleted =>
            TotalBytes > 0 && DownloadedBytes >= TotalBytes;
    }
}
