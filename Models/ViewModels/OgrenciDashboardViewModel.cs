namespace OgrenciDersYonetim.Models.ViewModels;

public class OgrenciDashboardViewModel
{
    public string KullaniciAdi { get; set; } = string.Empty;
    public string OgrenciAdiSoyadi { get; set; } = string.Empty;
    public string? ProfilFotografUrl { get; set; }
    public string Bolum { get; set; } = string.Empty;
    public int Sinif { get; set; }
    public string SubeKodu { get; set; } = string.Empty;
    public int ToplamDers { get; set; }
    public int GecenDers { get; set; }
    public double GenelOrtalama { get; set; }
    public int ToplamYoklama { get; set; }
    public int DevamsizlikSayisi { get; set; }
    public List<OgrenciDersOzetViewModel> Dersler { get; set; } = new();
    public List<NotOzetViewModel> SonNotlar { get; set; } = new();
}
