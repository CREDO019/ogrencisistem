namespace OgrenciDersYonetim.Models.ViewModels;

public class OgretmenDashboardViewModel
{
    public string KullaniciAdi { get; set; } = string.Empty;
    public string OgretmenAdiSoyadi { get; set; } = string.Empty;
    public string? ProfilFotografUrl { get; set; }
    public string? Bolum { get; set; }
    public int ToplamDers { get; set; }
    public int ToplamOgrenci { get; set; }
    public int ToplamNot { get; set; }
    public int ToplamYoklama { get; set; }
    public List<OgretmenDersOzetViewModel> Dersler { get; set; } = new();
    public List<NotOzetViewModel> SonNotlar { get; set; } = new();
}
