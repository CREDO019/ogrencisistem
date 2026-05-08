using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciDersYonetim.Migrations
{
    /// <inheritdoc />
    public partial class AddUniversityTenantArchitecture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UniversiteId",
                table: "Subeler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UniversiteId",
                table: "Ogretmenler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UniversiteId",
                table: "Ogrenciler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UniversiteId",
                table: "Notlar",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "BirincilAdminMi",
                table: "Kullanicilar",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "UniversiteId",
                table: "Kullanicilar",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UniversiteId",
                table: "HaftalikDersNotlari",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UniversiteId",
                table: "Devamsizliklar",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UniversiteId",
                table: "Dersler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UniversiteId",
                table: "DersAcilimlari",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FakulteId",
                table: "Bolumler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UniversiteId",
                table: "Bolumler",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Universiteler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    KisaAd = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    WebAdresi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    KurumsalEposta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    RektorlukTelefonu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    OgrenciIsleriTelefonu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    AdresIl = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AdresIlce = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PostaKodu = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    AcikAdres = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LogoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    KurulusYili = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Universiteler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Fakulteler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UniversiteId = table.Column<int>(type: "int", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    WebAdresi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AdresIl = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AdresIlce = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AcikAdres = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fakulteler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fakulteler_Universiteler_UniversiteId",
                        column: x => x.UniversiteId,
                        principalTable: "Universiteler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.Sql("""
                INSERT INTO [Universiteler] ([Ad], [KisaAd], [AktifMi], [OlusturmaTarihi])
                SELECT
                    CONCAT(N'Kurum ', [Id], N' - ', [AdSoyad]),
                    CONCAT(N'UNI', [Id]),
                    [AktifMi],
                    [OlusturmaTarihi]
                FROM [Kullanicilar]
                WHERE [Rol] = N'Admin';
                """);

            migrationBuilder.Sql("""
                UPDATE k
                SET
                    k.[UniversiteId] = u.[Id],
                    k.[BirincilAdminMi] = 1
                FROM [Kullanicilar] k
                INNER JOIN [Universiteler] u ON u.[KisaAd] = CONCAT(N'UNI', k.[Id])
                WHERE k.[Rol] = N'Admin';
                """);

            migrationBuilder.Sql("""
                UPDATE b
                SET b.[UniversiteId] = k.[UniversiteId]
                FROM [Bolumler] b
                INNER JOIN [Kullanicilar] k ON k.[Id] = b.[KullaniciId]
                WHERE k.[Rol] = N'Admin';
                """);

            migrationBuilder.Sql("""
                INSERT INTO [Fakulteler] ([UniversiteId], [Ad], [AktifMi])
                SELECT [Id], N'Genel Akademik Birimler', 1
                FROM [Universiteler];
                """);

            migrationBuilder.Sql("""
                UPDATE b
                SET b.[FakulteId] = f.[Id]
                FROM [Bolumler] b
                INNER JOIN [Fakulteler] f
                    ON f.[UniversiteId] = b.[UniversiteId]
                   AND f.[Ad] = N'Genel Akademik Birimler'
                WHERE b.[FakulteId] IS NULL;
                """);

            migrationBuilder.Sql("""
                UPDATE s
                SET s.[UniversiteId] = b.[UniversiteId]
                FROM [Subeler] s
                INNER JOIN [Bolumler] b ON b.[Id] = s.[BolumId];
                """);

            migrationBuilder.Sql("""
                UPDATE d
                SET d.[UniversiteId] = k.[UniversiteId]
                FROM [Dersler] d
                INNER JOIN [Kullanicilar] k ON k.[Id] = d.[KullaniciId]
                WHERE k.[Rol] = N'Admin';
                """);

            migrationBuilder.Sql("""
                UPDATE o
                SET o.[UniversiteId] = s.[UniversiteId]
                FROM [Ogrenciler] o
                LEFT JOIN [Subeler] s ON s.[Id] = o.[SubeId]
                INNER JOIN [Kullanicilar] k ON k.[Id] = o.[KullaniciId]
                WHERE k.[Rol] = N'Admin';
                """);

            migrationBuilder.Sql("""
                UPDATE o
                SET o.[UniversiteId] = b.[UniversiteId]
                FROM [Ogretmenler] o
                LEFT JOIN [Bolumler] b ON b.[Id] = o.[BolumId]
                INNER JOIN [Kullanicilar] k ON k.[Id] = o.[KullaniciId]
                WHERE k.[Rol] = N'Admin';
                """);

            migrationBuilder.Sql("""
                UPDATE d
                SET d.[UniversiteId] = s.[UniversiteId]
                FROM [DersAcilimlari] d
                LEFT JOIN [Subeler] s ON s.[Id] = d.[SubeId]
                INNER JOIN [Kullanicilar] k ON k.[Id] = d.[KullaniciId]
                WHERE k.[Rol] = N'Admin';
                """);

            migrationBuilder.Sql("""
                UPDATE n
                SET n.[UniversiteId] = d.[UniversiteId]
                FROM [Notlar] n
                INNER JOIN [DersAcilimlari] d ON d.[Id] = n.[DersAcilimiId];
                """);

            migrationBuilder.Sql("""
                UPDATE d
                SET d.[UniversiteId] = a.[UniversiteId]
                FROM [Devamsizliklar] d
                INNER JOIN [DersAcilimlari] a ON a.[Id] = d.[DersAcilimiId];
                """);

            migrationBuilder.Sql("""
                UPDATE h
                SET h.[UniversiteId] = d.[UniversiteId]
                FROM [HaftalikDersNotlari] h
                INNER JOIN [DersAcilimlari] d ON d.[Id] = h.[DersAcilimiId];
                """);

            migrationBuilder.Sql("""
                UPDATE ku
                SET ku.[UniversiteId] = ko.[UniversiteId]
                FROM [Kullanicilar] ku
                INNER JOIN [Ogretmenler] o ON o.[Id] = ku.[BagliOgretmenId]
                INNER JOIN [Kullanicilar] ko ON ko.[Id] = o.[KullaniciId]
                WHERE ku.[BagliOgretmenId] IS NOT NULL;
                """);

            migrationBuilder.Sql("""
                UPDATE ku
                SET ku.[UniversiteId] = ko.[UniversiteId]
                FROM [Kullanicilar] ku
                INNER JOIN [Ogrenciler] o ON o.[Id] = ku.[BagliOgrenciId]
                INNER JOIN [Kullanicilar] ko ON ko.[Id] = o.[KullaniciId]
                WHERE ku.[BagliOgrenciId] IS NOT NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Subeler_UniversiteId",
                table: "Subeler",
                column: "UniversiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Ogretmenler_UniversiteId",
                table: "Ogretmenler",
                column: "UniversiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Ogrenciler_UniversiteId",
                table: "Ogrenciler",
                column: "UniversiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Notlar_UniversiteId",
                table: "Notlar",
                column: "UniversiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_UniversiteId_BirincilAdminMi",
                table: "Kullanicilar",
                columns: new[] { "UniversiteId", "BirincilAdminMi" },
                unique: true,
                filter: "[UniversiteId] IS NOT NULL AND [BirincilAdminMi] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_HaftalikDersNotlari_UniversiteId",
                table: "HaftalikDersNotlari",
                column: "UniversiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Devamsizliklar_UniversiteId",
                table: "Devamsizliklar",
                column: "UniversiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Dersler_UniversiteId",
                table: "Dersler",
                column: "UniversiteId");

            migrationBuilder.CreateIndex(
                name: "IX_DersAcilimlari_UniversiteId",
                table: "DersAcilimlari",
                column: "UniversiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Bolumler_FakulteId",
                table: "Bolumler",
                column: "FakulteId");

            migrationBuilder.CreateIndex(
                name: "IX_Bolumler_UniversiteId",
                table: "Bolumler",
                column: "UniversiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Fakulteler_UniversiteId_Ad",
                table: "Fakulteler",
                columns: new[] { "UniversiteId", "Ad" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Universiteler_Ad",
                table: "Universiteler",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Universiteler_KisaAd",
                table: "Universiteler",
                column: "KisaAd",
                unique: true,
                filter: "[KisaAd] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Bolumler_Fakulteler_FakulteId",
                table: "Bolumler",
                column: "FakulteId",
                principalTable: "Fakulteler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bolumler_Universiteler_UniversiteId",
                table: "Bolumler",
                column: "UniversiteId",
                principalTable: "Universiteler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DersAcilimlari_Universiteler_UniversiteId",
                table: "DersAcilimlari",
                column: "UniversiteId",
                principalTable: "Universiteler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Dersler_Universiteler_UniversiteId",
                table: "Dersler",
                column: "UniversiteId",
                principalTable: "Universiteler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Devamsizliklar_Universiteler_UniversiteId",
                table: "Devamsizliklar",
                column: "UniversiteId",
                principalTable: "Universiteler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HaftalikDersNotlari_Universiteler_UniversiteId",
                table: "HaftalikDersNotlari",
                column: "UniversiteId",
                principalTable: "Universiteler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Kullanicilar_Universiteler_UniversiteId",
                table: "Kullanicilar",
                column: "UniversiteId",
                principalTable: "Universiteler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Notlar_Universiteler_UniversiteId",
                table: "Notlar",
                column: "UniversiteId",
                principalTable: "Universiteler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ogrenciler_Universiteler_UniversiteId",
                table: "Ogrenciler",
                column: "UniversiteId",
                principalTable: "Universiteler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ogretmenler_Universiteler_UniversiteId",
                table: "Ogretmenler",
                column: "UniversiteId",
                principalTable: "Universiteler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Subeler_Universiteler_UniversiteId",
                table: "Subeler",
                column: "UniversiteId",
                principalTable: "Universiteler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bolumler_Fakulteler_FakulteId",
                table: "Bolumler");

            migrationBuilder.DropForeignKey(
                name: "FK_Bolumler_Universiteler_UniversiteId",
                table: "Bolumler");

            migrationBuilder.DropForeignKey(
                name: "FK_DersAcilimlari_Universiteler_UniversiteId",
                table: "DersAcilimlari");

            migrationBuilder.DropForeignKey(
                name: "FK_Dersler_Universiteler_UniversiteId",
                table: "Dersler");

            migrationBuilder.DropForeignKey(
                name: "FK_Devamsizliklar_Universiteler_UniversiteId",
                table: "Devamsizliklar");

            migrationBuilder.DropForeignKey(
                name: "FK_HaftalikDersNotlari_Universiteler_UniversiteId",
                table: "HaftalikDersNotlari");

            migrationBuilder.DropForeignKey(
                name: "FK_Kullanicilar_Universiteler_UniversiteId",
                table: "Kullanicilar");

            migrationBuilder.DropForeignKey(
                name: "FK_Notlar_Universiteler_UniversiteId",
                table: "Notlar");

            migrationBuilder.DropForeignKey(
                name: "FK_Ogrenciler_Universiteler_UniversiteId",
                table: "Ogrenciler");

            migrationBuilder.DropForeignKey(
                name: "FK_Ogretmenler_Universiteler_UniversiteId",
                table: "Ogretmenler");

            migrationBuilder.DropForeignKey(
                name: "FK_Subeler_Universiteler_UniversiteId",
                table: "Subeler");

            migrationBuilder.DropTable(
                name: "Fakulteler");

            migrationBuilder.DropTable(
                name: "Universiteler");

            migrationBuilder.DropIndex(
                name: "IX_Subeler_UniversiteId",
                table: "Subeler");

            migrationBuilder.DropIndex(
                name: "IX_Ogretmenler_UniversiteId",
                table: "Ogretmenler");

            migrationBuilder.DropIndex(
                name: "IX_Ogrenciler_UniversiteId",
                table: "Ogrenciler");

            migrationBuilder.DropIndex(
                name: "IX_Notlar_UniversiteId",
                table: "Notlar");

            migrationBuilder.DropIndex(
                name: "IX_Kullanicilar_UniversiteId_BirincilAdminMi",
                table: "Kullanicilar");

            migrationBuilder.DropIndex(
                name: "IX_HaftalikDersNotlari_UniversiteId",
                table: "HaftalikDersNotlari");

            migrationBuilder.DropIndex(
                name: "IX_Devamsizliklar_UniversiteId",
                table: "Devamsizliklar");

            migrationBuilder.DropIndex(
                name: "IX_Dersler_UniversiteId",
                table: "Dersler");

            migrationBuilder.DropIndex(
                name: "IX_DersAcilimlari_UniversiteId",
                table: "DersAcilimlari");

            migrationBuilder.DropIndex(
                name: "IX_Bolumler_FakulteId",
                table: "Bolumler");

            migrationBuilder.DropIndex(
                name: "IX_Bolumler_UniversiteId",
                table: "Bolumler");

            migrationBuilder.DropColumn(
                name: "UniversiteId",
                table: "Subeler");

            migrationBuilder.DropColumn(
                name: "UniversiteId",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "UniversiteId",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "UniversiteId",
                table: "Notlar");

            migrationBuilder.DropColumn(
                name: "BirincilAdminMi",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "UniversiteId",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "UniversiteId",
                table: "HaftalikDersNotlari");

            migrationBuilder.DropColumn(
                name: "UniversiteId",
                table: "Devamsizliklar");

            migrationBuilder.DropColumn(
                name: "UniversiteId",
                table: "Dersler");

            migrationBuilder.DropColumn(
                name: "UniversiteId",
                table: "DersAcilimlari");

            migrationBuilder.DropColumn(
                name: "FakulteId",
                table: "Bolumler");

            migrationBuilder.DropColumn(
                name: "UniversiteId",
                table: "Bolumler");
        }
    }
}
