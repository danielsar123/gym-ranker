namespace GymCalculator.BLL.Services;

/// <summary>Brzycki (1993). Every load uses the same unit and exercise.</summary>
public sealed class RepMaxEstimate
{
    public const int MaxReps = 10;
    public const decimal MaxWeight = 2500m;
    private const decimal OneRepStep = 0.5m;

    public decimal Weight { get; }
    public int Reps { get; }
    public decimal OneRepMax { get; }
    public decimal? TargetWeight { get; }
    public int? TargetReps { get; }

    public RepMaxEstimate(decimal weight, int reps, decimal? targetWeight = null)
    {
        if (reps is < 1 or > MaxReps) throw new ArgumentOutOfRangeException(nameof(reps));
        if (weight is < 0.01m or > MaxWeight) throw new ArgumentOutOfRangeException(nameof(weight));
        if (targetWeight is < 0.01m or > MaxWeight) throw new ArgumentOutOfRangeException(nameof(targetWeight));

        Weight = weight;
        Reps = reps;
        OneRepMax = reps == 1 ? weight : RoundedMax();
        TargetWeight = targetWeight;
        if (targetWeight is not decimal target) return;
        if (target == weight)
        {
            TargetReps = reps;
            return;
        }
        if (target > OneRepMax || target < LoadFor(MaxReps)) return;
        TargetReps = Enumerable.Range(1, MaxReps).Last(count => LoadFor(count) >= target);
    }

    public static decimal Fraction(int reps) => reps is >= 1 and <= MaxReps
        ? 1.0278m - 0.0278m * reps
        : throw new ArgumentOutOfRangeException(nameof(reps));

    // Derive each row from the original set so rounding the single cannot change other estimates.
    public decimal LoadFor(int reps) => reps == 1 ? OneRepMax :
        decimal.Round(Weight * Fraction(reps) / Fraction(Reps), 2, MidpointRounding.AwayFromZero);

    private decimal RoundedMax()
    {
        var raw = Weight / Fraction(Reps);
        var nearest = decimal.Round(raw / OneRepStep, 0, MidpointRounding.AwayFromZero) * OneRepStep;
        // For light loads the gap between 1RM and 2RM can be less than half a step.
        return nearest < LoadFor(2) ? nearest + OneRepStep : nearest;
    }
}
