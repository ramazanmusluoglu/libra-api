using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Libra.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class BorrowBookPenaltyColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PenaltyPaidAmount",
                table: "BorrowBooks",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PenaltyPaidDate",
                table: "BorrowBooks",
                type: "datetimeoffset",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PenaltyPaidAmount",
                table: "BorrowBooks");

            migrationBuilder.DropColumn(
                name: "PenaltyPaidDate",
                table: "BorrowBooks");
        }
    }
}
