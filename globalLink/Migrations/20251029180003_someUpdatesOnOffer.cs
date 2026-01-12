using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace globalLink.Migrations
{
    public partial class someUpdatesOnOffer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Offers_TravelerTrips_TripId",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_TripId",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "TripId",
                table: "Offers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TripId",
                table: "Offers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Offers_TripId",
                table: "Offers",
                column: "TripId");

            migrationBuilder.AddForeignKey(
                name: "FK_Offers_TravelerTrips_TripId",
                table: "Offers",
                column: "TripId",
                principalTable: "TravelerTrips",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
