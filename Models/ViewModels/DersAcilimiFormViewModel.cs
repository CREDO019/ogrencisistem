using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OgrenciDersYonetim.Models.ViewModels;

public class DersAcilimiFormViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir ders seciniz.")]
    [Display(Name = "Ders")]
    public int DersId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir ogretmen seciniz.")]
    [Display(Name = "Ogretmen")]
    public int OgretmenId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir sube seciniz.")]
    [Display(Name = "Sube")]
    public int SubeId { get; set; }

    [Required(ErrorMessage = "Akademik yil zorunludur.")]
    [StringLength(20, ErrorMessage = "Akademik yil en fazla 20 karakter olabilir.")]
    [Display(Name = "Akademik Yil")]
    public string AkademikYil { get; set; } = DateTime.Now.Year + "-" + (DateTime.Now.Year + 1);

    [Required(ErrorMessage = "Donem zorunludur.")]
    [StringLength(20, ErrorMessage = "Donem en fazla 20 karakter olabilir.")]
    [Display(Name = "Donem")]
    public string Donem { get; set; } = "Guz";

    public List<SelectListItem> DersListesi { get; set; } = new();
    public List<SelectListItem> OgretmenListesi { get; set; } = new();
    public List<SelectListItem> SubeListesi { get; set; } = new();
}
