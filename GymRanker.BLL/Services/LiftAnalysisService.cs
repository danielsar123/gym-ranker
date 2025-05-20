using GymRanker.Domain.Entities;
using GymRanker.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymRanker.BLL.Services;

public class LiftAnalysisService
{
    private readonly ILiftStatsRepository _repository;

    public LiftAnalysisService(ILiftStatsRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<LiftStat>> GetAllLiftsAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<double> GetUserPercentileAsync(
    decimal userTotalKg,
    string sex = null,
    string weightClass = null
)
    {
        // 1) Start from the repository’s IQueryable
        var q = _repository.Query();

        // 2) Apply Sex filter
        if (!string.IsNullOrEmpty(sex))
            q = q.Where(l => l.Sex == sex);

        // 3) Apply WeightClass filter by translating the bucket name
        if (!string.IsNullOrEmpty(weightClass))
        {
            switch (weightClass)
            {
                case "59kg":
                    q = q.Where(l => l.BodyweightKg <= 59m);
                    break;
                case "66kg":
                    q = q.Where(l => l.BodyweightKg > 59m && l.BodyweightKg <= 66m);
                    break;
                case "74kg":
                    q = q.Where(l => l.BodyweightKg > 66m && l.BodyweightKg <= 74m);
                    break;
                case "83kg":
                    q = q.Where(l => l.BodyweightKg > 74m && l.BodyweightKg <= 83m);
                    break;
                case "93kg":
                    q = q.Where(l => l.BodyweightKg > 83m && l.BodyweightKg <= 93m);
                    break;
                case "105kg":
                    q = q.Where(l => l.BodyweightKg > 93m && l.BodyweightKg <= 105m);
                    break;
                case "120kg":
                    q = q.Where(l => l.BodyweightKg > 105m && l.BodyweightKg <= 120m);
                    break;
                case "120+kg":
                    q = q.Where(l => l.BodyweightKg > 120m);
                    break;
                default:
                    // unknown bucket → no filtering or throw
                    break;
            }
        }

        // 4) Total count
        var total = await q.CountAsync();
        if (total == 0) return 0;

        // 5) Count below and equal
        var below = await q.Where(l => l.TotalKg < userTotalKg).CountAsync();
        var equal = await q.Where(l => l.TotalKg == userTotalKg).CountAsync();

        // 6) Mid‑rank formula
        var percentilePortion = (below + (equal / 2.0m)) / total;
        return (double)(percentilePortion * 100m);
    }

    public async Task<Dictionary<string, double>> GetAverageTotalByClassAsync(string sex = null)
    {
        var weightClasses = new[]
        {
        "59kg","66kg","74kg","83kg","93kg","105kg","120kg","120+kg"
        };

        var result = new Dictionary<string, double>(weightClasses.Length);
        foreach (var wc in weightClasses)
        {
            var q = _repository.Query();
            if (!string.IsNullOrEmpty(sex))
                q = q.Where(l => l.Sex == sex);

            switch (wc)
            {
                case "59kg":
                    q = q.Where(l => l.BodyweightKg <= 59m);
                    break;
                case "66kg":
                    q = q.Where(l => l.BodyweightKg > 59m && l.BodyweightKg <= 66m);
                    break;
                case "74kg":
                    q = q.Where(l => l.BodyweightKg > 66m && l.BodyweightKg <= 74m);
                    break;
                case "83kg":
                    q = q.Where(l => l.BodyweightKg > 74m && l.BodyweightKg <= 83m);
                    break;
                case "93kg":
                    q = q.Where(l => l.BodyweightKg > 83m && l.BodyweightKg <= 93m);
                    break;
                case "105kg":
                    q = q.Where(l => l.BodyweightKg > 93m && l.BodyweightKg <= 105m);
                    break;
                case "120kg":
                    q = q.Where(l => l.BodyweightKg > 105m && l.BodyweightKg <= 120m);
                    break;
                case "120+kg":
                    q = q.Where(l => l.BodyweightKg > 120m);
                    break;
            }

            // compute the average total
            var avg = await q
              .Where(l => l.TotalKg.HasValue)
              .AverageAsync(l => (double)l.TotalKg.Value);

            result[wc] = avg;
        }

        return result;
    }

}
