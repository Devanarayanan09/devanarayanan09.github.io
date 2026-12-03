using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortfolioSite.Migrations
{
    /// <inheritdoc />
    public partial class AddCocopalmsPromotionLetter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Documents",
                columns: new[] { "Id", "Description", "DocumentType", "FilePath", "IsPublic", "Title" },
                values: new object[] { 7, "Promotion from Senior Backend Developer to Tech Lead at Cocopalms Tech Pvt Ltd, effective Jun 2026.", "Promotion Letter", "/images/Documents/Cocopalms_Promotion_Letter.pdf", true, "Promotion Letter, Cocopalms" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Documents",
                keyColumn: "Id",
                keyValue: 7);
        }
    }
}
