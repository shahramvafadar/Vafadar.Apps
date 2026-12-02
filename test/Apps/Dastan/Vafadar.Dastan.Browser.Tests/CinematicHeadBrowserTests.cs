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

    // A very long name, in the script of each language, and one word longer than a phone is wide: what a name
    // may be, beyond what the library holds today.
    private const string LongEnglish = "Rostam son of Zal son of Sam son of Nariman, the champion of Sistan and Zabulistan who rode Rakhsh";
    private const string LongPersian = "رستم پسر زال پسر سام پسر نریمان، جهان‌پهلوان سیستان و زابلستان که بر رخش می‌نشست";
    private const string LongWord = "Nebuchadnezzar-Ashurbanipal-Tiglath-Pileser-Shalmaneser";

    [Theory]
    [InlineData("en", 1280, true)]
    [InlineData("en", 360, true)]
    [InlineData("fa", 1280, true)]
    [InlineData("fa", 360, true)]
    [InlineData("en", 360, false)]
    [InlineData("fa", 1280, false)]
    public async Task A_very_long_name_stays_inside_its_head(string language, int width, bool cinematic)
    {
        var page = await site.Visitor(width: width, readTo: 2);
        await page.GotoAsync($"/{language}/{BrowserSite.Story}/entity/{(cinematic ? "character-rostam" : "character-zal")}");
        var head = page.Locator("header.identity");
        Assert.Equal(cinematic, await head.EvaluateAsync<bool>("head => head.classList.contains('cinematic')"));

        foreach (var name in new[] { language == "fa" ? LongPersian : LongEnglish, LongWord })
        {
            // Test data: the name of the page is replaced in the browser by a longer one than any record has, with
            // the class the site gives a long name (D-118).
            await head.Locator("h1").EvaluateAsync("(title, name) => { title.textContent = name; title.classList.toggle('long-name', name.length > 32); }", name);
            var box = (await head.BoundingBoxAsync())!;
            var title = (await head.Locator("h1").BoundingBoxAsync())!;
            Assert.True(title.X >= box.X - 1 && title.X + title.Width <= box.X + box.Width + 1, $"The name runs out of its head at {width} px: {name}");
            Assert.True(await head.Locator("h1").EvaluateAsync<bool>("title => title.scrollWidth <= title.clientWidth + 1"), $"The name is cut at {width} px: {name}");
            Assert.False(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth > window.innerWidth"), $"The page is wider than the window at {width} px: {name}");
            if (cinematic && width > 600)
            {
                // Over the picture the whole name stays inside the picture, where it is light on dark.
                var picture = (await page.Locator(".cinematic-picture").BoundingBoxAsync())!;
                Assert.True(title.Y + title.Height <= picture.Y + picture.Height + 1, $"The name runs below the picture: {name}");
            }
        }

        if (Environment.GetEnvironmentVariable("DASTAN_SCREENSHOTS") is { Length: > 0 } folder)
        {
            await head.Locator("h1").EvaluateAsync("(title, name) => { title.textContent = name; title.classList.toggle('long-name', name.length > 32); }", language == "fa" ? LongPersian : LongEnglish);
            await page.ScreenshotAsync(new() { Path = Path.Combine(folder, $"long-name-{language}-{width}{(cinematic ? "-cinematic" : string.Empty)}.png") });
        }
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
