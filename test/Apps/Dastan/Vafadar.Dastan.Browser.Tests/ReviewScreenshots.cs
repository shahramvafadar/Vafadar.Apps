using Microsoft.Playwright;

namespace Vafadar.Dastan.Browser.Tests;

/// <summary>
/// Pictures of the changed pages for somebody to look at (review of 2026-11-28): the start, the library, a story at
/// the reading boundary, a collection with its comparisons and the picker of names, in Persian and English, at the
/// width of a phone and of a desk. It runs only when DASTAN_SCREENSHOTS names a folder; it asserts only that each
/// page fits its window, and is no substitute for a person looking.
/// </summary>
public sealed class ReviewScreenshots(LibraryBrowserSite site) : IClassFixture<LibraryBrowserSite>
{
    public static TheoryData<string, int> Views => new() { { "en", 375 }, { "fa", 375 }, { "en", 1280 }, { "fa", 1280 }, { "en", 1920 }, { "fa", 1920 } };

    [Theory]
    [MemberData(nameof(Views))]
    public async Task The_changed_pages_are_photographed(string language, int width)
    {
        if (Environment.GetEnvironmentVariable("DASTAN_SCREENSHOTS") is not { Length: > 0 } folder || !LibraryBrowserSite.HasCollections)
        {
            return;
        }

        Directory.CreateDirectory(folder);
        var page = await site.Visitor(width, graph: true);
        var pages = new (string Name, string Address)[]
        {
            ("start", $"/{language}/"),
            ("library", $"/{language}/library"),
            ("library-history", $"/{language}/library?topic=history"),
            ("library-cosmos", $"/{language}/library?topic=cosmos"),
            ("story-boundary", $"/{language}/story-rostam-sohrab/story?step=99#reading"),
            ("iran", $"/{language}/subject-ancient-iran"),
            ("compare-pick", $"/{language}/compare#choose"),
            ("iran-china-rome", $"/{language}/compare/iran-china-rome?from=-200&to=700"),
            ("iran-china-rome-chosen", $"/{language}/compare/iran-china-rome?from=-200&to=700&item=roman-republic#comparison-detail"),
            ("story-step", $"/{language}/story-rostam-sohrab/story?step=2#reading"),
            ("story-list", $"/{language}/story-rostam-sohrab/story"),
            ("collection", $"/{language}/story-rostam-sohrab"),
            ("entity", $"/{language}/story-rostam-sohrab/entity/character-rostam"),
            ("gallery", $"/{language}/story-reign-bahram-v/gallery"),
            ("timeline", $"/{language}/subject-ancient-iran/timeline"),
            ("places", $"/{language}/subject-ancient-iran/places"),
            ("evidence", $"/{language}/story-rostam-sohrab/evidence/entity/character-rostam"),
            ("search", $"/{language}/search?q=rostam"),
            ("terms", $"/{language}/terms"),
        };
        foreach (var (name, address) in pages)
        {
            await page.GotoAsync(address);
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await page.ScreenshotAsync(new PageScreenshotOptions { Path = Path.Combine(folder, $"{name}-{language}-{width}.png"), FullPage = true });
            Assert.False(await page.EvaluateAsync<bool>("() => document.documentElement.scrollWidth > window.innerWidth"), $"{address} at {width}: {await page.EvaluateAsync<string>(BrowserSite.WiderThanPage)}");
        }

        // The controls of the head, open (D-109): the menu of a phone, the private space of a wide window.
        await page.GotoAsync($"/{language}/");
        await page.Locator(width <= 640 ? "details.site-menu > summary" : "details.site-space > summary").ClickAsync();
        await page.ScreenshotAsync(new PageScreenshotOptions { Path = Path.Combine(folder, $"head-open-{language}-{width}.png") });
    }

    public static TheoryData<string, int> DarkViews => new() { { "en", 375 }, { "fa", 375 }, { "en", 1280 }, { "fa", 1280 } };

    /// <summary>
    /// The journeys of the execution matrix of the UI handoff v1 (its checklist, 2026-12-01) in the dark theme: the
    /// light pictures above cover the light theme.
    /// </summary>
    [Theory]
    [MemberData(nameof(DarkViews))]
    public async Task The_journeys_of_the_handoff_are_photographed_dark(string language, int width)
    {
        if (Environment.GetEnvironmentVariable("DASTAN_SCREENSHOTS") is not { Length: > 0 } folder || !LibraryBrowserSite.HasCollections)
        {
            return;
        }

        Directory.CreateDirectory(folder);
        var page = await site.Visitor(width, dark: true, graph: true);
        var pages = new (string Name, string Address)[]
        {
            ("start", $"/{language}/"),
            ("library", $"/{language}/library?topic=history"),
            ("entity", $"/{language}/story-rostam-sohrab/entity/character-rostam"),
            ("family", $"/{language}/story-rostam-sohrab/entity/character-rostam/family"),
            ("iran-china-rome-chosen", $"/{language}/compare/iran-china-rome?from=-200&to=700&item=roman-republic#comparison-detail"),
            ("gallery", $"/{language}/story-reign-bahram-v/gallery"),
            ("evidence", $"/{language}/story-rostam-sohrab/evidence/entity/character-rostam"),
            ("unknown", $"/{language}/story-rostam-sohrab/entity/character-nobody"),
        };
        foreach (var (name, address) in pages)
        {
            await page.GotoAsync(address);
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await page.ScreenshotAsync(new PageScreenshotOptions { Path = Path.Combine(folder, $"dark-{name}-{language}-{width}.png"), FullPage = true });
            Assert.False(await page.EvaluateAsync<bool>("() => document.documentElement.scrollWidth > window.innerWidth"), $"{address} at {width}: {await page.EvaluateAsync<string>(BrowserSite.WiderThanPage)}");
        }
    }
}
