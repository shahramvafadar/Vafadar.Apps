using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;

namespace Vafadar.Dastan.Browser.Tests;

/// <summary>
/// The frame of every page in a real browser (step 20.5, ADR 0024; D-109): where the main ways and the search stand
/// in a wide window and on a phone, the menu of a phone, whether a finger reaches them, and the controls of the head
/// with a pointer and with the keyboard.
/// </summary>
public sealed class FrameBrowserTests(BrowserSite site) : IClassFixture<BrowserSite>
{
    private const string Story = "story-rostam-sohrab";

    private static Task<bool> ScrollsSideways(IPage page) =>
        page.EvaluateAsync<bool>("document.documentElement.scrollWidth > document.documentElement.clientWidth + 1");

    [Theory]
    [InlineData(360, "fa")]
    [InlineData(412, "en")]
    public async Task On_a_phone_the_ways_are_behind_a_menu_button_and_the_search_has_its_own_row(int width, string language)
    {
        var page = await site.Visitor(width: width);
        await page.GotoAsync($"/{language}/{Story}/entity/character-rostam");
        var window = await page.EvaluateAsync<double[]>("[innerWidth, innerHeight]");

        // The head keeps the name, the settings and the menu button; the ways of a wide window are not shown.
        Assert.False(await page.Locator(".site-nav").IsVisibleAsync());
        var button = page.Locator("details.site-menu > summary");
        var pressed = (await button.BoundingBoxAsync())!;
        Assert.True(pressed.Height >= 44 && pressed.Width >= 44, $"The menu button is {pressed.Width} by {pressed.Height} px.");

        // The search can be typed in at once, in a row of its own as wide as the head allows.
        var search = (await page.Locator(".site-search").BoundingBoxAsync())!;
        Assert.True(search.Width >= window[0] - 2 * 24, $"The search is {search.Width} px wide.");
        Assert.True(search.Y >= pressed.Y + pressed.Height - 1, "The search stands below the row of the name.");

        // Pressed, the menu is a drawer inside the window with the four ways and the private space; every way is
        // as high as a finger needs, its words are whole, and the way of the page is not marked here.
        await button.ClickAsync();
        var panel = page.Locator(".menu-panel");
        var drawer = (await panel.BoundingBoxAsync())!;
        Assert.True(drawer.X >= -1 && drawer.X + drawer.Width <= window[0] + 1, $"The drawer reaches from {drawer.X} to {drawer.X + drawer.Width}.");
        var ways = panel.Locator(".menu-ways a");
        Assert.Equal(4, await ways.CountAsync());
        for (var index = 0; index < 4; index++)
        {
            var way = (await ways.Nth(index).BoundingBoxAsync())!;
            Assert.True(way.Height >= 44, $"A way is {way.Height} px high.");
            Assert.False(await ways.Nth(index).Locator("span").First.EvaluateAsync<bool>("words => words.scrollWidth > words.clientWidth + 1"), "The words of a way are cut.");
        }

        Assert.True(await panel.Locator(".space-ways a[href=saved]").IsVisibleAsync());
        Assert.False(await ScrollsSideways(page));

        // The Escape key closes it and gives the focus back to the button; so does pressing on the dimmed page.
        await page.Keyboard.PressAsync("Escape");
        Assert.False(await panel.IsVisibleAsync());
        Assert.Equal("SUMMARY", await page.EvaluateAsync<string>("document.activeElement.tagName"));
        await button.ClickAsync();
        // The drawer comes from the side where a line begins: the dimmed page is on the other side.
        await page.Mouse.ClickAsync((float)(language == "fa" ? 8 : window[0] - 8), (float)(window[1] / 2));
        Assert.False(await panel.IsVisibleAsync());

        // Nothing lies over the foot of the page: its last line can be read at the end.
        await page.EvaluateAsync("window.scrollTo(0, document.documentElement.scrollHeight)");
        var foot = (await page.Locator(".site-footer").BoundingBoxAsync())!;
        Assert.InRange(foot.Y + foot.Height, window[1] - 2, window[1] + 2);

        var found = await page.RunAxe(new AxeRunOptions { RunOnly = new RunOnlyOptions { Type = "tag", Values = ["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "best-practice"] } });
        Assert.True(found.Violations.Length == 0, string.Join("; ", found.Violations.Select(rule => $"{rule.Id}: {rule.Nodes.Length}")));
    }

    [Fact]
    public async Task On_a_phone_a_way_of_the_menu_leads_to_its_page_and_is_marked_there()
    {
        var page = await site.Visitor(width: 360);
        await page.GotoAsync("/en/");

        await page.Locator("details.site-menu > summary").ClickAsync();
        await page.Locator(".menu-ways a[href=library]").ClickAsync();
        await page.WaitForURLAsync(new System.Text.RegularExpressions.Regex("/en/library$"));

        await page.Locator("details.site-menu > summary").ClickAsync();
        Assert.Equal("page", await page.Locator(".menu-ways a[href=library]").GetAttributeAsync("aria-current"));
    }

    [Fact]
    public async Task In_a_wide_window_the_ways_and_the_search_stand_beside_the_name_in_one_row()
    {
        var page = await site.Visitor(width: 1280);
        await page.GotoAsync("/en/");

        var name = (await page.Locator(".wordmark").BoundingBoxAsync())!;
        var ways = (await page.Locator(".site-nav").BoundingBoxAsync())!;
        var search = (await page.Locator(".site-search").BoundingBoxAsync())!;
        var tools = (await page.Locator(".site-tools").BoundingBoxAsync())!;
        foreach (var (part, box) in new[] { ("ways", ways), ("search", search), ("settings", tools) })
        {
            Assert.True(box.Y < name.Y + name.Height && box.Y + box.Height > name.Y, $"The {part} stand in the row of the name.");
        }

        Assert.True(name.X + name.Width <= ways.X && ways.X + ways.Width <= search.X + 1 && search.X + search.Width <= tools.X + 1, "Name, ways, search and settings follow each other.");
        Assert.False(await page.Locator("details.site-menu").IsVisibleAsync());
        Assert.Equal("page", await page.Locator(".site-nav a").First.GetAttributeAsync("aria-current"));
        // The name is the logo (ADR 0026): a drawing as wide as its geometry asks for its height, in the white
        // variant of the brand on the dark band of the head, in a link that is named once and can be pressed.
        var logo = (await page.Locator(".wordmark .logo").BoundingBoxAsync())!;
        Assert.Equal(1214d / 346, logo.Width / logo.Height, 0.02);
        Assert.InRange(logo.Height, 24, 40);
        Assert.True(name.Height >= 43.5, $"The logo is pressed in {name.Height} px.");
        Assert.Equal("Dastan", await page.Locator(".wordmark").GetAttributeAsync("aria-label"));
        // The head is a dark band in both appearances (UI handoff v1): the logo in it is the white variant of the brand.
        Assert.Equal(["rgb(255, 255, 255)", "rgb(255, 255, 255)"], await page.EvaluateAsync<string[]>("[getComputedStyle(document.querySelector('.logo-symbol')).fill, getComputedStyle(document.querySelector('.logo-word')).fill]"));

        // A name typed into the search of the head is looked for (here a site of one collection: in that one).
        await page.Locator("#site-q").FillAsync("Rostam");
        await page.Keyboard.PressAsync("Enter");
        await page.WaitForURLAsync(new System.Text.RegularExpressions.Regex("/search\\?q=Rostam$"));

        // The private space opens as a menu, with what was kept in it.
        await page.Locator("details.site-space > summary").ClickAsync();
        Assert.True(await page.Locator(".space-panel a[href=saved]").IsVisibleAsync());
    }

    [Theory]
    [InlineData("fa", 360)]
    [InlineData("en", 360)]
    [InlineData("fa", 1280)]
    public async Task On_a_dark_ground_the_logo_is_white_and_on_a_Persian_page_it_is_not_turned_around(string language, int width)
    {
        var page = await site.Visitor(width: width, dark: true);
        await page.GotoAsync($"/{language}/");

        Assert.Equal(["rgb(255, 255, 255)", "rgb(255, 255, 255)"], await page.EvaluateAsync<string[]>("[getComputedStyle(document.querySelector('.logo-symbol')).fill, getComputedStyle(document.querySelector('.logo-word')).fill]"));

        // The symbol stands left of the wordmark in every language: the D is a Latin letter and the word is Latin.
        var places = await page.EvaluateAsync<double[]>("[document.querySelector('.logo-symbol').getBoundingClientRect().right, document.querySelector('.logo-word').getBoundingClientRect().left]");
        Assert.True(places[0] < places[1], "The symbol stands before the wordmark.");
        Assert.Equal("none", await page.EvaluateAsync<string>("getComputedStyle(document.querySelector('.logo')).transform"));
        var logo = (await page.Locator(".wordmark .logo").BoundingBoxAsync())!;
        Assert.Equal(1214d / 346, logo.Width / logo.Height, 0.02);
        Assert.False(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth > document.documentElement.clientWidth + 1"), "The page scrolls sideways.");

        // The icon of the tab and the manifest lead to files that are there.
        var addresses = (await page.EvaluateAsync<string[]>("[...document.querySelectorAll('link[rel~=icon], link[rel=apple-touch-icon]')].map(link => link.href)")).ToList();
        Assert.Equal(3, addresses.Count);
        var manifest = await (await page.APIRequest.GetAsync("/manifest.webmanifest")).JsonAsync();
        addresses.AddRange(manifest!.Value.GetProperty("icons").EnumerateArray().Select(icon => icon.GetProperty("src").GetString()!));
        foreach (var address in addresses)
        {
            Assert.True((await page.APIRequest.GetAsync(address)).Ok, $"{address} is not there.");
        }
    }

    [Theory]
    [InlineData(360)]
    [InlineData(1280)]
    public async Task The_control_of_language_and_appearance_opens_inside_the_window_and_closes_as_a_menu_does(int width)
    {
        var page = await site.Visitor(width: width);
        await page.GotoAsync("/fa/");
        var settings = page.Locator("details.site-settings");
        var panel = settings.Locator(".settings-panel");

        // Closed, nothing of it is in the way; pressed, its panel lies inside the window.
        Assert.False(await panel.IsVisibleAsync());
        await settings.Locator("summary").ClickAsync();
        var box = (await panel.BoundingBoxAsync())!;
        Assert.True(box.X >= 0 && box.X + box.Width <= width, $"The panel reaches from {box.X} to {box.X + box.Width}.");
        Assert.False(await ScrollsSideways(page));

        // Pressing elsewhere closes it; so does the Escape key, which gives the focus back to the control.
        await page.Locator("main h1").ClickAsync();
        Assert.False(await panel.IsVisibleAsync());
        await settings.Locator("summary").FocusAsync();
        await page.Keyboard.PressAsync("Enter");
        Assert.True(await panel.IsVisibleAsync());
        await page.Keyboard.PressAsync("Tab");
        await page.Keyboard.PressAsync("Escape");
        Assert.False(await panel.IsVisibleAsync());
        Assert.Equal("SUMMARY", await page.EvaluateAsync<string>("document.activeElement.tagName"));

        // The other language is chosen there, and the page is the same page in it.
        await settings.Locator("summary").ClickAsync();
        await panel.Locator("a[hreflang=en]").ClickAsync();
        await page.WaitForURLAsync(new System.Text.RegularExpressions.Regex("/en/$"));
        Assert.Equal("ltr", await page.EvaluateAsync<string>("document.documentElement.dir"));
    }

    [Fact]
    public async Task Without_the_script_the_control_opens_and_closes_by_itself()
    {
        var page = await site.Visitor(width: 360, script: false);
        await page.GotoAsync("/en/");
        var settings = page.Locator("details.site-settings");

        await settings.Locator("summary").ClickAsync();
        Assert.True(await settings.Locator(".settings-panel").IsVisibleAsync());
        await settings.Locator("summary").ClickAsync();
        Assert.False(await settings.Locator(".settings-panel").IsVisibleAsync());
    }

    [Theory]
    [InlineData("en", 375, "details.site-menu")]
    [InlineData("fa", 375, "details.site-menu")]
    [InlineData("en", 1280, "details.site-space")]
    [InlineData("fa", 1280, "details.site-space")]
    [InlineData("en", 1280, "details.site-settings")]
    [InlineData("fa", 375, "details.site-settings")]
    public async Task An_open_control_of_the_head_is_readable_in_the_dark(string language, int width, string control)
    {
        // Checklist of the UI handoff v1: no floating element styled for the wrong theme. The menus that open
        // from the head float over the page; in the dark theme each is checked for contrast while it is open.
        var page = await site.Visitor(width: width, dark: true);
        await page.GotoAsync($"/{language}/");
        var open = page.Locator(control);
        await open.Locator("> summary").ClickAsync();
        Assert.True(await open.EvaluateAsync<bool>("details => details.open"));
        await page.EvaluateAsync("document.fonts.ready");

        var result = await page.RunAxe(
            new AxeRunContext { Include = [new AxeSelector(control)] },
            new AxeRunOptions { RunOnly = new RunOnlyOptions { Type = "rule", Values = ["color-contrast"] } });
        Assert.True(
            result.Violations.Length == 0,
            string.Join(Environment.NewLine, result.Violations.SelectMany(violation => violation.Nodes.Select(node => node.Html))));

        if (Environment.GetEnvironmentVariable("DASTAN_SCREENSHOTS") is { Length: > 0 } folder)
        {
            Directory.CreateDirectory(folder);
            await page.ScreenshotAsync(new() { Path = Path.Combine(folder, $"dark-open-{control.Replace("details.", string.Empty, StringComparison.Ordinal)}-{language}-{width}.png") });
        }
    }

    [Fact]
    public async Task Where_less_motion_is_asked_for_nothing_moves()
    {
        // Checklist of the UI handoff v1 (2026-12-01): the wish of the device for less motion is kept on every
        // element – no transition, no animation and no smooth scrolling that would take a visible time.
        var page = await site.Visitor(width: 1280);
        await page.EmulateMediaAsync(new PageEmulateMediaOptions { ReducedMotion = ReducedMotion.Reduce });
        await page.GotoAsync("/en/");

        var moving = await page.EvaluateAsync<string[]>(
            """
            () => {
              const seconds = value => Math.max(...value.split(',').map(part => part.trim().endsWith('ms') ? parseFloat(part) / 1000 : parseFloat(part)));
              return [...document.querySelectorAll('*')].filter(element => {
                const style = getComputedStyle(element);
                return seconds(style.transitionDuration) > 0.001 || seconds(style.animationDuration) > 0.001 || style.scrollBehavior === 'smooth';
              }).map(element => element.outerHTML.slice(0, 120));
            }
            """);

        Assert.Empty(moving);
    }
}
