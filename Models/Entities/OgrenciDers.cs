using System.ComponentModel.DataAnnotations;

namespace OgrenciDersYonetim.Models.Entities;

public class OgrenciDers
{
    public int OgrenciId { get; set; }
    public Ogrenci Ogrenci { get; set; } = null!;

    public int DersAcilimiId { get; set; }
    public DersAcilimi DersAcilimi { get; set; } = null!;

    [Required]
    public DateTime KayitTarihi { get; set; } = DateTime.Now;
}
