using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace globalLink.Migrations
{
    public partial class FixTravelerTripIdColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the old TravelerTripId foreign key and column
            migrationBuilder.DropForeignKey(
                name: "FK_Matches_TravelerTrips_TravelerTripId",
                table: "Matches");

            migrationBuilder.DropIndex(
                name: "IX_Matches_TravelerTripId",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "TravelerTripId",
                table: "Matches");

            // Ensure TravelerTripId1 foreign key exists and is properly configured
            migrationBuilder.DropForeignKey(
                name: "FK_Matches_TravelerTrips_TravelerTripId1",
                table: "Matches");

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_TravelerTrips_TravelerTripId1",
                table: "Matches",
                column: "TravelerTripId1",
                principalTable: "TravelerTrips",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revert: Drop TravelerTripId1 foreign key
            migrationBuilder.DropForeignKey(
                name: "FK_Matches_TravelerTrips_TravelerTripId1",
                table: "Matches");

            // Re-add the old TravelerTripId column
            migrationBuilder.AddColumn<Guid>(
                name: "TravelerTripId",
                table: "Matches",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Matches_TravelerTripId",
                table: "Matches",
                column: "TravelerTripId");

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
        }
    }
}
