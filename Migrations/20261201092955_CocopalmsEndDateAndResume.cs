using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortfolioSite.Migrations
{
    /// <inheritdoc />
    public partial class CocopalmsEndDateAndResume : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Experiences",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "EndDate", "IsCurrent" },
                values: new object[] { "Backend developer on Bizo Suite, a multi-tenant, microservices-based business platform. I built finance, tax and compliance features (GST, XBRL filing, fixed assets, cost centers), reports and dashboards, and the REST APIs and PostgreSQL functions behind them.", new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), false });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Experiences",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "EndDate", "IsCurrent" },
                values: new object[] { "Backend developer on Bizo Suite, a multi-tenant, microservices-based business platform. I build finance, tax and compliance features (GST, XBRL filing, fixed assets, cost centers), reports and dashboards, and the REST APIs and PostgreSQL functions behind them.", null, true });
        }
    }
}
