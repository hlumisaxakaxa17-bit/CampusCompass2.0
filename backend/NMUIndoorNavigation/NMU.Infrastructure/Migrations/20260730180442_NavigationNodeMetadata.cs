using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NMU.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NavigationNodeMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "NavigationNodes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "NavigationNodes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAccessible",
                table: "NavigationNodes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEmergencyExit",
                table: "NavigationNodes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<double>(
                name: "X",
                table: "NavigationNodes",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Y",
                table: "NavigationNodes",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "NavigationNodes");

            migrationBuilder.DropColumn(
                name: "IsAccessible",
                table: "NavigationNodes");

            migrationBuilder.DropColumn(
                name: "IsEmergencyExit",
                table: "NavigationNodes");

            migrationBuilder.DropColumn(
                name: "X",
                table: "NavigationNodes");

            migrationBuilder.DropColumn(
                name: "Y",
                table: "NavigationNodes");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "NavigationNodes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }
    }
}
