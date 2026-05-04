namespace OgrenciDersYonetim.Models.ViewModels;

public class OgrenciDersOzetViewModel
{
    public int DersAcilimiId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public string SubeBilgisi { get; set; } = string.Empty;
    public string? OgretmenAdiSoyadi { get; set; }
    public DateTime KayitTarihi { get; set; }
    public double? Ortalama { get; set; }
    public string? HarfNotu { get; set; }
    public bool? GectiMi { get; set; }
    public int ToplamYoklama { get; set; }
    public int DevamsizlikSayisi { get; set; }
}
