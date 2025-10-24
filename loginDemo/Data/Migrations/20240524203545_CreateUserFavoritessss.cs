using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace loginDemo.Data.Migrations
{
    /// <inheritdoc />
    public partial class CreateUserFavoritessss : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Score",
                table: "Participations",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Score",
                table: "Participations");
        }
    }
}
