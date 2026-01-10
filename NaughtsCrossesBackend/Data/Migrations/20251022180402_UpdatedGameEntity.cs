using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NaughtsCrossesBackend.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedGameEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "winner",
                table: "Games",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "winner",
                table: "Games");
        }
    }
}
