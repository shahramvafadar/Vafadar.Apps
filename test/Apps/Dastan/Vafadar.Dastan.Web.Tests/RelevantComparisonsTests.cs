namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// A collection offers the comparisons whose lanes name it (review F08, ADR 0033 §6), not every comparison of the
/// site; the others are one link away. Against the library of the repository.
/// </summary>
public sealed class RelevantComparisonsTests(LibrarySite site) : IClassFixture<LibrarySite>
{
    [Fact]
    public async Task A_land_offers_the_comparisons_that_name_it_and_a_story_none_but_the_way_to_all()
    {
        if (LibrarySite.Collections.Count == 0)
        {
            return;
        }

        var visitor = site.Visitor();
        var iran = await visitor.Get("/en/subject-ancient-iran");
        var story = await visitor.Get("/en/story-akvan");

        Assert.Contains("href=\"compare/iran-china-rome\"", iran.Html, StringComparison.Ordinal);
        Assert.Contains("href=\"compare/silk-road\"", iran.Html, StringComparison.Ordinal);
        Assert.DoesNotContain("href=\"compare/mediterranean\"", iran.Html, StringComparison.Ordinal);
        Assert.Contains("href=\"compare\"", iran.Html, StringComparison.Ordinal);

        Assert.DoesNotContain("href=\"compare/iran-china-rome\"", story.Html, StringComparison.Ordinal);
        Assert.Contains("href=\"compare\"", story.Html, StringComparison.Ordinal);
    }
}
