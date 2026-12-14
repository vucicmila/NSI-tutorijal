using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotekaWebApp.Migrations
{
    /// <inheritdoc />
    public partial class V5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "JBR",
                table: "Bibliotekari",
                type: "int",
                maxLength: 4,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Bibliotekari_JBR",
                table: "Bibliotekari",
                column: "JBR",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Autori_ImePrezime",
                table: "Autori",
                column: "ImePrezime",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Bibliotekari_JBR",
                table: "Bibliotekari");

            migrationBuilder.DropIndex(
                name: "IX_Autori_ImePrezime",
                table: "Autori");

            migrationBuilder.DropColumn(
                name: "JBR",
                table: "Bibliotekari");
        }
    }
}
