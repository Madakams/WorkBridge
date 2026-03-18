using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkBridgeApplication.Migrations
{
    /// <inheritdoc />
    public partial class ForceInsertJobs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Job",
                columns: new[] { "Id", "Title", "Description", "Location", "Deadline", "PostedAt", "Role", "YearsOfExperience" },
                values: new object[,]
                {
            { 1, "Software Developer", "Develop and maintain C#/.NET applications.", "Hyderabad", new DateTime(2025, 8, 31), new DateTime(2025, 7, 25, 10, 0, 0), "Developer", 2 },
            { 2, "System Analyst", "Analyze and design IT systems for business needs.", "Bangalore", new DateTime(2025, 9, 15), new DateTime(2025, 7, 25, 10, 0, 0), "Analyst", 3 }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(table: "Job", keyColumn: "Id", keyValue: 1);
            migrationBuilder.DeleteData(table: "Job", keyColumn: "Id", keyValue: 2);
        }

    }
}
