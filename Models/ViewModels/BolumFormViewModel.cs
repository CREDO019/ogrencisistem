using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OgrenciDersYonetim.Models.ViewModels;

public class BolumFormViewModel
{
    [Required(ErrorMessage = "Bolum adi zorunludur.")]
    [StringLength(150, ErrorMessage = "Bolum adi en fazla 150 karakter olabilir.")]
    [Display(Name = "Bolum Adi")]
    public string Ad { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Fakulte seciniz.")]
    [Display(Name = "Fakulte")]
    public int FakulteId { get; set; }

    [Display(Name = "Kayit Sahibi Admin")]
    public int? HedefKullaniciId { get; set; }

    public List<SelectListItem> KullaniciListesi { get; set; } = new();
    public List<SelectListItem> FakulteListesi { get; set; } = new();
}
