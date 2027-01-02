using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareNotes.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class LinkCarerToKeycloakUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "KeycloakUserId",
                table: "Carers",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Carers_KeycloakUserId",
                table: "Carers",
                column: "KeycloakUserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Carers_KeycloakUserId",
                table: "Carers");

            migrationBuilder.DropColumn(
                name: "KeycloakUserId",
                table: "Carers");
        }
    }
}
