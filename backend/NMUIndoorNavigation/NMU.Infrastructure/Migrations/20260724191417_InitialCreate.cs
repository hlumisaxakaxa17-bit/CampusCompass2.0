using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NMU.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NavigationEdges_NavigationNodes_NavigationNodeId",
                table: "NavigationEdges");

            migrationBuilder.DropForeignKey(
                name: "FK_NavigationEdges_NavigationNodes_NavigationNodeId1",
                table: "NavigationEdges");

            migrationBuilder.DropIndex(
                name: "IX_NavigationEdges_NavigationNodeId",
                table: "NavigationEdges");

            migrationBuilder.DropIndex(
                name: "IX_NavigationEdges_NavigationNodeId1",
                table: "NavigationEdges");

            migrationBuilder.DropColumn(
                name: "NavigationNodeId",
                table: "NavigationEdges");

            migrationBuilder.DropColumn(
                name: "NavigationNodeId1",
                table: "NavigationEdges");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NavigationNodeId",
                table: "NavigationEdges",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NavigationNodeId1",
                table: "NavigationEdges",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NavigationEdges_NavigationNodeId",
                table: "NavigationEdges",
                column: "NavigationNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_NavigationEdges_NavigationNodeId1",
                table: "NavigationEdges",
                column: "NavigationNodeId1");

            migrationBuilder.AddForeignKey(
                name: "FK_NavigationEdges_NavigationNodes_NavigationNodeId",
                table: "NavigationEdges",
                column: "NavigationNodeId",
                principalTable: "NavigationNodes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NavigationEdges_NavigationNodes_NavigationNodeId1",
                table: "NavigationEdges",
                column: "NavigationNodeId1",
                principalTable: "NavigationNodes",
                principalColumn: "Id");
        }
    }
}
