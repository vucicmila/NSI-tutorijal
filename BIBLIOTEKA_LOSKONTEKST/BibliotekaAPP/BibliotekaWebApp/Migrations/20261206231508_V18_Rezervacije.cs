using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotekaWebApp.Migrations
{
    /// <inheritdoc />
    public partial class V18_Rezervacije : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rezervacije",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DatumRezervacije = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    RokZaPreuzimanje = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DatumRealizacije = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DatumOtkazivanja = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KnjigaID = table.Column<int>(type: "int", nullable: false),
                    ClanID = table.Column<int>(type: "int", nullable: false),
                    PrimerakID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervacije", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rezervacije_Clanovi_ClanID",
                        column: x => x.ClanID,
                        principalTable: "Clanovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Rezervacije_Knjige_KnjigaID",
                        column: x => x.KnjigaID,
                        principalTable: "Knjige",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Rezervacije_Primerci_PrimerakID",
                        column: x => x.PrimerakID,
                        principalTable: "Primerci",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacije_ClanID",
                table: "Rezervacije",
                column: "ClanID");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacije_KnjigaID",
                table: "Rezervacije",
                column: "KnjigaID");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacije_PrimerakID",
                table: "Rezervacije",
                column: "PrimerakID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rezervacije");
        }
    }
}
