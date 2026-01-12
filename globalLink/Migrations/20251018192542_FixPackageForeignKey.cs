using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace globalLink.Migrations
{
    public partial class FixPackageForeignKey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Packages_BuyerRequests_RequestId1",
                table: "Packages");

            migrationBuilder.DropIndex(
                name: "IX_Packages_RequestId1",
                table: "Packages");

            migrationBuilder.DropColumn(
                name: "RequestId1",
                table: "Packages");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RequestId1",
                table: "Packages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Packages_RequestId1",
                table: "Packages",
                column: "RequestId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Packages_BuyerRequests_RequestId1",
                table: "Packages",
                column: "RequestId1",
                principalTable: "BuyerRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
