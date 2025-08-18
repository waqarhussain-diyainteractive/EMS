using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationalManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_FacultyAssignmentField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "tK/i1YEA/e3OZK5ncGUVtZ8T0xU7fcTTQlWLr8u7Tg0TRYJz8ZQFBgKk0nMVrkmA");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "c32Icni48b+QKKsS0VbaOFzvgjt4fO3aM0v5ws1fc1BAoesr9JxIJCwNXH23Juu3");
        }
    }
}
