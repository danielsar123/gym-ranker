using System.Text.Json;

namespace GymCalculator.BLL.Services;

public record GripGroup(string Sex, int Age, int Count, decimal P25, decimal Median, decimal P75);
public record GripResult(GripGroup Group, decimal CombinedKg, int Quartile);

public static class GripReference
{
    private record Snapshot(string Version, GripGroup[] Groups);
    public static IReadOnlyList<GripGroup> Groups { get; } = Load();

    private static IReadOnlyList<GripGroup> Load()
    {
        using var file = typeof(GripReference).Assembly.GetManifestResourceStream("grip-v1.json")
            ?? throw new InvalidDataException("Grip reference missing.");
        var snapshot = JsonSerializer.Deserialize<Snapshot>(file);
        if (snapshot is not { Version: "nhanes-grip-2011-14-v1", Groups.Length: 12 } ||
            snapshot.Groups.Any(g => g.Sex is not ("F" or "M") || g.Age is < 20 or > 70 || g.Age % 10 != 0 ||
                g.Count < 200 || g.P25 <= 0 || g.Median <= g.P25 || g.P75 <= g.Median) ||
            snapshot.Groups.DistinctBy(g => (g.Sex, g.Age)).Count() != 12)
            throw new InvalidDataException("Invalid grip reference.");
        return Array.AsReadOnly(snapshot.Groups);
    }

    public static GripResult? Compare(string sex, int ageBand, decimal left, decimal right, string unit)
    {
        var group = Groups.SingleOrDefault(g => g.Sex == sex && g.Age == ageBand);
        if (group is null || unit is not ("kg" or "lb") || left is < 0.1m or > 999 || right is < 0.1m or > 999)
            return null;
        var kg = Math.Round((left + right) * (unit == "lb" ? .45359237m : 1m), 1, MidpointRounding.AwayFromZero);
        int quartile = kg >= group.P75 ? 4 : kg >= group.Median ? 3 : kg >= group.P25 ? 2 : 1;
        return new(group, kg, quartile);
    }
}
