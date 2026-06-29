using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogAI.Migrations
{
    /// <inheritdoc />
    public partial class AddDetailedCargoFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AgirlikBirimi",
                table: "TeklifTalepleri",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GonderiTuru",
                table: "TeklifTalepleri",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Hacim",
                table: "TeklifTalepleri",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UrunTuru",
                table: "TeklifTalepleri",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgirlikBirimi",
                table: "TeklifTalepleri");

            migrationBuilder.DropColumn(
                name: "GonderiTuru",
                table: "TeklifTalepleri");

            migrationBuilder.DropColumn(
                name: "Hacim",
                table: "TeklifTalepleri");

            migrationBuilder.DropColumn(
                name: "UrunTuru",
                table: "TeklifTalepleri");
        }
    }
}
