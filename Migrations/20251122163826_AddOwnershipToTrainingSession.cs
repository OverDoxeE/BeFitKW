using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeFit.Migrations
{
    /// <inheritdoc />
    public partial class AddOwnershipToTrainingSession : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessionExercises_AspNetUsers_CreatedById",
                table: "SessionExercises");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_AspNetUsers_CreatedById",
                table: "TrainingSessions");

            migrationBuilder.DropIndex(
                name: "IX_SessionExercises_CreatedById",
                table: "SessionExercises");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "SessionExercises");

            migrationBuilder.RenameColumn(
                name: "CreatedById",
                table: "TrainingSessions",
                newName: "AppUserId");

            migrationBuilder.RenameIndex(
                name: "IX_TrainingSessions_CreatedById",
                table: "TrainingSessions",
                newName: "IX_TrainingSessions_AppUserId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_AspNetUsers_AppUserId",
                table: "TrainingSessions",
                column: "AppUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessionExercises_AspNetUsers_AppUserId",
                table: "SessionExercises");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_AspNetUsers_AppUserId",
                table: "TrainingSessions");

            migrationBuilder.DropIndex(
                name: "IX_SessionExercises_AppUserId",
                table: "SessionExercises");

            migrationBuilder.DropColumn(
                name: "AppUserId",
                table: "SessionExercises");

            migrationBuilder.RenameColumn(
                name: "AppUserId",
                table: "TrainingSessions",
                newName: "CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_TrainingSessions_AppUserId",
                table: "TrainingSessions",
                newName: "IX_TrainingSessions_CreatedById");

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

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_AspNetUsers_CreatedById",
                table: "TrainingSessions",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
