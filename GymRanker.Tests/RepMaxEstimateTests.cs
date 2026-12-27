using GymCalculator.BLL.Services;

namespace GymRanker.Tests;

public sealed class RepMaxEstimateTests
{
    [Fact]
    public void SingleAndTenRepLoadsUseThePublishedCoefficients()
    {
        var set = new RepMaxEstimate(100m, 1);
        Assert.Equal(100m, set.OneRepMax);
        Assert.Equal(88.88m, set.LoadFor(5));
        Assert.Equal(74.98m, set.LoadFor(10));
        Assert.Equal(100m, new RepMaxEstimate(74.98m, 10).OneRepMax);
        Assert.Null(set.TargetReps);
    }

    [Fact]
    public void RepChartReproducesTheSetAndDropsWithEachAdditionalRep()
    {
        for (var reps = 1; reps <= 10; reps++)
        {
            var set = new RepMaxEstimate(82.75m, reps, 82.75m);
            Assert.Equal(82.75m, set.LoadFor(reps));
            Assert.Equal(reps, set.TargetReps);
            for (var n = 2; n <= 10; n++)
                Assert.True(set.LoadFor(n) < set.LoadFor(n - 1));
        }
    }

    [Fact]
    public void TargetMatchesTheDisplayedChartAndDoesNotExtrapolate()
    {
        Assert.Equal(90.01m, new RepMaxEstimate(80m, 5).OneRepMax);
        Assert.Equal(3, new RepMaxEstimate(80m, 5, 85m).TargetReps);
        Assert.Equal(2, new RepMaxEstimate(80m, 5, 85.01m).TargetReps);
        Assert.Equal(1, new RepMaxEstimate(100m, 1, 100m).TargetReps);
        Assert.Null(new RepMaxEstimate(100m, 1, 100.01m).TargetReps);
        Assert.Equal(10, new RepMaxEstimate(100m, 1, 74.98m).TargetReps);
        Assert.Equal(9, new RepMaxEstimate(100m, 1, 75m).TargetReps);
        Assert.Null(new RepMaxEstimate(100m, 1, 74.97m).TargetReps);
    }

    [Fact]
    public void EveryChartWeightCanBeEnteredAsATargetWithoutRoundingTheMaxFirst()
    {
        var set = new RepMaxEstimate(80m, 5);
        for (var count = 1; count <= 10; count++)
        {
            var target = new RepMaxEstimate(set.Weight, set.Reps, set.LoadFor(count));
            Assert.Equal(count, target.TargetReps);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(11)]
    [InlineData(37)]
    public void RejectsUnsupportedCounts(int reps)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RepMaxEstimate(80m, reps));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RepMaxEstimate(80m, 1).LoadFor(reps));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(2501)]
    public void RejectsUnsupportedLoads(int weight)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RepMaxEstimate(weight, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RepMaxEstimate(80m, 1, weight));
    }
}
