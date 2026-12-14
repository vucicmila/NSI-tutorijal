using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotekaWebApp.Migrations
{
    /// <inheritdoc />
    public partial class V6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Telefon",
                table: "Bibliotekari",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Bibliotekari",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Bibliotekari_Email",
                table: "Bibliotekari",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bibliotekari_JMBG",
                table: "Bibliotekari",
                column: "JMBG",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bibliotekari_Telefon",
                table: "Bibliotekari",
                column: "Telefon",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Bibliotekari_Email",
                table: "Bibliotekari");

            migrationBuilder.DropIndex(
                name: "IX_Bibliotekari_JMBG",
                table: "Bibliotekari");

            migrationBuilder.DropIndex(
                name: "IX_Bibliotekari_Telefon",
                table: "Bibliotekari");

            migrationBuilder.AlterColumn<string>(
                name: "Telefon",
                table: "Bibliotekari",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Bibliotekari",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
