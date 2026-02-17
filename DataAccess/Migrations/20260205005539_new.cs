using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class @new : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Last_Name",
                table: "Categories_1",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Categories_1",
                keyColumn: "Id",
                keyValue: 1,
                column: "Last_Name",
                value: "hady");

            migrationBuilder.UpdateData(
                table: "Categories_1",
                keyColumn: "Id",
                keyValue: 2,
                column: "Last_Name",
                value: "youssef");

            migrationBuilder.UpdateData(
                table: "Categories_1",
                keyColumn: "Id",
                keyValue: 3,
                column: "Last_Name",
                value: "hamdy");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Last_Name",
                table: "Categories_1");
        }
    }
}
