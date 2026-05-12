namespace OgrenciDersYonetim.Models.ViewModels;

public class KurumAdminIndexViewModel
{
    public string? Arama { get; set; }
    public string? Durum { get; set; }
    public int? UniversiteId { get; set; }
    public int ToplamAdmin { get; set; }
    public int AktifAdmin { get; set; }
    public int PasifAdmin { get; set; }
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> UniversiteListesi { get; set; } = new();
    public List<KurumAdminListItemViewModel> Adminler { get; set; } = new();
}

public class KurumAdminListItemViewModel
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? UniversiteAdi { get; set; }
    public bool AktifMi { get; set; }
    public bool BirincilAdminMi { get; set; }
    public int BolumSayisi { get; set; }
    public int SubeSayisi { get; set; }
    public int OgrenciSayisi { get; set; }
    public int OgretmenSayisi { get; set; }
    public int DersSayisi { get; set; }
    public int DersAcilimiSayisi { get; set; }
}
