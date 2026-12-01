using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Milionar.Game;

/// <summary>Jeden záznam v síni slávy. Formát je stejný jako v Python verzi.</summary>
public class ScoreEntry
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("amount")] public long Amount { get; set; }
    [JsonPropertyName("reached")] public int Reached { get; set; }
    [JsonPropertyName("date")] public string Date { get; set; } = "";
}

/// <summary>
/// Síň slávy – ukládá se do ~/.milionar_vysledky.json (sdílí ji C# i Python verze).
/// </summary>
public static class Scores
{
    public const int MaxScores = 50;

    public static string DefaultPath =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".milionar_vysledky.json");

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // čeština bez \u escapů
    };

    public static List<ScoreEntry> Load(string? path = null)
    {
        path ??= DefaultPath;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            if (doc.RootElement.ValueKind != JsonValueKind.Array) return new();
            var list = new List<ScoreEntry>();
            foreach (var el in doc.RootElement.EnumerateArray())
            {
                if (el.ValueKind != JsonValueKind.Object) continue;
                if (!el.TryGetProperty("name", out var n) || n.ValueKind != JsonValueKind.String) continue;
                if (!el.TryGetProperty("amount", out var a) || !a.TryGetInt64(out var amount)) continue;
                list.Add(new ScoreEntry
                {
                    Name = n.GetString()!,
                    Amount = amount,
                    Reached = el.TryGetProperty("reached", out var r) && r.TryGetInt32(out var rv) ? rv : 0,
                    Date = el.TryGetProperty("date", out var d) && d.ValueKind == JsonValueKind.String ? d.GetString()! : "",
                });
            }
            return list;
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            return new();
        }
    }

    /// <summary>Uloží výsledek a vrátí (seřazený seznam, nově přidaný záznam).</summary>
    public static (List<ScoreEntry> Scores, ScoreEntry Entry) Save(string name, long amount, int reached, string? path = null)
    {
        path ??= DefaultPath;
        var scores = Load(path);
        var entry = new ScoreEntry
        {
            Name = name, Amount = amount, Reached = reached,
            Date = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        };
        scores.Add(entry);
        // stabilní řazení: při shodě má přednost starší výsledek
        scores = scores.OrderByDescending(s => s.Amount).Take(MaxScores).ToList();
        try
        {
            File.WriteAllText(path, JsonSerializer.Serialize(scores, JsonOpts));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // když se nepodaří uložit, hra jede dál
        }
        return (scores, entry);
    }
}
