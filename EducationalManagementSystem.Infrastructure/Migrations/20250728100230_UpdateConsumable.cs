using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationalManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateConsumable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "Uz/oa+gslDEX3xRn9B6ItYexzS+mC4DZzxiCFi7PQUUFhLfjwcLscdyfkgNZsMJx");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "q+UdFwb0qEWXEObta8YsRLpvUvP79s9zMylNK+qyQiA3SxRHxhV/iWKdWtg/xCvl");
        }
    }
}
