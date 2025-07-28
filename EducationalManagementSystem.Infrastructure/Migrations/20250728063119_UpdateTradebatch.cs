using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationalManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTradebatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TradeBatches_Trades_ExaminationBoardTradeId",
                table: "TradeBatches");

            migrationBuilder.DropIndex(
                name: "IX_TradeBatches_ExaminationBoardTradeId_BatchNumber",
                table: "TradeBatches");

            migrationBuilder.AddColumn<int>(
                name: "TradeId",
                table: "TradeBatches",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "5XwFgDeNmJfLKJcv1XeFG20g+/HcvjmxX20aP8h0oTE87cdvpnObUWFKd/8xuDxm");

            migrationBuilder.CreateIndex(
                name: "IX_TradeBatches_ExaminationBoardTradeId_BatchNumber_Session",
                table: "TradeBatches",
                columns: new[] { "ExaminationBoardTradeId", "BatchNumber", "Session" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TradeBatches_TradeId",
                table: "TradeBatches",
                column: "TradeId");

            migrationBuilder.AddForeignKey(
                name: "FK_TradeBatches_ExaminationBoardTrades_ExaminationBoardTradeId",
                table: "TradeBatches",
                column: "ExaminationBoardTradeId",
                principalTable: "ExaminationBoardTrades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TradeBatches_Trades_TradeId",
                table: "TradeBatches",
                column: "TradeId",
                principalTable: "Trades",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TradeBatches_ExaminationBoardTrades_ExaminationBoardTradeId",
                table: "TradeBatches");

            migrationBuilder.DropForeignKey(
                name: "FK_TradeBatches_Trades_TradeId",
                table: "TradeBatches");

            migrationBuilder.DropIndex(
                name: "IX_TradeBatches_ExaminationBoardTradeId_BatchNumber_Session",
                table: "TradeBatches");

            migrationBuilder.DropIndex(
                name: "IX_TradeBatches_TradeId",
                table: "TradeBatches");

            migrationBuilder.DropColumn(
                name: "TradeId",
                table: "TradeBatches");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "aZLAjFhgeDK0yRjWR1+z0g0ypg2LQaPxX7RS7HmNnsdYUQnjvCy84Juj8W5dMxzx");

            migrationBuilder.CreateIndex(
                name: "IX_TradeBatches_ExaminationBoardTradeId_BatchNumber",
                table: "TradeBatches",
                columns: new[] { "ExaminationBoardTradeId", "BatchNumber" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TradeBatches_Trades_ExaminationBoardTradeId",
                table: "TradeBatches",
                column: "ExaminationBoardTradeId",
                principalTable: "Trades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
