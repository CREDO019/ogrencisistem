using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OgrenciDersYonetim.Models.Entities;

[Index(nameof(KullaniciId), nameof(OgrenciId), nameof(DersAcilimiId), IsUnique = true)]
public class Not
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

    [Range(0, 100)]
    public double Vize { get; set; }

    [Range(0, 100)]
    public double Final { get; set; }

    public double HamBasariNotu { get; set; }
    public double Ortalama { get; set; }
    public double? ZNotu { get; set; }
    public double? TNotu { get; set; }

    [Required, StringLength(5)]
    public string HarfNotu { get; set; } = string.Empty;

    public bool GectiMi { get; set; }

    [Required]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public DateTime? GuncellenmeTarihi { get; set; }

    [StringLength(300)]
    public string? Aciklama { get; set; }
}
