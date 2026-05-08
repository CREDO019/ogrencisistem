using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OgrenciDersYonetim.Models.ViewModels;

public class FakulteFormViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Universite seciniz.")]
    [Display(Name = "Universite")]
    public int UniversiteId { get; set; }

    [Required(ErrorMessage = "Fakulte adi zorunludur.")]
    [StringLength(150, ErrorMessage = "Fakulte adi en fazla 150 karakter olabilir.")]
    [Display(Name = "Fakulte Adi")]
    public string Ad { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir.")]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [StringLength(200, ErrorMessage = "Web adresi en fazla 200 karakter olabilir.")]
    [Display(Name = "Web Adresi")]
    public string? WebAdresi { get; set; }

    [StringLength(50)]
    [Display(Name = "Il")]
    public string? AdresIl { get; set; }

    [StringLength(100)]
    [Display(Name = "Ilce")]
    public string? AdresIlce { get; set; }

    [StringLength(500)]
    [Display(Name = "Acik Adres")]
    public string? AcikAdres { get; set; }

    [Display(Name = "Aktif Mi")]
    public bool AktifMi { get; set; } = true;

    public List<SelectListItem> UniversiteListesi { get; set; } = new();
}

public class FakulteIndexViewModel
{
    public int? UniversiteId { get; set; }
    public List<SelectListItem> UniversiteListesi { get; set; } = new();
    public List<FakulteListItemViewModel> Fakulteler { get; set; } = new();
}

public class FakulteListItemViewModel
{
    public int Id { get; set; }
    public string UniversiteAdi { get; set; } = string.Empty;
    public string Ad { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public string? WebAdresi { get; set; }
    public bool AktifMi { get; set; }
    public int BolumSayisi { get; set; }
}
