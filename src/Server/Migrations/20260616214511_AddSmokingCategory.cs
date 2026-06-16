using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Planner.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddSmokingCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Color", "IsDefault", "Name", "Type", "UserId" },
                values: new object[] { 17, "#78909C", true, "Smoking", "Outcome", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 17);
        }
    }
}
