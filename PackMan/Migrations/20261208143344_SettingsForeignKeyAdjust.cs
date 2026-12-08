using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PackMan.Migrations
{
    /// <inheritdoc />
    public partial class SettingsForeignKeyAdjust : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Orders_TransportOrderId",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_TransportOrderId",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "TransportOrderId",
                table: "Settings");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_SettingsId",
                table: "Orders",
                column: "SettingsId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Settings_SettingsId",
                table: "Orders",
                column: "SettingsId",
                principalTable: "Settings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Settings_SettingsId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_SettingsId",
                table: "Orders");

            migrationBuilder.AddColumn<int>(
                name: "TransportOrderId",
                table: "Settings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Settings_TransportOrderId",
                table: "Settings",
                column: "TransportOrderId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Orders_TransportOrderId",
                table: "Settings",
                column: "TransportOrderId",
                principalTable: "Orders",
                principalColumn: "TransportOrderId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
