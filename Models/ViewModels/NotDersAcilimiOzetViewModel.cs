namespace OgrenciDersYonetim.Models.ViewModels;

public class NotDersAcilimiOzetViewModel
{
    public int DersAcilimiId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public string SubeBilgisi { get; set; } = string.Empty;
    public string AkademikBilgi { get; set; } = string.Empty;
    public string? OgretmenAdiSoyadi { get; set; }
    public decimal EctsKredisi { get; set; }
    public int OgrenciSayisi { get; set; }
    public int NotGirilenOgrenciSayisi { get; set; }
    public bool BagilDegerlendirmeAktifMi { get; set; }
    public bool NotlarYayinlandiMi { get; set; }
    public double? SinifOrtalamasi { get; set; }
    public double? StandartSapma { get; set; }
    public DateTime? NotlarYayinlanmaTarihi { get; set; }
}
