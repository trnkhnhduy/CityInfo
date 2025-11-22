using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CityInfo.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialDataSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "ID", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "The one with the big park.", "New York City" },
                    { 2, "The one with the cathedral.", "Antwerp" },
                    { 3, "The one with the Eiffel Tower.", "Paris" }
                });

            migrationBuilder.InsertData(
                table: "PointOfInterests",
                columns: new[] { "ID", "CityId", "Description", "Name" },
                values: new object[,]
                {
                    { 101, 1, "The largest park in Manhattan.", "Central Park" },
                    { 102, 1, "A famous 102-story skyscraper.", "Empire State Building" },
                    { 201, 2, "A beautiful Gothic cathedral.", "Cathedral of Our Lady" },
                    { 301, 3, "A wrought-iron lattice tower.", "Eiffel Tower" },
                    { 302, 3, "Home to the Mona Lisa.", "Louvre Museum" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PointOfInterests",
                keyColumn: "ID",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "PointOfInterests",
                keyColumn: "ID",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "PointOfInterests",
                keyColumn: "ID",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "PointOfInterests",
                keyColumn: "ID",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "PointOfInterests",
                keyColumn: "ID",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cities",
                keyColumn: "ID",
                keyValue: 3);
        }
    }
}
