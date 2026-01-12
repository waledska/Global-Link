using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace globalLink.Migrations
{
    public partial class RemoveDeliveryOtp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryOtpCode",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "DeliveryOtpVerifiedAtUtc",
                table: "Matches");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeliveryOtpCode",
                table: "Matches",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeliveryOtpVerifiedAtUtc",
                table: "Matches",
                type: "datetime2",
                nullable: true);
        }
    }
}
