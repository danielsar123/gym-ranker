namespace GymRanker.Presentation.Models
{
    using GymRanker.BLL.Models;

    public class PercentileResultViewModel
    {
        public bool HasReliablePercentileData { get; set; }
        public string? NoDataMessage { get; set; }

        public double Percentile { get; set; }
        public int HeadlinePercentile => (int)Math.Round(Percentile, MidpointRounding.AwayFromZero);
        public int SampleCount { get; set; }

        // Specific mode
        public string? Lift { get; set; }
        public string? WeightClassLabel { get; set; }
        public LiftTarget[]? LiftTargets { get; set; }

        // Global mode
        public string? GlobalMetric { get; set; }

        // Common
        public string? AgeClass { get; set; }
        public string? Sex { get; set; }
        public string? Tested { get; set; }
        public string? Equipment { get; set; }

        // Chart data
        public double[]? SeriesValues { get; set; }
        public double[]? SeriesPcts { get; set; }
        public double? UserX { get; set; }
        public string? XLabel { get; set; }
        public string? XUnit { get; set; }

    }
}
