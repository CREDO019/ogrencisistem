using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Models.Entities;

namespace OgrenciDersYonetim.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Universite> Universiteler => Set<Universite>();
    public DbSet<Fakulte> Fakulteler => Set<Fakulte>();
    public DbSet<Bolum> Bolumler => Set<Bolum>();
    public DbSet<Sube> Subeler => Set<Sube>();
    public DbSet<Ogrenci> Ogrenciler => Set<Ogrenci>();
    public DbSet<Ders> Dersler => Set<Ders>();
    public DbSet<DersAcilimi> DersAcilimlari => Set<DersAcilimi>();
    public DbSet<OgrenciDers> OgrenciDersler => Set<OgrenciDers>();
    public DbSet<Ogretmen> Ogretmenler => Set<Ogretmen>();
    public DbSet<OgretmenDers> OgretmenDersler => Set<OgretmenDers>();
    public DbSet<Not> Notlar => Set<Not>();
    public DbSet<Devamsizlik> Devamsizliklar => Set<Devamsizlik>();
    public DbSet<HaftalikDersNotu> HaftalikDersNotlari => Set<HaftalikDersNotu>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<RefreshToken> RefreshTokenlar => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Kullanici>()
            .Property(x => x.Rol)
            .HasDefaultValue(Helpers.UserRoles.Admin);

        modelBuilder.Entity<Kullanici>()
            .Property(x => x.AktifMi)
            .HasDefaultValue(true);

        modelBuilder.Entity<Kullanici>()
            .Property(x => x.BirincilAdminMi)
            .HasDefaultValue(false);

        modelBuilder.Entity<Kullanici>()
            .HasIndex(x => new { x.UniversiteId, x.BirincilAdminMi })
            .IsUnique()
            .HasFilter("[UniversiteId] IS NOT NULL AND [BirincilAdminMi] = 1");

        modelBuilder.Entity<Ders>()
            .Property(x => x.EctsKredisi)
            .HasColumnType("decimal(4,2)")
            .HasDefaultValue(5m);

        modelBuilder.Entity<Kullanici>()
            .HasIndex(x => x.BagliOgretmenId)
            .IsUnique()
            .HasFilter("[BagliOgretmenId] IS NOT NULL");

        modelBuilder.Entity<Kullanici>()
            .HasIndex(x => x.BagliOgrenciId)
            .IsUnique()
            .HasFilter("[BagliOgrenciId] IS NOT NULL");

        modelBuilder.Entity<Kullanici>()
            .HasOne(x => x.BagliOgretmen)
            .WithOne()
            .HasForeignKey<Kullanici>(x => x.BagliOgretmenId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Kullanici>()
            .HasOne(x => x.BagliOgrenci)
            .WithOne()
            .HasForeignKey<Kullanici>(x => x.BagliOgrenciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Kullanici>()
            .HasOne(x => x.Universite)
            .WithMany(x => x.Kullanicilar)
            .HasForeignKey(x => x.UniversiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Fakulte>()
            .HasOne(x => x.Universite)
            .WithMany(x => x.Fakulteler)
            .HasForeignKey(x => x.UniversiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Bolum>()
            .HasOne(x => x.Kullanici)
            .WithMany(x => x.Bolumler)
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Bolum>()
            .HasOne(x => x.Universite)
            .WithMany(x => x.Bolumler)
            .HasForeignKey(x => x.UniversiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Bolum>()
            .HasOne(x => x.Fakulte)
            .WithMany(x => x.Bolumler)
            .HasForeignKey(x => x.FakulteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sube>()
            .HasOne(x => x.Kullanici)
            .WithMany(x => x.Subeler)
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sube>()
            .HasOne(x => x.Universite)
            .WithMany(x => x.Subeler)
            .HasForeignKey(x => x.UniversiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sube>()
            .HasOne(x => x.Bolum)
            .WithMany(x => x.Subeler)
            .HasForeignKey(x => x.BolumId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ogrenci>()
            .HasOne(x => x.Kullanici)
            .WithMany(x => x.Ogrenciler)
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ogrenci>()
            .HasOne(x => x.Universite)
            .WithMany(x => x.Ogrenciler)
            .HasForeignKey(x => x.UniversiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ogrenci>()
            .HasOne(x => x.Sube)
            .WithMany(x => x.Ogrenciler)
            .HasForeignKey(x => x.SubeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ders>()
            .HasOne(x => x.Kullanici)
            .WithMany(x => x.Dersler)
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ders>()
            .HasOne(x => x.Universite)
            .WithMany(x => x.Dersler)
            .HasForeignKey(x => x.UniversiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DersAcilimi>()
            .HasOne(x => x.Kullanici)
            .WithMany(x => x.DersAcilimlari)
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DersAcilimi>()
            .HasOne(x => x.Universite)
            .WithMany(x => x.DersAcilimlari)
            .HasForeignKey(x => x.UniversiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DersAcilimi>()
            .HasOne(x => x.Ders)
            .WithMany(x => x.DersAcilimlari)
            .HasForeignKey(x => x.DersId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DersAcilimi>()
            .HasOne(x => x.Ogretmen)
            .WithMany(x => x.DersAcilimlari)
            .HasForeignKey(x => x.OgretmenId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DersAcilimi>()
            .HasOne(x => x.Sube)
            .WithMany(x => x.DersAcilimlari)
            .HasForeignKey(x => x.SubeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DersAcilimi>()
            .Property(x => x.VizeAgirlikYuzdesi)
            .HasDefaultValue(40d);

        modelBuilder.Entity<DersAcilimi>()
            .Property(x => x.FinalAgirlikYuzdesi)
            .HasDefaultValue(60d);

        modelBuilder.Entity<DersAcilimi>()
            .Property(x => x.BagilDegerlendirmeAktifMi)
            .HasDefaultValue(true);

        modelBuilder.Entity<OgrenciDers>()
            .HasKey(x => new { x.OgrenciId, x.DersAcilimiId });

        modelBuilder.Entity<OgrenciDers>()
            .HasOne(x => x.Ogrenci)
            .WithMany(x => x.OgrenciDersler)
            .HasForeignKey(x => x.OgrenciId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OgrenciDers>()
            .HasOne(x => x.DersAcilimi)
            .WithMany(x => x.OgrenciDersler)
            .HasForeignKey(x => x.DersAcilimiId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OgretmenDers>()
            .HasKey(x => new { x.OgretmenId, x.DersId });

        modelBuilder.Entity<OgretmenDers>()
            .HasOne(x => x.Ogretmen)
            .WithMany(x => x.OgretmenDersler)
            .HasForeignKey(x => x.OgretmenId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OgretmenDers>()
            .HasOne(x => x.Ders)
            .WithMany(x => x.OgretmenDersler)
            .HasForeignKey(x => x.DersId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Ogretmen>()
            .HasOne(x => x.Kullanici)
            .WithMany(x => x.Ogretmenler)
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ogretmen>()
            .HasOne(x => x.Universite)
            .WithMany(x => x.Ogretmenler)
            .HasForeignKey(x => x.UniversiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ogretmen>()
            .HasOne(x => x.Bolum)
            .WithMany(x => x.Ogretmenler)
            .HasForeignKey(x => x.BolumId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Not>()
            .HasOne(x => x.Kullanici)
            .WithMany(x => x.Notlar)
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Not>()
            .HasOne(x => x.Universite)
            .WithMany(x => x.Notlar)
            .HasForeignKey(x => x.UniversiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Not>()
            .HasOne(x => x.Ogrenci)
            .WithMany(x => x.Notlar)
            .HasForeignKey(x => x.OgrenciId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Not>()
            .HasOne(x => x.DersAcilimi)
            .WithMany(x => x.Notlar)
            .HasForeignKey(x => x.DersAcilimiId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Devamsizlik>()
            .HasOne(x => x.Kullanici)
            .WithMany(x => x.Devamsizliklar)
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Devamsizlik>()
            .HasOne(x => x.Universite)
            .WithMany(x => x.Devamsizliklar)
            .HasForeignKey(x => x.UniversiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Devamsizlik>()
            .HasOne(x => x.Ogrenci)
            .WithMany(x => x.Devamsizliklar)
            .HasForeignKey(x => x.OgrenciId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Devamsizlik>()
            .HasOne(x => x.DersAcilimi)
            .WithMany(x => x.Devamsizliklar)
            .HasForeignKey(x => x.DersAcilimiId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<HaftalikDersNotu>()
            .HasOne(x => x.Kullanici)
            .WithMany(x => x.HaftalikDersNotlari)
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<HaftalikDersNotu>()
            .HasOne(x => x.Universite)
            .WithMany(x => x.HaftalikDersNotlari)
            .HasForeignKey(x => x.UniversiteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<HaftalikDersNotu>()
            .HasOne(x => x.DersAcilimi)
            .WithMany(x => x.HaftalikDersNotlari)
            .HasForeignKey(x => x.DersAcilimiId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PasswordResetToken>()
            .HasOne(x => x.Kullanici)
            .WithMany()
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RefreshToken>()
            .HasOne(x => x.Kullanici)
            .WithMany()
            .HasForeignKey(x => x.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RefreshToken>()
            .HasIndex(x => x.Token)
            .IsUnique();
    }
}
