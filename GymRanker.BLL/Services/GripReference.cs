using static GymRanker.BLL.CalculatorConstants;

namespace GymCalculator.BLL.Services;

public record GripGroup(string Sex, int Age, int Count, decimal P25, decimal Median, decimal P75);
public record GripResult(GripGroup Group, decimal CombinedKg, int Quartile);

public sealed class GripReference
{
    public int SurveyAdultCount { get; }
    private record Snapshot(string Version, Dictionary<string, string> Sources, GripGroup[] Groups);
    public IReadOnlyList<GripGroup> Groups { get; }
    public int ParticipantCount { get; }

    public GripReference(string root)
    {
        var dataset = new ReferenceDataset(root, "GripStrength", GripFile);
        SurveyAdultCount = dataset.SurveyAdultCount ?? throw new InvalidDataException("Missing grip survey denominator.");
        var snapshot = dataset.Read<Snapshot>(GripFile);
        if (snapshot.Version != "nhanes-grip-2011-14-v1" || snapshot.Groups.Length != 12 ||
            !snapshot.Sources.Keys.ToHashSet().SetEquals(["DEMO_G", "DEMO_H", "MGX_G", "MGX_H"]) ||
            snapshot.Sources.Values.Any(hash => hash is not { Length: 64 } || !hash.All(Uri.IsHexDigit)) ||
            snapshot.Groups.Any(g => g is null || g.Sex is not ("F" or "M") || g.Age is < 20 or > 70 || g.Age % 10 != 0 ||
                g.Count < 200 || g.P25 <= 0 || g.Median <= g.P25 || g.P75 <= g.Median) ||
            snapshot.Groups.Sum(g => (long)g.Count) > SurveyAdultCount ||
            snapshot.Groups.DistinctBy(g => (g.Sex, g.Age)).Count() != 12)
            throw new InvalidDataException("Invalid grip reference.");
        Groups = Array.AsReadOnly(snapshot.Groups);
        ParticipantCount = Groups.Sum(g => g.Count);
    }

    public GripResult? Compare(string sex, int ageBand, decimal left, decimal right, string unit)
    {
        var group = Groups.SingleOrDefault(g => g.Sex == sex && g.Age == ageBand);
        if (group is null || unit is not (Kilograms or Pounds) ||
            left < MinGripValue || left > MaxGripValue || right < MinGripValue || right > MaxGripValue)
            return null;
        var kg = Math.Round((left + right) * (unit == Pounds ? GripKgPerLb : 1m), 1, MidpointRounding.AwayFromZero);
        int quartile = kg >= group.P75 ? 4 : kg >= group.Median ? 3 : kg >= group.P25 ? 2 : 1;
        return new(group, kg, quartile);
    }
}
