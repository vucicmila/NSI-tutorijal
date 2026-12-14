using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotekaWebApp.Migrations
{
    /// <inheritdoc />
    public partial class V12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Primerci_Knjige_KnjigaID",
                table: "Primerci");

            migrationBuilder.AlterColumn<int>(
                name: "KnjigaID",
                table: "Primerci",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Primerci_Knjige_KnjigaID",
                table: "Primerci",
                column: "KnjigaID",
                principalTable: "Knjige",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Primerci_Knjige_KnjigaID",
                table: "Primerci");

            migrationBuilder.AlterColumn<int>(
                name: "KnjigaID",
                table: "Primerci",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Primerci_Knjige_KnjigaID",
                table: "Primerci",
                column: "KnjigaID",
                principalTable: "Knjige",
                principalColumn: "ID");
        }
    }
}
