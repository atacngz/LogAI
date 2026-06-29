using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogAI.Migrations
{
    /// <inheritdoc />
    public partial class AddManagerAndAdminPerformances : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Miktar",
                table: "TeklifTalepleri",
                type: "numeric",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<string>(
                name: "AgirlikBirimi",
                table: "TeklifTalepleri",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<string>(
                name: "IslemeAlanAdminAdSoyad",
                table: "TeklifTalepleri",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IslemeAlanAdminId",
                table: "TeklifTalepleri",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SonuclayanAdminAdSoyad",
                table: "TeklifTalepleri",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SonuclayanAdminId",
                table: "TeklifTalepleri",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Rol",
                table: "Kullanicilar",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IslemeAlanAdminAdSoyad",
                table: "TeklifTalepleri");

            migrationBuilder.DropColumn(
                name: "IslemeAlanAdminId",
                table: "TeklifTalepleri");

            migrationBuilder.DropColumn(
                name: "SonuclayanAdminAdSoyad",
                table: "TeklifTalepleri");

            migrationBuilder.DropColumn(
                name: "SonuclayanAdminId",
                table: "TeklifTalepleri");

            migrationBuilder.DropColumn(
                name: "Rol",
                table: "Kullanicilar");

            migrationBuilder.AlterColumn<decimal>(
                name: "Miktar",
                table: "TeklifTalepleri",
                type: "numeric",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AgirlikBirimi",
                table: "TeklifTalepleri",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);
        }
    }
}
