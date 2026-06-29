using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogAI.Migrations
{
    /// <inheritdoc />
    public partial class AddFirmaVeMusteriSilme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "FirmaSildiMi",
                table: "TeklifTalepleri",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MusteriMesajSildiMi",
                table: "TeklifTalepleri",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirmaSildiMi",
                table: "TeklifTalepleri");

            migrationBuilder.DropColumn(
                name: "MusteriMesajSildiMi",
                table: "TeklifTalepleri");
        }
    }
}
