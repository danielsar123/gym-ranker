using System.ComponentModel.DataAnnotations;
using GymRanker.Presentation.Models;

namespace GymRanker.Tests;

public sealed class ProfileValidationTests
{
    [Fact]
    public void SpecificProfile_Rejects_Invalid_Input_Fields()
    {
        var dto = new SpecificProfileDto
        {
            Age = 101,
            Sex = "X",
            Unit = "stones",
            Bodyweight = 0,
            Lift = "Total",
            LiftValue = -1,
            Tested = "Any",
            Equipment = "Wraps"
        };
        var errors = new List<ValidationResult>();

        Assert.False(Validator.TryValidateObject(dto, new ValidationContext(dto), errors, validateAllProperties: true));
        Assert.Equal(
            new[] { "Age", "Bodyweight", "Equipment", "Lift", "LiftValue", "Sex", "Tested", "Unit" },
            errors.SelectMany(error => error.MemberNames).Distinct().OrderBy(name => name));
    }

    [Fact]
    public void GlobalProfile_Rejects_Unsupported_Category_And_Missing_Score()
    {
        var dto = new GlobalProfileDto { Age = 7, Sex = "X", GlobalMetric = "IPF", GlobalValue = null };
        var errors = new List<ValidationResult>();

        Assert.False(Validator.TryValidateObject(dto, new ValidationContext(dto), errors, validateAllProperties: true));
        Assert.Equal(
            new[] { "Age", "GlobalMetric", "GlobalValue", "Sex" },
            errors.SelectMany(error => error.MemberNames).Distinct().OrderBy(name => name));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Profiles_Reject_Fractional_Values_Outside_The_Advertised_Ranges(bool aboveMaximum)
    {
        var specific = new SpecificProfileDto
        {
            Sex = "M",
            Age = aboveMaximum ? 101 : 7,
            Bodyweight = aboveMaximum ? 700.01m : 29.99m,
            LiftValue = aboveMaximum ? 1200.01m : 19.99m
        };
        var global = new GlobalProfileDto { Sex = "F", Age = 30, GlobalValue = aboveMaximum ? 900.01m : 39.99m };
        var errors = new List<ValidationResult>();

        Assert.False(Validator.TryValidateObject(specific, new ValidationContext(specific), errors, validateAllProperties: true));
        Assert.False(Validator.TryValidateObject(global, new ValidationContext(global), errors, validateAllProperties: true));
        var messages = errors.ToDictionary(error => error.MemberNames.Single(), error => error.ErrorMessage);
        Assert.Equal("Please enter an age between 8 and 100.", messages[nameof(specific.Age)]);
        Assert.Equal("Please enter a bodyweight between 30 and 700.", messages[nameof(specific.Bodyweight)]);
        Assert.Equal("Please enter a lift between 20 and 1200.", messages[nameof(specific.LiftValue)]);
        Assert.Equal("Please enter a score between 40 and 900.", messages[nameof(global.GlobalValue)]);
    }

    [Theory]
    [InlineData(8, 30, 20, 40, "kg")]
    [InlineData(100, 700, 1200, 900, "lb")]
    public void Profiles_Accept_The_Supported_Input_Boundaries(int age, int bodyweight, int liftValue, int score, string unit)
    {
        var specific = new SpecificProfileDto
        {
            Age = age,
            Sex = "M",
            Unit = unit,
            Bodyweight = bodyweight,
            Lift = "Bench",
            LiftValue = liftValue,
            Tested = "Tested",
            Equipment = "Raw"
        };
        var global = new GlobalProfileDto { Age = age, Sex = "F", GlobalMetric = "Dots", GlobalValue = score };

        Assert.True(Validator.TryValidateObject(specific, new ValidationContext(specific), new List<ValidationResult>(), validateAllProperties: true));
        Assert.True(Validator.TryValidateObject(global, new ValidationContext(global), new List<ValidationResult>(), validateAllProperties: true));
    }
}
