using Microsoft.EntityFrameworkCore;
using TrafficPenaltyManagement.Models.Entities;
using TrafficPenaltyManagement.Models.Enums;

namespace TrafficPenaltyManagement.Data;

/// <summary>
/// Sistemin çalışabilmesi için gereken başlangıç kullanıcılarını oluşturur.
/// Parolalar veritabanında PBKDF2 özeti olarak saklanır.
/// Demo parolaları README dosyasında listelenmiştir.
/// </summary>
public static class SeedData
{
    private static readonly DateTime SeedDate =
        new(2026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

    internal const int OperatorUserId = 1;
    internal const int YoneticiUserId = 2;
    internal const int FinansUserId = 3;
    internal const int AdminUserId = 4;

    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = OperatorUserId,
                UserName = "operator",
                FullName = "Ahmet Operatör",
                Email = "operator@trafik.local",
                Role = UserRole.Operator,
                IsActive = true,
                CreatedAt = SeedDate,
                PasswordHash =
                    "100000.ERQXGh0gIyYpLC8yNTg7Pg==." +
                    "UkKZRMLgs2ay5FrjXrywSSzrQKS3n9RdQN+gwE8k3fs="
            },
            new User
            {
                Id = YoneticiUserId,
                UserName = "yonetici",
                FullName = "Merve Yönetici",
                Email = "yonetici@trafik.local",
                Role = UserRole.Yonetici,
                IsActive = true,
                CreatedAt = SeedDate,
                PasswordHash =
                    "100000.IiUoKy4xNDc6PUBDRklMTw==." +
                    "JypZgoFwkKDtdQQeQ6g+hKVW4pz8Bvrhft/+PFbwQjU="
            },
            new User
            {
                Id = FinansUserId,
                UserName = "finans",
                FullName = "Kerem Finans",
                Email = "finans@trafik.local",
                Role = UserRole.Finans,
                IsActive = true,
                CreatedAt = SeedDate,
                PasswordHash =
                    "100000.MzY5PD9CRUhLTlFUV1pdYA==." +
                    "1m1Jh8FHu1p6I3RMdQYUz8Ik7wDVh143+5v4rAmXQik="
            },
            new User
            {
                Id = AdminUserId,
                UserName = "admin",
                FullName = "Sistem Admin",
                Email = "admin@trafik.local",
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = SeedDate,
                PasswordHash =
                    "100000.REdKTVBTVllcX2JlaGtucQ==." +
                    "Ieih/3kXPZTxAWyeRCI5CQls5A2zj14fieUobliC6qY="
            });
    }
}