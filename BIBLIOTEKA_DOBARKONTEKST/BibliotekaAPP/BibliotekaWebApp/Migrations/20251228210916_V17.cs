using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotekaWebApp.Migrations
{
    /// <inheritdoc />
    public partial class V17 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ime",
                table: "Clanovi");

            migrationBuilder.DropColumn(
                name: "Prezime",
                table: "Clanovi");

            migrationBuilder.AddColumn<string>(
                name: "ImePrezime",
                table: "Clanovi",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImePrezime",
                table: "Clanovi");

            migrationBuilder.AddColumn<string>(
                name: "Ime",
                table: "Clanovi",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Prezime",
                table: "Clanovi",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }
    }
}
