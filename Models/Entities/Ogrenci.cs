using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OgrenciDersYonetim.Models.Entities;

[Index(nameof(KullaniciId), nameof(Numara), IsUnique = true)]
public class Ogrenci
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Soyad { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Numara { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Bolum { get; set; } = string.Empty;

    [Range(1, 8)]
    public int Sinif { get; set; }

    public int? SubeId { get; set; }
    public Sube? Sube { get; set; }

    [StringLength(500)]
    public string? ProfilFotografUrl { get; set; }

    [StringLength(11)]
    public string? TcKimlikNo { get; set; }

    public DateTime? DogumTarihi { get; set; }

    [StringLength(100)]
    public string? DogumYeri { get; set; }

    [StringLength(20)]
    public string? Cinsiyet { get; set; }

    [StringLength(10)]
    public string? KanGrubu { get; set; }

    [StringLength(20)]
    public string? MedeniDurum { get; set; }

    [StringLength(50)]
    public string? AdresIl { get; set; }

    [StringLength(100)]
    public string? AdresIlce { get; set; }

    [StringLength(100)]
    public string? AdresSemt { get; set; }

    [StringLength(150)]
    public string? AdresMahalle { get; set; }

    [StringLength(10)]
    public string? PostaKodu { get; set; }

    [StringLength(500)]
    public string? AcikAdres { get; set; }

    public int? UniversiteId { get; set; }
    public Universite? Universite { get; set; }

    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;

    public ICollection<OgrenciDers> OgrenciDersler { get; set; } = new List<OgrenciDers>();
    public ICollection<Not> Notlar { get; set; } = new List<Not>();
    public ICollection<Devamsizlik> Devamsizliklar { get; set; } = new List<Devamsizlik>();
}
