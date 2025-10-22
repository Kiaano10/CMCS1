using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMCS1.Migrations
{
    /// <inheritdoc />
    public partial class AddNotesToMonthlyClaim : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "MonthlyClaims",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Notes",
                table: "MonthlyClaims");
        }
    }
}
