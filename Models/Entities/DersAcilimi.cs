using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OgrenciDersYonetim.Models.Entities;

[Index(nameof(KullaniciId), nameof(DersId), nameof(SubeId), nameof(AkademikYil), nameof(Donem), IsUnique = true)]
public class DersAcilimi
{
    public int Id { get; set; }

    public int? UniversiteId { get; set; }
    public Universite? Universite { get; set; }

    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;

    public int DersId { get; set; }
    public Ders Ders { get; set; } = null!;

    public int? OgretmenId { get; set; }
    public Ogretmen? Ogretmen { get; set; }

    public int? SubeId { get; set; }
    public Sube? Sube { get; set; }

    [Required, StringLength(20)]
    public string AkademikYil { get; set; } = DateTime.Now.Year + "-" + (DateTime.Now.Year + 1);

    [Required, StringLength(20)]
    public string Donem { get; set; } = "Guz";

    public bool AktifMi { get; set; } = true;
    public bool BagilDegerlendirmeAktifMi { get; set; } = true;
    public bool NotlarYayinlandiMi { get; set; }

    [Range(0, 100)]
    public double VizeAgirlikYuzdesi { get; set; } = 40;

    [Range(0, 100)]
    public double FinalAgirlikYuzdesi { get; set; } = 60;

    public double? SinifOrtalamasi { get; set; }
    public double? StandartSapma { get; set; }
    public DateTime? NotlarYayinlanmaTarihi { get; set; }

    public ICollection<OgrenciDers> OgrenciDersler { get; set; } = new List<OgrenciDers>();
    public ICollection<Not> Notlar { get; set; } = new List<Not>();
    public ICollection<Devamsizlik> Devamsizliklar { get; set; } = new List<Devamsizlik>();
    public ICollection<HaftalikDersNotu> HaftalikDersNotlari { get; set; } = new List<HaftalikDersNotu>();
}
