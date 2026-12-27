using static GymRanker.BLL.CalculatorConstants;

namespace GymCalculator.BLL.Services;

/// <summary>Brzycki (1993). Every load uses the same unit and exercise.</summary>
public sealed class RepMaxEstimate
{
    public decimal Weight { get; }
    public int Reps { get; }
    public decimal OneRepMax { get; }
    public decimal? TargetWeight { get; }
    public int? TargetReps { get; }

    public RepMaxEstimate(decimal weight, int reps, decimal? targetWeight = null)
    {
        if (reps is < MinSetReps or > MaxSetReps) throw new ArgumentOutOfRangeException(nameof(reps));
        if (weight is < MinSetWeight or > MaxSetWeight) throw new ArgumentOutOfRangeException(nameof(weight));
        if (targetWeight is < MinSetWeight or > MaxSetWeight) throw new ArgumentOutOfRangeException(nameof(targetWeight));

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
        if (target > OneRepMax || target < LoadFor(MaxSetReps)) return;
        TargetReps = Enumerable.Range(MinSetReps, MaxSetReps - MinSetReps + 1).Last(count => LoadFor(count) >= target);
    }

    public static decimal Fraction(int reps) => reps is >= MinSetReps and <= MaxSetReps
        ? BrzyckiIntercept - BrzyckiSlope * reps
        : throw new ArgumentOutOfRangeException(nameof(reps));

    // Derive each row from the original set so rounding the single cannot change other estimates.
    public decimal LoadFor(int reps) => reps == 1 ? OneRepMax :
        decimal.Round(Weight * Fraction(reps) / Fraction(Reps), SetWeightDecimals, MidpointRounding.AwayFromZero);

    private decimal RoundedMax()
    {
        var raw = Weight / Fraction(Reps);
        var nearest = decimal.Round(raw / OneRepStep, 0, MidpointRounding.AwayFromZero) * OneRepStep;
        // For light loads the gap between 1RM and 2RM can be less than half a step.
        return nearest < LoadFor(2) ? nearest + OneRepStep : nearest;
    }
}
