using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NaPotezu.Web.Migrations
{
    /// <inheritdoc />
    public partial class SudioniciDogadaja : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SudioniciDogadaja",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DogadajId = table.Column<int>(type: "INTEGER", nullable: false),
                    KorisnikId = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SudioniciDogadaja", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SudioniciDogadaja_Dogadaji_DogadajId",
                        column: x => x.DogadajId,
                        principalTable: "Dogadaji",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SudioniciDogadaja_Korisnici_KorisnikId",
                        column: x => x.KorisnikId,
                        principalTable: "Korisnici",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SudioniciDogadaja_DogadajId_KorisnikId",
                table: "SudioniciDogadaja",
                columns: new[] { "DogadajId", "KorisnikId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SudioniciDogadaja_KorisnikId",
                table: "SudioniciDogadaja",
                column: "KorisnikId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SudioniciDogadaja");
        }
    }
}
