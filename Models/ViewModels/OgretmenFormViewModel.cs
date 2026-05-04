using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using OgrenciDersYonetim.Helpers;

namespace OgrenciDersYonetim.Models.ViewModels;

public class OgretmenFormViewModel
{
    [Required(ErrorMessage = "Unvan alani zorunludur.")]
    [StringLength(30, ErrorMessage = "Unvan en fazla 30 karakter olabilir.")]
    [Display(Name = "Unvan")]
    public string Unvan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ad alani zorunludur.")]
    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    [Display(Name = "Ad")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad alani zorunludur.")]
    [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
    [Display(Name = "Soyad")]
    public string Soyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sicil numarasi zorunludur.")]
    [StringLength(20, ErrorMessage = "Sicil numarasi en fazla 20 karakter olabilir.")]
    [Display(Name = "Sicil No")]
    public string SicilNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Brans alani zorunludur.")]
    [StringLength(100, ErrorMessage = "Brans en fazla 100 karakter olabilir.")]
    [Display(Name = "Brans")]
    public string Brans { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir bolum seciniz.")]
    [Display(Name = "Bolum")]
    public int BolumId { get; set; }

    [Required(ErrorMessage = "E-posta alani zorunludur.")]
    [EmailAddress(ErrorMessage = "Gecerli bir e-posta adresi giriniz.")]
    [StringLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    [Phone(ErrorMessage = "Gecerli bir telefon numarasi giriniz.")]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [Required(ErrorMessage = "TC kimlik no zorunludur.")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "TC kimlik no 11 haneli olmalidir.")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "TC kimlik no sadece rakamlardan olusmalidir.")]
    [Display(Name = "TC Kimlik No")]
    public string TcKimlikNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Dogum tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Dogum Tarihi")]
    public DateTime? DogumTarihi { get; set; }

    [Required(ErrorMessage = "Dogum yeri zorunludur.")]
    [StringLength(100, ErrorMessage = "Dogum yeri en fazla 100 karakter olabilir.")]
    [Display(Name = "Dogum Yeri")]
    public string DogumYeri { get; set; } = string.Empty;

    [Required(ErrorMessage = "Cinsiyet zorunludur.")]
    [StringLength(20)]
    [Display(Name = "Cinsiyet")]
    public string Cinsiyet { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kan grubu zorunludur.")]
    [StringLength(10)]
    [Display(Name = "Kan Grubu")]
    public string KanGrubu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Medeni durum zorunludur.")]
    [StringLength(20)]
    [Display(Name = "Medeni Durum")]
    public string MedeniDurum { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mezun olunan universite zorunludur.")]
    [StringLength(150, ErrorMessage = "Universite bilgisi en fazla 150 karakter olabilir.")]
    [Display(Name = "Mezun Universite")]
    public string MezunUniversite { get; set; } = string.Empty;

    [Required(ErrorMessage = "Il seciniz.")]
    [StringLength(50)]
    [Display(Name = "Il")]
    public string AdresIl { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ilce seciniz.")]
    [StringLength(100)]
    [Display(Name = "Ilce")]
    public string AdresIlce { get; set; } = string.Empty;

    [Required(ErrorMessage = "Acik adres zorunludur.")]
    [StringLength(500, ErrorMessage = "Acik adres en fazla 500 karakter olabilir.")]
    [Display(Name = "Acik Adres")]
    public string AcikAdres { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Fotograf adresi en fazla 500 karakter olabilir.")]
    public string? ProfilFotografUrl { get; set; }

    [Display(Name = "Profil Fotograf")]
    public IFormFile? ProfilFotografDosya { get; set; }

    [StringLength(50, ErrorMessage = "Kullanici adi en fazla 50 karakter olabilir.")]
    [Display(Name = "Kullanici Adi")]
    public string? KullaniciAdi { get; set; }

    [DataType(DataType.Password)]
    [StringLength(PasswordPolicy.MaximumLength, ErrorMessage = "Sifre en fazla 100 karakter olabilir.")]
    [RegularExpression(PasswordPolicy.StrongPasswordPattern, ErrorMessage = PasswordPolicy.ValidationMessage)]
    [Display(Name = "Sifre")]
    public string? Sifre { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(Sifre), ErrorMessage = "Sifreler birbiriyle eslesmiyor.")]
    [Display(Name = "Sifre Tekrari")]
    public string? ConfirmSifre { get; set; }

    public List<SelectListItem> BolumListesi { get; set; } = new();
    public List<SelectListItem> UnvanListesi { get; set; } = new();
    public List<SelectListItem> CinsiyetListesi { get; set; } = new();
    public List<SelectListItem> KanGrubuListesi { get; set; } = new();
    public List<SelectListItem> MedeniDurumListesi { get; set; } = new();
}
