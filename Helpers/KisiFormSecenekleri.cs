using Microsoft.AspNetCore.Mvc.Rendering;

namespace OgrenciDersYonetim.Helpers;

public static class KisiFormSecenekleri
{
    public static List<SelectListItem> Unvanlar(string? selectedValue = null) => Build(
    [
        "Prof. Dr.",
        "Doc. Dr.",
        "Dr. Ogr. Uyesi",
        "Ogr. Gor.",
        "Ars. Gor."
    ], selectedValue);

    public static List<SelectListItem> Cinsiyetler(string? selectedValue = null) => Build(
    [
        "Erkek",
        "Kadin"
    ], selectedValue);

    public static List<SelectListItem> KanGruplari(string? selectedValue = null) => Build(
    [
        "A+",
        "A-",
        "B+",
        "B-",
        "AB+",
        "AB-",
        "0+",
        "0-"
    ], selectedValue);

    public static List<SelectListItem> MedeniDurumlar(string? selectedValue = null) => Build(
    [
        "Bekar",
        "Evli"
    ], selectedValue);

    private static List<SelectListItem> Build(IEnumerable<string> values, string? selectedValue)
    {
        return values.Select(x => new SelectListItem
        {
            Value = x,
            Text = x,
            Selected = string.Equals(x, selectedValue, StringComparison.OrdinalIgnoreCase)
        }).ToList();
    }
}
