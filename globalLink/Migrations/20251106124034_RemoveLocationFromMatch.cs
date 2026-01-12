using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace globalLink.Migrations
{
    public partial class RemoveLocationFromMatch : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentLatitude",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "CurrentLocation",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "CurrentLongitude",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "LastLocationUpdate",
                table: "Matches");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CurrentLatitude",
                table: "Matches",
                type: "decimal(10,8)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentLocation",
                table: "Matches",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentLongitude",
                table: "Matches",
                type: "decimal(11,8)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLocationUpdate",
                table: "Matches",
                type: "datetime2",
                nullable: true);
        }
    }
}
