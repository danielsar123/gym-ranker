using GymRanker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymRanker.DAL.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<LiftStat> LiftStats { get; set; }
}
