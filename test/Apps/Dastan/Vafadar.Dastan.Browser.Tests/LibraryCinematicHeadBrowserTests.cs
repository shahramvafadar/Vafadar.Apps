using System.Globalization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Playwright;

namespace Vafadar.Dastan.Browser.Tests;

/// <summary>
/// The published revisions of the library (D-104) as the public gets them: the paintings of the museum are shown to
/// the public, not in a local demonstration of the working files of the editors.
/// </summary>
public sealed class ReleaseBrowserSite : BrowserSite
{
    /// <summary>Gets the folder of the published revisions in the repository.</summary>
    public static string Folder { get; } = Path.GetFullPath(Path.Combine(LibraryBrowserSite.Library, "..", "published"));

    /// <inheritdoc />
    protected override void Settings(IWebHostBuilder builder)
    {
        builder.UseSetting("Dastan:Content", Folder);
        builder.UseSetting("Dastan:Sample", string.Empty);
        builder.UseSetting("Dastan:Audience", "Public");
    }
}

/// <summary>
/// The ten persons of the library who open with their painting across the page (R09, D-116): each page has the wide
/// head with its own painting and band, loaded and readable, from the reading stage of its painting on; before that
/// stage the page has the ordinary head, so that the painting gives nothing away.
/// </summary>
public sealed class LibraryCinematicHeadBrowserTests(ReleaseBrowserSite site) : IClassFixture<ReleaseBrowserSite>
{
    private static async Task<IPage> Person(ReleaseBrowserSite site, string story, string person, int stage, int width)
    {
        var page = await site.Visitor(width: width);
        await page.GotoAsync($"/fa/{story}");
        var address = new Uri(page.Url).GetLeftPart(UriPartial.Authority) + "/";
        await page.Context.AddCookiesAsync([new Cookie { Name = $"dastan.reading.{story}", Value = stage.ToString(CultureInfo.InvariantCulture), Url = address }]);
        await page.GotoAsync($"/fa/{story}/entity/{person}");
        return page;
    }

    [Theory]
    [InlineData("story-rostam-sohrab", "character-rostam", "media-met-452419", 65, 0)]
    [InlineData("story-reign-bahram-v", "character-bahram-v", "media-met-451411", 30, 0)]
    [InlineData("story-zal-rudabeh", "character-zal", "media-met-449008", 70, 0)]
    [InlineData("story-zal-rudabeh", "character-simorgh", "media-met-452041", 70, 0)]
    [InlineData("story-siavash", "character-siavash", "media-met-450576", 50, 1)]
    [InlineData("story-siavash", "character-kay-kavus", "media-met-452129", 45, 1)]
    [InlineData("story-bizhan-manizheh", "character-bizhan", "media-met-448280", 5, 0)]
    [InlineData("story-great-war", "character-kay-khosrow", "media-met-449004", 25, 0)]
    [InlineData("story-rostam-esfandiar", "character-esfandiar", "media-met-448279", 50, 2)]
    [InlineData("story-chess", "character-bozorgmehr", "media-met-452180", 50, 2)]
    public async Task A_chosen_person_opens_with_its_painting(string story, string person, string picture, int band, int stage)
    {
        Assert.SkipUnless(Directory.Exists(Path.Combine(ReleaseBrowserSite.Folder, "samples")), "The published library is not here.");
        var page = await Person(site, story, person, stage, 1280);

        var head = page.Locator($"header.identity.cinematic .cinematic-picture.band-{band}");
        Assert.Equal(1, await head.CountAsync());
        var image = head.Locator("img");
        Assert.Contains(picture, await image.GetAttributeAsync("src") ?? string.Empty);
        await image.EvaluateAsync("image => image.complete || new Promise(done => image.onload = done)");
        Assert.True(await image.EvaluateAsync<int>("image => image.naturalWidth") > 0, "The painting did not load.");
        Assert.Equal("rgb(255, 255, 255)", await page.Locator("header.identity.cinematic h1").EvaluateAsync<string>("name => getComputedStyle(name).color"));
        Assert.False(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth > window.innerWidth"));
        if (Environment.GetEnvironmentVariable("DASTAN_SCREENSHOTS") is { Length: > 0 } folder)
        {
            Directory.CreateDirectory(folder);
            await page.ScreenshotAsync(new() { Path = Path.Combine(folder, $"wide-head-{person}-1280.png") });
            var phone = await Person(site, story, person, stage, 375);
            await phone.Locator(".cinematic-picture img").EvaluateAsync("image => image.complete || new Promise(done => image.onload = done)");
            await phone.ScreenshotAsync(new() { Path = Path.Combine(folder, $"wide-head-{person}-375.png") });
        }

        if (stage > 0)
        {
            var earlier = await Person(site, story, person, stage - 1, 1280);
            Assert.Equal(0, await earlier.Locator("header.identity.cinematic").CountAsync());
            Assert.DoesNotContain(picture, await earlier.ContentAsync());
        }
    }
}
