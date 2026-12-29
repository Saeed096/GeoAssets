using System.Net;
using System.Text.RegularExpressions;
using GeoAssets.Tests.Infrastructure;
using GeoAssets.Web.Shared.Data.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GeoAssets.Tests.Features.Account;

/// <summary>
/// TC-79 and TC-80 — Security headers on every answer (BUG-20), a null character is wrong input (BUG-22), a method without an action
/// opens no page (BUG-23), and only the names of this system are answered (BUG-24, T-21). T-19; F-13.AC-06, F-13.AC-07.
/// See docs/06-testing/TC-79-crafted-requests.md and TC-80-headers-session-and-tls.md.
/// </summary>
public sealed class HardeningTests(MigratedDatabase data) : IClassFixture<MigratedDatabase>
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    private static void AssertHeaders(HttpResponseMessage response, string what)
    {
        string Header(string name) => response.Headers.TryGetValues(name, out var values) ? string.Join("|", values) : "";
        var policy = Header("Content-Security-Policy").Split("; ");
        Assert.True(policy.Contains("default-src 'self'") && policy.Contains("frame-ancestors 'none'") && policy.Contains("object-src 'none'"), $"{what}: {string.Join("; ", policy)}");
        Assert.DoesNotContain(policy, p => p.StartsWith("script-src", StringComparison.Ordinal)); // scripts only from the system itself
        Assert.True(Header("X-Content-Type-Options") == "nosniff", what);
        Assert.True(Header("Referrer-Policy") == "same-origin", what);
    }

    [Fact]
    [Trait("TC", "TC-80")]
    public async Task TC80_Every_kind_of_answer_has_the_security_headers()
    {
        var guest = data.App.Browser();
        var admin = await data.App.SignedInAsync(UserRole.Administrator);
        foreach (var (browser, address, status) in new[]
        {
            (guest, "/sign-in", HttpStatusCode.OK), (guest, "/assets", HttpStatusCode.Redirect), (guest, "/css/assets.css", HttpStatusCode.OK),
            (admin, "/", HttpStatusCode.OK), (admin, "/assets/new", HttpStatusCode.OK), (admin, "/api/assets/points", HttpStatusCode.OK),
            (admin, "/no-such-page", HttpStatusCode.NotFound),
        })
        {
            using var response = await browser.GetAsync(address, Cancel);
            Assert.True(response.StatusCode == status, $"{address}: {response.StatusCode}");
            AssertHeaders(response, address);
        }
    }

    /// <summary>The value comes from the compose file, so the test proves the setting that is really used (D-042).</summary>
    [Theory]
    [Trait("TC", "TC-80")]
    [InlineData(null, new[] { "localhost", "127.0.0.1" }, new[] { "192.0.2.10", "other.example" })]
    [InlineData("demo.example;192.0.2.10", new[] { "localhost", "127.0.0.1", "demo.example", "192.0.2.10" }, new[] { "192.0.2.11", "other.example", "x.demo.example" })]
    public async Task TC80_Only_the_names_of_this_system_are_answered(string? setting, string[] own, string[] foreign)
    {
        var compose = await File.ReadAllTextAsync(Path.Combine(RepositoryRoot.Path, "deploy", "docker-compose.yml"), Cancel);
        var line = Regex.Match(compose, @"^\s+AllowedHosts: (\S+)\s*$", RegexOptions.Multiline);
        Assert.True(line.Success, "deploy/docker-compose.yml does not set AllowedHosts");
        var allowed = line.Groups[1].Value.Replace("${GEOASSETS_HOST:-localhost}", setting ?? "localhost", StringComparison.Ordinal);
        await using var app = data.App.WithWebHostBuilder(builder => builder.UseSetting("AllowedHosts", allowed));

        async Task<HttpResponseMessage> OpenAsync(string host)
        {
            using var browser = app.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri($"http://{host}"), AllowAutoRedirect = false });
            return await browser.GetAsync("/", Cancel);
        }

        foreach (var host in own)
        {
            using var response = await OpenAsync(host);
            Assert.True(response.StatusCode == HttpStatusCode.TemporaryRedirect, $"{host}: {response.StatusCode}");
            Assert.Equal($"https://{host}/", response.Headers.Location?.ToString());
        }

        foreach (var host in foreign)
        {
            using var response = await OpenAsync(host);
            Assert.True(response.StatusCode == HttpStatusCode.BadRequest, $"{host}: {response.StatusCode}");
            Assert.Null(response.Headers.Location);
        }
    }

    [Fact]
    [Trait("TC", "TC-79")]
    public async Task TC79_A_null_character_in_a_form_is_refused_as_wrong_input()
    {
        var guest = data.App.Browser();
        var admin = await data.App.SignedInAsync(UserRole.Administrator);
        foreach (var (browser, address, field) in new[] { (guest, "/sign-in", "username"), (admin, "/categories/new", "NameAr"), (admin, "/assets/new", "Name") })
        {
            // As multipart: the same form sent url-encoded is refused by the framework.
            using var form = new MultipartFormDataContent
            {
                { new StringContent(TestUsers.AntiforgeryToken(await browser.GetPageAsync(address))), "__RequestVerificationToken" },
                { new StringContent("a\0b"), field },
                { new StringContent("Some-Password-1"), "password" },
            };
            using var response = await browser.PostAsync(address, form, Cancel);
            Assert.True(response.StatusCode == HttpStatusCode.BadRequest, $"{address}: {response.StatusCode}");
            Assert.Contains("تعذّر إرسال النموذج", await response.Content.ReadAsStringAsync(Cancel)); // the page of the system, not an empty one
        }
    }

    [Fact]
    [Trait("TC", "TC-79")]
    public async Task TC79_A_method_that_a_page_has_no_action_for_is_refused()
    {
        var admin = await data.App.SignedInAsync(UserRole.Administrator);
        var token = TestUsers.AntiforgeryToken(await admin.GetPageAsync("/"));
        foreach (var (method, address) in new[] { ("PUT", "/users"), ("PUT", "/"), ("DELETE", "/assets"), ("POST", "/assets"), ("PUT", "/assets/new") })
        {
            using var request = new HttpRequestMessage(new HttpMethod(method), address);
            request.Headers.Add("RequestVerificationToken", token);
            using var response = await admin.SendAsync(request, Cancel);
            Assert.True(response.StatusCode == HttpStatusCode.MethodNotAllowed, $"{method} {address}: {response.StatusCode}");
        }
    }
}
