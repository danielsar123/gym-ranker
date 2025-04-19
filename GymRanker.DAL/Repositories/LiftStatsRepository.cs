using GymRanker.Domain.Entities;
using GymRanker.Domain.Interfaces;
using GymRanker.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace GymRanker.DAL.Repositories;

public class LiftStatsRepository : ILiftStatsRepository
{
    private readonly AppDbContext _context;

    public LiftStatsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LiftStat>> GetAllAsync() =>
        await _context.LiftStats.ToListAsync();

    public async Task<LiftStat?> GetByIdAsync(int id) =>
        await _context.LiftStats.FindAsync(id);

    public async Task AddAsync(LiftStat stat)
    {
        await _context.LiftStats.AddAsync(stat);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(LiftStat stat)
    {
        _context.LiftStats.Update(stat);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var stat = await _context.LiftStats.FindAsync(id);
        if (stat != null)
        {
            _context.LiftStats.Remove(stat);
            await _context.SaveChangesAsync();
        }
    }

    public IQueryable<LiftStat> Query() =>
       _context.LiftStats.AsQueryable();
}
