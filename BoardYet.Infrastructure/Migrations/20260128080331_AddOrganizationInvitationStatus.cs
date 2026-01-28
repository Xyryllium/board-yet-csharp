using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardYet.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOrganizationInvitationStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "OrganizationInvitations",
                type: "text",
                nullable: false,
                defaultValue: "Pending");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "OrganizationInvitations");
        }
    }
}
