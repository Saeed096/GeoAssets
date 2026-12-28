using System.Text;

namespace GeoAssets.Web.Shared.Text;

/// <summary>
/// The one normalization for asset-name search (BR-23 rules 1–5, 7, 8; CHG-01).
/// Fills <c>assets.name_search</c> on save (T-04) and is applied to the search text (T-10), so both sides always match.
/// The result is never shown and never longer than the input.
/// </summary>
public static class SearchText
{
    private const char Tatweel = '\u0640';

    public static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        // Form C first: an alef typed as two characters (alef + combining hamza) becomes the one letter handled below.
        var source = text.Normalize(NormalizationForm.FormC);
        var result = new StringBuilder(source.Length);
        foreach (var c in source)
        {
            if (c == Tatweel || IsArabicDiacritic(c))
            {
                continue;
            }

            if (char.IsWhiteSpace(c))
            {
                EndWord(result);
                if (result.Length > 0 && result[^1] != ' ')
                {
                    result.Append(' ');
                }

                continue;
            }

            if (!char.IsLetter(c))
            {
                EndWord(result);
            }

            result.Append(c switch
            {
                'أ' or 'إ' or 'آ' => 'ا',
                _ => char.ToLowerInvariant(c),
            });
        }

        EndWord(result);
        return result.ToString().TrimEnd();
    }

    /// <summary>Rules 2 and 3: ة and ى are changed only as the last letter of a word.</summary>
    private static void EndWord(StringBuilder result)
    {
        if (result.Length > 0)
        {
            result[^1] = result[^1] switch { 'ة' => 'ه', 'ى' => 'ي', var other => other };
        }
    }

    /// <summary>Tashkeel, superscript alef and Quranic marks (Unicode Mn in the Arabic block).</summary>
    private static bool IsArabicDiacritic(char c) =>
        c is >= '\u0610' and <= '\u061A' or >= '\u064B' and <= '\u065F' or '\u0670'
            or >= '\u06D6' and <= '\u06DC' or >= '\u06DF' and <= '\u06E4' or '\u06E7' or '\u06E8' or >= '\u06EA' and <= '\u06ED';
}
