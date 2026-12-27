using GymCalculator.BLL.Services;
using GymRanker.Presentation.Controllers;
using GymRanker.Presentation.Models;
using GymRanker.Tests.Fixtures;

namespace GymRanker.Tests;

public class MilitaryComparisonTests
{
    private readonly MilitaryComparison military = new(ReferenceFixture.Root);

    [Theory]
    [InlineData("run2", "10:15", 615)]
    [InlineData("run24", "0:00", -1)]
    [InlineData("mile", "12:60", -1)]
    [InlineData("mile", "1:3", -1)]
    [InlineData("plank", "0:00", 0)]
    [InlineData("pull", "0", 0)]
    [InlineData("pull", "2.5", -1)]
    [InlineData("pushES", "-1", -1)]
    [InlineData("agility", "15.49", 15.4)]
    [InlineData("agility", "15.50", 15.5)]
    [InlineData("agility", "0.01", -1)]
    [InlineData("agility", "0.09", -1)]
    [InlineData("agility", "0.10", 0.1)]
    [InlineData("agility", "0.19", 0.1)]
    [InlineData("agility", "999.99", 999.9)]
    [InlineData("agility", "1000", -1)]
    [InlineData("throw", "3,10", 3.1)]
    [InlineData("throw", "3.101", -1)]
    [InlineData("thigh", "NaN", -1)]
    public void ValidatesAccordingToProtocol(string key, string text, double expected)
    {
        var item = military.Reference.Movements.Single(m => m.Key == key);
        var parsed = MilitaryComparison.TryRead(item, text, out var value);
        Assert.Equal((decimal)expected, parsed ? value : -1m);
    }

    [Fact]
    public void OnlyCompatibleResultsCarryBetweenCountries()
    {
        var rows = military.Compare("M", new Dictionary<string, decimal>
            { ["run24"] = 720, ["pushNZ"] = 15, ["run2"] = 616, ["plank"] = 40 })
            .ToDictionary(r => r.Test.Code);
        Assert.Equal(Outcome.Met, rows["NZ"].Status);
        Assert.Equal(1, rows["BR"].Met);
        Assert.Equal(1, rows["ES"].Met); // The Spanish plank needs its own measurement.
        Assert.Equal(1, rows["US"].Met);
        Assert.Equal(2, rows["US"].Missing);
        Assert.Equal(Outcome.Short, rows["GB"].Status);
        Assert.Equal(1m, rows["GB"].Requirements[0].Options[0].Gap);
    }

    [Theory]
    [InlineData("M", 3, null, Outcome.Met)]
    [InlineData("M", 0, null, Outcome.Incomplete)]
    [InlineData("M", 2, 33, Outcome.Short)]
    [InlineData("M", 2, 34, Outcome.Met)]
    [InlineData("F", null, 15, Outcome.Met)]
    [InlineData("F", 0, 0, Outcome.Short)]
    public void MarineUpperBodyIsOneRequirement(string sex, int? pulls, int? pushes, Outcome expected)
    {
        var entries = new Dictionary<string, decimal> { ["mile"] = 810, ["plank"] = 40 };
        if (pulls.HasValue) entries.Add("pull", pulls.Value);
        if (pushes.HasValue) entries.Add("pushUS", pushes.Value);
        var us = military.Compare(sex, entries).Single(r => r.Test.Code == "US");
        Assert.Equal(expected, us.Status);
        Assert.Equal(3, us.Requirements.Length);
    }

    [Fact]
    public void MeasuredZeroComesBeforeUnattemptedTests()
    {
        var rows = military.Compare("M", new Dictionary<string, decimal> { ["pushNZ"] = 0 });
        Assert.Equal("NZ", rows[0].Test.Code);
        Assert.Equal(Outcome.Short, rows[0].Status);
        Assert.True(rows[0].HasResults);
        Assert.All(rows.Skip(1), row => Assert.False(row.HasResults));
    }

    [Fact]
    public void ExactFemaleLimitsPassAndOneStepOutsideFails()
    {
        var data = new Dictionary<string, decimal>
        {
            ["mile"] = 900, ["pull"] = 1, ["plank"] = 40, ["plankES"] = 40,
            ["run2"] = 615, ["throw"] = 3.1m, ["thigh"] = 76,
            ["run24"] = 840, ["pushNZ"] = 8, ["pushES"] = 5,
            ["agility"] = 17.1m, ["swim"] = 140
        };
        var tests = military.Compare("F", data);
        Assert.Equal(5, tests.Length);
        Assert.All(tests, row => Assert.Equal(Outcome.Met, row.Status));
        data["run2"] = 778;
        data["run24"] = 960;
        var next = military.Compare("F", data);
        Assert.Equal(Outcome.Met, next.Single(r => r.Test.Code == "ES").Status);
        Assert.Equal(Outcome.Met, next.Single(r => r.Test.Code == "BR").Status);
        data["run2"]++;
        data["swim"]++;
        data["mile"]++;
        Assert.All(military.Compare("F", data), row => Assert.Equal(Outcome.Short, row.Status));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1:70")]
    public void BadOrEmptyFormKeepsInputOutOfIndex(string time)
    {
        var controller = new MilitaryController(military);
        var form = new MilitaryForm { Table = "M", Stats = new() { ["run24"] = time } };
        controller.Compare(form);
        Assert.False(controller.ModelState.IsValid);
        Assert.True(controller.ViewData["NoIndex"] is true);
        Assert.Same(form, controller.ViewData.Model);
        Assert.Null(form.Results);
    }

    [Fact]
    public void ExampleShowsTwoMatchesTwoGapsAndOneMissingEvent()
    {
        var controller = new MilitaryController(military);
        controller.Compare(new MilitaryForm(), example: true);
        var rows = Assert.IsType<MilitaryForm>(controller.ViewData.Model).Results!.ToDictionary(r => r.Test.Code);
        Assert.Equal(Outcome.Met, rows["US"].Status);
        Assert.Equal(Outcome.Met, rows["NZ"].Status);
        Assert.Equal(Outcome.Incomplete, rows["ES"].Status);
        Assert.Equal(1, rows["ES"].Missing);
        Assert.Equal(5m, rows["GB"].Requirements.SelectMany(g => g.Options).Single(o => o.Status == Outcome.Short).Gap);
        Assert.Equal(6m, rows["BR"].Requirements.SelectMany(g => g.Options).Single(o => o.Status == Outcome.Short).Gap);
    }
}
