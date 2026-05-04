using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OgrenciDersYonetim.Models.ViewModels;

public class HaftalikDersNotuFormViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir ders acilimi seciniz.")]
    [Display(Name = "Ders Acilimi")]
    public int DersAcilimiId { get; set; }

    [Range(1, 20, ErrorMessage = "Hafta numarasi 1 ile 20 arasinda olmalidir.")]
    [Display(Name = "Hafta No")]
    public int HaftaNo { get; set; }

    [Required(ErrorMessage = "Konu alani zorunludur.")]
    [StringLength(150, ErrorMessage = "Konu en fazla 150 karakter olabilir.")]
    [Display(Name = "Konu")]
    public string Konu { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Aciklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Aciklama")]
    public string? Aciklama { get; set; }

    [Display(Name = "Dosya")]
    public IFormFile? Dosya { get; set; }

    public string? DosyaAdi { get; set; }
    public string? DosyaYolu { get; set; }

    public List<SelectListItem> DersAcilimiListesi { get; set; } = new();
}
