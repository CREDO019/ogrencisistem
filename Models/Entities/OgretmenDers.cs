using System.ComponentModel.DataAnnotations;

namespace OgrenciDersYonetim.Models.Entities;

public class OgretmenDers
{
    public int OgretmenId { get; set; }
    public Ogretmen Ogretmen { get; set; } = null!;

    public int DersId { get; set; }
    public Ders Ders { get; set; } = null!;

    [Required]
    public DateTime AtamaTarihi { get; set; } = DateTime.Now;
}
