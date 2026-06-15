using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Planner.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddTravellingCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Color", "IsDefault", "Name", "Type", "UserId" },
                values: new object[] { 14, "#009688", true, "Travelling", "Outcome", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 14);
        }
    }
}
