using Microsoft.Playwright;

namespace Vafadar.Dastan.Browser.Tests;

/// <summary>
/// The wide head of an important person (D-114): on a wide screen the picture across the page and the name over it,
/// inside the head and readable; on a phone the picture above the words. Test data: the project's own diagram as
/// the picture of Rostam.
/// </summary>
public sealed class CinematicHeadBrowserTests(IllustratedBrowserSite site) : IClassFixture<IllustratedBrowserSite>
{
    private static async Task<IPage> Head(IllustratedBrowserSite site, string language, int width, bool dark)
    {
        var page = await site.Visitor(width: width, readTo: 2, dark: dark);
        await page.GotoAsync($"/{language}/{BrowserSite.Story}/entity/character-rostam");
        await page.Locator(".cinematic-picture img").EvaluateAsync("image => image.complete || new Promise(done => image.onload = done)");
        if (Environment.GetEnvironmentVariable("DASTAN_SCREENSHOTS") is { Length: > 0 } folder)
        {
            Directory.CreateDirectory(folder);
            await page.ScreenshotAsync(new() { Path = Path.Combine(folder, $"cinematic-{language}-{width}{(dark ? "-dark" : string.Empty)}.png") });
        }

        return page;
    }

    [Theory]
    [InlineData("en", false)]
    [InlineData("fa", true)]
    public async Task On_a_wide_screen_the_name_stands_over_the_picture(string language, bool dark)
    {
        var page = await Head(site, language, 1280, dark);

        var head = await page.Locator("header.identity.cinematic").BoundingBoxAsync();
        var picture = await page.Locator(".cinematic-picture").BoundingBoxAsync();
        var name = await page.Locator("header.identity.cinematic h1").BoundingBoxAsync();
        Assert.NotNull(head);
        Assert.InRange(picture!.Width, head!.Width - 2, head.Width + 2);
        Assert.True(name!.Y >= head.Y && name.Y + name.Height <= head.Y + head.Height, "The name is outside its head.");
        Assert.Equal("rgb(255, 255, 255)", await page.Locator("header.identity.cinematic h1").EvaluateAsync<string>("name => getComputedStyle(name).color"));
        Assert.False(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth > window.innerWidth"));
    }

    [Theory]
    [InlineData("en")]
    [InlineData("fa")]
    public async Task On_a_phone_the_picture_stands_above_the_words(string language)
    {
        var page = await Head(site, language, 375, false);

        var picture = await page.Locator(".cinematic-picture").BoundingBoxAsync();
        var name = await page.Locator("header.identity.cinematic h1").BoundingBoxAsync();
        Assert.True(picture!.Y + picture.Height <= name!.Y + 1, "The name lies over the picture on a phone.");
        Assert.False(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth > window.innerWidth"));
    }
}
