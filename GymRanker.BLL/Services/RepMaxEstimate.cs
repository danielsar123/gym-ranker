namespace GymCalculator.BLL.Services;

/// <summary>Brzycki (1993). Every load uses the same unit and exercise.</summary>
public sealed class RepMaxEstimate
{
    public const int MaxReps = 10;
    public const decimal MaxWeight = 2500m;

    public decimal Weight { get; }
    public int Reps { get; }
    public decimal OneRepMax => LoadFor(1);
    public decimal? TargetWeight { get; }
    public int? TargetReps { get; }

    public RepMaxEstimate(decimal weight, int reps, decimal? targetWeight = null)
    {
        if (reps is < 1 or > MaxReps) throw new ArgumentOutOfRangeException(nameof(reps));
        if (weight is < 0.01m or > MaxWeight) throw new ArgumentOutOfRangeException(nameof(weight));
        if (targetWeight is < 0.01m or > MaxWeight) throw new ArgumentOutOfRangeException(nameof(targetWeight));

        Weight = weight;
        Reps = reps;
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

    // Round each final row once, to the same precision the form accepts.
    // The inverse lookup uses those rows so typing a displayed load reproduces it.
    public decimal LoadFor(int reps) =>
        decimal.Round(Weight * Fraction(reps) / Fraction(Reps), 2, MidpointRounding.AwayFromZero);
}
