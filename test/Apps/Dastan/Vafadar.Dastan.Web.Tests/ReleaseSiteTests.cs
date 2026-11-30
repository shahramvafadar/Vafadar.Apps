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

        // A collection corrected after the first release names its own, later revision (2026-11-30).
        var corrected = await site.Visitor().Get("/en/subject-ford-motor-company");
        Assert.Equal(HttpStatusCode.OK, corrected.Status);
        Assert.Contains("revision 2", corrected.Html, StringComparison.OrdinalIgnoreCase);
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
}
