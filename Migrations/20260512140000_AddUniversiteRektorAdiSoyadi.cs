using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciDersYonetim.Migrations;

[Migration("20260512140000_AddUniversiteRektorAdiSoyadi")]
public partial class AddUniversiteRektorAdiSoyadi : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF COL_LENGTH(N'Universiteler', N'RektorAdiSoyadi') IS NULL
                ALTER TABLE [Universiteler]
                ADD [RektorAdiSoyadi] nvarchar(150) NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF COL_LENGTH(N'Universiteler', N'RektorAdiSoyadi') IS NOT NULL
                ALTER TABLE [Universiteler] DROP COLUMN [RektorAdiSoyadi];
            """);
    }
}
