using System.ComponentModel.DataAnnotations;

namespace OgrenciDersYonetim.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Kullanici adi zorunludur.")]
    [StringLength(50, ErrorMessage = "Kullanici adi en fazla 50 karakter olabilir.")]
    [Display(Name = "Kullanici Adi")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sifre zorunludur.")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Sifre en az 6 karakter olmalidir.")]
    [Display(Name = "Sifre")]
    public string Password { get; set; } = string.Empty;
}
