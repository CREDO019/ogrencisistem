using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciDersYonetim.Migrations
{
    /// <inheritdoc />
    public partial class AddHaftalikDersNotuModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HaftalikDersNotlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    DersAcilimiId = table.Column<int>(type: "int", nullable: false),
                    HaftaNo = table.Column<int>(type: "int", nullable: false),
                    Konu = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DosyaAdi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DosyaYolu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HaftalikDersNotlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HaftalikDersNotlari_DersAcilimlari_DersAcilimiId",
                        column: x => x.DersAcilimiId,
                        principalTable: "DersAcilimlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HaftalikDersNotlari_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HaftalikDersNotlari_DersAcilimiId",
                table: "HaftalikDersNotlari",
                column: "DersAcilimiId");

            migrationBuilder.CreateIndex(
                name: "IX_HaftalikDersNotlari_KullaniciId_DersAcilimiId_HaftaNo",
                table: "HaftalikDersNotlari",
                columns: new[] { "KullaniciId", "DersAcilimiId", "HaftaNo" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HaftalikDersNotlari");
        }
    }
}
