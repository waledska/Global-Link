using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace globalLink.Migrations
{
    public partial class RemoveTripDimensionsAndReceiveWindowEnd : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxHeightCm",
                table: "TravelerTrips");

            migrationBuilder.DropColumn(
                name: "MaxLengthCm",
                table: "TravelerTrips");

            migrationBuilder.DropColumn(
                name: "MaxWidthCm",
                table: "TravelerTrips");

            migrationBuilder.DropColumn(
                name: "ReceiveWindowEndUtc",
                table: "TravelerTrips");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "MaxHeightCm",
                table: "TravelerTrips",
                type: "decimal(9,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxLengthCm",
                table: "TravelerTrips",
                type: "decimal(9,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxWidthCm",
                table: "TravelerTrips",
                type: "decimal(9,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReceiveWindowEndUtc",
                table: "TravelerTrips",
                type: "datetime2",
                nullable: true);
        }
    }
}
