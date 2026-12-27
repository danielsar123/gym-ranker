using GymRanker.BLL;
using GymRanker.BLL.Models;

namespace GymCalculator.BLL.Services;

public static class LiftTargetCalculator
{
    public static LiftTarget[]? BuildTargets(PercentileSeriesResult series, decimal currentLift, string unit)
    {
        if (!series.HasReliableData || currentLift <= 0 ||
            unit is not (CalculatorConstants.Kilograms or CalculatorConstants.Pounds))
            return null;

        var values = series.Values!;
        var pcts = series.Pcts!;
        var unitsPerKg = CalculatorConstants.UnitsPerKg(unit);
        var increment = CalculatorConstants.TargetStep(unit);
        var targets = new LiftTarget[CalculatorConstants.MaxPercentile];
        int index = 0;

        // Higher goals can reuse the previous load or require a heavier one.
        for (int goal = 1; goal <= targets.Length; goal++)
        {
            while (index < pcts.Length && pcts[index] < goal)
                index++;

            if (index == pcts.Length || !double.IsFinite(values[index]) || values[index] <= 0)
                return null;

            var threshold = (decimal)values[index] * unitsPerKg;
            var weight = decimal.Ceiling(threshold / increment) * increment;

            // Rounding up can pass other recorded lifts. Plot the rank at the displayed weight.
            var weightKg = (double)(weight / unitsPerKg);
            while (index + 1 < values.Length && values[index + 1] <= weightKg)
                index++;

            if (!double.IsFinite(pcts[index]) || pcts[index] < goal || pcts[index] > CalculatorConstants.MaxPercentile)
                return null;

            var increase = series.Percentile >= goal ? 0m : weight - currentLift;
            targets[goal - 1] = new LiftTarget(weight, increase, pcts[index]);
        }
        return targets;
    }
}
