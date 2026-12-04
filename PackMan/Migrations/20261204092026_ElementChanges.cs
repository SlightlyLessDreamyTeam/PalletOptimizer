using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PackMan.Migrations
{
    /// <inheritdoc />
    public partial class ElementChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequireSpecialPallet",
                table: "Elements");

            migrationBuilder.AddColumn<int>(
                name: "palletType",
                table: "Elements",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "palletType",
                table: "Elements");

            migrationBuilder.AddColumn<bool>(
                name: "RequireSpecialPallet",
                table: "Elements",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
