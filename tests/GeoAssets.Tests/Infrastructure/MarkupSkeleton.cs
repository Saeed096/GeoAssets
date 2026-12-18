using System.Text.RegularExpressions;

namespace GeoAssets.Tests.Infrastructure;

/// <summary>
/// Reduces HTML to its structure: each tag with its NDS classes and its structural attributes, without
/// texts, links, image sources or the prototype's language twins. Two blocks with the same skeleton draw
/// the same NDS components in the same order, so they look the same with the same nds.css (T-02).
/// </summary>
public static partial class MarkupSkeleton
{
    // Attributes that decide structure or behaviour. Texts (title, aria-label, alt), links (href, src),
    // the prototype's data-en* twins, data-lang-toggle and lang are left out on purpose.
    private static readonly string[] KeptAttributes = ["class", "id", "role", "type", "aria-expanded", "aria-controls", "data-hidden", "width", "height"];

    public static IReadOnlyList<string> Of(string html)
    {
        var withoutComments = CommentPattern().Replace(html, "");
        var result = new List<string>();
        foreach (Match tag in TagPattern().Matches(withoutComments))
        {
            var name = tag.Groups["name"].Value.ToLowerInvariant();
            if (tag.Groups["close"].Success)
            {
                result.Add("/" + name);
                continue;
            }

            var attributes = AttributePattern().Matches(tag.Groups["attrs"].Value)
                .Select(a => (Name: a.Groups["n"].Value.ToLowerInvariant(), Value: Regex.Replace(a.Groups["v"].Value, @"\s+", " ").Trim()))
                .Where(a => KeptAttributes.Contains(a.Name))
                .OrderBy(a => a.Name, StringComparer.Ordinal)
                .Select(a => $"{a.Name}=\"{a.Value}\"");
            result.Add(string.Join(' ', new[] { name }.Concat(attributes)));
        }

        return result;
    }

    /// <summary>The text between &lt;!-- partial:NAME --&gt; and &lt;!-- /partial:NAME --&gt; in a prototype screen.</summary>
    public static string PrototypePartial(string screenHtml, string name)
    {
        var start = screenHtml.IndexOf($"<!-- partial:{name} -->", StringComparison.Ordinal);
        var end = screenHtml.IndexOf($"<!-- /partial:{name} -->", StringComparison.Ordinal);
        Assert.True(start >= 0 && end > start, $"partial {name} not found");
        return screenHtml[(start + $"<!-- partial:{name} -->".Length)..end];
    }

    /// <summary>The first element that starts with <paramref name="openingTag"/>, up to its matching closing tag.</summary>
    public static string Element(string html, string openingTag, string tagName)
    {
        var start = html.IndexOf(openingTag, StringComparison.Ordinal);
        Assert.True(start >= 0, $"{openingTag} not found");
        var depth = 0;
        foreach (Match tag in TagPattern().Matches(html[start..]))
        {
            if (!tag.Groups["name"].Value.Equals(tagName, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            depth += tag.Groups["close"].Success ? -1 : 1;
            if (depth == 0)
            {
                return html.Substring(start, tag.Index + tag.Length);
            }
        }

        throw new InvalidOperationException($"{openingTag} is not closed");
    }

    [GeneratedRegex(@"<!--.*?-->", RegexOptions.Singleline)]
    private static partial Regex CommentPattern();

    [GeneratedRegex(@"<(?<close>/)?(?<name>[a-zA-Z][a-zA-Z0-9]*)(?<attrs>[^>]*)>")]
    private static partial Regex TagPattern();

    [GeneratedRegex(@"(?<n>[a-zA-Z_:][-a-zA-Z0-9_:.]*)(?:\s*=\s*""(?<v>[^""]*)"")?")]
    private static partial Regex AttributePattern();
}
