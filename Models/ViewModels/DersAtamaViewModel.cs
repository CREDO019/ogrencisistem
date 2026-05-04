using System.ComponentModel.DataAnnotations;

namespace OgrenciDersYonetim.Models.ViewModels;

public class DersAtamaViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir ogrenci seciniz.")]
    public int OgrenciId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir ders acilimi seciniz.")]
    public int DersAcilimiId { get; set; }

    public int TopluSubeId { get; set; }
    public string OgrenciArama { get; set; } = string.Empty;
    public string SeciliOgrenciAdSoyad { get; set; } = string.Empty;
    public string SeciliOgrenciNumara { get; set; } = string.Empty;
    public string SeciliOgrenciBolum { get; set; } = string.Empty;
    public string SeciliOgrenciSube { get; set; } = string.Empty;
    public string TopluSubeBilgisi { get; set; } = string.Empty;
    public int TopluSubeOgrenciSayisi { get; set; }

    public List<OgrenciSecimItemViewModel> Ogrenciler { get; set; } = new();
    public List<SubeSecimItemViewModel> Subeler { get; set; } = new();
    public List<DersAcilimiSecimItemViewModel> UygunDersAcilimlari { get; set; } = new();
    public List<OgrenciDersAtamaItemViewModel> MevcutAtamalar { get; set; } = new();
    public List<TopluDersAcilimiOzetViewModel> TopluDersAcilimlari { get; set; } = new();
}

public class OgrenciSecimItemViewModel
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Numara { get; set; } = string.Empty;
    public string Bolum { get; set; } = string.Empty;
    public string Sube { get; set; } = string.Empty;
    public bool SeciliMi { get; set; }
}

public class DersAcilimiSecimItemViewModel
{
    public int DersAcilimiId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public string OgretmenAdi { get; set; } = string.Empty;
    public string DonemBilgisi { get; set; } = string.Empty;
    public bool AtanmisMi { get; set; }
}

public class OgrenciDersAtamaItemViewModel
{
    public int OgrenciId { get; set; }
    public int DersAcilimiId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public string OgretmenAdi { get; set; } = string.Empty;
    public string DonemBilgisi { get; set; } = string.Empty;
}

public class SubeSecimItemViewModel
{
    public int Id { get; set; }
    public string Bolum { get; set; } = string.Empty;
    public string Sube { get; set; } = string.Empty;
    public int OgrenciSayisi { get; set; }
    public bool SeciliMi { get; set; }
}

public class TopluDersAcilimiOzetViewModel
{
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public string OgretmenAdi { get; set; } = string.Empty;
    public string DonemBilgisi { get; set; } = string.Empty;
}
