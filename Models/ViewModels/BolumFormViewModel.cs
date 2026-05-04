using System.ComponentModel.DataAnnotations;

namespace OgrenciDersYonetim.Models.ViewModels;

public class BolumFormViewModel
{
    [Required(ErrorMessage = "Bolum adi zorunludur.")]
    [StringLength(150, ErrorMessage = "Bolum adi en fazla 150 karakter olabilir.")]
    [Display(Name = "Bolum Adi")]
    public string Ad { get; set; } = string.Empty;
}
