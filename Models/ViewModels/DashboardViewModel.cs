using System.ComponentModel.DataAnnotations;

namespace OgrenciDersYonetim.Models.ViewModels;

public class DashboardViewModel
{
    [Display(Name = "Kullanici Rol")]
    public string Rol { get; set; } = string.Empty;

    [Display(Name = "Toplam Ogrenci")]
    public int ToplamOgrenci { get; set; }

    [Display(Name = "Toplam Universite")]
    public int ToplamUniversite { get; set; }

    [Display(Name = "Toplam Fakulte")]
    public int ToplamFakulte { get; set; }

    [Display(Name = "Toplam Ogretmen")]
    public int ToplamOgretmen { get; set; }

    [Display(Name = "Toplam Ders")]
    public int ToplamDers { get; set; }

    [Display(Name = "Toplam Bolum")]
    public int ToplamBolum { get; set; }

    [Display(Name = "Toplam Sube")]
    public int ToplamSube { get; set; }

    [Display(Name = "Toplam Ders Acilimi")]
    public int ToplamDersAcilimi { get; set; }

    [Display(Name = "Toplam Not")]
    public int ToplamNot { get; set; }

    [Display(Name = "Toplam Ogrenci Ders Atama")]
    public int ToplamOgrenciAtama { get; set; }

    [Display(Name = "Toplam Ogretmen Ders Atama")]
    public int ToplamOgretmenAtama { get; set; }

    [Display(Name = "Kullanici Adi")]
    public string KullaniciAdi { get; set; } = string.Empty;
}
