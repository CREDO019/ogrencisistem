using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using OgrenciDersYonetim.Helpers;

namespace OgrenciDersYonetim.Models.ViewModels;

public class KurumAdminFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kullanici adi zorunludur.")]
    [StringLength(50, ErrorMessage = "Kullanici adi en fazla 50 karakter olabilir.")]
    [Display(Name = "Kullanici Adi")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Gecerli bir e-posta adresi giriniz.")]
    [StringLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [StringLength(PasswordPolicy.MaximumLength, ErrorMessage = "Sifre en fazla 100 karakter olabilir.")]
    [RegularExpression(PasswordPolicy.StrongPasswordPattern, ErrorMessage = PasswordPolicy.ValidationMessage)]
    [Display(Name = "Sifre")]
    public string? Password { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Sifreler birbiriyle eslesmiyor.")]
    [Display(Name = "Sifre Tekrari")]
    public string? ConfirmPassword { get; set; }

    [Display(Name = "Aktif Mi")]
    public bool AktifMi { get; set; } = true;

    [Range(1, int.MaxValue, ErrorMessage = "Universite seciniz.")]
    public int? UniversiteId { get; set; }
    public string? UniversiteAdi { get; set; }
    public bool BirincilAdminMi { get; set; }
    public List<SelectListItem> UniversiteListesi { get; set; } = new();

    public bool IsEdit { get; set; }
}
