namespace GymRanker.BLL.Services;

using GymRanker.BLL.Utils;
using GymRanker.DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;

public class PrecomputedStats
{
    // Map key = $"{sex ?? "All"}|{weightClass}" → sorted list of totals
    private readonly Dictionary<string, List<double>> _sortedTotals;
    // Map key = $"{sex ?? "All"}|{weightClass}" → precomputed average
    private readonly Dictionary<string, double> _averages;

    
    public PrecomputedStats(AppDbContext db)
    {
        // 1) Pull raw data, bucket each by sex and class
        var all = db.LiftStats
            .AsNoTracking()
            .Where(l => l.TotalKg.HasValue && l.BodyweightKg.HasValue)
            .Select(l => new {
                Sex = string.IsNullOrEmpty(l.Sex) ? "All" : l.Sex,
                Bodyweight = l.BodyweightKg.Value,
                Total = (double)l.TotalKg.Value
            })
            .ToList();

        // 2) Define male & female limits
        var maleClasses = new[] { "59kg", "66kg", "74kg", "83kg", "93kg", "105kg", "120kg", "120+kg" };
        var femaleClasses = new[] { "47kg", "52kg", "57kg", "63kg", "72kg", "84kg", "84+kg" };

        var sexes = new[] { "All", "M", "F" };

        _sortedTotals = new();
        _averages = new();

        foreach (var sex in sexes)
        {
            // pick the right class list
            var classes = sex == "F"
                ? femaleClasses
                : maleClasses;

            // but “All” should include everyone in those same buckets
            foreach (var wc in classes)
            {
                var subset = all
                    .Where(x => sex == "All" || x.Sex == sex)  // filter if M/F
                    .Where(x => WeightClassHelper.Bucket(x.Bodyweight, x.Sex) == wc)
                    .Select(x => x.Total)
                    .OrderBy(v => v)
                    .ToList();

                _sortedTotals[$"{sex}|{wc}"] = subset;
                _averages[$"{sex}|{wc}"] = subset.Any() ? subset.Average() : 0.0;
            }
        }
    }

    private static bool InClass(double bw, string wc) => wc switch
    {
        "59kg" => bw <= 59,
        "66kg" => bw > 59 && bw <= 66,
        "74kg" => bw > 66 && bw <= 74,
        "83kg" => bw > 74 && bw <= 83,
        "93kg" => bw > 83 && bw <= 93,
        "105kg" => bw > 93 && bw <= 105,
        "120kg" => bw > 105 && bw <= 120,
        "120+kg" => bw > 120,
        _ => false
    };

    public double GetAverage(string sex, string wc)
        => _averages.TryGetValue($"{sex}|{wc}", out var a) ? a : 0.0;

    public double GetPercentile(string sex, string wc, double userTotal)
    {
        var list = _sortedTotals[$"{sex}|{wc}"];
        if (list.Count == 0) return 0;

        // binary search to find index of first >= userTotal
        int idx = list.BinarySearch(userTotal);
        if (idx < 0) idx = ~idx;        // if not exact match, ~idx is insertion point
        // count of below:
        int below = idx;
        // count of equals:
        int equal = list.Skip(below).TakeWhile(x => x == userTotal).Count();
        double portion = (below + equal / 2.0) / list.Count;
        return portion * 100;
    }
}
