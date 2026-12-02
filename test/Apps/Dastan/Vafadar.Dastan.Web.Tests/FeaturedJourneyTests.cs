using System.Net;
using System.Text.RegularExpressions;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// The story to begin with on the start (D-110): one story, with a picture of its own collection where it has one
/// and words alone where it has none, and one main action in the warm colour that opens it at its first step.
/// </summary>
public sealed class FeaturedJourneyTests : IClassFixture<LibrarySite>
{
    private const string Section = "<section class=\"featured-journey[^\"]*\".*?</section>";

    private readonly LibrarySite _site;

    public FeaturedJourneyTests(LibrarySite site) => _site = site;

    [Theory]
    [InlineData("en")]
    [InlineData("fa")]
    public async Task The_start_has_one_story_to_begin_with_and_its_one_warm_action_opens_its_first_step(string language)
    {
        if (LibrarySite.Collections.Count == 0)
        {
            return;
        }

        var page = await _site.Visitor().Get($"/{language}/");
        Assert.Equal(HttpStatusCode.OK, page.Status);
        var journey = Assert.Single(Regex.Matches(page.Main, Section, RegexOptions.Singleline)).Value;

        // A local demonstration shows none of the museum pictures, but the project's own pictures of the persons
        // (D-123): the story to begin with shows one of those, never a museum painting.
        Assert.Contains("<figure", journey, StringComparison.Ordinal);
        Assert.Matches("<img[^>]+src=\"[^\"]*media-dastan-head-", journey);
        Assert.DoesNotContain("media-met-", journey, StringComparison.Ordinal);

        // One action of the page is warm, and it is this one: it opens the story at its first step.
        Assert.Single(Regex.Matches(page.Main, "class=\"action warm\""));
        Assert.Matches("<a class=\"action warm\" href=\"[^\"]+\\?step=1#reading\">", journey);
        Assert.Matches("<h2 id=\"featured-journey\"><a href=\"[^\"]+\\?step=1#reading\">", journey);
    }

    [Fact]
    public async Task On_the_public_site_the_story_to_begin_with_has_a_described_picture_of_its_own_collection()
    {
        if (!Directory.Exists(Path.Combine(ReleaseSite.Folder, "samples")))
        {
            return;
        }

        using var site = new ReleaseSite();
        var page = await site.Visitor().Get("/en/");
        var journey = Regex.Match(page.Main, Section, RegexOptions.Singleline).Value;

        Assert.Matches("<figure class=\"featured-picture\"><img src=\"[^\"]+\"[^>]* alt=\"[^\"]+\"", journey);
        Assert.Contains("class=\"action warm\"", journey, StringComparison.Ordinal);

        // D-124: the project's own picture first, and the way in by pictures shows another one than the story.
        var featured = Regex.Match(journey, "<img src=\"([^\"]+)\"").Groups[1].Value;
        Assert.Contains("media-dastan-head-", featured, StringComparison.Ordinal);
        var ways = Regex.Match(page.Main, "<section class=\"ways-in\".*?</section>", RegexOptions.Singleline).Value;
        var other = Regex.Match(ways, "<img src=\"([^\"]+)\"").Groups[1].Value;
        Assert.NotEmpty(other);
        Assert.NotEqual(featured, other);
    }
}
