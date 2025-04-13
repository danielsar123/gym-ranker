using System.ComponentModel.DataAnnotations.Schema;

namespace GymRanker.Domain.Entities;

[Table("lift_stats")]
public class LiftStat
{
    [Column("id")]
    public int Id { get; set; }
    [Column("sex")]
    public string? Sex { get; set; }
    [Column("age")]
    public decimal? Age { get; set; }
    [Column("bodyweight_kg")]
    public decimal? BodyweightKg { get; set; }
    [Column("squat_kg")]
    public decimal? SquatKg { get; set; }
    [Column("bench_kg")]
    public decimal? BenchKg { get; set; }
    [Column("deadlift_kg")]
    public decimal? DeadliftKg { get; set; }
    [Column("total_kg")]
    public decimal? TotalKg { get; set; }
    [Column("wilks")]
    public decimal? Wilks { get; set; }
    [Column("ipf_points")]
    public decimal? IpfPoints { get; set; }
    [Column("country")]
    public string? Country { get; set; }
    [Column("federation")]
    public string? Federation { get; set; }
    [Column("meet_date")]
    public DateTime MeetDate { get; set; }
}
