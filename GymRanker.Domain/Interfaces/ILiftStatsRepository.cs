using GymRanker.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GymRanker.Domain.Interfaces;

public interface ILiftStatsRepository
{
    Task<IEnumerable<LiftStat>> GetAllAsync();
    Task<LiftStat?> GetByIdAsync(int id);
    Task AddAsync(LiftStat stat);
    Task UpdateAsync(LiftStat stat);
    Task DeleteAsync(int id);
    IQueryable<LiftStat> Query();
}
