using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace globalLink.Migrations
{
    public partial class testttt : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BuyerRequests_AspNetUsers_BuyerId1",
                table: "BuyerRequests");

            migrationBuilder.DropIndex(
                name: "IX_BuyerRequests_BuyerId1",
                table: "BuyerRequests");

            migrationBuilder.DropColumn(
                name: "BuyerId1",
                table: "BuyerRequests");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BuyerId1",
                table: "BuyerRequests",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_BuyerRequests_BuyerId1",
                table: "BuyerRequests",
                column: "BuyerId1");

            migrationBuilder.AddForeignKey(
                name: "FK_BuyerRequests_AspNetUsers_BuyerId1",
                table: "BuyerRequests",
                column: "BuyerId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
