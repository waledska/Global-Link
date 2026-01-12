using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace globalLink.Migrations
{
    public partial class FixEscrowTransactionForeignKey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EscrowTransactions_Matches_MatchId1",
                table: "EscrowTransactions");

            migrationBuilder.DropIndex(
                name: "IX_EscrowTransactions_MatchId1",
                table: "EscrowTransactions");

            migrationBuilder.DropColumn(
                name: "MatchId1",
                table: "EscrowTransactions");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "MatchId1",
                table: "EscrowTransactions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EscrowTransactions_MatchId1",
                table: "EscrowTransactions",
                column: "MatchId1");

            migrationBuilder.AddForeignKey(
                name: "FK_EscrowTransactions_Matches_MatchId1",
                table: "EscrowTransactions",
                column: "MatchId1",
                principalTable: "Matches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
