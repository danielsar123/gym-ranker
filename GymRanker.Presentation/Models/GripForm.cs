using System.ComponentModel.DataAnnotations;
using GymCalculator.BLL.Services;
using GymRanker.BLL;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GymRanker.Presentation.Models;

public class GripForm
{
    [Required, RegularExpression(CalculatorConstants.SexPattern, ErrorMessage = "Choose a survey sex category.")]
    public string? Sex { get; set; }

    [Required(ErrorMessage = "Select your age group.")]
    public int? AgeBand { get; set; }

    [Required, RegularExpression(CalculatorConstants.UnitPattern, ErrorMessage = "Select kg or lb.")]
    public string? Unit { get; set; }

    [Required, Display(Name = "Left hand")]
    [Range(typeof(decimal), CalculatorConstants.MinGrip, CalculatorConstants.MaxGrip, ParseLimitsInInvariantCulture = true)]
    public decimal? Left { get; set; }

    [Required, Display(Name = "Right hand")]
    [Range(typeof(decimal), CalculatorConstants.MinGrip, CalculatorConstants.MaxGrip, ParseLimitsInInvariantCulture = true)]
    public decimal? Right { get; set; }

    [BindNever]
    public GripResult? Result { get; set; }
}
