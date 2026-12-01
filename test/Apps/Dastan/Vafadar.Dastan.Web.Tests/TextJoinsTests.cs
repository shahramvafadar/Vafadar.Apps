using System.Net;
using System.Text.RegularExpressions;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// Where two texts of a page meet (D-113): the blanks between them are in the page, a list of sources is a list,
/// and what a visitor typed does not reorder the sentence it is written into. Each case was seen broken in the
/// review of 2026-12-01: a text of blanks alone between two elements is left out of a page by the framework.
/// </summary>
public sealed class TextJoinsTests(DemoSite site) : IClassFixture<DemoSite>
{
    private const string Story = "story-rostam-sohrab";

    private static readonly string Web = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..", "..", "src", "Apps", "Dastan", "Vafadar.Dastan.Web"));

    [Fact]
    public async Task The_words_that_an_empty_place_is_no_fault_follow_the_sentence_with_a_blank()
    {
        var visitor = site.Visitor();
        await visitor.ReadTo(2);

        var page = await visitor.Get($"/en/{Story}/entity/place-zabul/connections");

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Matches(@"show\.(<[^>]+>)*\s+This is no fault", page.Main);
    }

    [Fact]
    public async Task The_sources_of_what_is_chosen_on_a_chart_are_one_a_line()
    {
        // The Roman republic of the library has three sources; the sample states none.
        if (LibrarySite.Collections.Count == 0)
        {
            return;
        }

        using var library = new LibrarySite();
        var page = await library.Visitor().Get("/fa/compare/iran-china-rome?item=roman-republic");
        var panel = ComparisonDetailTests.Panel(page);

        var list = Regex.Match(panel, "<ul class=\"cited\">(.*?)</ul>", RegexOptions.Singleline);
        Assert.True(list.Success, panel);
        // Each title is an item of its own: no two links of sources stand in one item.
        Assert.All(Regex.Matches(list.Groups[1].Value, "<li>(.*?)</li>", RegexOptions.Singleline), item => Assert.Single(Regex.Matches(item.Value, "<a ")));
    }

    [Fact]
    public void Every_custom_property_the_style_sheet_uses_is_defined()
    {
        // A value that is not defined makes its declaration void – a gap of nothing, as between the chart and its
        // panel (D-111, seen 2026-12-01). A property set by a class (the colour of a lane) is defined there.
        var sheets = new[] { Path.Combine(Web, "wwwroot", "app.css"), Path.Combine(Web, "..", "..", "..", "Libraries", "Vafadar.Web", "wwwroot", "vafadar.css") }
            .Select(File.ReadAllText).ToArray();
        var defined = sheets.SelectMany(sheet => Regex.Matches(sheet, @"(--[a-z0-9-]+)\s*:").Select(match => match.Groups[1].Value)).ToHashSet(StringComparer.Ordinal);
        var used = Regex.Matches(sheets[0], @"var\((--[a-z0-9-]+)(\s*\))").Select(match => match.Groups[1].Value).Distinct(StringComparer.Ordinal);

        Assert.All(used, name => Assert.Contains(name, defined));
    }

    [Theory]
    [InlineData("en", "Found for “\u2068rost\u2069”:")]
    [InlineData("fa", "یافته‌ها برای «\u2068rost\u2069»:")]
    public async Task What_a_visitor_searched_for_is_isolated_in_the_sentence_that_names_it(string language, string said)
    {
        var page = await site.Visitor().Get($"/{language}/{Story}/search?q=rost");

        Assert.Contains(said, WebUtility.HtmlDecode(page.Main), StringComparison.Ordinal);
    }
}
