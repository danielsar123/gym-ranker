using System.ComponentModel.DataAnnotations;
using GymCalculator.BLL.Services;
using GymRanker.BLL;
using GymRanker.BLL.Models.Military;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GymRanker.Presentation.Models;

public sealed class MilitaryForm
{
    [Required(ErrorMessage = "Select a standards table.")]
    [RegularExpression(CalculatorConstants.SexPattern, ErrorMessage = "Choose male or female standards.")]
    public string? Table { get; set; }

    public Dictionary<string, string?> Stats { get; set; } = new();

    [BindNever] public TestResult[]? Results { get; set; }

    public static string Format(Movement movement, decimal value) => movement.Unit switch
    {
        "time" or "hold" => $"{(int)value / 60}:{value % 60:00}",
        "seconds" => $"{value:0.0} s",
        "reps" => value == 1 ? "1 rep" : $"{value} reps",
        _ => $"{value:0.##} {movement.Unit}"
    };

    public static string GapText(EventResult result)
    {
        if (result.Gap is not decimal gap) return "No result";
        if (gap == 0) return "Met";
        return result.Movement.Unit switch
        {
            "time" => $"Cut {gap} s",
            "hold" => $"Hold {gap} s longer",
            "seconds" => $"Cut {gap:0.0} s",
            _ => $"{Format(result.Movement, gap)} more"
        };
    }
}
