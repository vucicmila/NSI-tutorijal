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
                    DatumSpremnosti = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RokZaPreuzimanje = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DatumRealizacije = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DatumIsteka = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ClanID = table.Column<int>(type: "int", nullable: false),
                    KnjigaID = table.Column<int>(type: "int", nullable: false),
                    PrimerakID = table.Column<int>(type: "int", nullable: true),
                    IznajmljivanjeID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervacije", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rezervacije_Clanovi_ClanID",
                        column: x => x.ClanID,
                        principalTable: "Clanovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Rezervacije_Iznajmljivanja_IznajmljivanjeID",
                        column: x => x.IznajmljivanjeID,
                        principalTable: "Iznajmljivanja",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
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
                name: "IX_Rezervacije_AktivanPrimerak",
                table: "Rezervacije",
                column: "PrimerakID",
                unique: true,
                filter: "[Status] = N'SpremnaZaPreuzimanje' AND [PrimerakID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacije_AktivnaClanKnjiga",
                table: "Rezervacije",
                columns: new[] { "ClanID", "KnjigaID" },
                unique: true,
                filter: "[Status] IN (N'NaCekanju', N'SpremnaZaPreuzimanje')");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacije_IznajmljivanjeID",
                table: "Rezervacije",
                column: "IznajmljivanjeID");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacije_KnjigaStatusDatum",
                table: "Rezervacije",
                columns: new[] { "KnjigaID", "Status", "DatumRezervacije" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rezervacije");
        }
    }
}
