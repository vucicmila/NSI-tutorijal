using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotekaWebApp.Migrations
{
    /// <inheritdoc />
    public partial class V3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BrojClanskeKarte",
                table: "Clanovi",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Zanrovi_Naziv",
                table: "Zanrovi",
                column: "Naziv",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clanovi_BrojClanskeKarte",
                table: "Clanovi",
                column: "BrojClanskeKarte",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Zanrovi_Naziv",
                table: "Zanrovi");

            migrationBuilder.DropIndex(
                name: "IX_Clanovi_BrojClanskeKarte",
                table: "Clanovi");

            migrationBuilder.DropColumn(
                name: "BrojClanskeKarte",
                table: "Clanovi");
        }
    }
}
