namespace OgrenciDersYonetim.Models.ViewModels;

public class OgretmenDersOzetViewModel
{
    public int DersAcilimiId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public string SubeBilgisi { get; set; } = string.Empty;
    public int OgrenciSayisi { get; set; }
    public DateTime AtamaTarihi { get; set; }
    public int YoklamaSayisi { get; set; }
    public List<string> Ogrenciler { get; set; } = new();
}
