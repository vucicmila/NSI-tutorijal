using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotekaWebApp.Migrations
{
    /// <inheritdoc />
    public partial class V13 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Primerci_Knjige_KnjigaID",
                table: "Primerci");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Primerci",
                type: "nvarchar(64)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Primerci_Knjige_KnjigaID",
                table: "Primerci");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Primerci",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)");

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
    }
}
