using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrafficPenaltyManagement.Models.Entities;

namespace TrafficPenaltyManagement.Data.Configurations;

// Vehicle entity'sinin veritabani kurallari.
public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicles");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.PlateNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(v => v.Brand)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(v => v.Model)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(v => v.VehicleType)
            .IsRequired()
            .HasConversion<int>();

        // Benzersizlik yalnızca silinmemiş kayıtlar için geçerlidir; silinen bir aracın
        // plakası tekrar kullanılabilmelidir.
        builder.HasIndex(v => v.PlateNumber)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasQueryFilter(v => !v.IsDeleted);
    }
}

