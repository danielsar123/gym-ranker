namespace GymRanker.BLL.Models
{
    public sealed class PercentileSeriesResult
    {
        public double Percentile { get; init; }
        public double[]? Values { get; init; }   // for ECDF chart (optional)
        public double[]? Pcts { get; init; }     // for ECDF chart (optional)
        public int SampleCount { get; init; }    // authoritative Count from the selected node

        public bool HasReliableData => SampleCount >= CalculatorConstants.MinimumSampleCount && Values is { Length: > 0 }
            && Pcts?.Length == Values.Length;
    }
}
