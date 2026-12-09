using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NaPotezu.Web.Migrations
{
    /// <inheritdoc />
    public partial class Dogadaji : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dogadaji",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Igra = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Lokacija = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Termin = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Opis = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    MaxIgraca = table.Column<int>(type: "INTEGER", nullable: false),
                    BrojIgraca = table.Column<int>(type: "INTEGER", nullable: false),
                    OrganizatorId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dogadaji", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dogadaji_Korisnici_OrganizatorId",
                        column: x => x.OrganizatorId,
                        principalTable: "Korisnici",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dogadaji_OrganizatorId",
                table: "Dogadaji",
                column: "OrganizatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Dogadaji_Termin",
                table: "Dogadaji",
                column: "Termin");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Dogadaji");
        }
    }
}
