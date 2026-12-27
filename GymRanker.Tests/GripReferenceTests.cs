using GymCalculator.BLL.Services;
using GymRanker.Presentation.Controllers;
using GymRanker.Presentation.Models;
using GymRanker.Tests.Fixtures;

namespace GymRanker.Tests;

public class GripReferenceTests
{
    private readonly GripReference grip = new(ReferenceFixture.Root);

    [Theory]
    [InlineData(53.1, 1)]
    [InlineData(53.2, 2)]
    [InlineData(59.5, 3)]
    [InlineData(66.5, 4)]
    public void ExactCutEntersHigherBand(double total, int expected)
    {
        var result = grip.Compare("F", 20, 25, (decimal)total - 25, "kg");
        Assert.Equal(expected, result!.Quartile);
        Assert.Equal(858, result.Group.Count);
    }

    [Fact]
    public void PooledSnapshotAndConversionMatchReference()
    {
        Assert.Equal(9794, grip.ParticipantCount);
        Assert.Equal(1113, grip.SurveyAdultCount - grip.ParticipantCount);
        var result = grip.Compare("M", 70, 78, 78, "lb");
        Assert.Equal(grip.Compare("M", 70, 35, 35.8m, "kg"), result);
        Assert.Equal(70.7m, result!.Group.Median);
        Assert.Equal(3, result.Quartile);
    }

    [Theory]
    [InlineData("M", 19, 1, "kg")]
    [InlineData("F", 80, 1, "kg")]
    [InlineData("M", 30, 0, "kg")]
    [InlineData("M", 30, -1, "kg")]
    [InlineData("M", 30, 1, "oz")]
    [InlineData("?", 30, 1, "kg")]
    public void NoFallbackForInvalidChoices(string sex, int band, int right, string unit) =>
        Assert.Null(grip.Compare(sex, band, 30, right, unit));

    [Fact]
    public void InvalidPostPreservesFieldsAndDisablesIndexing()
    {
        var controller = new GripController(grip);
        var form = new GripForm { Left = 42 };
        controller.ModelState.AddModelError("Right", "Missing");
        controller.Compare(form);
        Assert.True(controller.ViewData["NoIndex"] is true);
        Assert.Same(form, controller.ViewData.Model);
        Assert.Null(form.Result);
    }
}
