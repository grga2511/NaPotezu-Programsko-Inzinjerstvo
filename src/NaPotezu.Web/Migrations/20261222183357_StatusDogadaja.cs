using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NaPotezu.Web.Migrations
{
    /// <inheritdoc />
    public partial class StatusDogadaja : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Dogadaji",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Dogadaji");
        }
    }
}
