using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chorganize.Api.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIdToChores : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Chores from before login existed have no owner, so nobody could ever see them again.
            // Their completions are deleted along with them.
            migrationBuilder.Sql("""DELETE FROM "Chores";""");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Chores",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_Chores_UserId",
                table: "Chores",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Chores_UserId",
                table: "Chores");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Chores");
        }
    }
}
