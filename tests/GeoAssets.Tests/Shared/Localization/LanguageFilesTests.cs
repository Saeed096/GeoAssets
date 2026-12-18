using System.Globalization;
using GeoAssets.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace GeoAssets.Tests.Shared.Localization;

/// <summary>
/// TC-08 — The missing-key check: every text exists in Arabic and English, in our resource files and in the NDS
/// word files; the check fails on a deliberately missing key (T-03; D-026; F-11.AC-05 partial; BR-22).
/// See docs/06-testing/TC-08-missing-key-check.md.
/// </summary>
[Trait("TC", "TC-08")]
public sealed class LanguageFilesTests(PostGisDatabase database)
{
    [Fact]
    public void TC08_Resource_files_have_every_key_in_Arabic_and_English()
    {
        Assert.Empty(LanguageFiles.CompareResx(LanguageFiles.ReadResx("ar"), LanguageFiles.ReadResx("en")));
    }

    [Fact]
    public void TC08_NDS_word_files_have_every_word_in_Arabic_and_English()
    {
        Assert.Empty(LanguageFiles.CompareNds(LanguageFiles.ReadNds("ar"), LanguageFiles.ReadNds("en")));
    }

    [Fact]
    public void TC08_Nds_keys_in_the_resource_files_are_the_NDS_words()
    {
        Assert.Empty(LanguageFiles.CompareNdsCopies(LanguageFiles.ReadResx("ar"), LanguageFiles.ReadNds("ar"), "ar"));
        Assert.Empty(LanguageFiles.CompareNdsCopies(LanguageFiles.ReadResx("en"), LanguageFiles.ReadNds("en"), "en"));
    }

    [Fact]
    public void TC08_The_check_fails_on_a_deliberately_missing_or_empty_key()
    {
        var arabic = LanguageFiles.ReadResx("ar");
        var english = LanguageFiles.ReadResx("en");

        var withoutKey = new Dictionary<string, string>(english);
        withoutKey.Remove("Shell.SignOut");
        Assert.Equal(["'Shell.SignOut' is in Arabic only"], LanguageFiles.CompareResx(arabic, withoutKey));

        var extraKey = new Dictionary<string, string>(arabic) { ["Assets.NewText"] = "نص جديد" };
        Assert.Equal(["'Assets.NewText' is in Arabic only"], LanguageFiles.CompareResx(extraKey, english));

        var emptyText = new Dictionary<string, string>(english) { ["Shell.SignOut"] = " " };
        Assert.Equal(["'Shell.SignOut' is empty in English"], LanguageFiles.CompareResx(arabic, emptyText));

        var ndsEnglish = LanguageFiles.ReadNds("en");
        ndsEnglish.Remove("form.clear_input");
        Assert.Equal(["NDS word 'form.clear_input' is in Arabic only"], LanguageFiles.CompareNds(LanguageFiles.ReadNds("ar"), ndsEnglish));

        var changedCopy = new Dictionary<string, string>(english) { ["Nds.form.clear_input"] = "Clear" };
        Assert.Equal(["'Nds.form.clear_input' (en) is 'Clear' but NDS says 'Clear input'"], LanguageFiles.CompareNdsCopies(changedCopy, LanguageFiles.ReadNds("en"), "en"));
    }

    [Fact]
    public async Task TC08_Framework_validation_messages_follow_the_language()
    {
        await using var app = await GeoAssetsAppFactory.CreateAsync(database);
        var messages = app.Services.GetRequiredService<IOptions<MvcOptions>>().Value.ModelBindingMessageProvider;

        var before = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ar");
            Assert.Equal("القيمة «abc» غير صحيحة للحقل «العدد».", messages.AttemptedValueIsInvalidAccessor("abc", "العدد"));
            Assert.Equal("هذه القيمة مطلوبة.", messages.MissingKeyOrValueAccessor());

            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
            Assert.Equal("The value \"abc\" is not valid for Count.", messages.AttemptedValueIsInvalidAccessor("abc", "Count"));
            Assert.Equal("Count must be a number.", messages.ValueMustBeANumberAccessor("Count"));
        }
        finally
        {
            CultureInfo.CurrentUICulture = before;
        }
    }
}
