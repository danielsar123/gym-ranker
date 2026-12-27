using GymRanker.Tests.Fixtures;

namespace GymRanker.Tests;

public sealed class PrecomputedStatsTests : IDisposable
{
    private readonly TestSnapshot _snapshot = new();

    [Theory]
    [InlineData(99.99, 0)]
    [InlineData(100, 50)]
    [InlineData(125, 50)]
    [InlineData(150, 75)]
    [InlineData(199.99, 75)]
    [InlineData(200, 100)]
    [InlineData(201, 100)]
    public void LiftPercentile_Uses_Inclusive_Ecdf_Steps(double input, double expected)
    {
        var reader = _snapshot.CreateReader();

        var result = reader.ComputeLift("24-29", "M", "93kg", "Tested", "Raw", "Bench", input);

        Assert.Equal(expected, result.Percentile);
        Assert.Equal(40, result.SampleCount);
        Assert.Equal(new[] { 100d, 150d, 200d }, result.Values);
        Assert.Equal(new[] { 50d, 75d, 100d }, result.Pcts);
        Assert.Equal(expected, reader.GetLiftPercentile("24-29", "M", "93kg", "Tested", "Raw", "Bench", input));
    }

    [Theory]
    [InlineData(149.99, 0)]
    [InlineData(150, 100)]
    [InlineData(150.01, 100)]
    public void LiftPercentile_Handles_All_Tied_Observations(double input, double expected)
    {
        var result = _snapshot.CreateReader().ComputeLift("24-29", "M", "93kg", "Tested", "Raw", "Squat", input);

        Assert.Equal(expected, result.Percentile);
        Assert.Equal(29, result.SampleCount);
        Assert.Equal(new[] { 150d }, result.Values);
        Assert.Equal(new[] { 100d }, result.Pcts);
    }

    [Theory]
    [InlineData("M", "93kg", "Tested", "All", "Bench", 150, 80, 60)]
    [InlineData("M", " 93KG ", "tested", "rAw", "Bench", 150, 75, 40)]
    [InlineData("M", "93kg", "Untested", "Raw", "Bench", 150, 60, 35)]
    [InlineData("M", "93kg", "Tested", "Single-ply", "Bench", 150, 90, 20)]
    [InlineData("M", "83kg", "Tested", "Raw", "Bench", 100, 60, 30)]
    [InlineData("f", "63kg", "Tested", "Raw", "Bench", 60, 60, 30)]
    [InlineData("M", "93kg", "Tested", "Raw", "Deadlift", 200, 60, 30)]
    public void LiftPercentile_Resolves_The_Selected_Cohort_And_Metric(
        string sex, string band, string tested, string equipment, string lift,
        double input, double expected, int expectedCount)
    {
        var result = _snapshot.CreateReader().ComputeLift("24-29", sex, band, tested, equipment, lift, input);

        Assert.Equal(expected, result.Percentile);
        Assert.Equal(expectedCount, result.SampleCount);
    }

    [Theory]
    [InlineData("24-29", "M", "Dots", 300, 75, 40)]
    [InlineData("24-29", "M", "Wilks", 300, 20, 30)]
    [InlineData("24-29", "F", "Dots", 200, 50, 30)]
    [InlineData("30-34", "M", "dots", 300, 25, 40)]
    public void GlobalPercentile_Resolves_Age_Sex_And_Score(
        string ageClass, string sex, string metric, double input, double expected, int expectedCount)
    {
        var reader = _snapshot.CreateReader();

        var result = reader.ComputeGlobal(ageClass, sex, metric, input);

        Assert.Equal(expected, result.Percentile);
        Assert.Equal(expectedCount, result.SampleCount);
        Assert.Equal(expected, reader.GetGlobalPercentile(ageClass, sex, metric, input));
    }

    [Theory]
    [InlineData("M", "105kg", "Tested", "Raw", "Bench")]
    [InlineData("F", "93kg", "Tested", "Raw", "Bench")]
    [InlineData("M", "93kg", "Tested", "Multi-ply", "Bench")]
    [InlineData("M", "93kg", "Tested", "Single-ply", "Squat")]
    public void LiftPercentile_Returns_Empty_Result_For_Unavailable_Cohort_Or_Metric(
        string sex, string band, string tested, string equipment, string lift)
    {
        var result = _snapshot.CreateReader().ComputeLift("24-29", sex, band, tested, equipment, lift, 150);

        Assert.Equal(0, result.Percentile);
        Assert.Equal(0, result.SampleCount);
        Assert.Null(result.Values);
        Assert.Null(result.Pcts);
    }

    [Theory]
    [InlineData("24-29", "F", "Wilks")]
    [InlineData("30-34", "F", "Dots")]
    [InlineData("24-29", "M", "Unknown")]
    public void GlobalPercentile_Returns_Empty_Result_For_Unavailable_Score(
        string ageClass, string sex, string metric)
    {
        var reader = _snapshot.CreateReader();

        var result = reader.ComputeGlobal(ageClass, sex, metric, 300);

        Assert.Equal(0, result.Percentile);
        Assert.Equal(0, result.SampleCount);
        Assert.Null(result.Values);
        Assert.Null(result.Pcts);
        Assert.Null(reader.GetGlobalSeries(ageClass, sex, metric));
    }

    public void Dispose() => _snapshot.Dispose();
}
