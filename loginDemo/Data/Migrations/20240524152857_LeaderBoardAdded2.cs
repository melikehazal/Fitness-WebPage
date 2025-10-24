using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace loginDemo.Data.Migrations
{
    /// <inheritdoc />
    public partial class LeaderBoardAdded2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Feedbacks_ChallengeId",
                table: "Feedbacks",
                column: "ChallengeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_Challenges_ChallengeId",
                table: "Feedbacks",
                column: "ChallengeId",
                principalTable: "Challenges",
                principalColumn: "ChallengeId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_Challenges_ChallengeId",
                table: "Feedbacks");

            migrationBuilder.DropIndex(
                name: "IX_Feedbacks_ChallengeId",
                table: "Feedbacks");
        }
    }
}
