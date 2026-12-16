using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MovieZone.Migrations;

/// <inheritdoc />
public partial class _20261215200406_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Platforms",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Icon = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Platforms", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Movies",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                Cover = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                CategoryId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Movies", x => x.Id);
                table.ForeignKey(
                    name: "FK_Movies_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "MoviePlatforms",
            columns: table => new
            {
                MovieId = table.Column<int>(type: "int", nullable: false),
                PlatformId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MoviePlatforms", x => new { x.MovieId, x.PlatformId });
                table.ForeignKey(
                    name: "FK_MoviePlatforms_Movies_MovieId",
                    column: x => x.MovieId,
                    principalTable: "Movies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_MoviePlatforms_Platforms_PlatformId",
                    column: x => x.PlatformId,
                    principalTable: "Platforms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Categories",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "Action" },
                { 2, "Drama" },
                { 3, "Comedy" },
                { 4, "Romance" },
                { 5, "Cartoon" },
                { 6, "Anime" },
                { 7, "Documentary" },
                { 8, "Adventure" },
                { 9, "Family" },
                { 10, "Sports" },
                { 11, "TV-Series" }
            });

        migrationBuilder.InsertData(
            table: "Platforms",
            columns: new[] { "Id", "Icon", "Name" },
            values: new object[,]
            {
                { 1, "bi bi-netflix", "Netflix" },
                { 2, "bi bi-apple tv", "Apple Tv" },
                { 3, "bi bi-amazon prime", "Amazon Prime" },
                { 4, "bi bi-HbO", "HBO" },
                { 5, "bi bi-shahid", "Shahid" },
                { 6, "bi bi-disney+", "Disney+" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_MoviePlatforms_PlatformId",
            table: "MoviePlatforms",
            column: "PlatformId");

        migrationBuilder.CreateIndex(
            name: "IX_Movies_CategoryId",
            table: "Movies",
            column: "CategoryId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MoviePlatforms");

        migrationBuilder.DropTable(
            name: "Movies");

        migrationBuilder.DropTable(
            name: "Platforms");

        migrationBuilder.DropTable(
            name: "Categories");
    }
}
