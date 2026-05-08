namespace OgrenciDersYonetim.Models.ViewModels;

public class NotTopluGirisViewModel
{
    public int DersAcilimiId { get; set; }
    public string DersBilgisi { get; set; } = string.Empty;
    public string SubeBilgisi { get; set; } = string.Empty;
    public string? OgretmenAdiSoyadi { get; set; }
    public string AkademikYil { get; set; } = string.Empty;
    public string Donem { get; set; } = string.Empty;
    public decimal EctsKredisi { get; set; }
    public double VizeAgirlikYuzdesi { get; set; }
    public double FinalAgirlikYuzdesi { get; set; }
    public bool BagilDegerlendirmeAktifMi { get; set; }
    public bool NotlarYayinlandiMi { get; set; }
    public DateTime? NotlarYayinlanmaTarihi { get; set; }
    public double? SinifOrtalamasi { get; set; }
    public double? StandartSapma { get; set; }
    public bool SaltOkunur { get; set; }
    public List<NotSatirViewModel> OgrenciNotlari { get; set; } = new();
}
