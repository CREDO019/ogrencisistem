using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OgrenciDersYonetim.Models.ViewModels;

public class DevamsizlikFormViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Lutfen bir ders acilimi seciniz.")]
    [Display(Name = "Ders Acilimi")]
    public int DersAcilimiId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Tarih")]
    public DateTime Tarih { get; set; } = DateTime.Today;

    [StringLength(300, ErrorMessage = "Aciklama en fazla 300 karakter olabilir.")]
    [Display(Name = "Aciklama")]
    public string? Aciklama { get; set; }

    public string DersBilgisi { get; set; } = string.Empty;
    public List<SelectListItem> DersAcilimiListesi { get; set; } = new();
    public List<DevamsizlikOgrenciItemViewModel> Ogrenciler { get; set; } = new();
}

public class DevamsizlikOgrenciItemViewModel
{
    public int OgrenciId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Numara { get; set; } = string.Empty;
    public bool KatildiMi { get; set; }
}
