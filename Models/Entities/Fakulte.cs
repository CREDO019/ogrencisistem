using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OgrenciDersYonetim.Models.Entities;

[Index(nameof(UniversiteId), nameof(Ad), IsUnique = true)]
public class Fakulte
{
    public int Id { get; set; }

    public int UniversiteId { get; set; }
    public Universite Universite { get; set; } = null!;

    [Required, StringLength(150)]
    public string Ad { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Telefon { get; set; }

    [StringLength(200)]
    public string? WebAdresi { get; set; }

    [StringLength(50)]
    public string? AdresIl { get; set; }

    [StringLength(100)]
    public string? AdresIlce { get; set; }

    [StringLength(500)]
    public string? AcikAdres { get; set; }

    public bool AktifMi { get; set; } = true;

    public ICollection<Bolum> Bolumler { get; set; } = new List<Bolum>();
}
