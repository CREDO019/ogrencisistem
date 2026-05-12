using Microsoft.AspNetCore.Mvc.Rendering;

namespace OgrenciDersYonetim.Models.ViewModels;

public class DevamsizlikIndexViewModel
{
    public int? DersAcilimiId { get; set; }
    public string? OgrenciArama { get; set; }
    public string? Durum { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public List<SelectListItem> DersAcilimiListesi { get; set; } = new();
    public List<SelectListItem> DurumListesi { get; set; } = new();
    public List<DevamsizlikListeItemViewModel> Kayitlar { get; set; } = new();
}

public class DevamsizlikListeItemViewModel
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; }
    public string OgrenciAdiSoyadi { get; set; } = string.Empty;
    public string OgrenciNumarasi { get; set; } = string.Empty;
    public string DersBilgisi { get; set; } = string.Empty;
    public bool KatildiMi { get; set; }
    public string? Aciklama { get; set; }
}

public class HaftalikDersNotuIndexViewModel
{
    public int? DersAcilimiId { get; set; }
    public int? HaftaNo { get; set; }
    public string? Arama { get; set; }
    public DateTime? BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public List<SelectListItem> DersAcilimiListesi { get; set; } = new();
    public List<SelectListItem> HaftaListesi { get; set; } = new();
    public List<HaftalikDersNotuListeItemViewModel> Kayitlar { get; set; } = new();
}

public class NotIndexViewModel
{
    public int? DersAcilimiId { get; set; }
    public int? OgretmenId { get; set; }
    public string? Durum { get; set; }
    public string? Sistem { get; set; }
    public string? Arama { get; set; }
    public List<SelectListItem> DersAcilimiListesi { get; set; } = new();
    public List<SelectListItem> OgretmenListesi { get; set; } = new();
    public List<SelectListItem> DurumListesi { get; set; } = new();
    public List<SelectListItem> SistemListesi { get; set; } = new();
    public List<NotDersAcilimiOzetViewModel> Kayitlar { get; set; } = new();
}
