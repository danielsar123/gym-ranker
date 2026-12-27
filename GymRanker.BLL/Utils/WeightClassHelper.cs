using System;
using System.Linq;
using System.Globalization;
using static GymRanker.BLL.CalculatorConstants;

namespace GymRanker.BLL.Utils
{
    public static class WeightClassHelper
    {
        private static readonly decimal[] MaleLimits = { 59, 66, 74, 83, 93, 105, 120 };
        private static readonly decimal[] FemaleLimits = { 47, 52, 57, 63, 69, 76, 84 };

        // Use the same boundaries as the interactive calculator, including the open-ended class.
        public static IEnumerable<(string Key, string Label)> Classes(string sex)
        {
            var limits = sex == "F" ? FemaleLimits : MaleLimits;
            foreach (var kg in limits.Append(limits[^1] + 1))
                yield return (Bucket(kg, sex), RangeLabel(kg, sex));
        }

        // Existing (unchanged) — still returns "93kg" / "120+kg" for lookups
        public static string Bucket(decimal bodyweightKg, string? sex = null, string unit = Kilograms)
        {
            var isFemale = string.Equals(sex, "F", StringComparison.OrdinalIgnoreCase);
            var limits = isFemale ? FemaleLimits : MaleLimits;

            foreach (var limit in limits)
                if (bodyweightKg <= limit) return Format(limit, unit);

            return Format(limits.Last(), unit, plus: true);
        }

        // Display the comparison band, including the strict lower bound of the plus class.
        public static string RangeLabel(decimal bodyweightKg, string? sex = null, string unit = Kilograms)
        {
            var isFemale = string.Equals(sex, "F", StringComparison.OrdinalIgnoreCase);
            var limits = isFemale ? FemaleLimits : MaleLimits;

            // Find class index
            int idx = 0;
            while (idx < limits.Length && bodyweightKg > limits[idx]) idx++;

            // First class: ≤ first
            if (idx == 0)
                return unit.Equals(Pounds, StringComparison.OrdinalIgnoreCase)
                    ? $"≤{Math.Round(limits[0] * LbPerKg)} lb"
                    : $"≤{limits[0]} kg";

            // Plus class: strictly above the last upper-inclusive boundary.
            if (idx >= limits.Length)
                return unit.Equals(Pounds, StringComparison.OrdinalIgnoreCase)
                    ? $">{(limits[^1] * LbPerKg).ToString("0.#####", CultureInfo.InvariantCulture)} lb"
                    : $">{limits[^1]} kg";

            // Middle classes: previous → current (closed on upper bound)
            var lowKg = limits[idx - 1];
            var highKg = limits[idx];

            if (unit.Equals(Pounds, StringComparison.OrdinalIgnoreCase))
            {
                var lowLb = Math.Round(lowKg * LbPerKg);
                var highLb = Math.Round(highKg * LbPerKg);
                return $"{lowLb}–{highLb} lb";
            }
            else
            {
                return $"{lowKg}–{highKg} kg";
            }
        }

        private static string Format(decimal limitKg, string unit, bool plus = false)
        {
            if (unit.Equals(Pounds, StringComparison.OrdinalIgnoreCase))
            {
                var limitLb = Math.Round(limitKg * LbPerKg);
                return plus ? $"{limitLb}+lb" : $"{limitLb}lb";
            }
            return plus ? $"{limitKg}+kg" : $"{limitKg}kg";
        }
    }
}
