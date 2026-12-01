using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Playwright;

namespace Vafadar.Dastan.Browser.Tests;

/// <summary>
/// The demonstration site in which the project's own diagram is the illustration of the second step, told in full.
/// Test data: the owner has the stories illustrated for Dastan later (D-108).
/// </summary>
public sealed class IllustratedBrowserSite : BrowserSite
{
    private readonly string _content = Path.Combine(Path.GetTempPath(), "dastan-illustrated-browser-" + Guid.NewGuid().ToString("N"), "content");

    /// <inheritdoc />
    protected override void Settings(IWebHostBuilder builder)
    {
        builder.UseSetting("Dastan:Content", _content);
        if (Directory.Exists(_content))
        {
            return;
        }

        var app = Path.GetFullPath(Path.Combine(LibraryBrowserSite.Library, ".."));
        var copies = Path.GetDirectoryName(_content)!;
        foreach (var folder in new[] { "content", Path.Combine("docs", "product") })
        {
            foreach (var file in Directory.EnumerateFiles(Path.Combine(app, folder), "*", SearchOption.AllDirectories))
            {
                var copy = Path.Combine(copies, Path.GetRelativePath(app, file));
                Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
                File.Copy(file, copy, overwrite: true);
            }
        }

        var path = Path.Combine(_content, "samples", "shahnameh-pilot.json");
        var sample = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        var diagram = sample["media"]!.AsArray().Select(node => node!.AsObject()).First(item => (string?)item["id"] == "media-dastan-family-illustration");
        diagram["depictedEventIds"] = new JsonArray("event-02");
        var step = sample["events"]!.AsArray().Select(node => node!.AsObject()).First(item => (string?)item["id"] == "event-02");
        step["telling"] = string.Join("\n\n", Enumerable.Range(1, 3).Select(paragraph => $"Test data: paragraph {paragraph} of the second step, long enough to be read as running text over several lines of the page, so that the half of the page beside the illustration holds a real telling and not a single line."));
        // The same diagram as the picture of Rostam, shown as a wide head (D-114) – test data.
        var hero = sample["entities"]!.AsArray().Select(node => node!.AsObject()).First(item => (string?)item["id"] == "character-rostam");
        hero["picture"] = "media-dastan-family-illustration";
        hero["cinematic"] = "upper";
        File.WriteAllText(path, sample.ToJsonString());
    }
}

/// <summary>
/// A step of a story with its illustration (D-108): on a wide screen the step is told on one half of the page and the
/// illustration stands on the other; on a phone the illustration stands above the text.
/// </summary>
public sealed class StepPictureBrowserTests(IllustratedBrowserSite site) : IClassFixture<IllustratedBrowserSite>
{
    private static async Task<IPage> Step(IllustratedBrowserSite site, string language, int width)
    {
        var page = await site.Visitor(width: width);

        // The illustration belongs to the third part of the story; the reader reads that far.
        await page.GotoAsync($"/{language}/{BrowserSite.Story}");
        await page.Locator(".reading-form input[name=level][value='2']").CheckAsync();
        await BrowserSite.Sent(page, page.Locator(".reading-form button[type=submit]"), new System.Text.RegularExpressions.Regex($"/{language}/{BrowserSite.Story}#reading$"));
        await page.GotoAsync($"/{language}/{BrowserSite.Story}/story?step=2#reading");
        await page.Locator(".reader-picture img").EvaluateAsync("image => image.complete || new Promise(done => image.onload = done)");
        return page;
    }

    [Theory]
    [InlineData("en")]
    [InlineData("fa")]
    public async Task On_a_wide_screen_the_step_and_its_illustration_stand_half_and_half(string language)
    {
        var page = await Step(site, language, 1920);
        var step = (await page.Locator(".reader-step").BoundingBoxAsync())!;
        var text = (await page.Locator(".reader-text").BoundingBoxAsync())!;
        var picture = (await page.Locator(".reader-picture").BoundingBoxAsync())!;

        // Side by side, each about half of the step, and nothing of the one over the other.
        Assert.InRange(text.Width / step.Width, 0.4, 0.55);
        Assert.InRange(picture.Width / step.Width, 0.4, 0.55);
        Assert.True(text.X + text.Width <= picture.X + 1 || picture.X + picture.Width <= text.X + 1, "The text and the illustration lie over each other.");
        Assert.Equal(3, await page.Locator(".telling p").CountAsync());

        if (Environment.GetEnvironmentVariable("DASTAN_SCREENSHOTS") is { Length: > 0 } folder)
        {
            Directory.CreateDirectory(folder);
            await page.ScreenshotAsync(new PageScreenshotOptions { Path = Path.Combine(folder, $"step-picture-{language}-1920.png"), FullPage = true });
        }
    }

    [Theory]
    [InlineData("en")]
    [InlineData("fa")]
    public async Task On_a_phone_the_illustration_stands_above_the_step(string language)
    {
        var page = await Step(site, language, 375);
        var text = (await page.Locator(".reader-text").BoundingBoxAsync())!;
        var picture = (await page.Locator(".reader-picture").BoundingBoxAsync())!;

        Assert.True(picture.Y + picture.Height <= text.Y + 1, "The illustration does not stand above the text.");
        Assert.False(await page.EvaluateAsync<bool>("() => document.documentElement.scrollWidth > window.innerWidth"), await page.EvaluateAsync<string>(BrowserSite.WiderThanPage));

        if (Environment.GetEnvironmentVariable("DASTAN_SCREENSHOTS") is { Length: > 0 } folder)
        {
            Directory.CreateDirectory(folder);
            await page.ScreenshotAsync(new PageScreenshotOptions { Path = Path.Combine(folder, $"step-picture-{language}-375.png"), FullPage = true });
        }
    }
}
