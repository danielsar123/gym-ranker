using GymRanker.Presentation.Models;
using System.ComponentModel.DataAnnotations;

public class SpecificProfileDto : BaseProfileDto
{
    [Display(Name = "Unit")]
    [Required]
    [RegularExpression("kg|lb")]
    public string Unit { get; set; } = "kg";

    [Display(Name = "Bodyweight")]
    [Required]
    [Range(30, 300)]
    public decimal? BodyweightKg { get; set; }

    [Display(Name = "Lift")]
    [Required]
    [RegularExpression("Bench|Squat|Deadlift")]
    public string Lift { get; set; } = "Bench";

    [Display(Name = "Lift Value")]
    [Required]
    [Range(20, 600)]
    public decimal? LiftValueKg { get; set; }

    [Display(Name = "Tested Status")]
    [Required]
    [RegularExpression("Tested|Untested")]
    public string Tested { get; set; } = "Tested";

    [Display(Name = "Equipment")]
    [Required]
    [RegularExpression("All|Raw|Single-ply|Multi-ply")]
    public string Equipment { get; set; } = "All";
}
