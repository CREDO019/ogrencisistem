using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OgrenciDersYonetim.Models.Entities;

[Index(nameof(KullaniciId), nameof(SicilNo), IsUnique = true)]
[Index(nameof(KullaniciId), nameof(Email), IsUnique = true)]
public class Ogretmen
{
    public int Id { get; set; }

    [StringLength(30)]
    public string? Unvan { get; set; }

    [Required, StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Soyad { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string SicilNo { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Brans { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Telefon { get; set; }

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

    [StringLength(150)]
    public string? MezunUniversite { get; set; }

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

    [StringLength(500)]
    public string? ProfilFotografUrl { get; set; }

    public int? UniversiteId { get; set; }
    public Universite? Universite { get; set; }

    public int? BolumId { get; set; }
    public Bolum? Bolum { get; set; }

    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;

    public ICollection<OgretmenDers> OgretmenDersler { get; set; } = new List<OgretmenDers>();
    public ICollection<DersAcilimi> DersAcilimlari { get; set; } = new List<DersAcilimi>();

    [NotMapped]
    public string TamAd
    {
        get
        {
            var unvan = (Unvan ?? string.Empty).Trim();
            var ad = (Ad ?? string.Empty).Trim();
            var soyad = (Soyad ?? string.Empty).Trim();

            if (!string.IsNullOrWhiteSpace(unvan) &&
                ad.StartsWith(unvan, StringComparison.OrdinalIgnoreCase))
            {
                ad = ad[unvan.Length..].Trim();
            }

            return string.Join(" ", RemoveConsecutiveDuplicates(
                string.Join(" ", new[] { unvan, ad, soyad }
                    .Where(x => !string.IsNullOrWhiteSpace(x)))
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)));
        }
    }

    private static IEnumerable<string> RemoveConsecutiveDuplicates(IEnumerable<string> values)
    {
        string? previous = null;

        foreach (var value in values)
        {
            if (previous is not null && string.Equals(previous, value, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            previous = value;
            yield return value;
        }
    }
}
