using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KAFEREZERVASYON.Migrations
{
    /// <inheritdoc />
    public partial class mg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminGirisYaps",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    adminloginkullaniciadi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    adminloginsifre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminGirisYaps", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "AdminKayitOls",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    adminkayitkullaniciadi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    adminkayitemail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    adminkayitsifre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminKayitOls", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "AdminSifremiUnuttums",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    adminemail = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminSifremiUnuttums", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "AdminYeniSifres",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    adminyenisifre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    adminyenisifretekrar = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminYeniSifres", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "İletisims",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    iletisimad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    iletisimsoyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    iletisimemail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    iletisimkonu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    iletisimmesaj = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_İletisims", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Rezervasyons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MusteriAd = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MusteriSoyad = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MusteriEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MusteriTelefon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RezervasyonTuru = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EkTalep = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    kisiSayisi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Saat = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervasyons", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminGirisYaps");

            migrationBuilder.DropTable(
                name: "AdminKayitOls");

            migrationBuilder.DropTable(
                name: "AdminSifremiUnuttums");

            migrationBuilder.DropTable(
                name: "AdminYeniSifres");

            migrationBuilder.DropTable(
                name: "İletisims");

            migrationBuilder.DropTable(
                name: "Rezervasyons");
        }
    }
}
