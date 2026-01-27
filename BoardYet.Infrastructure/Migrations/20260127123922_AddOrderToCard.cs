using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardYet.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderToCard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "Cards",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Order",
                table: "Cards");
        }
    }
}
