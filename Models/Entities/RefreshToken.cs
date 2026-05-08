using System.ComponentModel.DataAnnotations;

namespace OgrenciDersYonetim.Models.Entities;

public class RefreshToken
{
    public int Id { get; set; }

    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;

    [Required, StringLength(256)]
    public string Token { get; set; } = string.Empty;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public DateTime SonKullanmaTarihi { get; set; }

    public bool KullanildiMi { get; set; } = false;

    public DateTime? KullanilmaTarihi { get; set; }
}
