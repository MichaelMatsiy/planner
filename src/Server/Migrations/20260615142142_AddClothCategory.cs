using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Planner.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddClothCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Color", "IsDefault", "Name", "Type", "UserId" },
                values: new object[] { 15, "#F06292", true, "Cloth", "Outcome", null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 15);
        }
    }
}
