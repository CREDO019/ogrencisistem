using System.ComponentModel.DataAnnotations;

namespace OgrenciDersYonetim.Models.ViewModels;

public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "Kullanıcı adı veya e-posta zorunludur.")]
    [StringLength(100, ErrorMessage = "Kullanıcı adı veya e-posta en fazla 100 karakter olabilir.")]
    [Display(Name = "Kullanıcı Adı veya E-posta")]
    public string UserNameOrEmail { get; set; } = string.Empty;
}
