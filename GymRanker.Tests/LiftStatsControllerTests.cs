using GymCalculator.BLL.Services;
using GymCalculator.Presentation.Controllers;
using GymRanker.Presentation.Models;
using GymRanker.Tests.Fixtures;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace GymRanker.Tests;

public sealed class LiftStatsControllerTests : IDisposable
{
    private const decimal LbPerKg = 2.20462m;
    private readonly TestSnapshot _snapshot = new();

    [Fact]
    public void SpecificPercentile_Returns_Same_Result_For_Equivalent_Kg_And_Lb_Inputs()
    {
        var controller = CreateController();

        var kg = ResultModel(controller.SpecificPercentile(Specific(bodyweight: 85, liftValue: 150)));
        var lb = ResultModel(controller.SpecificPercentile(Specific(
            bodyweight: 85 * LbPerKg, liftValue: 150 * LbPerKg, unit: "lb")));

        Assert.True(kg.HasReliablePercentileData);
        Assert.True(lb.HasReliablePercentileData);
        Assert.Equal("24-29", kg.AgeClass);
        Assert.Equal(kg.AgeClass, lb.AgeClass);
        Assert.Equal(75, kg.Percentile);
        Assert.Equal(kg.Percentile, lb.Percentile);
        Assert.Equal(40, kg.SampleCount);
        Assert.Equal(kg.SampleCount, lb.SampleCount);
        Assert.Equal(kg.SeriesValues, lb.SeriesValues);
        Assert.Equal(kg.SeriesPcts, lb.SeriesPcts);
        Assert.Equal(150d, kg.UserX);
        Assert.Equal(150d, lb.UserX);
        Assert.Equal("83–93 kg", kg.WeightClassLabel);
        Assert.Equal("183–205 lb", lb.WeightClassLabel);
        Assert.Equal("Bench (kg)", kg.XLabel);
        Assert.Equal("Bench (lb)", lb.XLabel);
        Assert.Equal("kg", kg.XUnit);
        Assert.Equal("lb", lb.XUnit);
    }

    [Theory]
    [InlineData("kg", 85, 120, 150, 30)]
    [InlineData("lb", 187, 265, 335, 70)]
    [InlineData("lb", 187, 331, 335, 0)]
    public void SpecificPercentile_Uses_The_Original_Lift_And_Unit_For_Targets(
        string unit, int bodyweight, int lift, int weight, int increase)
    {
        var controller = CreateController();
        var result = ResultModel(controller.SpecificPercentile(Specific(bodyweight, lift, unit)));

        Assert.NotNull(result.LiftTargets);
        var target = result.LiftTargets[75 - 1];
        Assert.Equal((decimal)weight, target.Weight);
        Assert.Equal((decimal)increase, target.Increase);
        Assert.Equal(75, target.Percentile);

        var resubmitted = ResultModel(controller.SpecificPercentile(Specific(bodyweight, target.Weight, unit)));
        Assert.Equal(target.Percentile, resubmitted.Percentile);
    }

    [Theory]
    [InlineData("kg", false, 20, 30)]
    [InlineData("kg", true, 80, 40)]
    [InlineData("lb", false, 20, 30)]
    [InlineData("lb", true, 80, 40)]
    public void SpecificPercentile_Converts_Units_Before_Selecting_WeightClass(
        string unit, bool aboveBoundary, double expectedPercentile, int expectedCount)
    {
        var measuredKg = aboveBoundary ? 120.01m : 120m;
        var multiplier = unit == "lb" ? LbPerKg : 1m;

        var result = ResultModel(CreateController().SpecificPercentile(Specific(
            bodyweight: measuredKg * multiplier, liftValue: 100 * multiplier, unit: unit)));

        Assert.True(result.HasReliablePercentileData);
        Assert.Equal(expectedPercentile, result.Percentile);
        Assert.Equal(expectedCount, result.SampleCount);
        Assert.Equal(100d, result.UserX);
    }

    [Theory]
    [InlineData("Squat", "Raw", 150, 29, 100, false)]
    [InlineData("Deadlift", "Raw", 200, 30, 60, true)]
    [InlineData("Bench", "Raw", 90, 40, 0, true)]
    [InlineData("Squat", "Single-ply", 150, 0, 0, false)]
    [InlineData("Bench", "Multi-ply", 150, 0, 0, false)]
    public void SpecificPercentile_Distinguishes_Insufficient_Data_From_A_Valid_Percentile(
        string lift, string equipment, int liftValue, int expectedCount, double expectedPercentile, bool reliable)
    {
        var result = ResultModel(CreateController().SpecificPercentile(Specific(
            bodyweight: 85, liftValue: liftValue, lift: lift, equipment: equipment)));

        Assert.Equal(expectedCount, result.SampleCount);
        Assert.Equal(expectedPercentile, result.Percentile);
        Assert.Equal(reliable, result.HasReliablePercentileData);
        Assert.Equal(reliable, result.LiftTargets is not null);
        if (reliable)
        {
            Assert.Null(result.NoDataMessage);
            Assert.NotEmpty(result.SeriesValues!);
            Assert.NotEmpty(result.SeriesPcts!);
        }
        else
        {
            Assert.False(string.IsNullOrWhiteSpace(result.NoDataMessage));
        }
    }

    [Theory]
    [InlineData(29, "24-29", "Dots", 75, 40)]
    [InlineData(30, "30-34", "Dots", 25, 40)]
    [InlineData(29, "24-29", "Wilks", 20, 30)]
    public void GlobalPercentile_Uses_The_Correct_Partition_And_Score(
        int age, string ageClass, string metric, double expectedPercentile, int expectedCount)
    {
        var result = ResultModel(CreateController().GlobalPercentile(new GlobalProfileDto
        {
            Age = age,
            Sex = "M",
            GlobalMetric = metric,
            GlobalValue = 300
        }));

        Assert.True(result.HasReliablePercentileData);
        Assert.Equal(ageClass, result.AgeClass);
        Assert.Equal(metric, result.GlobalMetric);
        Assert.Null(result.LiftTargets);
        Assert.Equal(metric, result.XLabel);
        Assert.Equal(300d, result.UserX);
        Assert.Equal(expectedPercentile, result.Percentile);
        Assert.Equal(expectedCount, result.SampleCount);
    }

    [Fact]
    public void GlobalPercentile_Reports_Unavailable_Score_As_Insufficient_Data()
    {
        var result = ResultModel(CreateController().GlobalPercentile(new GlobalProfileDto
        {
            Age = 25,
            Sex = "F",
            GlobalMetric = "Wilks",
            GlobalValue = 300
        }));

        Assert.False(result.HasReliablePercentileData);
        Assert.False(string.IsNullOrWhiteSpace(result.NoDataMessage));
        Assert.Equal(0, result.SampleCount);
        Assert.Null(result.SeriesValues);
        Assert.Null(result.SeriesPcts);
    }

    [Fact]
    public void Invalid_Specific_Request_Preserves_Form_Inputs()
    {
        var controller = CreateController();
        var dto = Specific(bodyweight: 187, liftValue: 225, unit: "lb", lift: "Squat", equipment: "Single-ply");
        dto.Age = 101;
        dto.Tested = "Untested";
        controller.ModelState.AddModelError(nameof(dto.Age), "Invalid age.");

        var view = Assert.IsType<ViewResult>(controller.SpecificPercentile(dto));

        Assert.Equal("Create", view.ViewName);
        var form = Assert.IsType<PercentileFormViewModel>(view.Model);
        Assert.Equal("Specific", form.Mode);
        Assert.Equal(dto.Sex, form.Sex);
        Assert.Equal(dto.Age, form.Age);
        Assert.Equal(dto.Unit, form.Unit);
        Assert.Equal(dto.Bodyweight, form.Bodyweight);
        Assert.Equal(dto.Lift, form.Lift);
        Assert.Equal(dto.LiftValue, form.LiftValue);
        Assert.Equal(dto.Tested, form.Tested);
        Assert.Equal(dto.Equipment, form.Equipment);
    }

    [Fact]
    public void Invalid_Global_Request_Preserves_Form_Inputs()
    {
        var controller = CreateController();
        var dto = new GlobalProfileDto { Age = 25, Sex = "F", GlobalMetric = "Dots", GlobalValue = null };
        controller.ModelState.AddModelError(nameof(dto.GlobalValue), "Score is required.");

        var view = Assert.IsType<ViewResult>(controller.GlobalPercentile(dto));

        Assert.Equal("Create", view.ViewName);
        var form = Assert.IsType<PercentileFormViewModel>(view.Model);
        Assert.Equal("Global", form.Mode);
        Assert.Equal(dto.Sex, form.Sex);
        Assert.Equal(dto.Age, form.Age);
        Assert.Equal(dto.GlobalMetric, form.GlobalMetric);
        Assert.Null(form.GlobalValue);
    }

    [Fact]
    public void Methodology_Uses_The_Active_Dataset_Manifest()
    {
        _snapshot.WriteManifest(_snapshot.CreateManifest());
        var reader = _snapshot.CreateReader();

        var view = Assert.IsType<ViewResult>(new MethodologyController(reader).Index());

        Assert.NotNull(reader.Manifest);
        Assert.Same(reader.Manifest, view.Model);
    }

    private LiftStatsController CreateController() =>
        new(new LiftAnalysisService(_snapshot.CreateReader()), NullLogger<LiftStatsController>.Instance);

    private static SpecificProfileDto Specific(decimal bodyweight, decimal liftValue,
        string unit = "kg", string lift = "Bench", string equipment = "Raw") => new()
    {
        Age = 25,
        Sex = "M",
        Unit = unit,
        Bodyweight = bodyweight,
        Lift = lift,
        LiftValue = liftValue,
        Tested = "Tested",
        Equipment = equipment
    };

    private static PercentileResultViewModel ResultModel(IActionResult action)
    {
        var view = Assert.IsType<ViewResult>(action);
        Assert.Equal("Result", view.ViewName);
        return Assert.IsType<PercentileResultViewModel>(view.Model);
    }

    public void Dispose() => _snapshot.Dispose();
}
