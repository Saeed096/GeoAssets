using System.Net;
using System.Security.Cryptography;
using System.Text;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GeoAssets.Tests.Shared.Layout;

/// <summary>
/// TC-04 — The app serves the NDS files from design-system/assets/ unchanged, the JS bundles are upstream's
/// files from commit 779e1b2, and every page loads them the D-024 way (T-02; F-12.AC-06, AC-07, partial).
/// See docs/06-testing/TC-04-nds-files-served-from-pinned-source.md.
/// </summary>
[Trait("TC", "TC-04")]
public sealed class NdsAssetsTests(PostGisDatabase database) : IAsyncLifetime
{
    /// <summary>Git blob hashes of upstream mazin-musleh/NDS-vanilla at 779e1b2 (also in design-system/README.md).</summary>
    private static readonly Dictionary<string, string> UpstreamBundles = new()
    {
        ["nds-main.min.js"] = "ffb71725e1fff58b6dfb52807d3561cd659ab5d3",
        ["nds-delegated.min.js"] = "9369ed383b7b6cb4b234898761900dbc0fab09fa",
        ["nds-extras.min.js"] = "52d544c571245e52e800657886c15e5db8830e65",
    };

    private static readonly string Assets = Path.Combine(RepositoryRoot.Path, "design-system", "assets");

    private GeoAssetsAppFactory _app = null!;

    public async ValueTask InitializeAsync() => _app = await GeoAssetsAppFactory.CreateAsync(database);

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    public static TheoryData<string> ServedFiles()
    {
        var data = new TheoryData<string> { "css/nds.css" };
        foreach (var folder in new[] { "fonts", "img", "i18n", "js" })
        {
            foreach (var file in Directory.GetFiles(Path.Combine(Assets, folder)).Order(StringComparer.Ordinal))
            {
                data.Add($"{folder}/{Path.GetFileName(file)}");
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(ServedFiles))]
    public async Task TC04_Nds_file_is_served_unchanged_from_the_design_system(string file)
    {
        var client = _app.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

        var response = await client.GetAsync("/lib/nds/" + file, TestContext.Current.CancellationToken);
        var served = await response.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(await File.ReadAllBytesAsync(Path.Combine(Assets, file), TestContext.Current.CancellationToken), served);
    }

    [Fact]
    public void TC04_Bundles_are_the_upstream_files_of_the_pinned_commit()
    {
        var readme = File.ReadAllText(Path.Combine(RepositoryRoot.Path, "design-system", "README.md"));
        Assert.Equal(UpstreamBundles.Keys.Order(), Directory.GetFiles(Path.Combine(Assets, "js")).Select(Path.GetFileName).Order());
        foreach (var (file, hash) in UpstreamBundles)
        {
            Assert.Equal(hash, GitBlobHash(Path.Combine(Assets, "js", file)));
            Assert.Contains(hash, readme);
        }
    }

    [Fact]
    public void TC04_Main_bundle_injects_only_bundles_that_are_present_or_opted_out()
    {
        // The loader injects these from nds-main.min.js's own folder (D-024). Cookies is switched off by
        // data-cookies-no-auto-open; the other leaf bundles load only when their component is on a page.
        var main = File.ReadAllText(Path.Combine(Assets, "js", "nds-main.min.js"));
        Assert.Contains("\"delegated\":{\"file\":\"nds-delegated.min.js\"", main);
        Assert.Contains("\"extras\":{\"file\":\"nds-extras.min.js\"", main);
    }

    [Fact]
    public async Task TC04_Every_page_loads_nds_css_and_the_main_bundle()
    {
        var html = await (await _app.SignedInAsync(UserRole.Viewer)).GetPageAsync("/");

        Assert.Contains("<link rel=\"stylesheet\" href=\"/lib/nds/css/nds.css\">", html);
        Assert.Contains("<script defer src=\"/lib/nds/js/nds-main.min.js\"></script>", html);
        // The NDS loader stamps these itself once the page is styled; the server must not (design-system skill).
        Assert.DoesNotContain("data-nds-loaded", html);
        Assert.DoesNotContain("data-nds-i18n", html);
        Assert.Contains("data-cookies-no-auto-open", html);
        // Only external scripts: NDS's main bundle and, since T-03, the language-switch helper (D-014).
        // Since T-07, signed-in pages also load the idle-session warning, and since T-18 the help for the keyboard (BUG-14, BUG-16).
        // No inline script, no prototype toggle script.
        Assert.Equal(
            ["<script defer src=\"/lib/nds/js/nds-main.min.js\">", "<script defer src=\"/js/language-switch.js\">", "<script defer src=\"/js/keyboard.js\">", "<script defer src=\"/js/session-timeout.js\" data-timeout=\"1800\" data-warn=\"300\">"],
            System.Text.RegularExpressions.Regex.Matches(html, "<script[^>]*>").Select(m => m.Value));
    }

    /// <summary>Git's object id of a file (line endings as stored by git: LF).</summary>
    private static string GitBlobHash(string path)
    {
        var content = File.ReadAllBytes(path);
        var normalized = Encoding.Latin1.GetBytes(Encoding.Latin1.GetString(content).Replace("\r\n", "\n", StringComparison.Ordinal));
        var header = Encoding.ASCII.GetBytes($"blob {normalized.Length}\0");
        return Convert.ToHexStringLower(SHA1.HashData([.. header, .. normalized]));
    }
}
