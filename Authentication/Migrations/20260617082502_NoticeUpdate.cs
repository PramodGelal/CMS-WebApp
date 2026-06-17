using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Authentication.Migrations
{
    /// <inheritdoc />
    public partial class NoticeUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Notices",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedByUserId",
                table: "Notices",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notices_UpdatedByUserId",
                table: "Notices",
                column: "UpdatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Notices_AspNetUsers_UpdatedByUserId",
                table: "Notices",
                column: "UpdatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notices_AspNetUsers_UpdatedByUserId",
                table: "Notices");

            migrationBuilder.DropIndex(
                name: "IX_Notices_UpdatedByUserId",
                table: "Notices");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Notices");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "Notices");
        }
    }
}
