using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciDersYonetim.Migrations
{
    /// <inheritdoc />
    public partial class AddPersonalInfoAndAddressFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AcikAdres",
                table: "Ogretmenler",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdresIl",
                table: "Ogretmenler",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdresIlce",
                table: "Ogretmenler",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdresMahalle",
                table: "Ogretmenler",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdresSemt",
                table: "Ogretmenler",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Cinsiyet",
                table: "Ogretmenler",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DogumTarihi",
                table: "Ogretmenler",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DogumYeri",
                table: "Ogretmenler",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KanGrubu",
                table: "Ogretmenler",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MedeniDurum",
                table: "Ogretmenler",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MezunUniversite",
                table: "Ogretmenler",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostaKodu",
                table: "Ogretmenler",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TcKimlikNo",
                table: "Ogretmenler",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Unvan",
                table: "Ogretmenler",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcikAdres",
                table: "Ogrenciler",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdresIl",
                table: "Ogrenciler",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdresIlce",
                table: "Ogrenciler",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdresMahalle",
                table: "Ogrenciler",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdresSemt",
                table: "Ogrenciler",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Cinsiyet",
                table: "Ogrenciler",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DogumTarihi",
                table: "Ogrenciler",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DogumYeri",
                table: "Ogrenciler",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KanGrubu",
                table: "Ogrenciler",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MedeniDurum",
                table: "Ogrenciler",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostaKodu",
                table: "Ogrenciler",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TcKimlikNo",
                table: "Ogrenciler",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcikAdres",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "AdresIl",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "AdresIlce",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "AdresMahalle",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "AdresSemt",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "Cinsiyet",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "DogumTarihi",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "DogumYeri",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "KanGrubu",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "MedeniDurum",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "MezunUniversite",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "PostaKodu",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "TcKimlikNo",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "Unvan",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "AcikAdres",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "AdresIl",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "AdresIlce",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "AdresMahalle",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "AdresSemt",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "Cinsiyet",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "DogumTarihi",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "DogumYeri",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "KanGrubu",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "MedeniDurum",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "PostaKodu",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "TcKimlikNo",
                table: "Ogrenciler");
        }
    }
}
