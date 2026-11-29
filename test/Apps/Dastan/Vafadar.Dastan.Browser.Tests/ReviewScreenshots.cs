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
    public static TheoryData<string, int> Views => new() { { "en", 375 }, { "fa", 375 }, { "en", 1280 }, { "fa", 1280 } };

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
            ("story-boundary", $"/{language}/story-rostam-sohrab/story?step=99#reading"),
            ("iran", $"/{language}/subject-ancient-iran"),
            ("compare-pick", $"/{language}/compare#choose"),
            ("iran-china-rome", $"/{language}/compare/iran-china-rome?from=-200&to=700"),
        };
        foreach (var (name, address) in pages)
        {
            await page.GotoAsync(address);
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await page.ScreenshotAsync(new PageScreenshotOptions { Path = Path.Combine(folder, $"{name}-{language}-{width}.png"), FullPage = name is "start" or "library" });
            Assert.False(await page.EvaluateAsync<bool>("() => document.documentElement.scrollWidth > window.innerWidth"), $"{address} at {width}: {await page.EvaluateAsync<string>(BrowserSite.WiderThanPage)}");
        }
    }
}
