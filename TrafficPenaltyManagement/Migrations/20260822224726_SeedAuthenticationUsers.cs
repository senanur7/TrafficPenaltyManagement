using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TrafficPenaltyManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedAuthenticationUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "IsActive", "IsDeleted", "PasswordHash", "Role", "UpdatedAt", "UserName" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "operator@trafik.local", "Ahmet Operatör", true, false, "100000.ERQXGh0gIyYpLC8yNTg7Pg==.UkKZRMLgs2ay5FrjXrywSSzrQKS3n9RdQN+gwE8k3fs=", 1, null, "operator" },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "yonetici@trafik.local", "Merve Yönetici", true, false, "100000.IiUoKy4xNDc6PUBDRklMTw==.JypZgoFwkKDtdQQeQ6g+hKVW4pz8Bvrhft/+PFbwQjU=", 2, null, "yonetici" },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "finans@trafik.local", "Kerem Finans", true, false, "100000.MzY5PD9CRUhLTlFUV1pdYA==.1m1Jh8FHu1p6I3RMdQYUz8Ik7wDVh143+5v4rAmXQik=", 3, null, "finans" },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@trafik.local", "Sistem Admin", true, false, "100000.REdKTVBTVllcX2JlaGtucQ==.Ieih/3kXPZTxAWyeRCI5CQls5A2zj14fieUobliC6qY=", 4, null, "admin" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
