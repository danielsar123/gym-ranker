using GymCalculator.BLL.Services;
using GymRanker.BLL.Models;

namespace GymRanker.Tests;

public sealed class LiftTargetCalculatorTests
{
    [Fact]
    public void BuildTargets_Rounds_Tied_Kilogram_Lifts_Up_And_Preserves_The_Original_Lift_For_The_Gap()
    {
        var series = Series([101.25], [100], count: 30);

        var targets = LiftTargetCalculator.BuildTargets(series, 97.25m, "kg");

        Assert.NotNull(targets);
        Assert.Equal(100, targets.Length);
        Assert.All(targets, target =>
        {
            Assert.Equal(102.5m, target.Weight);
            Assert.Equal(5.25m, target.Increase);
            Assert.Equal(100d, target.Percentile);
        });
    }

    [Fact]
    public void BuildTargets_Uses_The_First_Weight_On_A_Percentile_Plateau()
    {
        var series = Series([100, 120, 130, 140, 150], [40, 75, 75, 75, 100]);

        var targets = LiftTargetCalculator.BuildTargets(series, 90m, "kg");

        Assert.NotNull(targets);
        Assert.Equal(120m, targets[75 - 1].Weight);
        Assert.Equal(150m, targets[76 - 1].Weight);
    }

    [Fact]
    public void BuildTargets_Converts_Before_Rounding_And_Reports_The_Rank_At_The_Rounded_Load()
    {
        // 133.81 kg converts to 295.0002022 lb. A lift of 295 lb falls just short.
        // 300 lb clears the 136 kg breakpoint but falls short of 136.08 kg.
        var series = Series([133.81, 136, 136.08], [75, 90, 100]);

        var targets = LiftTargetCalculator.BuildTargets(series, 295m, "lb");

        Assert.NotNull(targets);
        var target = targets[75 - 1];
        Assert.Equal(300m, target.Weight);
        Assert.Equal(5m, target.Increase);
        Assert.Equal(90d, target.Percentile);
    }

    [Fact]
    public void BuildTargets_Recognizes_An_Exact_Lift_Before_Rounding_The_Pound_Target()
    {
        var series = Series([150, 200], [75, 100], currentPercentile: 75);

        var targets = LiftTargetCalculator.BuildTargets(series, 330.693m, "lb");

        Assert.NotNull(targets);
        Assert.Equal(335m, targets[75 - 1].Weight);
        Assert.Equal(0m, targets[75 - 1].Increase);
    }

    [Fact]
    public void BuildTargets_Uses_The_Unrounded_Percentile_When_Checking_Progress()
    {
        var series = Series([100, 101.1, 105], [74.9, 75.1, 100], currentPercentile: 74.9, count: 1000);

        var targets = LiftTargetCalculator.BuildTargets(series, 100m, "kg");

        Assert.NotNull(targets);
        Assert.Equal(0m, targets[74 - 1].Increase);
        var target = targets[75 - 1];
        Assert.Equal(102.5m, target.Weight);
        Assert.Equal(2.5m, target.Increase);
        Assert.Equal(75.1, target.Percentile);
    }

    [Theory]
    [InlineData("kg", 0)]
    [InlineData("lb", -1)]
    [InlineData("oz", 90)]
    public void BuildTargets_Rejects_Invalid_Lifts_Or_Units(string unit, int lift)
    {
        var series = Series([100, 150], [50, 100]);

        Assert.Null(LiftTargetCalculator.BuildTargets(series, lift, unit));
    }

    [Fact]
    public void BuildTargets_Returns_No_Targets_For_Unavailable_Incomplete_Or_Sparse_Curves()
    {
        Assert.Null(LiftTargetCalculator.BuildTargets(Series(null, null), 90m, "kg"));
        Assert.Null(LiftTargetCalculator.BuildTargets(Series([], []), 90m, "kg"));
        Assert.Null(LiftTargetCalculator.BuildTargets(Series([100], [75, 100]), 90m, "kg"));
        Assert.Null(LiftTargetCalculator.BuildTargets(Series([100], [100], count: 29), 90m, "kg"));
        Assert.Null(LiftTargetCalculator.BuildTargets(Series([100], [70]), 90m, "kg"));
    }

    [Theory]
    [InlineData("kg")]
    [InlineData("lb")]
    public void BuildTargets_Returns_The_Lightest_Qualifying_Weight_For_Every_Goal(string unit)
    {
        // Count individual observations independently of the calculator's lookup.
        decimal[] valuesKg = [95, 100, 100.25m, 101, 102.75m, 133.81m, 136, 136.08m, 150, 200];
        var observations = valuesKg.SelectMany(v => Enumerable.Repeat(v, 4)).ToArray();
        var unitsPerKg = unit == "lb" ? 2.20462m : 1m;
        var increment = unit == "lb" ? 5m : 2.5m;
        var current = 101m * unitsPerKg;
        double Rank(decimal weight) =>
            100d * observations.Count(kg => kg * unitsPerKg <= weight) / observations.Length;

        var series = Series(valuesKg.Select(kg => (double)kg).ToArray(),
            valuesKg.Select(kg => Rank(kg * unitsPerKg)).ToArray(), Rank(current), observations.Length);
        var targets = LiftTargetCalculator.BuildTargets(series, current, unit);

        Assert.NotNull(targets);
        Assert.Equal(100, targets.Length);
        for (int goal = 1; goal <= 100; goal++)
        {
            var target = targets[goal - 1];
            Assert.Equal(0m, target.Weight % increment);
            Assert.Equal(Rank(target.Weight), target.Percentile);
            Assert.True(target.Percentile >= goal);
            Assert.True(Rank(target.Weight - increment) < goal);
            Assert.Equal(Rank(current) >= goal ? 0m : target.Weight - current, target.Increase);
        }
    }

    private static PercentileSeriesResult Series(
        double[]? values, double[]? pcts, double currentPercentile = 0, int count = 40) => new()
    {
        Values = values,
        Pcts = pcts,
        Percentile = currentPercentile,
        SampleCount = count
    };
}
