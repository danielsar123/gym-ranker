using System.ComponentModel.DataAnnotations;
using GymCalculator.BLL.Services;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GymRanker.Presentation.Models;

public class GripForm
{
    [Required, RegularExpression("M|F", ErrorMessage = "Choose a survey sex category.")]
    public string? Sex { get; set; }

    [Required(ErrorMessage = "Select your age group.")]
    public int? AgeBand { get; set; }

    [Required, RegularExpression("kg|lb", ErrorMessage = "Select kg or lb.")]
    public string? Unit { get; set; }

    [Required, Range(typeof(decimal), "0.1", "999"), Display(Name = "Left hand")]
    public decimal? Left { get; set; }

    [Required, Range(typeof(decimal), "0.1", "999"), Display(Name = "Right hand")]
    public decimal? Right { get; set; }

    [BindNever]
    public GripResult? Result { get; set; }
}
