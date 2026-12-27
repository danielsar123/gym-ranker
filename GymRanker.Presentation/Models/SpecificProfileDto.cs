using GymRanker.Presentation.Models;
using System.ComponentModel.DataAnnotations;
using GymRanker.BLL;

public class SpecificProfileDto : BaseProfileDto
{
    [Display(Name = "Unit")]
    [Required]
    [RegularExpression(CalculatorConstants.UnitPattern)]
    public string Unit { get; set; } = CalculatorConstants.Kilograms;

    [Display(Name = "Bodyweight")]
    [Required]
    [Range(typeof(decimal), CalculatorConstants.MinBodyweight, CalculatorConstants.MaxBodyweight,
        ParseLimitsInInvariantCulture = true, ErrorMessage = "Please enter a bodyweight between {1} and {2}.")]
    public decimal? Bodyweight { get; set; }

    [Display(Name = "Lift")]
    [Required]
    [RegularExpression(CalculatorConstants.LiftPattern)]
    public string Lift { get; set; } = "Bench";

    [Display(Name = "Lift Value")]
    [Required]
    [Range(typeof(decimal), CalculatorConstants.MinLift, CalculatorConstants.MaxLift,
        ParseLimitsInInvariantCulture = true, ErrorMessage = "Please enter a lift between {1} and {2}.")]
    public decimal? LiftValue { get; set; }

    [Display(Name = "Tested Status")]
    [Required]
    [RegularExpression(CalculatorConstants.TestedPattern)]
    public string Tested { get; set; } = "Tested";

    [Display(Name = "Equipment")]
    [Required]
    [RegularExpression(CalculatorConstants.EquipmentPattern)]
    public string Equipment { get; set; } = "All";
}
