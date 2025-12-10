using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UniversityPortal.Data.Migrations
{
    public partial class SeedBasicData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "UniversityCampuses",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1, "North Campus" });

            migrationBuilder.InsertData(
                table: "UniversityCampuses",
                columns: new[] { "Id", "Name" },
                values: new object[] { 2, "South Campus" });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Address", "CampusId", "Name" },
                values: new object[] { 1, "101 Street", 1, "Alice" });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Address", "CampusId", "Name" },
                values: new object[] { 2, "102 Street", 1, "Bob" });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Address", "CampusId", "Name" },
                values: new object[] { 3, "201 Street", 2, "Charlie" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "UniversityCampuses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "UniversityCampuses",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
