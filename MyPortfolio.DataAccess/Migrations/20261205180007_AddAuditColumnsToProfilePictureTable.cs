using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyPortfolio.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditColumnsToProfilePictureTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDateTime",
                table: "userProfilePicture",
                type: "datetime",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<int>(
                name: "CreatedUserId",
                table: "userProfilePicture",
                type: "int",
                nullable: false,
                defaultValue: -1);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDateTime",
                table: "userProfilePicture",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModifiedUserId",
                table: "userProfilePicture",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedDateTime",
                table: "userProfilePicture");

            migrationBuilder.DropColumn(
                name: "CreatedUserId",
                table: "userProfilePicture");

            migrationBuilder.DropColumn(
                name: "ModifiedDateTime",
                table: "userProfilePicture");

            migrationBuilder.DropColumn(
                name: "ModifiedUserId",
                table: "userProfilePicture");
        }
    }
}
