using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OgrenciDersYonetim.Models.Entities;

[Index(nameof(KullaniciId), nameof(DersAcilimiId), nameof(HaftaNo), IsUnique = true)]
public class HaftalikDersNotu
{
    public int Id { get; set; }

    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;

    public int? UniversiteId { get; set; }
    public Universite? Universite { get; set; }

    public int DersAcilimiId { get; set; }
    public DersAcilimi DersAcilimi { get; set; } = null!;

    [Range(1, 20)]
    public int HaftaNo { get; set; }

    [Required, StringLength(150)]
    public string Konu { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Aciklama { get; set; }

    [Required, StringLength(255)]
    public string DosyaAdi { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string DosyaYolu { get; set; } = string.Empty;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public DateTime? GuncellenmeTarihi { get; set; }
}
