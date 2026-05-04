using System.ComponentModel.DataAnnotations;

namespace OgrenciDersYonetim.Models.ViewModels;

public class ProfilViewModel
{
    [Required]
    [StringLength(100)]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "Kullanici Adi")]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Rol")]
    public string Rol { get; set; } = string.Empty;

    [Display(Name = "Hesap Durumu")]
    public bool AktifMi { get; set; }

    [Display(Name = "Olusturma Tarihi")]
    [DataType(DataType.DateTime)]
    public DateTime OlusturmaTarihi { get; set; }

    [Display(Name = "Sicil No")]
    public string? SicilNo { get; set; }

    [Display(Name = "Unvan")]
    public string? Unvan { get; set; }

    [Display(Name = "Brans")]
    public string? Brans { get; set; }

    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [Display(Name = "Profil Fotograf Url")]
    public string? ProfilFotografUrl { get; set; }

    [Display(Name = "TC Kimlik No")]
    public string? TcKimlikNo { get; set; }

    [Display(Name = "Dogum Tarihi")]
    public DateTime? DogumTarihi { get; set; }

    [Display(Name = "Dogum Yeri")]
    public string? DogumYeri { get; set; }

    [Display(Name = "Cinsiyet")]
    public string? Cinsiyet { get; set; }

    [Display(Name = "Kan Grubu")]
    public string? KanGrubu { get; set; }

    [Display(Name = "Medeni Durum")]
    public string? MedeniDurum { get; set; }

    [Display(Name = "Mezun Universite")]
    public string? MezunUniversite { get; set; }

    [Display(Name = "Il")]
    public string? AdresIl { get; set; }

    [Display(Name = "Ilce")]
    public string? AdresIlce { get; set; }

    [Display(Name = "Semt")]
    public string? AdresSemt { get; set; }

    [Display(Name = "Mahalle")]
    public string? AdresMahalle { get; set; }

    [Display(Name = "Posta Kodu")]
    public string? PostaKodu { get; set; }

    [Display(Name = "Acik Adres")]
    public string? AcikAdres { get; set; }

    [Display(Name = "Toplam Ders")]
    public int ToplamDers { get; set; }

    [Display(Name = "Toplam Ogrenci")]
    public int ToplamOgrenci { get; set; }

    [Display(Name = "Numara")]
    public string? Numara { get; set; }

    [Display(Name = "Bolum")]
    public string? Bolum { get; set; }

    [Display(Name = "Sinif")]
    public int? Sinif { get; set; }

    [Display(Name = "Sube")]
    public string? SubeKodu { get; set; }

    [Display(Name = "Aldigi Ders Sayisi")]
    public int AldigiDersSayisi { get; set; }

    [Display(Name = "Genel Ortalama")]
    public double GenelOrtalama { get; set; }

    [Display(Name = "Toplam Yoklama")]
    public int ToplamYoklama { get; set; }

    [Display(Name = "Devamsizlik")]
    public int DevamsizlikSayisi { get; set; }
}
