using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OgrenciDersYonetim.Models.Entities;

[Index(nameof(Ad), IsUnique = true)]
[Index(nameof(KisaAd), IsUnique = true)]
public class Universite
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Ad { get; set; } = string.Empty;

    [StringLength(50)]
    public string? KisaAd { get; set; }

    [StringLength(200)]
    public string? WebAdresi { get; set; }

    [StringLength(100)]
    public string? KurumsalEposta { get; set; }

    [StringLength(20)]
    public string? Telefon { get; set; }

    [StringLength(20)]
    public string? RektorlukTelefonu { get; set; }

    [StringLength(20)]
    public string? OgrenciIsleriTelefonu { get; set; }

    [StringLength(150)]
    public string? RektorAdiSoyadi { get; set; }

    [StringLength(50)]
    public string? AdresIl { get; set; }

    [StringLength(100)]
    public string? AdresIlce { get; set; }

    [StringLength(10)]
    public string? PostaKodu { get; set; }

    [StringLength(500)]
    public string? AcikAdres { get; set; }

    [StringLength(500)]
    public string? LogoUrl { get; set; }

    public int? KurulusYili { get; set; }

    public bool AktifMi { get; set; } = true;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public ICollection<Kullanici> Kullanicilar { get; set; } = new List<Kullanici>();
    public ICollection<Fakulte> Fakulteler { get; set; } = new List<Fakulte>();
    public ICollection<Bolum> Bolumler { get; set; } = new List<Bolum>();
    public ICollection<Sube> Subeler { get; set; } = new List<Sube>();
    public ICollection<Ogrenci> Ogrenciler { get; set; } = new List<Ogrenci>();
    public ICollection<Ogretmen> Ogretmenler { get; set; } = new List<Ogretmen>();
    public ICollection<Ders> Dersler { get; set; } = new List<Ders>();
    public ICollection<DersAcilimi> DersAcilimlari { get; set; } = new List<DersAcilimi>();
    public ICollection<Not> Notlar { get; set; } = new List<Not>();
    public ICollection<Devamsizlik> Devamsizliklar { get; set; } = new List<Devamsizlik>();
    public ICollection<HaftalikDersNotu> HaftalikDersNotlari { get; set; } = new List<HaftalikDersNotu>();
}
