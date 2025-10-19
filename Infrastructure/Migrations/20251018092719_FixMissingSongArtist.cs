using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixMissingSongArtist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 82,
                column: "ArtistId",
                value: 109);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "SongArtists",
                keyColumn: "Id",
                keyValue: 82,
                column: "ArtistId",
                value: 25);
        }
    }
}
