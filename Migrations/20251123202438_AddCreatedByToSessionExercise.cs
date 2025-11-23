using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeFit.Migrations
{
    /// <inheritdoc />
    public partial class AddCreatedByToSessionExercise : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessionExercises_AspNetUsers_AppUserId",
                table: "SessionExercises");

            migrationBuilder.DropIndex(
                name: "IX_SessionExercises_AppUserId",
                table: "SessionExercises");

            migrationBuilder.DropColumn(
                name: "AppUserId",
                table: "SessionExercises");

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "SessionExercises",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_SessionExercises_CreatedById",
                table: "SessionExercises",
                column: "CreatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_SessionExercises_AspNetUsers_CreatedById",
                table: "SessionExercises",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessionExercises_AspNetUsers_CreatedById",
                table: "SessionExercises");

            migrationBuilder.DropIndex(
                name: "IX_SessionExercises_CreatedById",
                table: "SessionExercises");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "SessionExercises");

            migrationBuilder.AddColumn<string>(
                name: "AppUserId",
                table: "SessionExercises",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SessionExercises_AppUserId",
                table: "SessionExercises",
                column: "AppUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_SessionExercises_AspNetUsers_AppUserId",
                table: "SessionExercises",
                column: "AppUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
