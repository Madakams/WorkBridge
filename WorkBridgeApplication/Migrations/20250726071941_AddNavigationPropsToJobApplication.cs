using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkBridgeApplication.Migrations
{
    /// <inheritdoc />
    public partial class AddNavigationPropsToJobApplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_UserId",
                table: "JobApplication",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplication_User_UserId",
                table: "JobApplication",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobApplication_User_UserId",
                table: "JobApplication");

            migrationBuilder.DropIndex(
                name: "IX_JobApplication_UserId",
                table: "JobApplication");
        }
    }
}
