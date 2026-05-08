using OgrenciDersYonetim.Models.Entities;

namespace OgrenciDersYonetim.Services;

public class NotHesaplamaService
{
    public double OrtalamaHesapla(double vize, double final)
    {
        return HamBasariNotuHesapla(vize, final, 40, 60);
    }

    public double HamBasariNotuHesapla(double vize, double final, double vizeAgirlikYuzdesi, double finalAgirlikYuzdesi)
    {
        var toplamAgirlik = vizeAgirlikYuzdesi + finalAgirlikYuzdesi;
        if (toplamAgirlik <= 0)
        {
            return 0;
        }

        return Math.Round(((vize * vizeAgirlikYuzdesi) + (final * finalAgirlikYuzdesi)) / toplamAgirlik, 2);
    }

    public void DersAcilimiNotlariniHesapla(DersAcilimi dersAcilimi, IList<Not> notlar)
    {
        foreach (var not in notlar)
        {
            not.HamBasariNotu = HamBasariNotuHesapla(
                not.Vize,
                not.Final,
                dersAcilimi.VizeAgirlikYuzdesi,
                dersAcilimi.FinalAgirlikYuzdesi);

            // Mevcut ekranlar Ortalama alanını kullanıyor. Uyum için ham başarı notunu burada da saklıyoruz.
            not.Ortalama = not.HamBasariNotu;
        }

        if (notlar.Count == 0)
        {
            dersAcilimi.SinifOrtalamasi = null;
            dersAcilimi.StandartSapma = null;
            return;
        }

        var hamNotlar = notlar.Select(x => x.HamBasariNotu).ToList();
        var ortalama = Math.Round(hamNotlar.Average(), 2);
        var standartSapma = HamNotStandartSapmaHesapla(hamNotlar, ortalama);

        dersAcilimi.SinifOrtalamasi = ortalama;
        dersAcilimi.StandartSapma = standartSapma;

        var bagilKullan = dersAcilimi.BagilDegerlendirmeAktifMi && notlar.Count >= 3 && standartSapma > 0.01;

        foreach (var not in notlar)
        {
            if (bagilKullan)
            {
                var zNotu = Math.Round((not.HamBasariNotu - ortalama) / standartSapma, 2);
                var tNotu = Math.Round(50 + (10 * zNotu), 2);

                not.ZNotu = zNotu;
                not.TNotu = tNotu;
                not.HarfNotu = BagilHarfNotuHesapla(tNotu);
            }
            else
            {
                not.ZNotu = null;
                not.TNotu = null;
                not.HarfNotu = HarfNotuHesapla(not.HamBasariNotu);
            }

            not.GectiMi = GectiMiHesapla(not.HarfNotu);
        }
    }

    public string HarfNotuHesapla(double ortalama)
    {
        if (ortalama >= 90) return "AA";
        if (ortalama >= 85) return "BA";
        if (ortalama >= 80) return "BB";
        if (ortalama >= 75) return "CB";
        if (ortalama >= 70) return "CC";
        if (ortalama >= 65) return "DC";
        if (ortalama >= 60) return "DD";
        if (ortalama >= 50) return "FD";
        return "FF";
    }

    public string BagilHarfNotuHesapla(double tNotu)
    {
        if (tNotu >= 70) return "AA";
        if (tNotu >= 65) return "BA";
        if (tNotu >= 60) return "BB";
        if (tNotu >= 55) return "CB";
        if (tNotu >= 50) return "CC";
        if (tNotu >= 45) return "DC";
        if (tNotu >= 40) return "DD";
        if (tNotu >= 35) return "FD";
        return "FF";
    }

    public bool GectiMiHesapla(double ortalama)
    {
        return ortalama >= 60;
    }

    public bool GectiMiHesapla(string harfNotu)
    {
        return harfNotu != "FD" && harfNotu != "FF";
    }

    private double HamNotStandartSapmaHesapla(IReadOnlyCollection<double> hamNotlar, double ortalama)
    {
        if (hamNotlar.Count <= 1)
        {
            return 0;
        }

        var varyans = hamNotlar.Sum(x => Math.Pow(x - ortalama, 2)) / hamNotlar.Count;
        return Math.Round(Math.Sqrt(varyans), 2);
    }
}
