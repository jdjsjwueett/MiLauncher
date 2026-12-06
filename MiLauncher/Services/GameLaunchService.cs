using System;
using System.Diagnostics;
using System.IO;

namespace MiLauncher.Services
{
    public class GameLaunchService
    {
        public void Launch(
            string javaPath,
            string gameDirectory,
            string version,
            string nickname,
            int ramMb)
        {
            if (!File.Exists(javaPath))
                throw new FileNotFoundException("Java не найдена.");

            if (string.IsNullOrWhiteSpace(nickname))
                throw new ArgumentException("Введите никнейм.");

            if (string.IsNullOrWhiteSpace(version))
                throw new ArgumentException("Выберите версию Minecraft.");

            if (!Directory.Exists(gameDirectory))
                throw new DirectoryNotFoundException(
                    "Папка Minecraft не найдена.");

            throw new NotSupportedException(
                "Запуск пока не подключён: сначала нужно установить версию " +
                "и сформировать корректные JVM-аргументы Minecraft.");
        }
    }
}
