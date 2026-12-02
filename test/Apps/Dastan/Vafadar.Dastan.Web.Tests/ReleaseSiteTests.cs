using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Vafadar.Dastan.Data;
using Vafadar.Dastan.Web.Site;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// The published revisions of the library (`src/Apps/Dastan/published`, decision D-104): a site in the settings of
/// the public, given that folder, starts with every collection and comparison of the library and shows them to
/// everybody – each page names the revision, none says "local demonstration".
/// </summary>
public sealed class ReleaseSite : DemoSite
{
    /// <summary>Gets the folder of the published revisions in the repository.</summary>
    public static string Folder { get; } = Path.GetFullPath(Path.Combine(LibrarySite.Library, "..", "published"));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Production");
        builder.UseSetting("Dastan:Content", Folder);
        builder.UseSetting("Dastan:Sample", string.Empty);
    }
}

/// <summary>The released library, as the public gets it.</summary>
public sealed class ReleaseSiteTests
{
    [Theory]
    [InlineData("en")]
    [InlineData("fa")]
    public async Task Every_collection_and_comparison_of_the_library_is_shown_to_everybody(string language)
    {
        if (!Directory.Exists(Path.Combine(ReleaseSite.Folder, "samples")))
        {
            return;
        }

        using var site = new ReleaseSite();
        var visitor = site.Visitor();
        var library = site.Services.GetRequiredService<DastanLibrary>();

        // Every collection of the working files has its revision, and nothing more.
        Assert.Equal(LibrarySite.Collections.Count, library.Collections.Length);
        Assert.Equal(Directory.EnumerateFiles(Path.Combine(LibrarySite.Library, "comparisons"), "*.json").Count(file => !Path.GetFileNameWithoutExtension(file).Contains('.', StringComparison.Ordinal)), library.Comparisons.Length);

        foreach (var collection in library.Collections.Select(each => each.Collection))
        {
            var page = await visitor.Get($"/{language}/{collection}");
            Assert.True(page.Status == HttpStatusCode.OK, $"{collection} answered {(int)page.Status}.");
            Assert.DoesNotContain("noindex", page.Html, StringComparison.Ordinal);
        }

        foreach (var comparison in library.Comparisons)
        {
            var page = await visitor.Get($"/{language}/compare/{comparison.Id}");
            Assert.True(page.Status == HttpStatusCode.OK, $"compare/{comparison.Id} answered {(int)page.Status}.");
        }

        var start = await visitor.Get($"/{language}/library");
        Assert.Equal(HttpStatusCode.OK, start.Status);
    }

    [Fact]
    public async Task A_released_page_names_its_revision_and_is_no_demonstration()
    {
        if (!Directory.Exists(Path.Combine(ReleaseSite.Folder, "samples")))
        {
            return;
        }

        using var site = new ReleaseSite();
        var page = await site.Visitor().Get("/en/subject-rostam-and-sohrab");
        if (page.Status == HttpStatusCode.NotFound)
        {
            var library = site.Services.GetRequiredService<DastanLibrary>();
            page = await site.Visitor().Get($"/en/{library.Collections[0].Collection}");
        }

        Assert.Equal(HttpStatusCode.OK, page.Status);
        // Revision 1, or a later one where the collection was corrected after the first release.
        Assert.Matches("(?i)revision [1-9]", page.Html);
        Assert.DoesNotContain("local demonstration", page.Html, StringComparison.OrdinalIgnoreCase);

        // A collection corrected after the first release names its own, later revision (2026-11-30; 3 since D-109).
        var corrected = await site.Visitor().Get("/en/subject-ford-motor-company");
        Assert.Equal(HttpStatusCode.OK, corrected.Status);
        Assert.Matches("(?i)revision ([2-9]|[1-9][0-9])", corrected.Html);
    }

    [Fact]
    public async Task A_painting_of_the_museum_is_shown_to_everybody_with_its_description()
    {
        // D-107: the pictures of the Metropolitan Museum with verified open access are taken in and shown; a folio
        // without a painting stays a reference.
        if (!Directory.Exists(Path.Combine(ReleaseSite.Folder, "samples")))
        {
            return;
        }

        using var site = new ReleaseSite();
        var painting = await site.Visitor().Get("/en/story-reign-bahram-v/media/media-met-451411");
        Assert.Equal(HttpStatusCode.OK, painting.Status);
        var image = System.Text.RegularExpressions.Regex.Match(painting.Html, "<img src=\"([^\"]*media-met-451411/file)\"");
        Assert.True(image.Success);
        Assert.Contains("rides a camel", painting.Html, StringComparison.Ordinal);

        var address = System.Net.WebUtility.HtmlDecode(image.Groups[1].Value);
        var picture = await site.Visitor().Get(address.StartsWith('/') ? address : $"/en/{address}");
        Assert.Equal(HttpStatusCode.OK, picture.Status);
    }

    [Theory]
    [InlineData("en", "Artwork made long after the story", "Explanatory diagram made today")]
    [InlineData("fa", "اثری هنری که مدت‌ها پس از قصه ساخته شده", null)]
    public async Task A_shown_picture_says_on_its_page_and_in_its_gallery_what_kind_of_picture_it_is(string language, string artwork, string? diagram)
    {
        // Checklist of the UI handoff v1: later depictions and diagrams of today are labelled on the page a visitor
        // sees, not only in the data – the painting a museum holds, in the gallery and on its own page, and a map
        // of the project's own.
        if (!Directory.Exists(Path.Combine(ReleaseSite.Folder, "samples")))
        {
            return;
        }

        using var site = new ReleaseSite();
        var visitor = site.Visitor();
        foreach (var address in new[] { $"/{language}/story-reign-bahram-v/media/media-met-451411", $"/{language}/story-reign-bahram-v/gallery" })
        {
            var page = await visitor.Get(address);
            Assert.Equal(HttpStatusCode.OK, page.Status);
            Assert.Contains(artwork, System.Net.WebUtility.HtmlDecode(page.Html), StringComparison.Ordinal);
        }

        if (diagram is not null)
        {
            var map = await visitor.Get($"/{language}/subject-ancient-anatolia/media/media-dastan-map-ancient-anatolia");
            Assert.Equal(HttpStatusCode.OK, map.Status);
            Assert.Contains(diagram, map.Html, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("en", "Rostam saw that he was in the grip of a contrary demon")]
    [InlineData("fa", "رستم دید که در چنگ دیوی واژگونه‌کار گرفتار است")]
    public async Task A_step_read_on_its_own_is_told_in_full_and_a_painting_of_a_museum_stays_in_its_gallery(string language, string begins)
    {
        // D-108: a step is told in several paragraphs. Beside it stands only an illustration of the project's own –
        // the owner has the stories illustrated later – so the painting of the museum that shows Rostam thrown into
        // the sea is not put beside the fourth step; the reader reads that far.
        if (!Directory.Exists(Path.Combine(ReleaseSite.Folder, "samples")))
        {
            return;
        }

        using var site = new ReleaseSite();
        var visitor = site.Visitor();
        await visitor.Post("/preferences/reading", $"/{language}/story-akvan/story", ("collection", "story-akvan"), ("level", "3"), ("returnUrl", $"/{language}/story-akvan/story?step=4"));
        var step = await visitor.Get($"/{language}/story-akvan/story?step=4");

        Assert.Equal(HttpStatusCode.OK, step.Status);
        Assert.DoesNotContain("reader-picture", step.Html, StringComparison.Ordinal);
        var telling = System.Text.RegularExpressions.Regex.Match(step.Html, "<div class=\"telling\"[^>]*>(.*?)</div>", System.Text.RegularExpressions.RegexOptions.Singleline);
        Assert.True(telling.Success);
        Assert.True(System.Text.RegularExpressions.Regex.Matches(telling.Groups[1].Value, "<p>").Count >= 2);
        Assert.Contains(begins, System.Net.WebUtility.HtmlDecode(telling.Groups[1].Value), StringComparison.Ordinal);
    }
}
