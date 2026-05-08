using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OgrenciDersYonetim.Models.ViewModels;

public class DersFormViewModel
{
    [Required(ErrorMessage = "Ders kodu zorunludur.")]
    [StringLength(20, ErrorMessage = "Ders kodu en fazla 20 karakter olabilir.")]
    [Display(Name = "Ders Kodu")]
    public string DersKodu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ders adi zorunludur.")]
    [StringLength(100, ErrorMessage = "Ders adi en fazla 100 karakter olabilir.")]
    [Display(Name = "Ders Adi")]
    public string DersAdi { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "Kredi bilgisi 1 ile 10 arasinda olmalidir.")]
    [Display(Name = "Kredi")]
    public int Kredi { get; set; }

    [Range(typeof(decimal), "0.5", "60", ErrorMessage = "ECTS kredisi 0.5 ile 60 arasinda olmalidir.")]
    [Display(Name = "ECTS Kredisi")]
    public decimal EctsKredisi { get; set; } = 5;

    [StringLength(500, ErrorMessage = "Aciklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Aciklama")]
    public string? Aciklama { get; set; }

    [Display(Name = "Kayit Sahibi Admin")]
    public int? HedefKullaniciId { get; set; }

    public List<SelectListItem> KullaniciListesi { get; set; } = new();
}
