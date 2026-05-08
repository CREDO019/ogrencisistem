using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OgrenciDersYonetim.Models.Entities;

[Index(nameof(KullaniciId), nameof(OgrenciId), nameof(DersAcilimiId), nameof(Tarih), IsUnique = true)]
public class Devamsizlik
{
    public int Id { get; set; }

    public int OgrenciId { get; set; }
    public Ogrenci Ogrenci { get; set; } = null!;

    public int DersAcilimiId { get; set; }
    public DersAcilimi DersAcilimi { get; set; } = null!;

    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;

    public int? UniversiteId { get; set; }
    public Universite? Universite { get; set; }

    [Required]
    public DateTime Tarih { get; set; } = DateTime.Now;

    [Required]
    public bool KatildiMi { get; set; }

    [StringLength(300)]
    public string? Aciklama { get; set; }
}
