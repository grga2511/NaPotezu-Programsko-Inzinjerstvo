using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NaPotezu.Web.Migrations
{
    /// <inheritdoc />
    public partial class KaskadnoBrisanjeDogadaja : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dogadaji_Korisnici_OrganizatorId",
                table: "Dogadaji");

            migrationBuilder.AddForeignKey(
                name: "FK_Dogadaji_Korisnici_OrganizatorId",
                table: "Dogadaji",
                column: "OrganizatorId",
                principalTable: "Korisnici",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dogadaji_Korisnici_OrganizatorId",
                table: "Dogadaji");

            migrationBuilder.AddForeignKey(
                name: "FK_Dogadaji_Korisnici_OrganizatorId",
                table: "Dogadaji",
                column: "OrganizatorId",
                principalTable: "Korisnici",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
