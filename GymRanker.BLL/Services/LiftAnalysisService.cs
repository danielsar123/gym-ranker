using GymRanker.Domain.Entities;
using GymRanker.Domain.Interfaces;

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

    // Example logic to calculate percentile (mock)
    public async Task<double> GetUserPercentileAsync(decimal userTotalKg)
    {
        var lifts = await _repository.GetAllAsync();
        var below = lifts.Count(l => l.TotalKg < userTotalKg);
        var total = lifts.Count();

        return total == 0 ? 0 : (double)below / total * 100;
    }
}
