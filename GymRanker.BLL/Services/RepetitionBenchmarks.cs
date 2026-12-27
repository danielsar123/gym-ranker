using GymRanker.BLL;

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

public sealed class RepetitionBenchmarks
{
    private sealed record Snapshot<T>(string Version, string Source, string Credit, T[] Groups);

    public IReadOnlyList<PftGroup> Marines { get; }
    public IReadOnlyList<RecruitGroup> Recruits { get; }
    public string MarineSource { get; }
    public string MarineCredit { get; }
    public string RecruitSource { get; }
    public string RecruitCredit { get; }

    public RepetitionBenchmarks(string root)
    {
        var dataset = new ReferenceDataset(root, "Repetitions", CalculatorConstants.MarineFile, CalculatorConstants.RecruitFile);
        var pft = dataset.Read<Snapshot<PftGroup>>(CalculatorConstants.MarineFile);
        var study = dataset.Read<Snapshot<RecruitGroup>>(CalculatorConstants.RecruitFile);
        if (pft.Version != "usmc-pft-v1" || study.Version != "norwegian-recruits-v1" ||
            !ReferenceDataset.IsSource(pft.Source) || !ReferenceDataset.IsSource(study.Source) ||
            string.IsNullOrWhiteSpace(pft.Credit) || string.IsNullOrWhiteSpace(study.Credit))
            throw new InvalidDataException("Unsupported repetition reference or missing source.");

        ValidateTables(pft.Groups);
        if (study.Groups.Length != 2 || study.Groups.Any(g => g is null || g.Sex is not ("M" or "F") ||
                !ValidQuartiles(g.Push) || !ValidQuartiles(g.Pull)) || study.Groups[0].Sex == study.Groups[1].Sex)
            throw new InvalidDataException("Invalid recruit benchmarks.");

        Marines = Array.AsReadOnly(pft.Groups);
        Recruits = Array.AsReadOnly(study.Groups);
        MarineSource = pft.Source;
        MarineCredit = pft.Credit;
        RecruitSource = study.Source;
        RecruitCredit = study.Credit;
    }

    private static bool ValidQuartiles(RepQuartiles q) =>
        q.Lower >= CalculatorConstants.MinEventReps && q.Lower <= q.Median &&
        q.Median <= q.Upper && q.Upper <= CalculatorConstants.MaxEventReps;

    private static bool ValidScale(EventScale scale) =>
        scale.Minimum > 0 && scale.Minimum < scale.Maximum && scale.Maximum <= CalculatorConstants.MaxEventReps &&
        scale.Floor > 0 && scale.Floor < scale.Cap && scale.Cap <= 100;

    private static void ValidateTables(PftGroup[] rows)
    {
        if (rows.Length != 16 || rows.Any(g => g is null || g.Table is not ("M" or "F") ||
            !ValidScale(g.Push) || !ValidScale(g.Pull) || g.Push.Cap >= g.Pull.Cap ||
            g.Push.Cap != rows[0].Push.Cap || g.Pull.Cap != rows[0].Pull.Cap))
            throw new InvalidDataException("Invalid Marine Corps scoring scale.");

        // Both tables feed one age selector. Require aligned, continuous bands.
        var male = rows.Where(g => g.Table == "M").ToArray();
        var female = rows.Where(g => g.Table == "F").ToArray();
        if (male.Length != 8 || !male.Select(g => (g.Start, g.End)).SequenceEqual(female.Select(g => (g.Start, g.End))) ||
            male[0].Start != 17 || male[^1].End is not null)
            throw new InvalidDataException("Missing or inconsistent PFT age bands.");
        for (int i = 0; i < male.Length - 1; i++)
            if (male[i].End is not int end || end < male[i].Start || end >= 100 || end + 1 != male[i + 1].Start)
                throw new InvalidDataException("PFT age bands must have no gaps or overlaps.");
    }
}
