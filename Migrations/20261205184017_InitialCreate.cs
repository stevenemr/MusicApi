using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MusicApi.Migrations;

/// <inheritdoc />
public partial class _20261205184017_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Artists",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Firstname = table.Column<string>(type: "TEXT", nullable: true),
                Lastname = table.Column<string>(type: "TEXT", nullable: true),
                DateOfBirth = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Artists", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Songs",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ArtistId = table.Column<int>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: true),
                ReleaseDate = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Songs", x => x.Id);
                table.ForeignKey(
                    name: "FK_Songs_Artists_ArtistId",
                    column: x => x.ArtistId,
                    principalTable: "Artists",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Artists",
            columns: new[] { "Id", "DateOfBirth", "Firstname", "Lastname" },
            values: new object[,]
            {
                { 1, "1958-08-29", "Michael", "Jackson" },
                { 2, "1989-09-13", "Taylor", "Swift" }
            });

        migrationBuilder.InsertData(
            table: "Songs",
            columns: new[] { "Id", "ArtistId", "Name", "ReleaseDate" },
            values: new object[,]
            {
                { 1, 1, "Thriller", "1982-11-11" },
                { 2, 1, "Man In the Mirror", "1988-01-16" },
                { 3, 2, "Anti-Hero", "2022-10-21" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Songs_ArtistId",
            table: "Songs",
            column: "ArtistId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Songs");

        migrationBuilder.DropTable(
            name: "Artists");
    }
}
