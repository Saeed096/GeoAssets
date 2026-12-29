using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;

namespace GeoAssets.Tests.Features.Dashboard;

/// <summary>TC-58 — The dashboard shows the three counts, to both roles and in both languages (T-16; F-10; BR-6, BR-21, BR-22; AX-3). See docs/06-testing/TC-58-dashboard-page.md.</summary>
[Trait("TC", "TC-58")]
public sealed class DashboardPageTests(PostGisDatabase database) : IAsyncLifetime
{
    private GeoAssetsAppFactory _app = null!;
    private HttpClient _viewer = null!;

    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    // A database per test: the dashboard counts every asset in it.
    public async ValueTask InitializeAsync()
    {
        _app = await GeoAssetsAppFactory.CreateAsync(database);
        _viewer = await _app.SignedInAsync(UserRole.Viewer);
    }

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    [Fact]
    public async Task TC58_Viewers_and_administrators_see_the_same_counts_and_guests_do_not()
    {
        await AddAsync(await CategoryAsync("نوافير", "Fountains"), AssetStatus.Good);
        var admin = await _app.SignedInAsync(UserRole.Administrator);

        var seen = DashboardView.Read(await _viewer.GetPageAsync("/"));

        Assert.Equal(1, seen.Total);
        Assert.Equivalent(seen, DashboardView.Read(await admin.GetPageAsync("/")), strict: true);
        using var guest = await _app.Browser().GetAsync("/", Cancel);
        guest.AssertSentToSignIn();
        Assert.DoesNotContain("نوافير", await guest.Content.ReadAsStringAsync(Cancel));
    }

    [Fact]
    public async Task TC58_The_page_has_the_parts_of_the_prototype()
    {
        for (var i = 0; i < 6; i++) // as many as the prototype draws
        {
            await CategoryAsync($"تصنيف {i}", $"Category {i}");
        }

        var prototype = await File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "docs", "03-design", "ui", "dashboard.html"), Cancel);
        var html = await _viewer.GetPageAsync("/");

        foreach (var opening in new[]
        {
            "<section class=\"nds-hero-section",
            "<section class=\"nds-content-section\" aria-labelledby=\"status-counts-title\"",
            "<section class=\"nds-content-section\" aria-labelledby=\"category-counts-title\"",
        })
        {
            Assert.Equal(MarkupSkeleton.Of(MarkupSkeleton.Element(prototype, opening, "section")), MarkupSkeleton.Of(MarkupSkeleton.Element(html, opening, "section")));
        }
    }

    [Fact]
    public async Task TC58_Every_status_and_every_category_has_its_name_and_its_number_also_zero()
    {
        var poles = await CategoryAsync("أعمدة إنارة", "Street-light poles");
        var benches = await CategoryAsync("مقاعد عامة", "Public benches");
        await CategoryAsync("نوافير", "Fountains");
        await AddAsync(poles, AssetStatus.Good, AssetStatus.Good, AssetStatus.Good, AssetStatus.OutOfService);
        await AddAsync(benches, AssetStatus.OutOfService);

        var seen = DashboardView.Read(await _viewer.GetPageAsync("/"));

        Assert.Equal(5, seen.Total);
        Assert.Equal(5, seen.TableTotal);
        Assert.Equal([("بحالة جيدة", 3), ("يحتاج إلى صيانة", 0), ("خارج الخدمة", 2)], seen.Statuses); // BR-6
        Assert.Equal([("أعمدة إنارة", 4), ("مقاعد عامة", 1), ("نوافير", 0)], seen.Categories);
    }

    [Fact]
    public async Task TC58_The_page_follows_the_language_in_its_texts_and_in_the_order_of_the_categories()
    {
        await AddAsync(await CategoryAsync("نوافير", "Bridges"), AssetStatus.Good);
        await CategoryAsync("أعمدة", "Zebra crossings");
        await CategoryAsync("إشارات", "apple stands");

        var arabic = await _viewer.GetPageAsync("/");
        Assert.Matches("<html lang=\"ar\" dir=\"rtl\"[ >]", arabic);
        Assert.Contains("<title>لوحة المؤشرات — جيو أصول</title>", arabic);
        Assert.Equal(["إشارات", "أعمدة", "نوافير"], DashboardView.Read(arabic).Categories.Select(c => c.Name));

        (await _viewer.PostFormAsync("/language", arabic, ("language", "en"), ("returnUrl", "/"))).Dispose();
        var english = await _viewer.GetPageAsync("/");
        Assert.Matches("<html lang=\"en\" dir=\"ltr\"[ >]", english);
        Assert.Contains("<title>Dashboard — GeoAssets</title>", english);
        var seen = DashboardView.Read(english);
        Assert.Equal([("apple stands", 0), ("Bridges", 1), ("Zebra crossings", 0)], seen.Categories);
        Assert.Equal(["Good", "Needs maintenance", "Out of service"], seen.Statuses.Select(s => s.Name));
        Assert.DoesNotMatch("[؀-ۿ]", MarkupSkeleton.Element(english, "<section class=\"nds-content-section\" aria-labelledby=\"status-counts-title\"", "section"));
        Assert.DoesNotMatch("[؀-ۿ]", MarkupSkeleton.Element(english, "<section class=\"nds-content-section\" aria-labelledby=\"category-counts-title\"", "section"));
    }

    [Fact]
    public async Task TC58_An_empty_system_shows_zeros_and_says_that_there_are_no_categories()
    {
        var html = await _viewer.GetPageAsync("/");

        var seen = DashboardView.Read(html);
        Assert.Equal((0, 0), (seen.Total, seen.TableTotal));
        Assert.Equal([("بحالة جيدة", 0), ("يحتاج إلى صيانة", 0), ("خارج الخدمة", 0)], seen.Statuses);
        Assert.Empty(seen.Categories);
        Assert.Contains("لا توجد تصنيفات بعد.", html);
        (await _viewer.PostFormAsync("/language", html, ("language", "en"), ("returnUrl", "/"))).Dispose();
        Assert.Contains("No categories yet.", await _viewer.GetPageAsync("/"));
    }

    [Fact]
    public async Task TC58_A_category_name_is_shown_as_text()
    {
        await CategoryAsync("<b>نوافير</b>", "<b>Fountains</b>");

        var html = await _viewer.GetPageAsync("/");

        Assert.Contains("&lt;b&gt;نوافير&lt;/b&gt;", html);
        Assert.DoesNotContain("<b>نوافير", html);
    }

    private Task<int> CategoryAsync(string arabic, string english) => _app.QueryAsync(async db =>
    {
        var category = new Category { NameAr = arabic, NameEn = english };
        db.Categories.Add(category);
        await db.SaveChangesAsync(Cancel);
        return category.Id;
    });

    private Task<int> AddAsync(int category, params AssetStatus[] statuses) => _app.QueryAsync(db =>
    {
        foreach (var status in statuses)
        {
            var asset = MigratedDatabase.NewAsset(category);
            asset.Status = status;
            db.Assets.Add(asset);
        }

        return db.SaveChangesAsync(Cancel);
    });
}
