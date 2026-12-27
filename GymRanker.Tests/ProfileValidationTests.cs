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
