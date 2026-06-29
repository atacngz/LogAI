using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogAI.Migrations
{
    /// <inheritdoc />
    public partial class AddSistemFiyati : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "OlusturulmaTarihi",
                table: "TeklifTalepleri",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<decimal>(
                name: "SistemFiyati",
                table: "TeklifTalepleri",
                type: "numeric",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Tarih",
                table: "SohbetMesajlari",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SistemFiyati",
                table: "TeklifTalepleri");

            migrationBuilder.AlterColumn<DateTime>(
                name: "OlusturulmaTarihi",
                table: "TeklifTalepleri",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Tarih",
                table: "SohbetMesajlari",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");
        }
    }
}
