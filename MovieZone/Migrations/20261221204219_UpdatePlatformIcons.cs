using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieZone.Migrations;

/// <inheritdoc />
public partial class _20261221204219_UpdatePlatformIcons : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Platforms",
            keyColumn: "Id",
            keyValue: 1,
            column: "Icon",
            value: "netflix.svg");

        migrationBuilder.UpdateData(
            table: "Platforms",
            keyColumn: "Id",
            keyValue: 2,
            column: "Icon",
            value: "appletv.svg");

        migrationBuilder.UpdateData(
            table: "Platforms",
            keyColumn: "Id",
            keyValue: 3,
            column: "Icon",
            value: "primevideo.svg");

        migrationBuilder.UpdateData(
            table: "Platforms",
            keyColumn: "Id",
            keyValue: 4,
            column: "Icon",
            value: "hbo.svg");

        migrationBuilder.UpdateData(
            table: "Platforms",
            keyColumn: "Id",
            keyValue: 5,
            column: "Icon",
            value: "shahid.svg");

        migrationBuilder.UpdateData(
            table: "Platforms",
            keyColumn: "Id",
            keyValue: 6,
            column: "Icon",
            value: "disneyplus.svg");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Platforms",
            keyColumn: "Id",
            keyValue: 1,
            column: "Icon",
            value: "bi bi-netflix");

        migrationBuilder.UpdateData(
            table: "Platforms",
            keyColumn: "Id",
            keyValue: 2,
            column: "Icon",
            value: "bi bi-apple tv");

        migrationBuilder.UpdateData(
            table: "Platforms",
            keyColumn: "Id",
            keyValue: 3,
            column: "Icon",
            value: "bi bi-amazon prime");

        migrationBuilder.UpdateData(
            table: "Platforms",
            keyColumn: "Id",
            keyValue: 4,
            column: "Icon",
            value: "bi bi-HbO");

        migrationBuilder.UpdateData(
            table: "Platforms",
            keyColumn: "Id",
            keyValue: 5,
            column: "Icon",
            value: "bi bi-shahid");

        migrationBuilder.UpdateData(
            table: "Platforms",
            keyColumn: "Id",
            keyValue: 6,
            column: "Icon",
            value: "bi bi-disney+");
    }
}
