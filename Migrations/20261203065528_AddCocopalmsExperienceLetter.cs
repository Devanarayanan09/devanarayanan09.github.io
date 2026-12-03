using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortfolioSite.Migrations
{
    /// <inheritdoc />
    public partial class AddCocopalmsExperienceLetter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Documents",
                columns: new[] { "Id", "Description", "DocumentType", "FilePath", "IsPublic", "Title" },
                values: new object[] { 6, "Experience and relieving letter from Cocopalms Tech Pvt Ltd (Dec 2025 to Dec 2026).", "Experience Letter", "/images/Documents/Cocopalms_Experience_Letter.pdf", true, "Experience Letter, Cocopalms" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Documents",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
