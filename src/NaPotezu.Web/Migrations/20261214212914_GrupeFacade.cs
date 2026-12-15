using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace NaPotezu.Web.Migrations
{
    /// <inheritdoc />
    public partial class GrupeFacade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Grupe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Opis = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    AdministratorId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grupe", x => x.Id);
                    table.ForeignKey(name: "FK_Grupe_Korisnici_AdministratorId", column: x => x.AdministratorId, principalTable: "Korisnici", principalColumn: "Id", onDelete: ReferentialAction.Cascade);
                });
            migrationBuilder.CreateTable(
                name: "ClanoviGrupa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GrupaId = table.Column<int>(type: "INTEGER", nullable: false),
                    KorisnikId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClanoviGrupa", x => x.Id);
                    table.ForeignKey(name: "FK_ClanoviGrupa_Grupe_GrupaId", column: x => x.GrupaId, principalTable: "Grupe", principalColumn: "Id", onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(name: "FK_ClanoviGrupa_Korisnici_KorisnikId", column: x => x.KorisnikId, principalTable: "Korisnici", principalColumn: "Id", onDelete: ReferentialAction.Cascade);
                });
            migrationBuilder.CreateTable(
                name: "Pozivnice",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GrupaId = table.Column<int>(type: "INTEGER", nullable: false),
                    KorisnikId = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pozivnice", x => x.Id);
                    table.ForeignKey(name: "FK_Pozivnice_Grupe_GrupaId", column: x => x.GrupaId, principalTable: "Grupe", principalColumn: "Id", onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(name: "FK_Pozivnice_Korisnici_KorisnikId", column: x => x.KorisnikId, principalTable: "Korisnici", principalColumn: "Id", onDelete: ReferentialAction.Cascade);
                });
            migrationBuilder.CreateIndex(name: "IX_ClanoviGrupa_GrupaId_KorisnikId", table: "ClanoviGrupa", columns: new[] { "GrupaId", "KorisnikId" }, unique: true);
            migrationBuilder.CreateIndex(name: "IX_ClanoviGrupa_KorisnikId", table: "ClanoviGrupa", column: "KorisnikId");
            migrationBuilder.CreateIndex(name: "IX_Grupe_AdministratorId", table: "Grupe", column: "AdministratorId");
            migrationBuilder.CreateIndex(name: "IX_Pozivnice_GrupaId_KorisnikId", table: "Pozivnice", columns: new[] { "GrupaId", "KorisnikId" }, unique: true);
            migrationBuilder.CreateIndex(name: "IX_Pozivnice_KorisnikId", table: "Pozivnice", column: "KorisnikId");
        }
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "ClanoviGrupa");
            migrationBuilder.DropTable(name: "Pozivnice");
            migrationBuilder.DropTable(name: "Grupe");
        }
    }
}
