using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace globalLink.Migrations
{
    public partial class FixPayoutForeignKeys : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payouts_AspNetUsers_TravelerId1",
                table: "Payouts");

            migrationBuilder.DropForeignKey(
                name: "FK_Payouts_EscrowTransactions_EscrowTransactionId1",
                table: "Payouts");

            migrationBuilder.DropIndex(
                name: "IX_Payouts_EscrowTransactionId1",
                table: "Payouts");

            migrationBuilder.DropIndex(
                name: "IX_Payouts_TravelerId1",
                table: "Payouts");

            migrationBuilder.DropColumn(
                name: "EscrowTransactionId1",
                table: "Payouts");

            migrationBuilder.DropColumn(
                name: "TravelerId1",
                table: "Payouts");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EscrowTransactionId1",
                table: "Payouts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "TravelerId1",
                table: "Payouts",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Payouts_EscrowTransactionId1",
                table: "Payouts",
                column: "EscrowTransactionId1");

            migrationBuilder.CreateIndex(
                name: "IX_Payouts_TravelerId1",
                table: "Payouts",
                column: "TravelerId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Payouts_AspNetUsers_TravelerId1",
                table: "Payouts",
                column: "TravelerId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Payouts_EscrowTransactions_EscrowTransactionId1",
                table: "Payouts",
                column: "EscrowTransactionId1",
                principalTable: "EscrowTransactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
