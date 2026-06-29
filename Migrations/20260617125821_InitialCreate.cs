using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LogAI.Migrations
{
    
    public partial class InitialCreate : Migration
    {
        
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Fiyatlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CikisSehri = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    VarisSehri = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    YukTipi = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    MinMiktar = table.Column<decimal>(type: "numeric", nullable: false),
                    MaxMiktar = table.Column<decimal>(type: "numeric", nullable: false),
                    Tutar = table.Column<decimal>(type: "numeric", nullable: false),
                    ParaBirimi = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fiyatlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AdSoyad = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Telefon = table.Column<string>(type: "text", nullable: false),
                    Sifre = table.Column<string>(type: "text", nullable: false),
                    EmailOnayliMi = table.Column<bool>(type: "boolean", nullable: false),
                    DogrulamaKodu = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SohbetMesajlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TeklifTalepId = table.Column<int>(type: "integer", nullable: false),
                    GonderenEmail = table.Column<string>(type: "text", nullable: false),
                    AliciEmail = table.Column<string>(type: "text", nullable: false),
                    Mesaj = table.Column<string>(type: "text", nullable: false),
                    Tarih = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OkunduMu = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SohbetMesajlari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TeklifTalepleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CikisSehri = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    VarisSehri = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    YukTipi = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Miktar = table.Column<decimal>(type: "numeric", nullable: false),
                    AdSoyad = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Telefon = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    TalepDurumu = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    AdminCevabi = table.Column<string>(type: "text", nullable: true),
                    FirmaEmail = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeklifTalepleri", x => x.Id);
                });
        }

        
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Fiyatlar");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "SohbetMesajlari");

            migrationBuilder.DropTable(
                name: "TeklifTalepleri");
        }
    }
}
