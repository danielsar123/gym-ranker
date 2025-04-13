
namespace GymRanker.Presentation.Models;

public class LifterProfileDto
{
    public decimal? SquatKg { get; set; }
    public decimal? BenchKg { get; set; }
    public decimal? DeadliftKg { get; set; }
    public string? Sex { get; set; }
    public decimal? BodyweightKg { get; set; }
    public decimal? TotalKg => SquatKg + BenchKg + DeadliftKg;
}
