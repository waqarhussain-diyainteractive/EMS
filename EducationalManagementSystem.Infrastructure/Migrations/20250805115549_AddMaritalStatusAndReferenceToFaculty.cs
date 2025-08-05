using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationalManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMaritalStatusAndReferenceToFaculty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Specialization",
                table: "Faculties",
                newName: "ReferenceEmployeeId");

            migrationBuilder.AddColumn<string>(
                name: "MaritalStatus",
                table: "Faculties",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "8nGW+uPtq9wILylW6Hb/P5y6fG/jeqjbnflXQxKVAodj5irkez7SkNpoW47UOeTw");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaritalStatus",
                table: "Faculties");

            migrationBuilder.RenameColumn(
                name: "ReferenceEmployeeId",
                table: "Faculties",
                newName: "Specialization");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "VxCk1VcPNdM3SWWSt2XmermlAOHbzjGw1o9BcqvLtoJbKMZ0MoG3zIAbQRBt5gPb");
        }
    }
}
