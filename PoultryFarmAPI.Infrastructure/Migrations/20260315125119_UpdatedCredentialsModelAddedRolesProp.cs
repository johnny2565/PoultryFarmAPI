using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PoultryFarmAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedCredentialsModelAddedRolesProp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Credentials",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Role",
                table: "Credentials");
        }
    }
}
