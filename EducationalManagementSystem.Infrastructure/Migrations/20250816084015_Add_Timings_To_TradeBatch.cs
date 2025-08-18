using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationalManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_Timings_To_TradeBatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeOnly>(
                name: "EndTime",
                table: "TradeBatches",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "StartTime",
                table: "TradeBatches",
                type: "time",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "BSt9f6x2F1n9KbwmajPSMjSJ3AGD4llGzg+NTf1socbkE5YNqQRlk7jgGSJq3uia");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "TradeBatches");

            migrationBuilder.DropColumn(
                name: "StartTime",
                table: "TradeBatches");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "XWf+ASZuzkkJCiTfVbaF/njFZa7YTlkN19nIJHrGyQiUndqyMJ/9H5xZBfpnylr7");
        }
    }
}
