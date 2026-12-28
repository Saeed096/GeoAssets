namespace GeoAssets.Web.Shared.Data.Entities;

/// <summary>An asset category (F-03). Each name is unique within its language (BR-7).</summary>
public sealed class Category
{
    private string _nameAr = string.Empty;
    private string _nameEn = string.Empty;

    public int Id { get; private set; }

    public required string NameAr
    {
        get => _nameAr;
        set
        {
            _nameAr = value.Trim();
            NameArNormalized = NormalizeArabic(value);
        }
    }

    public required string NameEn
    {
        get => _nameEn;
        set
        {
            _nameEn = value.Trim();
            NameEnNormalized = NormalizeEnglish(value);
        }
    }

    public string NameArNormalized { get; private set; } = string.Empty;

    /// <summary>Lower-case: "Trees" and "trees" are the same name (data-model answer 2).</summary>
    public string NameEnNormalized { get; private set; } = string.Empty;

    public static string NormalizeArabic(string name) => name.Trim();

    public static string NormalizeEnglish(string name) => name.Trim().ToLowerInvariant();
}
