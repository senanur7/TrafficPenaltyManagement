using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrafficPenaltyManagement.Models.Entities;

namespace TrafficPenaltyManagement.Data.Configurations;

public class TrafficPenaltyConfiguration
    : IEntityTypeConfiguration<TrafficPenaltyRecord>
{
    public void Configure(EntityTypeBuilder<TrafficPenaltyRecord> builder)
    {
        builder.ToTable("TrafficPenalties");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.PenaltyNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Amount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(p => p.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(p => p.PenaltyType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(p => p.Location)
            .HasMaxLength(250);

        builder.Property(p => p.DriverName)
            .HasMaxLength(150);

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        builder.Property(p => p.RejectionReason)
            .HasMaxLength(1000);

        // Silinen bir cezanın numarası tekrar kullanılabilir.
        builder.HasIndex(p => p.PenaltyNumber)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(p => p.Status);

        builder.HasOne(p => p.Vehicle)
            .WithMany(v => v.Penalties)
            .HasForeignKey(p => p.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.CreatedByUser)
            .WithMany()
            .HasForeignKey(p => p.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}
