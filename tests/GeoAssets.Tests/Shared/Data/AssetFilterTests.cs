using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace GeoAssets.Tests.Shared.Data;

/// <summary>
/// TC-34 — The one asset filter: search, filters and order (T-10; F-09; BR-5, BR-6, BR-11, BR-23, BR-24).
/// It runs on the real database, from the address to the rows. See docs/06-testing/TC-34-asset-filter-rules.md.
/// </summary>
[Trait("TC", "TC-34")]
public sealed class AssetFilterTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    // ---- BR-23, one test per rule ----

    [Theory]
    [InlineData("احمد", "حديقة أحمد")]
    [InlineData("أحمد", "حديقة احمد")]
    [InlineData("إنارة", "عمود انارة")]
    [InlineData("ابار", "آبار الري")]
    public Task TC34_BR23_rule_1_alef_forms_are_equal(string text, string name) => AssertFindsAsync(text, name);

    [Theory]
    [InlineData("مدرسه", "مدرسة")]
    [InlineData("مكتبة", "مكتبه الحي")]
    public Task TC34_BR23_rule_2_final_ta_marbuta_and_ha_are_equal(string text, string name) => AssertFindsAsync(text, name);

    [Theory]
    [InlineData("مبني", "مبنى الأمانة")]
    [InlineData("مستشفى", "مستشفي الحي")]
    public Task TC34_BR23_rule_3_final_alef_maqsura_and_ya_are_equal(string text, string name) => AssertFindsAsync(text, name);

    [Theory]
    [InlineData("مدرسه", "مَدْرَسَة")]
    [InlineData("مَدْرَسَة", "مدرسة")]
    public Task TC34_BR23_rule_4_diacritics_are_ignored(string text, string name) => AssertFindsAsync(text, name);

    [Theory]
    [InlineData("مدرسة", "مـــدرســـة")]
    [InlineData("حـديـقـة", "حديقة")]
    public Task TC34_BR23_rule_5_tatweel_is_ignored(string text, string name) => AssertFindsAsync(text, name);

    [Theory]
    [InlineData("{0}")]
    [InlineData(" {0} ")]
    [InlineData("arabic")]
    public async Task TC34_BR23_rule_6_a_number_is_found_in_both_digit_forms(string typed)
    {
        var category = await CategoryAsync();
        await AddAsync(category, "الأول");
        var wanted = await AddAsync(category, "الثاني");
        await AddAsync(category, "الثالث");
        var number = $"{wanted.AssetNumber}";
        var text = typed == "arabic" ? string.Concat(number.Select(d => (char)('٠' + (d - '0')))) : string.Format(typed, number);

        Assert.Equal(["الثاني"], await FindAsync(category, text));
    }

    [Theory]
    [InlineData("  حديقة    الملك ", "حديقة الملك فهد")]
    [InlineData("حديقة الملك", "حديقة   الملك فهد")]
    public Task TC34_BR23_rule_7_extra_spaces_are_ignored(string text, string name) => AssertFindsAsync(text, name);

    [Theory]
    [InlineData("park", "King Park")]
    [InlineData("KING", "King Park")]
    public Task TC34_BR23_rule_8_English_letter_case_is_ignored(string text, string name) => AssertFindsAsync(text, name);

    [Fact]
    public async Task TC34_BR23_rule_9_without_search_text_the_newest_comes_first()
    {
        var category = await CategoryAsync();
        await AddAsync(category, "وسط", "2026-03-02T10:00:00Z");
        await AddAsync(category, "قديم", "2026-03-01T10:00:00Z");
        await AddAsync(category, "جديد", "2026-03-03T10:00:00Z");
        await AddAsync(category, "جديد أيضا", "2026-03-03T10:00:00Z"); // the same moment: the higher number first

        Assert.Equal(["جديد أيضا", "جديد", "وسط", "قديم"], await FindAsync(category, ""));
    }

    // Rule 10, the order of the categories in the filter, is on the page: TC-35.

    // ---- BR-24, one test per rule ----

    [Theory]
    [InlineData("النظم الجغرافية", true)]
    [InlineData("الجغرافية النظم", true)] // any order
    [InlineData("نظم جغراف", true)] // a part of a longer word
    [InlineData("النظم المالية", false)] // one word is missing from the name
    [InlineData("المالية", false)]
    public async Task TC34_BR24_rule_1_every_word_must_be_in_the_name(string text, bool found)
    {
        var category = await CategoryAsync();
        await AddAsync(category, "النظم الإدارية الجغرافية");

        Assert.Equal(found ? 1 : 0, (await FindAsync(category, text)).Count);
    }

    [Theory]
    [InlineData("النظم الجغرافية", "نظم جغرافية", true)]
    [InlineData("النظم", "نظم", true)] // three letters remain
    [InlineData("اليد", "يد", false)] // only two would remain
    [InlineData("نظم", "النظم", true)]
    [InlineData("مالنظم", "نظم", false)] // only at the start of the word
    [InlineData("ال123", "123", false)] // digits are not letters
    public async Task TC34_BR24_rule_2_a_leading_al_is_ignored_when_three_letters_remain(string text, string name, bool found)
    {
        var category = await CategoryAsync();
        await AddAsync(category, name);

        Assert.Equal(found ? 1 : 0, (await FindAsync(category, text)).Count);
    }

    [Fact]
    public async Task TC34_BR24_rule_3_the_whole_phrase_comes_first_then_the_newest()
    {
        var category = await CategoryAsync();
        await AddAsync(category, "إدارة النظم الجغرافية", "2026-01-01T10:00:00Z");
        await AddAsync(category, "قسم النظم الجغرافيه", "2026-01-02T10:00:00Z"); // the phrase after BR-23
        await AddAsync(category, "نظم جغرافية", "2026-01-03T10:00:00Z");
        await AddAsync(category, "النظم الإدارية الجغرافية", "2026-01-04T10:00:00Z");
        await AddAsync(category, "النظم المالية", "2026-01-05T10:00:00Z");

        Assert.Equal(
            ["قسم النظم الجغرافيه", "إدارة النظم الجغرافية", "النظم الإدارية الجغرافية", "نظم جغرافية"],
            await FindAsync(category, "النظم الجغرافية"));
    }

    [Theory]
    [InlineData("50%", "خصم 50% اليوم")]
    [InlineData("a_b", "road a_b")]
    [InlineData(@"c\d", @"path c\d")]
    public async Task TC34_Percent_underscore_and_backslash_are_ordinary_characters(string text, string name)
    {
        var category = await CategoryAsync();
        await AddAsync(category, name);
        await AddAsync(category, "خصم 500 اليوم");
        await AddAsync(category, "road axb cd");

        Assert.Equal([name], await FindAsync(category, text));
    }

    [Fact]
    public async Task TC34_The_asset_with_the_typed_number_comes_before_names_that_hold_it()
    {
        var category = await CategoryAsync();
        var wanted = await AddAsync(category, "عمود");
        await AddAsync(category, $"عمود {wanted.AssetNumber}");

        Assert.Equal(["عمود", $"عمود {wanted.AssetNumber}"], await FindAsync(category, $"{wanted.AssetNumber}"));
    }

    [Theory]
    [InlineData("99999999999999999999999999")] // larger than any number
    [InlineData("a\0b")]
    [InlineData("long")]
    public async Task TC34_Odd_text_finds_nothing_and_does_not_fail(string text)
    {
        var category = await CategoryAsync();
        await AddAsync(category, "عمود");

        Assert.Empty(await FindAsync(category, text == "long" ? string.Join(' ', Enumerable.Range(0, 3000)) : text));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ـ")] // nothing is left after BR-23
    public async Task TC34_Empty_text_finds_every_asset(string text)
    {
        var category = await CategoryAsync();
        await AddAsync(category, "عمود");

        Assert.Single(await FindAsync(category, text));
    }

    // ---- Filters ----

    [Fact]
    public async Task TC34_BR5_BR6_Deleted_assets_are_hidden_and_out_of_service_ones_are_not()
    {
        var category = await CategoryAsync();
        await AddAsync(category, "خارج الخدمة", status: AssetStatus.OutOfService);
        var deleted = await AddAsync(category, "محذوف");
        await data.QueryAsync(async db =>
        {
            (await db.Assets.SingleAsync(a => a.Id == deleted.Id, Cancel)).MarkDeleted(DateTimeOffset.UtcNow);
            return await db.SaveChangesAsync(Cancel);
        });

        Assert.Equal(["خارج الخدمة"], await FindAsync(category, ""));
        Assert.Empty(await FindAsync(category, $"{deleted.AssetNumber}"));
    }

    [Fact]
    public async Task TC34_One_or_several_categories()
    {
        var (first, second, third) = (await CategoryAsync(), await CategoryAsync(), await CategoryAsync());
        await AddAsync(first, "واحد");
        await AddAsync(second, "اثنان");
        await AddAsync(third, "ثلاثة");

        Assert.Equal(["اثنان"], await RunAsync($"?category={second}"));
        Assert.Equal(["ثلاثة", "واحد"], await RunAsync($"?category={first}&category={third}"));
    }

    [Theory]
    [InlineData("", "خارج,صيانة,جيد")]
    [InlineData("&status=2", "صيانة")]
    [InlineData("&status=1&status=3", "خارج,جيد")]
    [InlineData("&status=9&status=x", "خارج,صيانة,جيد")] // never offered by the page: ignored
    public async Task TC34_One_or_several_statuses(string statuses, string expected)
    {
        var category = await CategoryAsync();
        await AddAsync(category, "جيد");
        await AddAsync(category, "صيانة", status: AssetStatus.NeedsMaintenance);
        await AddAsync(category, "خارج", status: AssetStatus.OutOfService);

        Assert.Equal(expected.Split(','), await RunAsync($"?category={category}{statuses}"));
    }

    /// <summary>Saudi midnight is 21:00 UTC of the day before.</summary>
    [Theory]
    [InlineData("&from=10/03/2026&to=10/03/2026", "آخر اليوم,أول اليوم")]
    [InlineData("&from=10/03/2026", "بعده,آخر اليوم,أول اليوم")]
    [InlineData("&to=10/03/2026", "آخر اليوم,أول اليوم,قبله")]
    [InlineData("&from=11/03/2026&to=10/03/2026", "")]
    [InlineData("&from=١٠/٠٣/٢٠٢٦&to=١٠/٠٣/٢٠٢٦", "آخر اليوم,أول اليوم")]
    public async Task TC34_The_date_range_is_whole_Saudi_days_with_both_ends(string range, string expected)
    {
        var category = await CategoryAsync();
        await AddAsync(category, "قبله", "2026-03-09T20:59:59.999Z");
        await AddAsync(category, "أول اليوم", "2026-03-09T21:00:00Z");
        await AddAsync(category, "آخر اليوم", "2026-03-10T20:59:59.999Z");
        await AddAsync(category, "بعده", "2026-03-10T21:00:00Z");

        Assert.Equal(expected.Split(',', StringSplitOptions.RemoveEmptyEntries), await RunAsync($"?category={category}{range}"));
    }

    [Theory]
    [InlineData("31/02/2026")]
    [InlineData("03/15/2026")] // month first
    [InlineData("2026-03-10")]
    [InlineData("tomorrow")]
    [InlineData("01/01/0001")]
    [InlineData("31/12/9999")]
    public async Task TC34_A_text_that_is_not_a_date_is_reported_and_not_applied(string typed)
    {
        var category = await CategoryAsync();
        await AddAsync(category, "عمود");
        var address = $"?category={category}&from={typed}&to={typed}";

        var filter = Read(address);

        Assert.True(filter.IsFromRefused && filter.IsToRefused);
        Assert.False(Read("?from=&to=").IsFromRefused);
        Assert.False(Read("?from=10/03/2026").IsFromRefused);
        Assert.Single(await RunAsync(address));
    }

    [Fact]
    public async Task TC34_Search_and_every_filter_apply_together()
    {
        var (category, other) = (await CategoryAsync(), await CategoryAsync());
        const string day = "2026-03-10T10:00:00Z";
        await AddAsync(category, "حديقة النخيل العامة", day, AssetStatus.NeedsMaintenance); // the only full match
        await AddAsync(category, "حديقة الورود العامة", day, AssetStatus.NeedsMaintenance);
        await AddAsync(other, "حديقة النخيل العامة", day, AssetStatus.NeedsMaintenance);
        await AddAsync(category, "حديقة النخيل العامة", day, AssetStatus.Good);
        await AddAsync(category, "حديقة النخيل العامة", "2026-03-12T10:00:00Z", AssetStatus.NeedsMaintenance);

        Assert.Single(await RunAsync($"?q=العامة+النخيل&category={category}&status=2&from=10/03/2026&to=11/03/2026"));
    }

    // ---- The address ----

    [Fact]
    public void TC34_BR11_The_address_of_a_filter_gives_the_same_filter_again()
    {
        var filter = Read("?q=طريق+%26+50%25&category=3&category=5&category=3&status=2&from=01/02/2026&to=٠٣/٠٢/٢٠٢٦&page=4");

        var again = Read(filter.ToQuery());

        Assert.True(filter.IsActive);
        Assert.Equal("طريق & 50%", again.Text);
        Assert.Equal([3, 5], again.Categories);
        Assert.Equal([AssetStatus.NeedsMaintenance], again.Statuses);
        Assert.Equal((new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 3)), (again.From, again.To));
        Assert.DoesNotContain("page", filter.ToQuery());
    }

    [Fact]
    public void TC34_An_empty_form_is_no_filter()
    {
        var filter = Read("?q=&from=&to=");

        Assert.False(filter.IsActive);
        Assert.Equal("", filter.ToQuery());
    }

    private async Task AssertFindsAsync(string text, string name)
    {
        var category = await CategoryAsync();
        await AddAsync(category, name);
        await AddAsync(category, "نافورة");

        // The stored name comes back exactly as typed (F-09.AC-09).
        Assert.Equal([name], await FindAsync(category, text));
    }

    private static AssetFilter Read(string address) => AssetFilter.Read(new QueryCollection(QueryHelpers.ParseQuery(address)));

    private Task<List<string>> FindAsync(int category, string text) =>
        RunAsync(QueryHelpers.AddQueryString($"?category={category}", "q", text));

    /// <summary>The list, which is ordered, and the count and the map points, which are not, hold the same assets (BR-11).</summary>
    private Task<List<string>> RunAsync(string address) => data.QueryAsync(async db =>
    {
        var filter = Read(address);
        var ordered = await filter.Ordered(db.Assets).Select(a => a.Name).ToListAsync(Cancel);
        var matching = await filter.Matching(db.Assets).Select(a => a.Name).ToListAsync(Cancel);
        Assert.Equal(ordered.Order(StringComparer.Ordinal), matching.Order(StringComparer.Ordinal));
        return ordered;
    });

    private async Task<int> CategoryAsync()
    {
        var category = MigratedDatabase.NewCategory();
        await data.SaveAsync(category);
        return category.Id;
    }

    private async Task<Asset> AddAsync(int category, string name, string? registeredAt = null, AssetStatus status = AssetStatus.Good)
    {
        var asset = MigratedDatabase.NewAsset(category, name);
        asset.Status = status;
        await data.SaveAsync(asset);
        if (registeredAt is not null)
        {
            // The app cannot change the date (BR-13), so the test goes past it.
            var instant = DateTimeOffset.Parse(registeredAt, System.Globalization.CultureInfo.InvariantCulture).ToUniversalTime();
            await data.QueryAsync(db => db.Database.ExecuteSqlAsync($"UPDATE assets SET registered_at = {instant} WHERE id = {asset.Id}", Cancel));
        }

        return asset;
    }
}
