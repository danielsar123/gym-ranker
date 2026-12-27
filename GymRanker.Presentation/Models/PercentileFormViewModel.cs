public class PercentileFormViewModel
{
    public string Mode { get; set; } = "Global";

    // Common
    public string? Sex { get; set; }
    public int? Age { get; set; }

    // Global
    public string? GlobalMetric { get; set; }
    public decimal? GlobalValue { get; set; }

    // Specific
    public string? Unit { get; set; } = GymRanker.BLL.CalculatorConstants.Kilograms;
    public decimal? Bodyweight { get; set; }
    public string? Lift { get; set; }
    public string? FixedLiftLabel { get; init; }
    public decimal? LiftValue { get; set; }
    public string? Tested { get; set; }
    public string? Equipment { get; set; }
}
