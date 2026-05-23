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
    [Range(typeof(decimal), "30", "700", ErrorMessage = "Please enter a bodyweight between 30 and 300.")]
    public decimal? Bodyweight { get; set; }

    [Display(Name = "Lift")]
    [Required]
    [RegularExpression("Bench|Squat|Deadlift")]
    public string Lift { get; set; } = "Bench";

    [Display(Name = "Lift Value")]
    [Required]
    [Range(typeof(decimal), "20", "1200", ErrorMessage = "Please enter a lift between 20 and 1000.")]
    public decimal? LiftValue { get; set; }

    [Display(Name = "Tested Status")]
    [Required]
    [RegularExpression("Tested|Untested")]
    public string Tested { get; set; } = "Tested";

    [Display(Name = "Equipment")]
    [Required]
    [RegularExpression("All|Raw|Single-ply|Multi-ply")]
    public string Equipment { get; set; } = "All";
}
