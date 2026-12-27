using System.ComponentModel.DataAnnotations;
using GymCalculator.BLL.Services;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GymRanker.Presentation.Models;

public class RepMaxForm
{
    [Required(ErrorMessage = "Choose kg or lb."), RegularExpression("kg|lb", ErrorMessage = "Choose kg or lb.")]
    public string? Unit { get; set; }

    // Bind the raw load so a grouping separator cannot silently change its magnitude.
    [Required(ErrorMessage = "Enter the weight you lifted.")]
    public string? Weight { get; set; }

    [Required(ErrorMessage = "Enter the reps you completed.")]
    [Range(1, RepMaxEstimate.MaxReps, ErrorMessage = "Enter 1 to 10 completed reps.")]
    public int? Reps { get; set; }

    public string? TargetWeight { get; set; }

    [BindNever]
    public RepMaxEstimate? Result { get; set; }
}
