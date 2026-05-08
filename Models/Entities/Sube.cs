using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OgrenciDersYonetim.Models.Entities;

[Index(nameof(KullaniciId), nameof(BolumId), nameof(SinifSeviyesi), nameof(SubeKodu), IsUnique = true)]
public class Sube
{
    public int Id { get; set; }

    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;

    public int? UniversiteId { get; set; }
    public Universite? Universite { get; set; }

    public int BolumId { get; set; }
    public Bolum Bolum { get; set; } = null!;

    [Range(1, 8)]
    public int SinifSeviyesi { get; set; }

    [Required, StringLength(10)]
    public string SubeKodu { get; set; } = string.Empty;

    public bool AktifMi { get; set; } = true;

    public ICollection<Ogrenci> Ogrenciler { get; set; } = new List<Ogrenci>();
    public ICollection<DersAcilimi> DersAcilimlari { get; set; } = new List<DersAcilimi>();
}
