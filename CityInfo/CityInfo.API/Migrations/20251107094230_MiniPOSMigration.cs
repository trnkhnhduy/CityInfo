using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CityInfo.API.Migrations
{
    /// <inheritdoc />
    public partial class MiniPOSMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PointOfInterests",
                keyColumn: "ID",
                keyValue: 301);

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Cities",
                newName: "Id");

            migrationBuilder.InsertData(
                table: "PointOfInterests",
                columns: new[] { "ID", "CityId", "Description", "Name" },
                values: new object[] { 303, 3, "A wrought-iron lattice tower.", "Eiffel Tower" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PointOfInterests",
                keyColumn: "ID",
                keyValue: 303);

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Cities",
                newName: "ID");

            migrationBuilder.InsertData(
                table: "PointOfInterests",
                columns: new[] { "ID", "CityId", "Description", "Name" },
                values: new object[] { 301, 3, "A wrought-iron lattice tower.", "Eiffel Tower" });
        }
    }
}
