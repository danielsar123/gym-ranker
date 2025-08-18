namespace GymRanker.Presentation.Models
{
    public class GlobalMetrics
    {
        public int Count { get; set; }
        public MetricCurve? Dots { get; set; }
        public MetricCurve? Wilks { get; set; }
    }
}
