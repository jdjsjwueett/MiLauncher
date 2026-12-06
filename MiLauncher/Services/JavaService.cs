using System;
using System.Diagnostics;
using System.IO;

namespace MiLauncher.Services
{
    public class JavaService
    {
        public string? FindJava()
        {
            string javaHome = Environment.GetEnvironmentVariable("JAVA_HOME") ?? "";

            if (!string.IsNullOrWhiteSpace(javaHome))
            {
                string javaPath = Path.Combine(javaHome, "bin", "java.exe");

                if (File.Exists(javaPath))
                    return javaPath;
            }

            string[] paths =
                (Environment.GetEnvironmentVariable("PATH") ?? "")
                .Split(Path.PathSeparator);

            foreach (string path in paths)
            {
                string javaPath = Path.Combine(path, "java.exe");

                if (File.Exists(javaPath))
                    return javaPath;
            }

            return null;
        }

        public bool IsJavaAvailable()
        {
            string? java = FindJava();

            if (java == null)
                return false;

            try
            {
                using Process process = Process.Start(
                    new ProcessStartInfo
                    {
                        FileName = java,
                        Arguments = "-version",
                        UseShellExecute = false,
                        CreateNoWindow = true
                    })!;

                process.WaitForExit();
                return process.ExitCode == 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
