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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }
}