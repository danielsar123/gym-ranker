using System.Collections.Concurrent;
using GymRanker.BLL;
using GymRanker.BLL.Utils;

namespace GymCalculator.BLL.Services;

public sealed record TargetLoad(decimal Kg, decimal Lb);
public sealed record StandardRow(string Sex, string Band, int Count, TargetLoad P50, TargetLoad P75, TargetLoad P90);
public sealed record LiftExample(string Sex, int BodyweightKg, int LiftLb, double Rank, int Count, decimal TargetLb);
public sealed record StandardTable(IReadOnlyList<StandardRow> Rows, IReadOnlyList<LiftExample> Examples, DateOnly? ExportDate);

// Only the three public examples are cached. Personal comparisons never enter this cache.
public sealed class LiftStandards(PrecomputedStats stats)
{
    private readonly ConcurrentDictionary<string, StandardTable> _cache = new();

    public StandardTable For(string lift) => _cache.GetOrAdd(lift, Build);

    private StandardTable Build(string lift)
    {
        var (men, women) = lift switch
        {
            "Bench" => (225, 135),
            "Squat" => (315, 225),
            "Deadlift" => (405, 315),
            _ => throw new ArgumentOutOfRangeException(nameof(lift))
        };
        var rows = new List<StandardRow>();
        var examples = new List<LiftExample>();
        foreach (var sex in new[] { "M", "F" })
        {
            int bodyweight = sex == "M" ? 85 : 65;
            int milestone = sex == "M" ? men : women;
            decimal kg = milestone / CalculatorConstants.LbPerKg;
            foreach (var (key, label) in WeightClassHelper.Classes(sex))
            {
                var series = stats.ComputeLift(AgeClassHelper.ToAgeClass(32), sex, key, "Tested", "Raw", lift, (double)kg);
                if (!series.HasReliableData) continue;

                // Independent rounding: the lightest qualifying 5 lb load may not equal the converted kg target.
                var metric = LiftTargetCalculator.BuildTargets(series, kg, CalculatorConstants.Kilograms);
                var pounds = LiftTargetCalculator.BuildTargets(series, milestone, CalculatorConstants.Pounds);
                if (metric is null || pounds is null) continue;
                TargetLoad At(int rank) => new(metric[rank - 1].Weight, pounds[rank - 1].Weight);
                rows.Add(new(sex, label, series.SampleCount, At(50), At(75), At(90)));

                if (key == WeightClassHelper.Bucket(bodyweight, sex))
                    examples.Add(new(sex, bodyweight, milestone, series.Percentile, series.SampleCount, At(75).Lb));
            }
        }
        return new(rows.AsReadOnly(), examples.AsReadOnly(), stats.Manifest?.SourceExportDate);
    }
}
