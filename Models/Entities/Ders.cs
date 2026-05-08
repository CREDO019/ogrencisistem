using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OgrenciDersYonetim.Models.Entities;

[Index(nameof(KullaniciId), nameof(DersKodu), IsUnique = true)]
public class Ders
{
    public int Id { get; set; }

    [Required, StringLength(20)]
    public string DersKodu { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string DersAdi { get; set; } = string.Empty;

    [Range(1, 10)]
    public int Kredi { get; set; }

    [Range(typeof(decimal), "0.5", "60")]
    public decimal EctsKredisi { get; set; } = 5;

    [StringLength(500)]
    public string? Aciklama { get; set; }

    public int? UniversiteId { get; set; }
    public Universite? Universite { get; set; }

    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;

    public ICollection<OgretmenDers> OgretmenDersler { get; set; } = new List<OgretmenDers>();
    public ICollection<DersAcilimi> DersAcilimlari { get; set; } = new List<DersAcilimi>();
}
