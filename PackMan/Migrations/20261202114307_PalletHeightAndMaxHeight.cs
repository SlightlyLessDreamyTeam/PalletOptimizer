using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PackMan.Migrations
{
    /// <inheritdoc />
    public partial class PalletHeightAndMaxHeight : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxHeight",
                table: "Pallets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "height",
                table: "Pallets",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxHeight",
                table: "Pallets");

            migrationBuilder.DropColumn(
                name: "height",
                table: "Pallets");
        }
    }
}
