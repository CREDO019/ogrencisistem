namespace OgrenciDersYonetim.Services;

public class NotHesaplamaService
{
    public double OrtalamaHesapla(double vize, double final)
    {
        return Math.Round((vize * 0.4) + (final * 0.6), 2);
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

    public bool GectiMiHesapla(double ortalama)
    {
        return ortalama >= 60;
    }
}
