using System.ComponentModel.DataAnnotations;
using GymCalculator.BLL.Services;
using GymRanker.BLL;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GymRanker.Presentation.Models;

public class RepetitionForm
{
    [Required, RegularExpression(CalculatorConstants.SexPattern, ErrorMessage = "Choose a listed comparison group.")]
    public string? Group { get; set; }

    [Display(Name = "Age group")]
    public int? Age { get; set; }

    [Display(Name = "Push-ups"), Range(CalculatorConstants.MinEventReps, CalculatorConstants.MaxEventReps, ErrorMessage = "Enter {1} to {2} whole reps.")]
    public int? Push { get; set; }

    [Display(Name = "Pull-ups"), Range(CalculatorConstants.MinEventReps, CalculatorConstants.MaxEventReps, ErrorMessage = "Enter {1} to {2} whole reps.")]
    public int? Pull { get; set; }

    [BindNever] public bool Study { get; set; }
    [BindNever] public PftGroup? Pft { get; set; }
    [BindNever] public RecruitGroup? Recruit { get; set; }
}
