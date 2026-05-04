using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OgrenciDersYonetim.Models.ViewModels;

public class NotFormViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir ogrenci seciniz.")]
    [Display(Name = "Ogrenci")]
    public int OgrenciId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir ders acilimi seciniz.")]
    [Display(Name = "Ders Acilimi")]
    public int DersAcilimiId { get; set; }

    [Range(0, 100, ErrorMessage = "Vize notu 0 ile 100 arasinda olmalidir.")]
    [Display(Name = "Vize")]
    public double Vize { get; set; }

    [Range(0, 100, ErrorMessage = "Final notu 0 ile 100 arasinda olmalidir.")]
    [Display(Name = "Final")]
    public double Final { get; set; }

    [StringLength(300, ErrorMessage = "Aciklama en fazla 300 karakter olabilir.")]
    [Display(Name = "Aciklama")]
    public string? Aciklama { get; set; }

    public List<SelectListItem> OgrenciListesi { get; set; } = new();
    public List<SelectListItem> DersAcilimiListesi { get; set; } = new();
}
