namespace OgrenciDersYonetim.Models.ViewModels;

public class HaftalikDersNotuListeItemViewModel
{
    public int Id { get; set; }
    public int DersAcilimiId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public string SubeBilgisi { get; set; } = string.Empty;
    public int HaftaNo { get; set; }
    public string Konu { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public string DosyaAdi { get; set; } = string.Empty;
    public string DosyaYolu { get; set; } = string.Empty;
    public DateTime OlusturmaTarihi { get; set; }
}
