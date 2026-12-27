using GymCalculator.BLL.Services;
using GymRanker.Presentation.Controllers;
using GymRanker.Presentation.Models;
using GymRanker.Tests.Fixtures;

namespace GymRanker.Tests;

public class RepetitionTests
{
    private readonly RepetitionBenchmarks benchmarks = new(ReferenceFixture.Root);

    [Theory]
    [InlineData("M", 17, 80, 69, 12, 70)]
    [InlineData("M", 21, 87, 70, 15, 73)]
    [InlineData("F", 26, 26, 48, 6, 70)]
    [InlineData("F", 51, 10, 40, 2, 60)]
    [InlineData("F", 36, 43, 70, 5, 71)]
    [InlineData("M", 51, 20, 40, 18, 100)]
    public void ReproducesPublishedPoints(string table, int band, int push, int pushScore, int pull, int pullScore)
    {
        var row = benchmarks.Marines.Single(g => g.Table == table && g.Start == band);
        Assert.Equal(pushScore, row.Push.Points(push));
        Assert.Equal(pullScore, row.Pull.Points(pull));
    }

    [Fact]
    public void EveryTableCoversAgesAndFindsSmallestImprovement()
    {
        foreach (var table in new[] { "F", "M" })
        {
            var groups = benchmarks.Marines.Where(g => g.Table == table).ToArray();
            for (int age = 17; age <= 100; age++)
                Assert.Single(groups, g => age >= g.Start && (g.End == null || age <= g.End));

            foreach (var scale in groups.SelectMany(g => new[] { g.Push, g.Pull }))
            {
                Assert.Null(scale.Points(scale.Minimum - 1));
                Assert.Equal(scale.Floor, scale.Points(scale.Minimum));
                Assert.Equal(scale.Cap, scale.Points(scale.Maximum + 1));
                Assert.Null(scale.FirstAbove(scale.Cap));
                for (int score = scale.Floor; score < scale.Cap; score++)
                {
                    int next = scale.FirstAbove(score)!.Value;
                    Assert.True(scale.Points(next) > score);
                    Assert.True(scale.Points(next - 1) <= score);
                }
            }
        }
    }

    [Fact]
    public void OneMoreRepMayNotChangePoints()
    {
        var scale = benchmarks.Marines.Single(g => g.Table == "M" && g.Start == 21).Push;
        Assert.Equal(69, scale.Points(85));
        Assert.Equal(87, scale.FirstAbove(69));
        Assert.Throws<ArgumentOutOfRangeException>(() => scale.Points(-1));
    }

    [Fact]
    public void ZeroPullUpsRetainBothReportedCutoffs()
    {
        var form = new RepetitionForm { Pull = 0, Group = "F" };
        var controller = new RepetitionsController(benchmarks);
        controller.Benchmark(form);
        Assert.True(controller.ViewData["NoIndex"] is true);
        Assert.Null(form.Pft);
        Assert.Contains("both", form.Recruit!.Pull.Position(0));
        Assert.Equal("At the 75th percentile cutoff", form.Recruit.Pull.Position(1));
        Assert.Equal("At the median", form.Recruit.Push.Position(10));
    }

    [Theory]
    [InlineData(17, null)]
    [InlineData(16, 4)]
    [InlineData(52, 4)]
    [InlineData(null, 4)]
    public void InvalidBandOrEmptyInputReturnsNoScore(int? band, int? push)
    {
        var controller = new RepetitionsController(benchmarks);
        var form = new RepetitionForm { Age = band, Push = push, Group = "M" };
        controller.Score(form);
        Assert.False(controller.ModelState.IsValid);
        Assert.True(controller.ViewData["NoIndex"] is true);
        Assert.Same(form, controller.ViewData.Model);
        Assert.Null(form.Pft);
    }
}
