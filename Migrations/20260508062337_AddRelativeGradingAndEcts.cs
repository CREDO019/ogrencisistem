using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciDersYonetim.Migrations
{
    /// <inheritdoc />
    public partial class AddRelativeGradingAndEcts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "HamBasariNotu",
                table: "Notlar",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "TNotu",
                table: "Notlar",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ZNotu",
                table: "Notlar",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EctsKredisi",
                table: "Dersler",
                type: "decimal(4,2)",
                nullable: false,
                defaultValue: 5m);

            migrationBuilder.AddColumn<bool>(
                name: "BagilDegerlendirmeAktifMi",
                table: "DersAcilimlari",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<double>(
                name: "FinalAgirlikYuzdesi",
                table: "DersAcilimlari",
                type: "float",
                nullable: false,
                defaultValue: 60.0);

            migrationBuilder.AddColumn<bool>(
                name: "NotlarYayinlandiMi",
                table: "DersAcilimlari",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "NotlarYayinlanmaTarihi",
                table: "DersAcilimlari",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SinifOrtalamasi",
                table: "DersAcilimlari",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "StandartSapma",
                table: "DersAcilimlari",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "VizeAgirlikYuzdesi",
                table: "DersAcilimlari",
                type: "float",
                nullable: false,
                defaultValue: 40.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HamBasariNotu",
                table: "Notlar");

            migrationBuilder.DropColumn(
                name: "TNotu",
                table: "Notlar");

            migrationBuilder.DropColumn(
                name: "ZNotu",
                table: "Notlar");

            migrationBuilder.DropColumn(
                name: "EctsKredisi",
                table: "Dersler");

            migrationBuilder.DropColumn(
                name: "BagilDegerlendirmeAktifMi",
                table: "DersAcilimlari");

            migrationBuilder.DropColumn(
                name: "FinalAgirlikYuzdesi",
                table: "DersAcilimlari");

            migrationBuilder.DropColumn(
                name: "NotlarYayinlandiMi",
                table: "DersAcilimlari");

            migrationBuilder.DropColumn(
                name: "NotlarYayinlanmaTarihi",
                table: "DersAcilimlari");

            migrationBuilder.DropColumn(
                name: "SinifOrtalamasi",
                table: "DersAcilimlari");

            migrationBuilder.DropColumn(
                name: "StandartSapma",
                table: "DersAcilimlari");

            migrationBuilder.DropColumn(
                name: "VizeAgirlikYuzdesi",
                table: "DersAcilimlari");
        }
    }
}
