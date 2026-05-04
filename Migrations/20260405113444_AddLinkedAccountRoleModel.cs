using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciDersYonetim.Migrations
{
    /// <inheritdoc />
    public partial class AddLinkedAccountRoleModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AktifMi",
                table: "Kullanicilar",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "BagliOgrenciId",
                table: "Kullanicilar",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BagliOgretmenId",
                table: "Kullanicilar",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_BagliOgrenciId",
                table: "Kullanicilar",
                column: "BagliOgrenciId",
                unique: true,
                filter: "[BagliOgrenciId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_BagliOgretmenId",
                table: "Kullanicilar",
                column: "BagliOgretmenId",
                unique: true,
                filter: "[BagliOgretmenId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Kullanicilar_Ogrenciler_BagliOgrenciId",
                table: "Kullanicilar",
                column: "BagliOgrenciId",
                principalTable: "Ogrenciler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Kullanicilar_Ogretmenler_BagliOgretmenId",
                table: "Kullanicilar",
                column: "BagliOgretmenId",
                principalTable: "Ogretmenler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Kullanicilar_Ogrenciler_BagliOgrenciId",
                table: "Kullanicilar");

            migrationBuilder.DropForeignKey(
                name: "FK_Kullanicilar_Ogretmenler_BagliOgretmenId",
                table: "Kullanicilar");

            migrationBuilder.DropIndex(
                name: "IX_Kullanicilar_BagliOgrenciId",
                table: "Kullanicilar");

            migrationBuilder.DropIndex(
                name: "IX_Kullanicilar_BagliOgretmenId",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "AktifMi",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "BagliOgrenciId",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "BagliOgretmenId",
                table: "Kullanicilar");
        }
    }
}
