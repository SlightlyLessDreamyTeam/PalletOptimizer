using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PackMan.Migrations
{
    /// <inheritdoc />
    public partial class CorrectedNamingconvention : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "width",
                table: "Pallets",
                newName: "Width");

            migrationBuilder.RenameColumn(
                name: "length",
                table: "Pallets",
                newName: "Length");

            migrationBuilder.RenameColumn(
                name: "isActive",
                table: "Pallets",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "height",
                table: "Pallets",
                newName: "Height");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Width",
                table: "Pallets",
                newName: "width");

            migrationBuilder.RenameColumn(
                name: "Length",
                table: "Pallets",
                newName: "length");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "Pallets",
                newName: "isActive");

            migrationBuilder.RenameColumn(
                name: "Height",
                table: "Pallets",
                newName: "height");
        }
    }
}
