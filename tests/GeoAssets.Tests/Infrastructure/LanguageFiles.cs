using System.Text.Json;
using System.Xml.Linq;

namespace GeoAssets.Tests.Infrastructure;

/// <summary>
/// The missing-key check of T-03 (BR-22, D-026): compares the Arabic and English text files and returns every
/// problem as a sentence. An empty list means the pair is complete.
/// </summary>
public static class LanguageFiles
{
    public static readonly string ResourceFolder = Path.Combine(RepositoryRoot.Path, "src", "GeoAssets.Web", "Shared", "Localization");
    public static readonly string NdsFolder = Path.Combine(RepositoryRoot.Path, "design-system", "assets", "i18n");

    /// <summary>Plural categories of CLDR. English uses only "one" and "other"; Arabic uses all six.</summary>
    private static readonly HashSet<string> PluralCategories = ["zero", "one", "two", "few", "many", "other"];
    private static readonly HashSet<string> EnglishPluralCategories = ["one", "other"];

    public static Dictionary<string, string> ReadResx(string language) =>
        XDocument.Load(Path.Combine(ResourceFolder, $"SharedResource.{language}.resx"))
            .Root!.Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? "", StringComparer.Ordinal);

    /// <summary>NDS words as "section.key" (nested objects joined with dots), without the "_" file note.</summary>
    public static Dictionary<string, string> ReadNds(string language)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(NdsFolder, $"{language}.json")));
        var words = new Dictionary<string, string>(StringComparer.Ordinal);
        Flatten(json.RootElement, "", words);
        words.Remove("_");
        return words;
    }

    /// <summary>Resource files: the same keys in both languages and no empty text.</summary>
    public static List<string> CompareResx(IReadOnlyDictionary<string, string> arabic, IReadOnlyDictionary<string, string> english)
    {
        var problems = new List<string>();
        problems.AddRange(arabic.Keys.Except(english.Keys).Order(StringComparer.Ordinal).Select(k => $"'{k}' is in Arabic only"));
        problems.AddRange(english.Keys.Except(arabic.Keys).Order(StringComparer.Ordinal).Select(k => $"'{k}' is in English only"));
        problems.AddRange(arabic.Where(p => string.IsNullOrWhiteSpace(p.Value)).Select(p => $"'{p.Key}' is empty in Arabic"));
        problems.AddRange(english.Where(p => string.IsNullOrWhiteSpace(p.Value)).Select(p => $"'{p.Key}' is empty in English"));
        return problems;
    }

    /// <summary>
    /// NDS word files: the same words in both languages, except plural forms English does not have
    /// ("two", "few", "many", "zero" of a word that also has "other").
    /// </summary>
    public static List<string> CompareNds(IReadOnlyDictionary<string, string> arabic, IReadOnlyDictionary<string, string> english)
    {
        var problems = new List<string>();
        foreach (var key in arabic.Keys.Except(english.Keys).Order(StringComparer.Ordinal))
        {
            if (!IsPluralFormEnglishLacks(key, arabic))
            {
                problems.Add($"NDS word '{key}' is in Arabic only");
            }
        }
        problems.AddRange(english.Keys.Except(arabic.Keys).Order(StringComparer.Ordinal).Select(k => $"NDS word '{k}' is in English only"));
        problems.AddRange(arabic.Where(p => string.IsNullOrWhiteSpace(p.Value)).Select(p => $"NDS word '{p.Key}' is empty in Arabic"));
        problems.AddRange(english.Where(p => string.IsNullOrWhiteSpace(p.Value)).Select(p => $"NDS word '{p.Key}' is empty in English"));
        return problems;
    }

    /// <summary>Every "Nds.x.y" resource key is a copy of NDS word "x.y" in the same language (D-026).</summary>
    public static List<string> CompareNdsCopies(IReadOnlyDictionary<string, string> resx, IReadOnlyDictionary<string, string> nds, string language)
    {
        var problems = new List<string>();
        foreach (var (key, text) in resx.Where(p => p.Key.StartsWith("Nds.", StringComparison.Ordinal)))
        {
            var word = key["Nds.".Length..];
            if (!nds.TryGetValue(word, out var ndsText))
            {
                problems.Add($"'{key}' ({language}): NDS has no word '{word}'");
            }
            else if (!string.Equals(text, ndsText, StringComparison.Ordinal))
            {
                problems.Add($"'{key}' ({language}) is '{text}' but NDS says '{ndsText}'");
            }
        }
        return problems;
    }

    private static bool IsPluralFormEnglishLacks(string key, IReadOnlyDictionary<string, string> arabic)
    {
        var dot = key.LastIndexOf('.');
        if (dot < 0)
        {
            return false;
        }
        var category = key[(dot + 1)..];
        return PluralCategories.Contains(category)
            && !EnglishPluralCategories.Contains(category)
            && arabic.ContainsKey(key[..dot] + ".other");
    }

    private static void Flatten(JsonElement element, string prefix, Dictionary<string, string> words)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                Flatten(property.Value, prefix.Length == 0 ? property.Name : prefix + "." + property.Name, words);
            }
            return;
        }
        words[prefix] = element.ValueKind == JsonValueKind.String ? element.GetString()! : element.GetRawText();
    }
}
