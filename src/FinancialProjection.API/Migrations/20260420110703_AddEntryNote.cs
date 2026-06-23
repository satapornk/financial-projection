using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinancialProjection.API.Migrations
{
    /// <inheritdoc />
    public partial class AddEntryNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "MonthlyEntries",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Note",
                table: "MonthlyEntries");
        }
    }
}
