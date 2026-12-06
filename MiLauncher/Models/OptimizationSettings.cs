namespace MiLauncher.Models
{
    public class OptimizationSettings
    {
        public bool EnableOptimization { get; set; } = true;

        public bool ReduceParticles { get; set; } = true;

        public bool ReduceEntities { get; set; } = true;

        public bool ReduceRenderDistance { get; set; } = false;

        public bool EnableMemoryOptimization { get; set; } = true;

        public int RenderDistance { get; set; } = 8;

        public int RamMb { get; set; } = 4096;
    }
}
