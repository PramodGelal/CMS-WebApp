using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Authentication.Migrations
{
    /// <inheritdoc />
    public partial class StaffRoleUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_StaffRoles_StaffRoleId",
                table: "Staffs");

            migrationBuilder.DropColumn(
                name: "StaffRole",
                table: "Staffs");

            migrationBuilder.AlterColumn<int>(
                name: "StaffRoleId",
                table: "Staffs",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_StaffRoles_StaffRoleId",
                table: "Staffs",
                column: "StaffRoleId",
                principalTable: "StaffRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_StaffRoles_StaffRoleId",
                table: "Staffs");

            migrationBuilder.AlterColumn<int>(
                name: "StaffRoleId",
                table: "Staffs",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<string>(
                name: "StaffRole",
                table: "Staffs",
                type: "text",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_StaffRoles_StaffRoleId",
                table: "Staffs",
                column: "StaffRoleId",
                principalTable: "StaffRoles",
                principalColumn: "Id");
        }
    }
}
