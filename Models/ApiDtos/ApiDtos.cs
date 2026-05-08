namespace OgrenciDersYonetim.Models.ApiDtos;

// --- Auth ---
public class LoginRequestDto
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RefreshRequestDto
{
    public string RefreshToken { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public int? BagliOgretmenId { get; set; }
    public int? BagliOgrenciId { get; set; }
}

// --- Dashboard ---
public class AdminDashboardDto
{
    public string KullaniciAdi { get; set; } = string.Empty;
    public int ToplamBolum { get; set; }
    public int ToplamSube { get; set; }
    public int ToplamOgrenci { get; set; }
    public int ToplamOgretmen { get; set; }
    public int ToplamDers { get; set; }
    public int ToplamDersAcilimi { get; set; }
    public int ToplamNot { get; set; }
    public int ToplamOgrenciAtama { get; set; }
    public int ToplamOgretmenAtama { get; set; }
}

public class OgretmenDashboardDto
{
    public string OgretmenAdiSoyadi { get; set; } = string.Empty;
    public string? ProfilFotografUrl { get; set; }
    public string? Bolum { get; set; }
    public int ToplamDers { get; set; }
    public int ToplamOgrenci { get; set; }
    public int ToplamNot { get; set; }
    public int ToplamYoklama { get; set; }
    public List<DersOzetDto> Dersler { get; set; } = new();
}

public class OgrenciDashboardDto
{
    public string OgrenciAdiSoyadi { get; set; } = string.Empty;
    public string? ProfilFotografUrl { get; set; }
    public string? Bolum { get; set; }
    public int Sinif { get; set; }
    public string SubeKodu { get; set; } = string.Empty;
    public int ToplamDers { get; set; }
    public int GecenDers { get; set; }
    public double GenelOrtalama { get; set; }
    public int ToplamYoklama { get; set; }
    public int DevamsizlikSayisi { get; set; }
    public List<DersOzetDto> Dersler { get; set; } = new();
}

// --- Genel ---
public class DersOzetDto
{
    public int DersAcilimiId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public string? OgretmenAdiSoyadi { get; set; }
    public string SubeBilgisi { get; set; } = string.Empty;
    public double? Ortalama { get; set; }
    public string? HarfNotu { get; set; }
    public bool? GectiMi { get; set; }
    public int ToplamYoklama { get; set; }
    public int DevamsizlikSayisi { get; set; }
    public int OgrenciSayisi { get; set; }
}

// --- Ogrenci ---
public class OgrenciListDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Numara { get; set; } = string.Empty;
    public string Bolum { get; set; } = string.Empty;
    public int Sinif { get; set; }
    public string? SubeAdi { get; set; }
    public string? ProfilFotografUrl { get; set; }
}

public class OgrenciDetayDto : OgrenciListDto
{
    public string? TcKimlikNo { get; set; }
    public DateTime? DogumTarihi { get; set; }
    public string? DogumYeri { get; set; }
    public string? Cinsiyet { get; set; }
    public string? KanGrubu { get; set; }
    public string? MedeniDurum { get; set; }
    public string? AdresIl { get; set; }
    public string? AdresIlce { get; set; }
    public string? AcikAdres { get; set; }
    public List<NotDto> Notlar { get; set; } = new();
}

// --- Ogretmen ---
public class OgretmenListDto
{
    public int Id { get; set; }
    public string? Unvan { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string TamAd { get; set; } = string.Empty;
    public string SicilNo { get; set; } = string.Empty;
    public string Brans { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public string? BolumAdi { get; set; }
    public string? ProfilFotografUrl { get; set; }
}

// --- Ders & DersAcilimi ---
public class DersDto
{
    public int Id { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public int Kredi { get; set; }
    public string? Aciklama { get; set; }
}

public class DersAcilimiDto
{
    public int Id { get; set; }
    public int DersId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public string? OgretmenAdiSoyadi { get; set; }
    public int? OgretmenId { get; set; }
    public string? SubeBilgisi { get; set; }
    public int? SubeId { get; set; }
    public string AkademikYil { get; set; } = string.Empty;
    public string Donem { get; set; } = string.Empty;
    public bool AktifMi { get; set; }
    public int OgrenciSayisi { get; set; }
}

// --- Not ---
public class NotDto
{
    public int Id { get; set; }
    public int OgrenciId { get; set; }
    public string OgrenciAdSoyad { get; set; } = string.Empty;
    public string OgrenciNumara { get; set; } = string.Empty;
    public int DersAcilimiId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public double Vize { get; set; }
    public double Final { get; set; }
    public double Ortalama { get; set; }
    public string HarfNotu { get; set; } = string.Empty;
    public bool GectiMi { get; set; }
    public string? Aciklama { get; set; }
    public DateTime Tarih { get; set; }
}

public class NotCreateDto
{
    public int OgrenciId { get; set; }
    public int DersAcilimiId { get; set; }
    public double Vize { get; set; }
    public double Final { get; set; }
    public string? Aciklama { get; set; }
}

// --- Devamsizlik ---
public class DevamsizlikDto
{
    public int Id { get; set; }
    public int OgrenciId { get; set; }
    public string OgrenciAdSoyad { get; set; } = string.Empty;
    public string OgrenciNumara { get; set; } = string.Empty;
    public int DersAcilimiId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
    public bool KatildiMi { get; set; }
    public string? Aciklama { get; set; }
}

public class YoklamaKayitDto
{
    public int DersAcilimiId { get; set; }
    public DateTime Tarih { get; set; }
    public List<YoklamaOgrenciDto> Ogrenciler { get; set; } = new();
    public string? Aciklama { get; set; }
}

public class YoklamaOgrenciDto
{
    public int OgrenciId { get; set; }
    public bool KatildiMi { get; set; }
}

// --- Haftalik Ders Notu ---
public class HaftalikDersNotuDto
{
    public int Id { get; set; }
    public int DersAcilimiId { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public string SubeBilgisi { get; set; } = string.Empty;
    public int HaftaNo { get; set; }
    public string Konu { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public string DosyaAdi { get; set; } = string.Empty;
    public string DosyaUrl { get; set; } = string.Empty;
    public DateTime Tarih { get; set; }
}

// --- Profil ---
public class ProfilDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string? ProfilFotografUrl { get; set; }
    // Ogretmen alanları
    public string? Unvan { get; set; }
    public string? SicilNo { get; set; }
    public string? Brans { get; set; }
    public string? Telefon { get; set; }
    public string? BolumAdi { get; set; }
    // Ogrenci alanları
    public string? Numara { get; set; }
    public string? SubeAdi { get; set; }
    public int? Sinif { get; set; }
}

// --- API hata/başarı yanıtı ---
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }

    public static ApiResponse<T> Ok(T data, string? message = null)
        => new() { Success = true, Data = data, Message = message };

    public static ApiResponse<T> Fail(string message)
        => new() { Success = false, Message = message };
}

public class ApiResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }

    public static ApiResponse Ok(string? message = null)
        => new() { Success = true, Message = message };

    public static ApiResponse Fail(string message)
        => new() { Success = false, Message = message };
}
