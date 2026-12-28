using GeoAssets.Web.Shared.Text;

namespace GeoAssets.Tests.Shared.Text;

/// <summary>TC-11 — Search normalization of asset names (T-04; BR-23 rules 1–5, 7, 8). See docs/06-testing/TC-11-search-normalization.md.</summary>
[Trait("TC", "TC-11")]
public sealed class SearchTextTests
{
    [Theory]
    [InlineData("أحمد", "احمد")] // rule 1
    [InlineData("إنارة", "اناره")] // rules 1 and 2
    [InlineData("آبار", "ابار")] // rule 1
    [InlineData("ا\u0654حمد", "احمد")] // rule 1: alef + combining hamza
    [InlineData("مدرسة", "مدرسه")] // rule 2
    [InlineData("مدرسة البنات", "مدرسه البنات")] // rule 2, at the end of a word inside the name
    [InlineData("(مدرسة)", "(مدرسه)")] // rule 2, before punctuation
    [InlineData("مبنى", "مبني")] // rule 3
    [InlineData("مَدْرَسَةٌ", "مدرسه")] // rules 2 and 4: the mark after the last letter does not hide it
    [InlineData("مـــدرســة", "مدرسه")] // rules 2 and 5
    [InlineData("  حديقة \t  الملك\u00A0فهد ", "حديقه الملك فهد")] // rule 7
    [InlineData("King PARK", "king park")] // rule 8
    [InlineData("مؤسسة", "مؤسسه")] // hamza on waw is not in the rules
    [InlineData("عمود 12-ب", "عمود 12-ب")]
    [InlineData("", "")]
    [InlineData(" \u0640\u064E ", "")]
    public void TC11_Name_is_normalized_by_the_BR23_rules(string typed, string expected) =>
        Assert.Equal(expected, SearchText.Normalize(typed));

    [Fact]
    public void TC11_Null_gives_an_empty_text() => Assert.Equal("", SearchText.Normalize(null));

    [Theory]
    [InlineData("مَدْرَسَة أُمّ القُرى الـثـانـويـة")]
    [InlineData("King Park")]
    public void TC11_Normalizing_twice_changes_nothing(string typed)
    {
        var once = SearchText.Normalize(typed);

        Assert.Equal(once, SearchText.Normalize(once));
    }
}
