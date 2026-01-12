using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace globalLink.Migrations
{
    public partial class updateUserIdentityDocMakeNotRequired : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserIdentityDocs_UserId_DocumentType",
                table: "UserIdentityDocs");

            migrationBuilder.AlterColumn<string>(
                name: "DocumentType",
                table: "UserIdentityDocs",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "DocumentNumber",
                table: "UserIdentityDocs",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.CreateIndex(
                name: "IX_UserIdentityDocs_UserId_DocumentType",
                table: "UserIdentityDocs",
                columns: new[] { "UserId", "DocumentType" },
                unique: true,
                filter: "[DocumentType] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserIdentityDocs_UserId_DocumentType",
                table: "UserIdentityDocs");

            migrationBuilder.AlterColumn<string>(
                name: "DocumentType",
                table: "UserIdentityDocs",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DocumentNumber",
                table: "UserIdentityDocs",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserIdentityDocs_UserId_DocumentType",
                table: "UserIdentityDocs",
                columns: new[] { "UserId", "DocumentType" },
                unique: true);
        }
    }
}
