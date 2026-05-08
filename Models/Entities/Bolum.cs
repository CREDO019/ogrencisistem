using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OgrenciDersYonetim.Models.Entities;

[Index(nameof(KullaniciId), nameof(Ad), IsUnique = true)]
public class Bolum
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Ad { get; set; } = string.Empty;

    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;

    public int? UniversiteId { get; set; }
    public Universite? Universite { get; set; }

    public int? FakulteId { get; set; }
    public Fakulte? Fakulte { get; set; }

    public bool AktifMi { get; set; } = true;

    public ICollection<Sube> Subeler { get; set; } = new List<Sube>();
    public ICollection<Ogretmen> Ogretmenler { get; set; } = new List<Ogretmen>();
}
