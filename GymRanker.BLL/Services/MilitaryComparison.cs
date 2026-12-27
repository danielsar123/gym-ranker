using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using GymRanker.BLL.Models.Military;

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
    public int Met => Requirements.Count(r => r.Status == Outcome.Met);
    public int Missing => Requirements.Count(r => r.Status == Outcome.Incomplete);
}

public static class MilitaryComparison
{
    public static MilitarySnapshot Reference { get; } = Load();
    private static readonly Dictionary<string, Movement> Movements = Reference.Movements.ToDictionary(m => m.Key);

    private static MilitarySnapshot Load()
    {
        using var stream = typeof(MilitaryComparison).Assembly.GetManifestResourceStream("military-v1.json")
            ?? throw new InvalidDataException("Missing military reference.");
        using var reader = new StreamReader(stream);
        string json = reader.ReadToEnd().ReplaceLineEndings("\n");
        // Pin the exact reviewed source URLs, grouping, operators and thresholds.
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json)));
        if (hash != "90E2FD8E637090969F27A13C39A2EF087583FE4889D063BF0EA4F535EDC8E61F")
            throw new InvalidDataException("Unexpected military reference digest.");
        return JsonSerializer.Deserialize<MilitarySnapshot>(json)
            ?? throw new InvalidDataException("Empty military reference.");
    }

    public static bool TryRead(Movement movement, string raw, out decimal value)
    {
        value = 0;
        raw = raw.Trim();
        if (raw.Length > 8) return false;
        if (movement.Unit is "time" or "hold")
        {
            if (!Regex.IsMatch(raw, @"^[0-9]{1,2}:[0-5][0-9]$")) return false;
            var parts = raw.Split(':');
            value = int.Parse(parts[0], CultureInfo.InvariantCulture) * 60 + int.Parse(parts[1], CultureInfo.InvariantCulture);
            return movement.Unit == "hold" || value > 0;
        }

        if (movement.Unit == "reps")
            return Regex.IsMatch(raw, @"^[0-9]{1,3}$") &&
                decimal.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out value);

        if (!Regex.IsMatch(raw, @"^[0-9]{1,3}([.,][0-9]{1,2})?$")) return false;
        value = decimal.Parse(raw.Replace(',', '.'), CultureInfo.InvariantCulture);
        if (movement.Unit == "seconds")
        {
            value = decimal.Truncate(value * 10) / 10;
            return value > 0;
        }
        return movement.Unit is "m" or "kg";
    }

    public static TestResult[] Compare(string table, IReadOnlyDictionary<string, decimal> inputs)
    {
        if (table is not ("F" or "M")) throw new ArgumentException("Unknown table.", nameof(table));
        EventResult Evaluate(Target target) => new(Movements[target.Key],
            table == "M" ? target.Male : target.Female,
            inputs.TryGetValue(target.Key, out var value) ? value : null);

        return Reference.Tests.Select(test => new TestResult(test,
            test.Requirements.Select(group => new RequirementResult(group.Select(Evaluate).ToArray())).ToArray()))
            .OrderByDescending(x => x.HasResults).ThenBy(x => x.Status).ThenByDescending(x => x.Met).ToArray();
    }
}
