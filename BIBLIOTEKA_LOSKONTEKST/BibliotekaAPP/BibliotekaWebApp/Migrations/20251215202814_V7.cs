using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotekaWebApp.Migrations
{
    /// <inheritdoc />
    public partial class V7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Telefon",
                table: "Clanovi",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Clanovi_Email",
                table: "Clanovi",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Clanovi_Telefon",
                table: "Clanovi",
                column: "Telefon",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clanovi_Email",
                table: "Clanovi");

            migrationBuilder.DropIndex(
                name: "IX_Clanovi_Telefon",
                table: "Clanovi");

            migrationBuilder.AlterColumn<string>(
                name: "Telefon",
                table: "Clanovi",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
