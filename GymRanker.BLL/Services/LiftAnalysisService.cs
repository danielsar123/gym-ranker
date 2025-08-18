// GymCalculator.BLL/Services/LiftAnalysisService.cs
using GymRanker.Presentation.Models;

namespace GymCalculator.BLL.Services
{
    public class LiftAnalysisService
    {
        private readonly PrecomputedStats _stats;
        public LiftAnalysisService(PrecomputedStats stats) => _stats = stats;

        public Task<double> GetGlobalPercentileAsync(
            string ageClass, string sex, string metric /* "Wilks" | "Dots" */, decimal value)
        {
            var pct = _stats.GetGlobalPercentile(ageClass, sex, metric, (double)value);
            return Task.FromResult(pct);
        }

        public Task<double> GetLiftPercentileAsync(
            string ageClass, string sex, string weightClassDisplay, string tested /* Tested|Untested|Any */,
            string equipment /* all|raw|single-ply|multi-ply|Any */, string lift /* Bench|Squat|Deadlift */, decimal value)
        {
            var pct = _stats.GetLiftPercentile(ageClass, sex, weightClassDisplay, tested, equipment, lift, (double)value);
            return Task.FromResult(pct);
        }
        public PercentileSeriesResult ComputeGlobal(string ageClass, string sex, string metric, double value)
    => _stats.ComputeGlobal(ageClass, sex, metric, value);

        public PercentileSeriesResult ComputeLift(string ageClass, string sex, string wcDisplayKg,
            string tested, string equipment, string lift, double value)
            => _stats.ComputeLift(ageClass, sex, wcDisplayKg, tested, equipment, lift, value);
        public (double[] values, double[] pcts)? GetGlobalSeries(string ageClass, string sex, string metric)
    => _stats.GetGlobalSeries(ageClass, sex, metric);

        public (double[] values, double[] pcts)? GetLiftSeries(
            string ageClass, string sex, string weightClassDisplay, string tested, string equipment, string lift)
            => _stats.GetLiftSeries(ageClass, sex, weightClassDisplay, tested, equipment, lift);

    }
}
