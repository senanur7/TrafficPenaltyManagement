using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrafficPenaltyManagement.Models.Entities;

namespace TrafficPenaltyManagement.Data.Configurations;

public class PenaltyApprovalHistoryConfiguration
    : IEntityTypeConfiguration<PenaltyApprovalHistory>
{
    public void Configure(EntityTypeBuilder<PenaltyApprovalHistory> builder)
    {
        builder.ToTable("PenaltyApprovalHistories");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.ActionType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(h => h.PreviousStatus)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(h => h.NewStatus)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(h => h.Description)
            .HasMaxLength(1000);

        builder.HasIndex(h => h.TrafficPenaltyId);

        builder.HasOne(h => h.TrafficPenalty)
            .WithMany(p => p.ApprovalHistories)
            .HasForeignKey(h => h.TrafficPenaltyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(h => h.User)
            .WithMany(u => u.ApprovalHistories)
            .HasForeignKey(h => h.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Geçmiş kayıtları silinmez; ceza pasif hâle getirilse bile geçmiş korunur.
        builder.HasQueryFilter(h => !h.IsDeleted);
    }
}
