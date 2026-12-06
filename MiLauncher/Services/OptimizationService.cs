using System;

namespace MiLauncher.Services
{
    public class OptimizationService
    {
        public int GetRecommendedRam()
        {
            long totalRam = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;

            int totalMb = (int)(totalRam / 1024 / 1024);

            int recommended = totalMb / 2;

            return Math.Clamp(recommended, 2048, 8192);
        }

        public string GetOptimizationInfo()
        {
            return
                "Рекомендации по оптимизации:\n" +
                "- Выделять игре не всю оперативную память\n" +
                "- Уменьшить дальность прорисовки\n" +
                "- Отключить лишние частицы\n" +
                "- Использовать Sodium для Fabric";
        }
    }
}
