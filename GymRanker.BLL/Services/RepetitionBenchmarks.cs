namespace GymCalculator.BLL.Services;

// MCO 6100.13A, Admin Change 5, table 2-2. Only one event contributes to the PFT.
public record EventScale(int Minimum, int Maximum, int Floor, int Cap)
{
    public int? Points(int reps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(reps);
        if (reps < Minimum) return null;
        if (reps >= Maximum) return Cap;
        // Rounding the linear scale to nearest (half up) reproduces the published cells.
        return Floor + (int)Math.Round((decimal)(reps - Minimum) * (Cap - Floor) / (Maximum - Minimum),
            MidpointRounding.AwayFromZero);
    }

    public int? FirstAbove(int points)
    {
        for (int reps = Minimum; reps <= Maximum; reps++)
            if (Points(reps) > points) return reps;
        return null;
    }
}

public record PftGroup(int Start, int? End, string Table, EventScale Push, EventScale Pull)
{
    public string Label => End is null ? $"{Start}+" : $"{Start}–{End}";
}

// Aandstad (2023), figure 4 A and C, CC BY 4.0. These are observed cutoffs,
// including possible ties. They do not define a continuous percentile function.
public record RepQuartiles(int Lower, int Median, int Upper)
{
    public string Position(int reps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(reps);
        if (reps < Lower) return "Below the 25th percentile cutoff";
        if (reps == Lower && reps == Median) return "Matches both the 25th percentile and the median";
        if (reps == Lower) return "At the 25th percentile cutoff";
        if (reps < Median) return "Between the 25th percentile and the median";
        if (reps == Median) return "At the median";
        if (reps < Upper) return "Between the median and the 75th percentile";
        if (reps == Upper) return "At the 75th percentile cutoff";
        return "Above the 75th percentile cutoff";
    }
}

public record RecruitGroup(string Sex, RepQuartiles Push, RepQuartiles Pull);

public static class RepetitionBenchmarks
{
    private static PftGroup Group(int start, int? end, string table, int pushMin, int pushMax, int pullMin, int pullMax)
        => new(start, end, table, new(pushMin, pushMax, 40, 70),
            new(pullMin, pullMax, table == "M" ? 40 : 60, 100));

    public static IReadOnlyList<PftGroup> Marines { get; } = Array.AsReadOnly<PftGroup>(
    [
        Group(17, 20, "M", 42, 82, 4, 20),
        Group(21, 25, "M", 40, 87, 5, 23),
        Group(26, 30, "M", 39, 84, 5, 23),
        Group(31, 35, "M", 36, 80, 5, 23),
        Group(36, 40, "M", 34, 76, 5, 21),
        Group(41, 45, "M", 30, 72, 5, 20),
        Group(46, 50, "M", 25, 68, 4, 19),
        Group(51, null, "M", 20, 64, 3, 18),
        Group(17, 20, "F", 19, 42, 1, 7),
        Group(21, 25, "F", 18, 48, 3, 11),
        Group(26, 30, "F", 18, 50, 4, 12),
        Group(31, 35, "F", 16, 46, 3, 11),
        Group(36, 40, "F", 14, 43, 3, 10),
        Group(41, 45, "F", 12, 41, 2, 8),
        Group(46, 50, "F", 11, 40, 2, 6),
        Group(51, null, "F", 10, 38, 2, 4)
    ]);

    public static IReadOnlyList<RecruitGroup> Recruits { get; } = Array.AsReadOnly<RecruitGroup>(
    [
        new("M", new(19, 27, 35), new(4, 8, 12)),
        new("F", new(3, 10, 16), new(0, 0, 1))
    ]);
}
