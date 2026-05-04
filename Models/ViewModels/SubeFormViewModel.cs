using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OgrenciDersYonetim.Models.ViewModels;

public class SubeFormViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir bolum seciniz.")]
    [Display(Name = "Bolum")]
    public int BolumId { get; set; }

    [Range(1, 8, ErrorMessage = "Sinif seviyesi 1 ile 8 arasinda olmalidir.")]
    [Display(Name = "Sinif")]
    public int SinifSeviyesi { get; set; }

    [Required(ErrorMessage = "Sube kodu zorunludur.")]
    [StringLength(10, ErrorMessage = "Sube kodu en fazla 10 karakter olabilir.")]
    [Display(Name = "Sube Kodu")]
    public string SubeKodu { get; set; } = string.Empty;

    public List<SelectListItem> BolumListesi { get; set; } = new();
}
