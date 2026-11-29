using System.Text.RegularExpressions;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// The search of many collections answers a page at a time (review F11): at most twenty hits on a page, the same
/// order every time, the question kept in the address of the next page, and no hit on two pages. Against the
/// library of the repository.
/// </summary>
public sealed class BoundedSearchTests(LibrarySite site) : IClassFixture<LibrarySite>
{
    private static List<string> Hits(Page page) =>
        [.. Regex.Matches(page.Html, "<li class=\"card\">\\s*<h3><a href=\"([^\"]+/entity/[^\"]+)\"").Select(found => found.Groups[1].Value)];

    [Fact]
    public async Task A_long_answer_comes_in_pages_of_one_order_without_a_hit_twice()
    {
        if (LibrarySite.Collections.Count == 0)
        {
            return;
        }

        var visitor = site.Visitor();
        var first = await visitor.Get("/en/search?q=king");
        var again = await visitor.Get("/en/search?q=king");
        var second = await visitor.Get("/en/search?q=king&page=2");

        Assert.InRange(Hits(first).Count, 1, 20);
        Assert.Equal(Hits(first), Hits(again));
        Assert.Contains("search?q=king&amp;page=2", first.Html, StringComparison.Ordinal);
        Assert.NotEmpty(Hits(second));
        Assert.Empty(Hits(first).Intersect(Hits(second)));
        Assert.Contains("search?q=king", second.Html, StringComparison.Ordinal);

        // A page beyond the last is the last page, not an empty one.
        Assert.NotEmpty(Hits(await visitor.Get("/en/search?q=king&page=999")));
    }
}
