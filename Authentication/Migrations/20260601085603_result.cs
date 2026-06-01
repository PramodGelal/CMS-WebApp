using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Authentication.Migrations
{
    /// <inheritdoc />
    public partial class result : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Results_Subjects_SubjectId",
                table: "Results");

            migrationBuilder.DropColumn(
                name: "Marks",
                table: "Results");

            migrationBuilder.RenameColumn(
                name: "SubjectId",
                table: "Results",
                newName: "SemesterId");

            migrationBuilder.RenameIndex(
                name: "IX_Results_SubjectId",
                table: "Results",
                newName: "IX_Results_SemesterId");

            migrationBuilder.AddColumn<int>(
                name: "FullMark",
                table: "Subjects",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ObtainMark",
                table: "Subjects",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PassMark",
                table: "Subjects",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Results_Semesters_SemesterId",
                table: "Results",
                column: "SemesterId",
                principalTable: "Semesters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Results_Semesters_SemesterId",
                table: "Results");

            migrationBuilder.DropColumn(
                name: "FullMark",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "ObtainMark",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "PassMark",
                table: "Subjects");

            migrationBuilder.RenameColumn(
                name: "SemesterId",
                table: "Results",
                newName: "SubjectId");

            migrationBuilder.RenameIndex(
                name: "IX_Results_SemesterId",
                table: "Results",
                newName: "IX_Results_SubjectId");

            migrationBuilder.AddColumn<double>(
                name: "Marks",
                table: "Results",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddForeignKey(
                name: "FK_Results_Subjects_SubjectId",
                table: "Results",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
