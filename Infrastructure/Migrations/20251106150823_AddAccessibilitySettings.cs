using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAccessibilitySettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserAccessibilitySettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TextToSpeechEnabled = table.Column<bool>(type: "bit", nullable: false),
                    SpeechRate = table.Column<int>(type: "int", nullable: false, defaultValue: 100),
                    SpeechVolume = table.Column<int>(type: "int", nullable: false, defaultValue: 100),
                    SpeechVoice = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: "default"),
                    HighContrastMode = table.Column<bool>(type: "bit", nullable: false),
                    ColorScheme = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "default"),
                    FontSize = table.Column<int>(type: "int", nullable: false, defaultValue: 100),
                    ReduceMotion = table.Column<bool>(type: "bit", nullable: false),
                    ScreenReaderOptimized = table.Column<bool>(type: "bit", nullable: false),
                    KeyboardNavigationOnly = table.Column<bool>(type: "bit", nullable: false),
                    AudioDescriptionsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAccessibilitySettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserAccessibilitySettings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserAccessibilitySettings_UserId",
                table: "UserAccessibilitySettings",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserAccessibilitySettings");
        }
    }
}
