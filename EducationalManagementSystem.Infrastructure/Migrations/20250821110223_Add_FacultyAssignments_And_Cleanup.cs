using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationalManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_FacultyAssignments_And_Cleanup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "AttendanceRecords",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "PPsNQztQTYK8tPihjTnF6RF4pPfP/sXk061VJdyMuZsu5t+/cDa0aoz5eWp7ydU+");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "AttendanceRecords",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "tK/i1YEA/e3OZK5ncGUVtZ8T0xU7fcTTQlWLr8u7Tg0TRYJz8ZQFBgKk0nMVrkmA");
        }
    }
}
