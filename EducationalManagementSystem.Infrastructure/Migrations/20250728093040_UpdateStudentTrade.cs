using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationalManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateStudentTrade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeedbacks_StudentProfiles_StudentProfileId",
                table: "StudentFeedbacks");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeedbacks_TradeBatches_TradeBatchId",
                table: "StudentFeedbacks");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeedbacks_Trades_TradeId",
                table: "StudentFeedbacks");

            migrationBuilder.DropIndex(
                name: "IX_StudentFeedbacks_StudentProfileId_TradeId_TradeBatchId",
                table: "StudentFeedbacks");

            migrationBuilder.DropIndex(
                name: "IX_StudentFeedbacks_TradeBatchId",
                table: "StudentFeedbacks");

            migrationBuilder.DropIndex(
                name: "IX_StudentFeedbacks_TradeId",
                table: "StudentFeedbacks");

            migrationBuilder.DropColumn(
                name: "TradeBatchId",
                table: "StudentFeedbacks");

            migrationBuilder.RenameColumn(
                name: "TradeId",
                table: "StudentFeedbacks",
                newName: "StudentTradeId");

            migrationBuilder.AlterColumn<int>(
                name: "StudentProfileId",
                table: "StudentFeedbacks",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Comments",
                table: "StudentFeedbacks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "q+UdFwb0qEWXEObta8YsRLpvUvP79s9zMylNK+qyQiA3SxRHxhV/iWKdWtg/xCvl");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeedbacks_StudentProfileId",
                table: "StudentFeedbacks",
                column: "StudentProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeedbacks_StudentTradeId",
                table: "StudentFeedbacks",
                column: "StudentTradeId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeedbacks_StudentProfiles_StudentProfileId",
                table: "StudentFeedbacks",
                column: "StudentProfileId",
                principalTable: "StudentProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeedbacks_StudentTrades_StudentTradeId",
                table: "StudentFeedbacks",
                column: "StudentTradeId",
                principalTable: "StudentTrades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeedbacks_StudentProfiles_StudentProfileId",
                table: "StudentFeedbacks");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeedbacks_StudentTrades_StudentTradeId",
                table: "StudentFeedbacks");

            migrationBuilder.DropIndex(
                name: "IX_StudentFeedbacks_StudentProfileId",
                table: "StudentFeedbacks");

            migrationBuilder.DropIndex(
                name: "IX_StudentFeedbacks_StudentTradeId",
                table: "StudentFeedbacks");

            migrationBuilder.RenameColumn(
                name: "StudentTradeId",
                table: "StudentFeedbacks",
                newName: "TradeId");

            migrationBuilder.AlterColumn<int>(
                name: "StudentProfileId",
                table: "StudentFeedbacks",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Comments",
                table: "StudentFeedbacks",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "TradeBatchId",
                table: "StudentFeedbacks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "5XwFgDeNmJfLKJcv1XeFG20g+/HcvjmxX20aP8h0oTE87cdvpnObUWFKd/8xuDxm");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeedbacks_StudentProfileId_TradeId_TradeBatchId",
                table: "StudentFeedbacks",
                columns: new[] { "StudentProfileId", "TradeId", "TradeBatchId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeedbacks_TradeBatchId",
                table: "StudentFeedbacks",
                column: "TradeBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeedbacks_TradeId",
                table: "StudentFeedbacks",
                column: "TradeId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeedbacks_StudentProfiles_StudentProfileId",
                table: "StudentFeedbacks",
                column: "StudentProfileId",
                principalTable: "StudentProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeedbacks_TradeBatches_TradeBatchId",
                table: "StudentFeedbacks",
                column: "TradeBatchId",
                principalTable: "TradeBatches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeedbacks_Trades_TradeId",
                table: "StudentFeedbacks",
                column: "TradeId",
                principalTable: "Trades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
