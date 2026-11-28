using System.Net;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// A lane of hypothetical placements in a comparison (ADR 0028): the comparison of the Near East carries the
/// Shahnameh's placed birth of Rostam in a lane of its own, drawn apart from the lanes of history and said to be a
/// placement wherever it is read.
/// </summary>
public sealed class PlacementLaneTests(LibrarySite site) : IClassFixture<LibrarySite>
{
    private const string Address = "compare/near-east";

    [Fact]
    public async Task The_lane_of_placements_is_drawn_apart_and_says_what_it_holds()
    {
        var page = await site.Visitor().Get($"/en/{Address}");

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Contains("tl-hypothetical", page.Main, StringComparison.Ordinal);
        Assert.Contains("Hypothetical placements in time – not dates of history.", page.Text, StringComparison.Ordinal);
        Assert.Contains("A hatched lane holds hypothetical placements in time", page.Text, StringComparison.Ordinal);
        Assert.Contains("hypothetical placement, not a date of history", WebUtility.HtmlDecode(page.Main), StringComparison.Ordinal);
        Assert.Contains("Rostam is born", page.Text, StringComparison.Ordinal);
        Assert.Contains("An editorial working hypothesis of Dastan", page.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_persian_page_says_the_same()
    {
        var page = await site.Visitor().Get($"/fa/{Address}");

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Contains("tl-hypothetical", page.Main, StringComparison.Ordinal);
        Assert.Contains("جای‌گذاری‌های فرضی در زمان – نه تاریخ‌هایی از تاریخ.", page.Text, StringComparison.Ordinal);
        Assert.Contains("زادن رستم", page.Text, StringComparison.Ordinal);
        Assert.Contains("فرضی ویراستارانهٔ داستان", page.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_comparison_without_placements_has_no_hatched_lane_and_no_legend()
    {
        var page = await site.Visitor().Get("/en/compare/iran-and-rome");

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.DoesNotContain("tl-hypothetical", page.Main, StringComparison.Ordinal);
        Assert.DoesNotContain("A hatched lane", page.Text, StringComparison.Ordinal);
    }
}
