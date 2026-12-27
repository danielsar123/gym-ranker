using GymRanker.BLL.Utils;

namespace GymRanker.Tests;

public sealed class CohortNormalizationTests
{
    [Theory]
    [InlineData(13, "5-13", "14-18")]
    [InlineData(18, "14-18", "19-23")]
    [InlineData(23, "19-23", "24-29")]
    [InlineData(29, "24-29", "30-34")]
    [InlineData(34, "30-34", "35-39")]
    [InlineData(39, "35-39", "40-44")]
    [InlineData(44, "40-44", "45-49")]
    [InlineData(49, "45-49", "50-54")]
    [InlineData(54, "50-54", "55-59")]
    [InlineData(59, "55-59", "60-64")]
    [InlineData(64, "60-64", "65-69")]
    [InlineData(69, "65-69", "70-74")]
    [InlineData(74, "70-74", "75-79")]
    [InlineData(79, "75-79", "80-999")]
    public void AgeClass_Boundaries_Are_Upper_Inclusive(int upperAge, string expected, string next)
    {
        Assert.Equal(expected, AgeClassHelper.ToAgeClass(upperAge));
        Assert.Equal(next, AgeClassHelper.ToAgeClass(upperAge + 1));
    }

    [Theory]
    [InlineData("M", 59, "66kg")]
    [InlineData("M", 66, "74kg")]
    [InlineData("M", 74, "83kg")]
    [InlineData("M", 83, "93kg")]
    [InlineData("M", 93, "105kg")]
    [InlineData("M", 105, "120kg")]
    [InlineData("M", 120, "120+kg")]
    [InlineData("F", 47, "52kg")]
    [InlineData("F", 52, "57kg")]
    [InlineData("F", 57, "63kg")]
    [InlineData("F", 63, "69kg")]
    [InlineData("F", 69, "76kg")]
    [InlineData("F", 76, "84kg")]
    [InlineData("F", 84, "84+kg")]
    public void WeightClass_Boundaries_Are_Upper_Inclusive(string sex, int upperKg, string next)
    {
        Assert.Equal($"{upperKg}kg", WeightClassHelper.Bucket(upperKg, sex));
        Assert.Equal(next, WeightClassHelper.Bucket(upperKg + 0.01m, sex));
    }

    [Theory]
    [InlineData("M", 120, "105–120 kg", ">120 kg", ">264.5544 lb")]
    [InlineData("F", 84, "76–84 kg", ">84 kg", ">185.18808 lb")]
    public void SuperHeavyweight_Label_Uses_The_Strict_Lower_Boundary(
        string sex, int upperKg, string exactKgLabel, string plusKgLabel, string plusLbLabel)
    {
        Assert.Equal(exactKgLabel, WeightClassHelper.RangeLabel(upperKg, sex, "kg"));
        Assert.Equal(plusKgLabel, WeightClassHelper.RangeLabel(upperKg + 0.01m, sex, "kg"));
        Assert.Equal(plusLbLabel, WeightClassHelper.RangeLabel(upperKg + 0.01m, sex, "lb"));
    }
}
