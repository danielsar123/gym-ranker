using System.Globalization;
using System.Text.RegularExpressions;
using GymRanker.BLL.Models.Military;
using static GymRanker.BLL.CalculatorConstants;

namespace GymCalculator.BLL.Services;

public enum Outcome { Met, Incomplete, Short }

public record EventResult(Movement Movement, decimal Threshold, decimal? Value)
{
    public bool Timed => Movement.Unit is "time" or "seconds";
    public decimal? Gap => Value is null ? null : Math.Max(0, Timed ? Value.Value - Threshold : Threshold - Value.Value);
    public Outcome Status => Gap switch { null => Outcome.Incomplete, 0 => Outcome.Met, _ => Outcome.Short };
}

public record RequirementResult(EventResult[] Options)
{
    // Missing alternatives cannot turn a short attempt into a confirmed failure.
    public Outcome Status => Options.Min(x => x.Status);
}

public record TestResult(FitnessTest Test, RequirementResult[] Requirements)
{
    public Outcome Status => Requirements.Max(x => x.Status);
    public bool HasResults => Requirements.Any(group => group.Options.Any(option => option.Value.HasValue));
    public string StatusLabel => Status switch
    {
        Outcome.Met => "Met",
        Outcome.Short => "Below target",
        _ => HasResults ? "Incomplete" : "No results"
    };
    public int Met => Requirements.Count(r => r.Status == Outcome.Met);
    public int Missing => Requirements.Count(r => r.Status == Outcome.Incomplete);
}

public sealed class MilitaryComparison
{
    public MilitarySnapshot Reference { get; }
    private readonly Dictionary<string, Movement> _movements = new();

    public MilitaryComparison(string root)
    {
        Reference = new ReferenceDataset(root, "Military", MilitaryFile).Read<MilitarySnapshot>(MilitaryFile);
        if (Reference.Version != "military-v1" || Reference.ReviewedUtc == default ||
            Reference.Movements.Length != 13 || Reference.Tests.Length != 5)
            throw new InvalidDataException("Unsupported military reference.");

        foreach (var item in Reference.Movements)
        {
            if (item is null || string.IsNullOrWhiteSpace(item.Label) || string.IsNullOrWhiteSpace(item.Protocol)
                || !MatchesInput(item) || !_movements.TryAdd(item.Key, item))
                throw new InvalidDataException("Invalid or repeated military movement.");
        }

        var countries = new HashSet<string> { "US", "GB", "NZ", "ES", "BR" };
        var used = new HashSet<string>();
        foreach (var test in Reference.Tests)
        {
            if (test is null || !countries.Remove(test.Code) || string.IsNullOrWhiteSpace(test.Name)
                || string.IsNullOrWhiteSpace(test.Country) || string.IsNullOrWhiteSpace(test.Scope)
                || string.IsNullOrWhiteSpace(test.Credit) || !ReferenceDataset.IsSource(test.Source)
                || !ReferenceDataset.IsSource(test.Reuse) || test.Requirements.Length == 0)
                throw new InvalidDataException("Invalid military test or attribution.");

            var keys = new HashSet<string>();
            foreach (var group in test.Requirements)
            {
                if (group is not { Length: > 0 } || group.Any(t => t is null || !_movements.TryGetValue(t.Key, out var movement)
                    || !keys.Add(t.Key) || !ValidLimit(movement.Unit, t.Male) || !ValidLimit(movement.Unit, t.Female)))
                    throw new InvalidDataException($"Invalid requirement for {test.Code}.");
            }
            used.UnionWith(keys);
        }

        if (used.Count != _movements.Count)
            throw new InvalidDataException("Unused military movement.");
    }

    // These keys and units are also used by the form and its worked example.
    private static bool MatchesInput(Movement item) => item.Key switch
    {
        "run2" or "run24" or "mile" or "swim" => item.Unit == "time",
        "plank" or "plankES" => item.Unit == "hold",
        "pull" or "pushUS" or "pushNZ" or "pushES" => item.Unit == "reps",
        "agility" => item.Unit == "seconds",
        "throw" => item.Unit == "m",
        "thigh" => item.Unit == Kilograms,
        _ => false
    };

    // An exact qualifying result must be representable by the input and displayed without rounding.
    private static bool ValidLimit(string unit, decimal value) => value > 0 && unit switch
    {
        "time" or "hold" => value <= 5999 && value == decimal.Truncate(value),
        "reps" => value <= MaxEventReps && value == decimal.Truncate(value),
        "seconds" => value is >= MinMilitarySeconds and <= MaxMilitaryMeasurement && value % MilitarySecondsStep == 0,
        "m" or Kilograms => value <= MaxMilitaryMeasurement && value == decimal.Round(value, 2),
        _ => false
    };

    public static bool TryRead(Movement movement, string raw, out decimal value)
    {
        value = 0;
        raw = raw.Trim();
        if (raw.Length > MilitaryInputLength) return false;
        if (movement.Unit is "time" or "hold")
        {
            if (!Regex.IsMatch(raw, @"^[0-9]{1,2}:[0-5][0-9]$")) return false;
            var parts = raw.Split(':');
            value = int.Parse(parts[0], CultureInfo.InvariantCulture) * 60 + int.Parse(parts[1], CultureInfo.InvariantCulture);
            return movement.Unit == "hold" || value > 0;
        }

        if (movement.Unit == "reps")
            return Regex.IsMatch(raw, @"^[0-9]{1,3}$") &&
                decimal.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out value) &&
                value is >= MinEventReps and <= MaxEventReps;

        if (!Regex.IsMatch(raw, @"^[0-9]{1,3}([.,][0-9]{1,2})?$")) return false;
        value = decimal.Parse(raw.Replace(',', '.'), CultureInfo.InvariantCulture);
        if (value > MaxMilitaryMeasurement) return false;
        if (movement.Unit == "seconds")
        {
            value = decimal.Truncate(value / MilitarySecondsStep) * MilitarySecondsStep;
            return value >= MinMilitarySeconds;
        }
        return movement.Unit is "m" or Kilograms;
    }

    public TestResult[] Compare(string table, IReadOnlyDictionary<string, decimal> inputs)
    {
        if (table is not ("F" or "M")) throw new ArgumentException("Unknown table.", nameof(table));
        EventResult Evaluate(Target target) => new(_movements[target.Key],
            table == "M" ? target.Male : target.Female,
            inputs.TryGetValue(target.Key, out var value) ? value : null);

        return Reference.Tests.Select(test => new TestResult(test,
            test.Requirements.Select(group => new RequirementResult(group.Select(Evaluate).ToArray())).ToArray()))
            .OrderByDescending(x => x.HasResults).ThenBy(x => x.Status).ThenByDescending(x => x.Met).ToArray();
    }
}
