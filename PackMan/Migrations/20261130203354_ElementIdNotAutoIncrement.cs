using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PackMan.Migrations
{
  public partial class ElementIdNotAutoIncrement : Migration
  {
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      // Remove primary key
      migrationBuilder.DropPrimaryKey(
        name: "PK_Elements",
        table: "Elements");

      // Drop old IDENTITY column
      migrationBuilder.DropColumn(
        name: "ElementId",
        table: "Elements");

      // Recreate column without IDENTITY
      migrationBuilder.AddColumn<int>(
        name: "ElementId",
        table: "Elements",
        type: "int",
        nullable: false);

      // Restore primary key
      migrationBuilder.AddPrimaryKey(
        name: "PK_Elements",
        table: "Elements",
        column: "ElementId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropPrimaryKey(
        name: "PK_Elements",
        table: "Elements");

      migrationBuilder.DropColumn(
        name: "ElementId",
        table: "Elements");

      migrationBuilder.AddColumn<int>(
          name: "ElementId",
          table: "Elements",
          type: "int",
          nullable: false)
        .Annotation("SqlServer:Identity", "1, 1");

      migrationBuilder.AddPrimaryKey(
        name: "PK_Elements",
        table: "Elements",
        column: "ElementId");
    }
  }
}
