namespace GymRanker.BLL.Models;

// Weight and increase use the lifter's selected unit. Percentile is the rank at that weight.
public sealed record LiftTarget(decimal Weight, decimal Increase, double Percentile);
