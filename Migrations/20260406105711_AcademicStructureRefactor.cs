using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciDersYonetim.Migrations
{
    /// <inheritdoc />
    public partial class AcademicStructureRefactor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Devamsizliklar_Dersler_DersId",
                table: "Devamsizliklar");

            migrationBuilder.DropForeignKey(
                name: "FK_Notlar_Dersler_DersId",
                table: "Notlar");

            migrationBuilder.DropForeignKey(
                name: "FK_OgrenciDersler_Dersler_DersId",
                table: "OgrenciDersler");

            migrationBuilder.RenameColumn(
                name: "DersId",
                table: "OgrenciDersler",
                newName: "DersAcilimiId");

            migrationBuilder.RenameIndex(
                name: "IX_OgrenciDersler_DersId",
                table: "OgrenciDersler",
                newName: "IX_OgrenciDersler_DersAcilimiId");

            migrationBuilder.RenameColumn(
                name: "DersId",
                table: "Notlar",
                newName: "DersAcilimiId");

            migrationBuilder.RenameIndex(
                name: "IX_Notlar_KullaniciId_OgrenciId_DersId",
                table: "Notlar",
                newName: "IX_Notlar_KullaniciId_OgrenciId_DersAcilimiId");

            migrationBuilder.RenameIndex(
                name: "IX_Notlar_DersId",
                table: "Notlar",
                newName: "IX_Notlar_DersAcilimiId");

            migrationBuilder.RenameColumn(
                name: "DersId",
                table: "Devamsizliklar",
                newName: "DersAcilimiId");

            migrationBuilder.RenameIndex(
                name: "IX_Devamsizliklar_KullaniciId_OgrenciId_DersId_Tarih",
                table: "Devamsizliklar",
                newName: "IX_Devamsizliklar_KullaniciId_OgrenciId_DersAcilimiId_Tarih");

            migrationBuilder.RenameIndex(
                name: "IX_Devamsizliklar_DersId",
                table: "Devamsizliklar",
                newName: "IX_Devamsizliklar_DersAcilimiId");

            migrationBuilder.AddColumn<int>(
                name: "BolumId",
                table: "Ogretmenler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SubeId",
                table: "Ogrenciler",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Bolumler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bolumler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bolumler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Subeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    BolumId = table.Column<int>(type: "int", nullable: false),
                    SinifSeviyesi = table.Column<int>(type: "int", nullable: false),
                    SubeKodu = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subeler_Bolumler_BolumId",
                        column: x => x.BolumId,
                        principalTable: "Bolumler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subeler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DersAcilimlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    OgretmenId = table.Column<int>(type: "int", nullable: true),
                    SubeId = table.Column<int>(type: "int", nullable: true),
                    AkademikYil = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Donem = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DersAcilimlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DersAcilimlari_Dersler_DersId",
                        column: x => x.DersId,
                        principalTable: "Dersler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DersAcilimlari_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DersAcilimlari_Ogretmenler_OgretmenId",
                        column: x => x.OgretmenId,
                        principalTable: "Ogretmenler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DersAcilimlari_Subeler_SubeId",
                        column: x => x.SubeId,
                        principalTable: "Subeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ogretmenler_BolumId",
                table: "Ogretmenler",
                column: "BolumId");

            migrationBuilder.CreateIndex(
                name: "IX_Ogrenciler_SubeId",
                table: "Ogrenciler",
                column: "SubeId");

            migrationBuilder.CreateIndex(
                name: "IX_Bolumler_KullaniciId_Ad",
                table: "Bolumler",
                columns: new[] { "KullaniciId", "Ad" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DersAcilimlari_DersId",
                table: "DersAcilimlari",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_DersAcilimlari_KullaniciId_DersId_SubeId_AkademikYil_Donem",
                table: "DersAcilimlari",
                columns: new[] { "KullaniciId", "DersId", "SubeId", "AkademikYil", "Donem" },
                unique: true,
                filter: "[SubeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DersAcilimlari_OgretmenId",
                table: "DersAcilimlari",
                column: "OgretmenId");

            migrationBuilder.CreateIndex(
                name: "IX_DersAcilimlari_SubeId",
                table: "DersAcilimlari",
                column: "SubeId");

            migrationBuilder.CreateIndex(
                name: "IX_Subeler_BolumId",
                table: "Subeler",
                column: "BolumId");

            migrationBuilder.CreateIndex(
                name: "IX_Subeler_KullaniciId_BolumId_SinifSeviyesi_SubeKodu",
                table: "Subeler",
                columns: new[] { "KullaniciId", "BolumId", "SinifSeviyesi", "SubeKodu" },
                unique: true);

            migrationBuilder.Sql("""
                INSERT INTO Bolumler (Ad, KullaniciId, AktifMi)
                SELECT DISTINCT LTRIM(RTRIM(Bolum)), KullaniciId, 1
                FROM Ogrenciler
                WHERE Bolum IS NOT NULL
                  AND LTRIM(RTRIM(Bolum)) <> ''
                  AND NOT EXISTS (
                      SELECT 1
                      FROM Bolumler b
                      WHERE b.KullaniciId = Ogrenciler.KullaniciId
                        AND b.Ad = LTRIM(RTRIM(Ogrenciler.Bolum))
                  );
                """);

            migrationBuilder.Sql("""
                INSERT INTO Subeler (KullaniciId, BolumId, SinifSeviyesi, SubeKodu, AktifMi)
                SELECT DISTINCT
                    o.KullaniciId,
                    b.Id,
                    CASE WHEN o.Sinif < 1 THEN 1 ELSE o.Sinif END,
                    N'A',
                    1
                FROM Ogrenciler o
                INNER JOIN Bolumler b
                    ON b.KullaniciId = o.KullaniciId
                   AND b.Ad = LTRIM(RTRIM(o.Bolum))
                WHERE o.Bolum IS NOT NULL
                  AND LTRIM(RTRIM(o.Bolum)) <> ''
                  AND NOT EXISTS (
                      SELECT 1
                      FROM Subeler s
                      WHERE s.KullaniciId = o.KullaniciId
                        AND s.BolumId = b.Id
                        AND s.SinifSeviyesi = CASE WHEN o.Sinif < 1 THEN 1 ELSE o.Sinif END
                        AND s.SubeKodu = N'A'
                  );
                """);

            migrationBuilder.Sql("""
                UPDATE o
                SET o.SubeId = s.Id
                FROM Ogrenciler o
                INNER JOIN Bolumler b
                    ON b.KullaniciId = o.KullaniciId
                   AND b.Ad = LTRIM(RTRIM(o.Bolum))
                INNER JOIN Subeler s
                    ON s.KullaniciId = o.KullaniciId
                   AND s.BolumId = b.Id
                   AND s.SinifSeviyesi = CASE WHEN o.Sinif < 1 THEN 1 ELSE o.Sinif END
                   AND s.SubeKodu = N'A'
                WHERE o.SubeId IS NULL
                  AND o.Bolum IS NOT NULL
                  AND LTRIM(RTRIM(o.Bolum)) <> '';
                """);

            migrationBuilder.Sql("""
                SET IDENTITY_INSERT DersAcilimlari ON;

                WITH TekOgretmen AS
                (
                    SELECT DersId, MIN(OgretmenId) AS OgretmenId
                    FROM OgretmenDersler
                    GROUP BY DersId
                    HAVING COUNT(*) = 1
                )
                INSERT INTO DersAcilimlari (Id, KullaniciId, DersId, OgretmenId, SubeId, AkademikYil, Donem, AktifMi)
                SELECT
                    d.Id,
                    d.KullaniciId,
                    d.Id,
                    t.OgretmenId,
                    NULL,
                    CAST(YEAR(GETDATE()) AS nvarchar(4)) + N'-' + CAST(YEAR(GETDATE()) + 1 AS nvarchar(4)),
                    N'Guz',
                    1
                FROM Dersler d
                LEFT JOIN TekOgretmen t ON t.DersId = d.Id
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM DersAcilimlari da
                    WHERE da.Id = d.Id
                );

                SET IDENTITY_INSERT DersAcilimlari OFF;
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_Devamsizliklar_DersAcilimlari_DersAcilimiId",
                table: "Devamsizliklar",
                column: "DersAcilimiId",
                principalTable: "DersAcilimlari",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Notlar_DersAcilimlari_DersAcilimiId",
                table: "Notlar",
                column: "DersAcilimiId",
                principalTable: "DersAcilimlari",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OgrenciDersler_DersAcilimlari_DersAcilimiId",
                table: "OgrenciDersler",
                column: "DersAcilimiId",
                principalTable: "DersAcilimlari",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ogrenciler_Subeler_SubeId",
                table: "Ogrenciler",
                column: "SubeId",
                principalTable: "Subeler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ogretmenler_Bolumler_BolumId",
                table: "Ogretmenler",
                column: "BolumId",
                principalTable: "Bolumler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Devamsizliklar_DersAcilimlari_DersAcilimiId",
                table: "Devamsizliklar");

            migrationBuilder.DropForeignKey(
                name: "FK_Notlar_DersAcilimlari_DersAcilimiId",
                table: "Notlar");

            migrationBuilder.DropForeignKey(
                name: "FK_OgrenciDersler_DersAcilimlari_DersAcilimiId",
                table: "OgrenciDersler");

            migrationBuilder.DropForeignKey(
                name: "FK_Ogrenciler_Subeler_SubeId",
                table: "Ogrenciler");

            migrationBuilder.DropForeignKey(
                name: "FK_Ogretmenler_Bolumler_BolumId",
                table: "Ogretmenler");

            migrationBuilder.DropTable(
                name: "DersAcilimlari");

            migrationBuilder.DropTable(
                name: "Subeler");

            migrationBuilder.DropTable(
                name: "Bolumler");

            migrationBuilder.DropIndex(
                name: "IX_Ogretmenler_BolumId",
                table: "Ogretmenler");

            migrationBuilder.DropIndex(
                name: "IX_Ogrenciler_SubeId",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "BolumId",
                table: "Ogretmenler");

            migrationBuilder.DropColumn(
                name: "SubeId",
                table: "Ogrenciler");

            migrationBuilder.RenameColumn(
                name: "DersAcilimiId",
                table: "OgrenciDersler",
                newName: "DersId");

            migrationBuilder.RenameIndex(
                name: "IX_OgrenciDersler_DersAcilimiId",
                table: "OgrenciDersler",
                newName: "IX_OgrenciDersler_DersId");

            migrationBuilder.RenameColumn(
                name: "DersAcilimiId",
                table: "Notlar",
                newName: "DersId");

            migrationBuilder.RenameIndex(
                name: "IX_Notlar_KullaniciId_OgrenciId_DersAcilimiId",
                table: "Notlar",
                newName: "IX_Notlar_KullaniciId_OgrenciId_DersId");

            migrationBuilder.RenameIndex(
                name: "IX_Notlar_DersAcilimiId",
                table: "Notlar",
                newName: "IX_Notlar_DersId");

            migrationBuilder.RenameColumn(
                name: "DersAcilimiId",
                table: "Devamsizliklar",
                newName: "DersId");

            migrationBuilder.RenameIndex(
                name: "IX_Devamsizliklar_KullaniciId_OgrenciId_DersAcilimiId_Tarih",
                table: "Devamsizliklar",
                newName: "IX_Devamsizliklar_KullaniciId_OgrenciId_DersId_Tarih");

            migrationBuilder.RenameIndex(
                name: "IX_Devamsizliklar_DersAcilimiId",
                table: "Devamsizliklar",
                newName: "IX_Devamsizliklar_DersId");

            migrationBuilder.AddForeignKey(
                name: "FK_Devamsizliklar_Dersler_DersId",
                table: "Devamsizliklar",
                column: "DersId",
                principalTable: "Dersler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Notlar_Dersler_DersId",
                table: "Notlar",
                column: "DersId",
                principalTable: "Dersler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OgrenciDersler_Dersler_DersId",
                table: "OgrenciDersler",
                column: "DersId",
                principalTable: "Dersler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
