using System;
using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace NaPotezu.Web.Migrations
{
    /// <inheritdoc />
    public partial class PredmetiStrategy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(name: "Uloga", table: "Korisnici", type: "TEXT", maxLength: 20, nullable: false, defaultValue: "Korisnik");
            migrationBuilder.CreateTable(
                name: "Predmeti",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naslov = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Opis = table.Column<string>(type: "TEXT", maxLength: 1500, nullable: false),
                    Vrsta = table.Column<int>(type: "INTEGER", nullable: false),
                    Prioritet = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    KreiranUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Napomena = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    AutorId = table.Column<int>(type: "INTEGER", nullable: true),
                    PrijavljeniKorisnikId = table.Column<int>(type: "INTEGER", nullable: true),
                    DodijeljenId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Predmeti", x => x.Id);
                    table.ForeignKey(name: "FK_Predmeti_Korisnici_AutorId", column: x => x.AutorId, principalTable: "Korisnici", principalColumn: "Id", onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(name: "FK_Predmeti_Korisnici_DodijeljenId", column: x => x.DodijeljenId, principalTable: "Korisnici", principalColumn: "Id", onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(name: "FK_Predmeti_Korisnici_PrijavljeniKorisnikId", column: x => x.PrijavljeniKorisnikId, principalTable: "Korisnici", principalColumn: "Id", onDelete: ReferentialAction.SetNull);
                });
            migrationBuilder.CreateIndex(name: "IX_Predmeti_AutorId", table: "Predmeti", column: "AutorId");
            migrationBuilder.CreateIndex(name: "IX_Predmeti_DodijeljenId", table: "Predmeti", column: "DodijeljenId");
            migrationBuilder.CreateIndex(name: "IX_Predmeti_PrijavljeniKorisnikId", table: "Predmeti", column: "PrijavljeniKorisnikId");
            migrationBuilder.CreateIndex(name: "IX_Predmeti_Status", table: "Predmeti", column: "Status");
        }
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Predmeti");
            migrationBuilder.DropColumn(name: "Uloga", table: "Korisnici");
        }
    }
}
