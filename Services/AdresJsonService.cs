using System.Text.Json;
using System.Text.Json.Serialization;

namespace OgrenciDersYonetim.Services;

public class AdresJsonService
{
    private readonly Lazy<List<IlKaydi>> _iller;
    private readonly Lazy<List<IlceKaydi>> _ilceler;

    public AdresJsonService(IWebHostEnvironment environment)
    {
        var ilPath = Path.Combine(environment.ContentRootPath, "Data", "Static", "turkiye-iller.json");
        var ilcePath = Path.Combine(environment.ContentRootPath, "Data", "Static", "turkiye-ilceler.json");

        _iller = new Lazy<List<IlKaydi>>(() => LoadTable<IlKaydi>(ilPath, "il"));
        _ilceler = new Lazy<List<IlceKaydi>>(() => LoadTable<IlceKaydi>(ilcePath, "ilce"));
    }

    public IReadOnlyList<string> GetIller()
    {
        return _iller.Value
            .Select(x => x.Name)
            .OrderBy(x => x)
            .ToList();
    }

    public IReadOnlyList<string> GetIlceler(string il)
    {
        var ilId = _iller.Value.FirstOrDefault(x => Same(x.Name, il))?.Id;
        if (string.IsNullOrWhiteSpace(ilId))
        {
            return [];
        }

        return _ilceler.Value
            .Where(x => x.IlId == ilId)
            .Select(x => x.Name)
            .OrderBy(x => x)
            .ToList();
    }

    private static bool Same(string? left, string? right)
    {
        return string.Equals(left?.Trim(), right?.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private static List<T> LoadTable<T>(string path, string tableName)
    {
        if (!File.Exists(path))
        {
            return [];
        }

        using var document = JsonDocument.Parse(File.ReadAllText(path));
        foreach (var item in document.RootElement.EnumerateArray())
        {
            if (!item.TryGetProperty("type", out var typeElement) ||
                !item.TryGetProperty("name", out var nameElement) ||
                !item.TryGetProperty("data", out var dataElement) ||
                typeElement.GetString() != "table" ||
                nameElement.GetString() != tableName)
            {
                continue;
            }

            return JsonSerializer.Deserialize<List<T>>(dataElement.GetRawText(), new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? [];
        }

        return [];
    }

    private sealed class IlKaydi
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }

    private sealed class IlceKaydi
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("il_id")]
        public string IlId { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}
