namespace GymRanker.BLL.Models
{
    public class MetricCurve
    {
        public int Count { get; set; }
        public double[] Values { get; set; } = [];
        public double[] Pcts { get; set; } = [];
    }
}
