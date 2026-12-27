using GymCalculator.BLL.Services;
using GymRanker.Tests.Fixtures;

namespace GymRanker.Tests;

public sealed class LiftStandardsTests
{
    [Fact]
    public void BenchTargetsUseInclusiveRanksAndRoundEachUnitIndependently()
    {
        using var snapshot = new TestSnapshot();
        snapshot.WriteManifest(snapshot.CreateManifest());
        var reader = new LiftStandards(snapshot.CreateReader());
        var table = reader.For("Bench");

        Assert.Same(table, reader.For("Bench"));
        Assert.Equal(new DateOnly(2026, 1, 2), table.ExportDate);
        var row = Assert.Single(table.Rows);
        Assert.Equal("83–93 kg", row.Band);
        Assert.Equal(40, row.Count);
        Assert.Equal(new TargetLoad(150, 335), row.P50);
        Assert.Equal(new TargetLoad(200, 445), row.P75);
        Assert.Equal(row.P75, row.P90);
        Assert.Equal(new LiftExample("M", 85, 225, 25, 40, 445), Assert.Single(table.Examples));
        Assert.Equal(new TargetLoad(200, 445), Assert.Single(reader.For("Deadlift").Rows).P50);
    }

    [Theory]
    [InlineData(29, 0)]
    [InlineData(30, 1)]
    public void LimitsDependOnTheSelectedLiftCount(int n, int expectedRows)
    {
        using var snapshot = new TestSnapshot();
        var file = snapshot.PathForAge("30-34");
        var json = File.ReadAllText(file).Replace("\"Bench\": { \"Count\": 40", $"\"Bench\": {{ \"Count\": {n}");
        File.WriteAllText(file, json);
        var reader = new LiftStandards(snapshot.CreateReader());
        var table = reader.For("Bench");

        Assert.Equal(expectedRows, table.Rows.Count);
        Assert.Equal(expectedRows, table.Examples.Count);
        Assert.Equal(40, Assert.Single(reader.For("Squat").Rows).Count);
        Assert.Null(table.ExportDate);
    }

    [Fact]
    public void DoesNotPublishUnverifiedTargets()
    {
        using var snapshot = new TestSnapshot();
        snapshot.WriteManifest(snapshot.CreateManifest());
        File.AppendAllText(snapshot.PathForAge("30-34"), " ");
        var standards = new LiftStandards(snapshot.CreateReader());
        Assert.Throws<InvalidDataException>(() => standards.For("Bench"));
        Assert.Throws<ArgumentOutOfRangeException>(() => standards.For("other"));
    }
}
