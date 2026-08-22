using Microsoft.EntityFrameworkCore;
using TrafficPenaltyManagement.Models.Entities;

namespace TrafficPenaltyManagement.Data;

/// <summary>
/// Entity Framework Core veritabanı bağlantısı
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    public DbSet<User> Users => Set<User>();

    public DbSet<TrafficPenaltyRecord> TrafficPenalties
        => Set<TrafficPenaltyRecord>();

    public DbSet<PenaltyApprovalHistory> PenaltyApprovalHistories
        => Set<PenaltyApprovalHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);

        SeedData.Apply(modelBuilder);
    }
}