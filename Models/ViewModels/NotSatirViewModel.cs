using System.ComponentModel.DataAnnotations;

namespace OgrenciDersYonetim.Models.ViewModels;

public class NotSatirViewModel
{
    public int OgrenciId { get; set; }
    public string OgrenciAdiSoyadi { get; set; } = string.Empty;
    public string Numara { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "Vize notu 0 ile 100 arasinda olmalidir.")]
    public double? Vize { get; set; }

    [Range(0, 100, ErrorMessage = "Final notu 0 ile 100 arasinda olmalidir.")]
    public double? Final { get; set; }

    [StringLength(300, ErrorMessage = "Aciklama en fazla 300 karakter olabilir.")]
    public string? Aciklama { get; set; }

    public double? HamBasariNotu { get; set; }
    public double? TNotu { get; set; }
    public string? HarfNotu { get; set; }
    public bool? GectiMi { get; set; }
}
