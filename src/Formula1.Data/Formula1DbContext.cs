using Formula1.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Formula1.Data;

public class Formula1DbContext(DbContextOptions<Formula1DbContext> options) : DbContext(options)
{
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Circuit> Circuits => Set<Circuit>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<HistoricalEvent> HistoricalEvents => Set<HistoricalEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Team>().Property(x => x.ColorHex).HasDefaultValue("#E10600");
        modelBuilder.Entity<Driver>()
            .HasOne(x => x.Team)
            .WithMany(x => x.Drivers)
            .HasForeignKey(x => x.TeamId)
            .OnDelete(DeleteBehavior.Restrict);

        Formula1Seed.Seed(modelBuilder);
    }
}
