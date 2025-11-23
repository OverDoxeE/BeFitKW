using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeFit.Migrations
{
    /// <inheritdoc />
    public partial class AddCreatedByToTrainingSession : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_AspNetUsers_AppUserId",
                table: "TrainingSessions");

            migrationBuilder.RenameColumn(
                name: "AppUserId",
                table: "TrainingSessions",
                newName: "CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_TrainingSessions_AppUserId",
                table: "TrainingSessions",
                newName: "IX_TrainingSessions_CreatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_AspNetUsers_CreatedById",
                table: "TrainingSessions",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_AspNetUsers_CreatedById",
                table: "TrainingSessions");

            migrationBuilder.RenameColumn(
                name: "CreatedById",
                table: "TrainingSessions",
                newName: "AppUserId");

            migrationBuilder.RenameIndex(
                name: "IX_TrainingSessions_CreatedById",
                table: "TrainingSessions",
                newName: "IX_TrainingSessions_AppUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_AspNetUsers_AppUserId",
                table: "TrainingSessions",
                column: "AppUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
