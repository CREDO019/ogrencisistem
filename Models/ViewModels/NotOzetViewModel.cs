namespace OgrenciDersYonetim.Models.ViewModels;

public class NotOzetViewModel
{
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public double Ortalama { get; set; }
    public string HarfNotu { get; set; } = string.Empty;
    public bool GectiMi { get; set; }
    public DateTime Tarih { get; set; }
}
