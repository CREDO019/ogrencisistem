using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OgrenciDersYonetim.Models.Entities;

[Index(nameof(UserName), IsUnique = true)]
[Index(nameof(Email), IsUnique = true)]
public class Kullanici
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string AdSoyad { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string UserName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Required, StringLength(20)]
    public string Rol { get; set; } = Helpers.UserRoles.Admin;

    [Required]
    public bool AktifMi { get; set; } = true;

    public int? UniversiteId { get; set; }
    public Universite? Universite { get; set; }

    public bool BirincilAdminMi { get; set; }

    public int? BagliOgretmenId { get; set; }
    public Ogretmen? BagliOgretmen { get; set; }

    public int? BagliOgrenciId { get; set; }
    public Ogrenci? BagliOgrenci { get; set; }

    public ICollection<Ogrenci> Ogrenciler { get; set; } = new List<Ogrenci>();
    public ICollection<Ders> Dersler { get; set; } = new List<Ders>();
    public ICollection<Ogretmen> Ogretmenler { get; set; } = new List<Ogretmen>();
    public ICollection<Bolum> Bolumler { get; set; } = new List<Bolum>();
    public ICollection<Sube> Subeler { get; set; } = new List<Sube>();
    public ICollection<DersAcilimi> DersAcilimlari { get; set; } = new List<DersAcilimi>();
    public ICollection<Not> Notlar { get; set; } = new List<Not>();
    public ICollection<Devamsizlik> Devamsizliklar { get; set; } = new List<Devamsizlik>();
    public ICollection<HaftalikDersNotu> HaftalikDersNotlari { get; set; } = new List<HaftalikDersNotu>();
}
