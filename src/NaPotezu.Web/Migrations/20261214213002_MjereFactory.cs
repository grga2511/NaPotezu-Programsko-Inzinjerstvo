using System;
using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace NaPotezu.Web.Migrations
{
    /// <inheritdoc />
    public partial class MjereFactory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(name: "Blokiran", table: "Korisnici", type: "INTEGER", nullable: false, defaultValue: false);
            migrationBuilder.CreateTable(
                name: "ModeratorskeEvidencije",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KorisnikId = table.Column<int>(type: "INTEGER", nullable: true),
                    ModeratorId = table.Column<int>(type: "INTEGER", nullable: true),
                    ImeKorisnika = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Razlog = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Vrsta = table.Column<int>(type: "INTEGER", nullable: false),
                    KreiranaUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModeratorskeEvidencije", x => x.Id);
                    table.ForeignKey(name: "FK_ModeratorskeEvidencije_Korisnici_KorisnikId", column: x => x.KorisnikId, principalTable: "Korisnici", principalColumn: "Id", onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(name: "FK_ModeratorskeEvidencije_Korisnici_ModeratorId", column: x => x.ModeratorId, principalTable: "Korisnici", principalColumn: "Id", onDelete: ReferentialAction.SetNull);
                });
            migrationBuilder.CreateIndex(name: "IX_ModeratorskeEvidencije_KorisnikId", table: "ModeratorskeEvidencije", column: "KorisnikId");
            migrationBuilder.CreateIndex(name: "IX_ModeratorskeEvidencije_ModeratorId", table: "ModeratorskeEvidencije", column: "ModeratorId");
        }
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "ModeratorskeEvidencije");
            migrationBuilder.DropColumn(name: "Blokiran", table: "Korisnici");
        }
    }
}
