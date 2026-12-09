using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Libra.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAccessTokenJtiToRefreshSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccessTokenJti",
                table: "RefreshSessions",
                type: "varchar(64)",
                unicode: false,
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshSessions_AccessTokenJti",
                table: "RefreshSessions",
                column: "AccessTokenJti",
                unique: true,
                filter: "[AccessTokenJti] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RefreshSessions_AccessTokenJti",
                table: "RefreshSessions");

            migrationBuilder.DropColumn(
                name: "AccessTokenJti",
                table: "RefreshSessions");
        }
    }
}
