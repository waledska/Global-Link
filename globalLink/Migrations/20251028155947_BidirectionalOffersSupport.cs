using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace globalLink.Migrations
{
    public partial class BidirectionalOffersSupport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Matches_TravelerTrips_TravelerTripId",
                table: "Matches");

            migrationBuilder.DropIndex(
                name: "IX_Matches_RequestId",
                table: "Matches");

            migrationBuilder.AlterColumn<string>(
                name: "TravelerId",
                table: "Offers",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<Guid>(
                name: "RequestId",
                table: "Offers",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "BuyerId",
                table: "Offers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TravelerTripId",
                table: "Offers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Offers",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "TravelerOffer");

            // Set Type for all existing offers to TravelerOffer (the original flow)
            migrationBuilder.Sql(@"
                UPDATE Offers 
                SET Type = 'TravelerOffer' 
                WHERE Type = '' OR Type IS NULL
            ");

            migrationBuilder.AlterColumn<Guid>(
                name: "RequestId",
                table: "Matches",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            // Add BuyerId column as nullable first
            migrationBuilder.AddColumn<string>(
                name: "BuyerId",
                table: "Matches",
                type: "nvarchar(450)",
                nullable: true);

            // Populate BuyerId from existing Request relationships
            migrationBuilder.Sql(@"
                UPDATE m
                SET m.BuyerId = r.BuyerId
                FROM Matches m
                INNER JOIN BuyerRequests r ON m.RequestId = r.Id
                WHERE m.RequestId IS NOT NULL
            ");

            // Now make BuyerId NOT NULL
            migrationBuilder.AlterColumn<string>(
                name: "BuyerId",
                table: "Matches",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TravelerTripId1",
                table: "Matches",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Offers_BuyerId",
                table: "Offers",
                column: "BuyerId");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_TravelerTripId_BuyerId",
                table: "Offers",
                columns: new[] { "TravelerTripId", "BuyerId" });

            migrationBuilder.CreateIndex(
                name: "IX_Matches_BuyerId",
                table: "Matches",
                column: "BuyerId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_RequestId",
                table: "Matches",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_TravelerTripId1",
                table: "Matches",
                column: "TravelerTripId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_AspNetUsers_BuyerId",
                table: "Matches",
                column: "BuyerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_TravelerTrips_TravelerTripId",
                table: "Matches",
                column: "TravelerTripId",
                principalTable: "TravelerTrips",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_TravelerTrips_TravelerTripId1",
                table: "Matches",
                column: "TravelerTripId1",
                principalTable: "TravelerTrips",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Offers_AspNetUsers_BuyerId",
                table: "Offers",
                column: "BuyerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Offers_TravelerTrips_TravelerTripId",
                table: "Offers",
                column: "TravelerTripId",
                principalTable: "TravelerTrips",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Matches_AspNetUsers_BuyerId",
                table: "Matches");

            migrationBuilder.DropForeignKey(
                name: "FK_Matches_TravelerTrips_TravelerTripId",
                table: "Matches");

            migrationBuilder.DropForeignKey(
                name: "FK_Matches_TravelerTrips_TravelerTripId1",
                table: "Matches");

            migrationBuilder.DropForeignKey(
                name: "FK_Offers_AspNetUsers_BuyerId",
                table: "Offers");

            migrationBuilder.DropForeignKey(
                name: "FK_Offers_TravelerTrips_TravelerTripId",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_BuyerId",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_TravelerTripId_BuyerId",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Matches_BuyerId",
                table: "Matches");

            migrationBuilder.DropIndex(
                name: "IX_Matches_RequestId",
                table: "Matches");

            migrationBuilder.DropIndex(
                name: "IX_Matches_TravelerTripId1",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "BuyerId",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "TravelerTripId",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "BuyerId",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "TravelerTripId1",
                table: "Matches");

            migrationBuilder.AlterColumn<string>(
                name: "TravelerId",
                table: "Offers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "RequestId",
                table: "Offers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "RequestId",
                table: "Matches",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Matches_RequestId",
                table: "Matches",
                column: "RequestId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_TravelerTrips_TravelerTripId",
                table: "Matches",
                column: "TravelerTripId",
                principalTable: "TravelerTrips",
                principalColumn: "Id");
        }
    }
}
