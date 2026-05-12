using System.ComponentModel.DataAnnotations;

namespace OgrenciDersYonetim.Models.ViewModels;

public class UniversiteFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Universite adi zorunludur.")]
    [StringLength(200, ErrorMessage = "Universite adi en fazla 200 karakter olabilir.")]
    [Display(Name = "Universite Adi")]
    public string Ad { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Kisa ad en fazla 50 karakter olabilir.")]
    [Display(Name = "Kisa Ad")]
    public string? KisaAd { get; set; }

    [StringLength(200, ErrorMessage = "Web adresi en fazla 200 karakter olabilir.")]
    [Display(Name = "Web Adresi")]
    public string? WebAdresi { get; set; }

    [EmailAddress(ErrorMessage = "Gecerli bir e-posta adresi giriniz.")]
    [StringLength(100, ErrorMessage = "Kurumsal e-posta en fazla 100 karakter olabilir.")]
    [Display(Name = "Kurumsal E-posta")]
    public string? KurumsalEposta { get; set; }

    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    [Display(Name = "Genel Telefon")]
    public string? Telefon { get; set; }

    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    [Display(Name = "Rektorluk Telefonu")]
    public string? RektorlukTelefonu { get; set; }

    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    [Display(Name = "Ogrenci Isleri Telefonu")]
    public string? OgrenciIsleriTelefonu { get; set; }

    [StringLength(150, ErrorMessage = "Rektor bilgisi en fazla 150 karakter olabilir.")]
    [Display(Name = "Rektor Adi Soyadi")]
    public string? RektorAdiSoyadi { get; set; }

    [StringLength(50, ErrorMessage = "Il en fazla 50 karakter olabilir.")]
    [Display(Name = "Il")]
    public string? AdresIl { get; set; }

    [StringLength(100, ErrorMessage = "Ilce en fazla 100 karakter olabilir.")]
    [Display(Name = "Ilce")]
    public string? AdresIlce { get; set; }

    [StringLength(10, ErrorMessage = "Posta kodu en fazla 10 karakter olabilir.")]
    [Display(Name = "Posta Kodu")]
    public string? PostaKodu { get; set; }

    [StringLength(500, ErrorMessage = "Acik adres en fazla 500 karakter olabilir.")]
    [Display(Name = "Acik Adres")]
    public string? AcikAdres { get; set; }

    [StringLength(500, ErrorMessage = "Logo adresi en fazla 500 karakter olabilir.")]
    [Display(Name = "Logo Url")]
    public string? LogoUrl { get; set; }

    [Range(1000, 3000, ErrorMessage = "Kurulus yili gecerli olmalidir.")]
    [Display(Name = "Kurulus Yili")]
    public int? KurulusYili { get; set; }

    [Display(Name = "Aktif Mi")]
    public bool AktifMi { get; set; } = true;

    public bool IsEdit { get; set; }

    [Display(Name = "Ana Admin Ad Soyad")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    public string? AdminAdSoyad { get; set; }

    [Display(Name = "Ana Admin Kullanici Adi")]
    [StringLength(50, ErrorMessage = "Kullanici adi en fazla 50 karakter olabilir.")]
    public string? AdminUserName { get; set; }

    [Display(Name = "Ana Admin E-posta")]
    [EmailAddress(ErrorMessage = "Gecerli bir e-posta adresi giriniz.")]
    [StringLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir.")]
    public string? AdminEmail { get; set; }

    [Display(Name = "Ana Admin Sifre")]
    [DataType(DataType.Password)]
    public string? AdminPassword { get; set; }

    [Display(Name = "Ana Admin Sifre Tekrari")]
    [DataType(DataType.Password)]
    [Compare(nameof(AdminPassword), ErrorMessage = "Sifreler birbiriyle eslesmiyor.")]
    public string? AdminConfirmPassword { get; set; }
}

public class UniversiteIndexViewModel
{
    public string? Arama { get; set; }
    public int ToplamUniversite { get; set; }
    public int AktifUniversite { get; set; }
    public int ToplamFakulte { get; set; }
    public List<UniversiteListItemViewModel> Universiteler { get; set; } = new();
}

public class UniversiteListItemViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string? KisaAd { get; set; }
    public string? WebAdresi { get; set; }
    public string? AdresIl { get; set; }
    public bool AktifMi { get; set; }
    public string? RektorAdiSoyadi { get; set; }
    public string? LogoUrl { get; set; }
    public string? AnaAdminAdSoyad { get; set; }
    public string? AnaAdminUserName { get; set; }
    public int AdminSayisi { get; set; }
    public int FakulteSayisi { get; set; }
    public int BolumSayisi { get; set; }
    public int OgrenciSayisi { get; set; }
    public int OgretmenSayisi { get; set; }
}
