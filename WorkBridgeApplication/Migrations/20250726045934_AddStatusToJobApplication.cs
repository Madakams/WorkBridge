using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkBridgeApplication.Migrations
{
    /// <inheritdoc />
    public partial class AddStatusToJobApplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ✅ Remove these lines that were dropping non-existent foreign keys
            // migrationBuilder.DropForeignKey(
            //     name: "FK_JobApplication_User_UserId",
            //     table: "JobApplication");

            // migrationBuilder.DropIndex(
            //     name: "IX_JobApplication_UserId",
            //     table: "JobApplication");

            // ✅ Only add the Status column
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "JobApplication",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "In Progress");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // ✅ Just remove the column when rolling back
            migrationBuilder.DropColumn(
                name: "Status",
                table: "JobApplication");
        }
    }
}
