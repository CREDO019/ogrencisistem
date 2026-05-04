using System.ComponentModel.DataAnnotations;

namespace OgrenciDersYonetim.Models.ViewModels;

public class OgretmenDersAtamaViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir ogretmen seciniz.")]
    public int OgretmenId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir ders seciniz.")]
    public int DersId { get; set; }

    public string OgretmenArama { get; set; } = string.Empty;
    public string SeciliOgretmenAdi { get; set; } = string.Empty;
    public string SeciliOgretmenSicilNo { get; set; } = string.Empty;
    public string SeciliOgretmenBolum { get; set; } = string.Empty;
    public string SeciliOgretmenBrans { get; set; } = string.Empty;

    public List<OgretmenSecimItemViewModel> Ogretmenler { get; set; } = new();
    public List<OgretmenIcinDersSecimItemViewModel> Dersler { get; set; } = new();
    public List<OgretmenDersAtamaItemViewModel> MevcutAtamalar { get; set; } = new();
}

public class OgretmenSecimItemViewModel
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string SicilNo { get; set; } = string.Empty;
    public string Bolum { get; set; } = string.Empty;
    public string Brans { get; set; } = string.Empty;
    public bool SeciliMi { get; set; }
}

public class OgretmenIcinDersSecimItemViewModel
{
    public int DersId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public int Kredi { get; set; }
    public bool AtanmisMi { get; set; }
}

public class OgretmenDersAtamaItemViewModel
{
    public int OgretmenId { get; set; }
    public int DersId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public int Kredi { get; set; }
    public DateTime AtamaTarihi { get; set; }
}
