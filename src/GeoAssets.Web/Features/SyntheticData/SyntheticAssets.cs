using GeoAssets.Web.Shared.Data.Entities;

namespace GeoAssets.Web.Features.SyntheticData;

/// <param name="PairDistance">Set on the second asset of a prepared pair: the database moves it exactly this many metres east (F-07).</param>
public sealed record SyntheticAsset(
    string Name, int Category, AssetStatus Status, double Longitude, double Latitude, double PairDistance,
    string? Notes, string? PhotoFile, DateTimeOffset RegisteredAt);

/// <summary>
/// Made-up assets for F-14 (T-06). A fixed seed gives the same assets on every run, in the order of their registration date.
/// Every name ends with a visible "test" mark, so nobody takes them for real data (F-14.AC-03).
/// </summary>
public static class SyntheticAssets
{
    public const int Count = 10_000;
    public const string ArabicMark = "(تجريبي)";
    public const string EnglishMark = "(Test)";

    /// <summary>Metres between the two assets of each prepared pair: warns, warns (10 m is included), does not warn (BR-4).</summary>
    public static readonly double[] PairDistances = [9.9, 10, 10.1];

    /// <summary>The first six are the categories of the approved prototypes. Only street lights get the sample photo, which shows one.</summary>
    public static readonly (string Ar, string En)[] Categories =
    [
        ("أعمدة إنارة", "Street-light poles"),
        ("حاويات نفايات", "Waste containers"),
        ("إشارات مرور", "Traffic signals"),
        ("لوحات إرشادية", "Guide signs"),
        ("مقاعد عامة", "Public benches"),
        ("نوافير", "Fountains"),
        ("أشجار", "Trees"),
        ("ألعاب أطفال", "Playground equipment"),
    ];

    private const int Seed = 20261228;
    private const int PairCategory = 4;

    private static readonly DateTimeOffset FirstDay = new(2025, 1, 1, 0, 0, 0, TimeSpan.FromHours(3));
    private static readonly DateTimeOffset LastDay = new(2026, 12, 27, 0, 0, 0, TimeSpan.FromHours(3));

    private static readonly (string Ar, string En)[] Singular =
    [
        ("عمود إنارة", "Street light"),
        ("حاوية نفايات", "Waste container"),
        ("إشارة مرور", "Traffic signal"),
        ("لوحة إرشادية", "Guide sign"),
        ("مقعد عام", "Public bench"),
        ("نافورة", "Fountain"),
        ("شجرة", "Tree"),
        ("لعبة أطفال", "Playground item"),
    ];

    private static readonly (string Ar, string En)[] Places =
    [
        ("حي النخيل", "Al Nakheel district"),
        ("حي الروضة", "Al Rawdah district"),
        ("حي الربوة", "Al Rabwah district"),
        ("حي النهضة", "Al Nahdah district"),
        ("طريق الملك فهد", "King Fahd Road"),
        ("طريق الملك عبدالعزيز", "King Abdulaziz Road"),
        ("شارع الأمير سلطان", "Prince Sultan Street"),
        ("الحديقة العامة", "Public park"),
        ("مبنى الأمانة", "Municipality building"),
        ("السوق المركزي", "Central market"),
        ("المدرسة الابتدائية", "Primary school"),
        ("المستشفى العام", "General hospital"),
    ];

    private static readonly string[] Notes =
    [
        "تمت المعاينة الميدانية، ولا توجد ملاحظات.",
        "يحتاج إلى تنظيف وإعادة طلاء.",
        "الوصول من الجهة الشمالية.",
        "Checked on site. No remarks.",
        "Needs cleaning and repainting.",
        "Access from the north side.\nCall before the visit.",
    ];

    /// <summary>
    /// Town centres and radius. Towns on the coast use a point inland and a small radius: the Kingdom boundary includes
    /// the territorial sea (D-018), so the boundary check alone would let an asset stand in the water.
    /// </summary>
    private static readonly (string Ar, string En, double Longitude, double Latitude, double RadiusKm, int Weight)[] Towns =
    [
        ("الرياض", "Riyadh", 46.716, 24.680, 18, 20),
        ("المجمعة", "Al Majmaah", 45.346, 25.904, 4, 2),
        ("مكة المكرمة", "Makkah", 39.827, 21.421, 7, 9),
        ("جدة", "Jeddah", 39.230, 21.550, 7, 11),
        ("الطائف", "Taif", 40.416, 21.270, 6, 4),
        ("المدينة المنورة", "Madinah", 39.611, 24.471, 8, 7),
        ("ينبع", "Yanbu", 38.100, 24.120, 3, 2),
        ("العلا", "AlUla", 37.960, 26.559, 3, 1),
        ("بريدة", "Buraydah", 43.972, 26.332, 6, 4),
        ("عنيزة", "Unaizah", 43.986, 26.091, 4, 2),
        ("الدمام", "Dammam", 50.050, 26.370, 5, 7),
        ("الهفوف", "Hofuf", 49.587, 25.370, 6, 4),
        ("الجبيل", "Jubail", 49.560, 27.000, 3, 2),
        ("حفر الباطن", "Hafar Al Batin", 45.963, 28.433, 6, 3),
        ("أبها", "Abha", 42.504, 18.216, 5, 3),
        ("خميس مشيط", "Khamis Mushait", 42.733, 18.300, 5, 3),
        ("بيشة", "Bishah", 42.600, 20.000, 4, 1),
        ("تبوك", "Tabuk", 36.567, 28.401, 7, 4),
        ("حائل", "Hail", 41.699, 27.521, 6, 3),
        ("عرعر", "Arar", 41.023, 30.975, 4, 2),
        ("جازان", "Jazan", 42.600, 16.920, 2.5, 2),
        ("صبيا", "Sabya", 42.621, 17.150, 3, 1),
        ("نجران", "Najran", 44.225, 17.544, 5, 2),
        ("شرورة", "Sharurah", 47.113, 17.491, 3, 1),
        ("الباحة", "Al Bahah", 41.466, 20.014, 3, 1),
        ("سكاكا", "Sakaka", 40.205, 29.978, 5, 2),
        ("القريات", "Al Qurayyat", 37.342, 31.333, 3, 1),
    ];

    public static IReadOnlyList<SyntheticAsset> Generate()
    {
        var random = new Random(Seed);
        var assets = new List<SyntheticAsset>(Count);

        // The prepared pairs come first, in Riyadh, about 1 km apart, so their asset numbers are easy to find.
        // At these places the 10 m pair is not pushed over 10 m by floating-point rounding (less than a nanometre); TC-14 checks it.
        foreach (var distance in PairDistances)
        {
            var latitude = 24.710 + (0.01 * assets.Count / 2);
            var label = distance.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
            assets.Add(new($"مقعد اختبار المسافة {label} م - أ {ArabicMark}", PairCategory, AssetStatus.Good, 46.700, latitude, 0, null, null, FirstDay));
            assets.Add(new($"مقعد اختبار المسافة {label} م - ب {ArabicMark}", PairCategory, AssetStatus.Good, 46.700, latitude, distance, null, null, FirstDay));
        }

        var dates = Enumerable.Range(0, Count - assets.Count)
            .Select(_ => FirstDay.AddMinutes(random.Next((int)(LastDay - FirstDay).TotalMinutes)))
            .Order().ToArray();
        var totalWeight = Towns.Sum(t => t.Weight);
        for (var i = 0; i < dates.Length; i++)
        {
            var town = PickTown(random.Next(totalWeight));
            var category = random.Next(Categories.Length);
            var place = Places[random.Next(Places.Length)];
            var number = assets.Count + 1; // equals the asset number when the database was empty
            var name = random.Next(2) == 0
                ? $"{Singular[category].Ar} {number} - {place.Ar} - {town.Ar} {ArabicMark}"
                : $"{Singular[category].En} {number} - {place.En} - {town.En} {EnglishMark}";
            var status = random.Next(100) switch
            {
                < 80 => AssetStatus.Good,
                < 95 => AssetStatus.NeedsMaintenance,
                _ => AssetStatus.OutOfService,
            };

            // Only spreads the points around the town, denser in the middle; no distance is measured here (CLAUDE.md).
            var angle = random.NextDouble() * 2 * Math.PI;
            var radius = random.NextDouble() * town.RadiusKm / 111;
            var longitude = Math.Round(town.Longitude + (radius * Math.Cos(angle) / Math.Cos(town.Latitude * Math.PI / 180)), 6);
            var latitude = Math.Round(town.Latitude + (radius * Math.Sin(angle)), 6);

            var notes = random.Next(100) < 30 ? Notes[random.Next(Notes.Length)] : null;
            var photo = category == 0 && random.Next(100) < 40 ? PhotoName(random) : null;
            assets.Add(new(name, category, status, longitude, latitude, 0, notes, photo, dates[i]));
        }

        return assets;
    }

    private static (string Ar, string En, double Longitude, double Latitude, double RadiusKm, int Weight) PickTown(int ticket)
    {
        foreach (var town in Towns)
        {
            ticket -= town.Weight;
            if (ticket < 0)
            {
                return town;
            }
        }

        throw new ArgumentOutOfRangeException(nameof(ticket));
    }

    /// <summary>Photos are named by a random identifier (D-012); here it comes from the seed, so a second run writes the same files.</summary>
    private static string PhotoName(Random random)
    {
        var bytes = new byte[16];
        random.NextBytes(bytes);
        return Convert.ToHexStringLower(bytes) + ".png";
    }
}
