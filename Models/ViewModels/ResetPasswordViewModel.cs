using System.ComponentModel.DataAnnotations;
using OgrenciDersYonetim.Helpers;

namespace OgrenciDersYonetim.Models.ViewModels;

public class ResetPasswordViewModel
{
    [Required]
    public string Token { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifre zorunludur.")]
    [DataType(DataType.Password)]
    [StringLength(PasswordPolicy.MaximumLength, ErrorMessage = "Yeni şifre en fazla 100 karakter olabilir.")]
    [RegularExpression(PasswordPolicy.StrongPasswordPattern, ErrorMessage = PasswordPolicy.ValidationMessage)]
    [Display(Name = "Yeni Şifre")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Şifreler birbiriyle eşleşmiyor.")]
    [Display(Name = "Yeni Şifre Tekrarı")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
