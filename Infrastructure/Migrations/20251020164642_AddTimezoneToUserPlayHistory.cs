using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTimezoneToUserPlayHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserPlayHistories_UserId_SongId_PlayedAt",
                table: "UserPlayHistories");

            migrationBuilder.DropColumn(
                name: "PlayedAt",
                table: "UserPlayHistories");

            migrationBuilder.AddColumn<DateTime>(
                name: "PlayedAtUtc",
                table: "UserPlayHistories",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Timezone",
                table: "UserPlayHistories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserPlayHistories_UserId_SongId_PlayedAtUtc",
                table: "UserPlayHistories",
                columns: new[] { "UserId", "SongId", "PlayedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserPlayHistories_UserId_SongId_PlayedAtUtc",
                table: "UserPlayHistories");

            migrationBuilder.DropColumn(
                name: "PlayedAtUtc",
                table: "UserPlayHistories");

            migrationBuilder.DropColumn(
                name: "Timezone",
                table: "UserPlayHistories");

            migrationBuilder.AddColumn<DateTime>(
                name: "PlayedAt",
                table: "UserPlayHistories",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.CreateIndex(
                name: "IX_UserPlayHistories_UserId_SongId_PlayedAt",
                table: "UserPlayHistories",
                columns: new[] { "UserId", "SongId", "PlayedAt" });
        }
    }
}
