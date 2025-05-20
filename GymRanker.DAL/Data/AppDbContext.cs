using GymRanker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymRanker.DAL.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<LiftStat> LiftStats { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LiftStat>(entity =>
        {
            entity.Property(e => e.Age).HasColumnType("REAL");
            entity.Property(e => e.BenchKg).HasColumnType("REAL");
            entity.Property(e => e.BodyweightKg).HasColumnType("REAL");
            entity.Property(e => e.DeadliftKg).HasColumnType("REAL");
            entity.Property(e => e.Sex).HasColumnType("REAL");
            entity.Property(e => e.TotalKg).HasColumnType("REAL");
            entity.Property(e => e.Wilks).HasColumnType("REAL");
            entity.Property(e => e.IpfPoints).HasColumnType("REAL");
            entity.Property(e => e.SquatKg).HasColumnType("REAL");
            entity.Property(e => e.MeetDate).HasColumnType("TEXT"); // still parsed correctly
        });
    }
}
