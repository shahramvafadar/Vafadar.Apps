using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Vafadar.Dastan.Browser.Tests;

/// <summary>
/// What the acceptance checklist of the UI handoff v1 asks and no earlier test asked (2026-12-01): text made twice
/// as large still fits its page, a visitor comes back to the library as it was narrowed, and a change of the
/// appearance on a deep page stays on that page with all its choices.
/// </summary>
public sealed class ChecklistBrowserTests(LibraryBrowserSite site) : IClassFixture<LibraryBrowserSite>
{
    public static TheoryData<string> Pages => new()
    {
        "/en/",
        "/fa/library?topic=history",
        "/en/subject-ancient-iran",
        "/fa/story-rostam-sohrab/story?step=2",
        "/en/story-rostam-sohrab/entity/character-rostam",
        "/fa/compare/iran-china-rome?item=roman-republic",
        "/en/cookies",
    };

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task Text_made_twice_as_large_still_fits_its_page(string address)
    {
        if (!LibraryBrowserSite.HasCollections)
        {
            return;
        }

        // WCAG 1.4.4: the size of text set by the visitor to 200 percent, the window that of a laptop.
        var page = await site.Visitor(1280, graph: true);
        await page.GotoAsync(address);
        await page.EvaluateAsync("document.documentElement.style.fontSize = '200%'");
        await page.EvaluateAsync("document.fonts.ready");

        Assert.False(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth > window.innerWidth"), $"{address}: {await page.EvaluateAsync<string>(BrowserSite.WiderThanPage)}");
        // The words of the head and of the first heading are all there, not cut by their boxes.
        var cut = await page.EvaluateAsync<string[]>(
            """
            () => [...document.querySelectorAll('header a, header summary, main h1, main h2')]
              .filter(element => element.offsetParent && !element.matches('.visually-hidden') && (element.scrollWidth > element.clientWidth + 1 && getComputedStyle(element).overflow !== 'visible'))
              .map(element => element.textContent.trim().slice(0, 40))
            """);
        Assert.Empty(cut);
    }

    [Fact]
    public async Task A_visitor_comes_back_to_the_library_as_it_was_narrowed()
    {
        if (!LibraryBrowserSite.HasCollections)
        {
            return;
        }

        var page = await site.Visitor(1280);
        await page.GotoAsync("/en/library?topic=history");
        var card = page.Locator("#all-collections ~ * h3 a[href]").First;
        var chosen = await card.GetAttributeAsync("href");
        await card.ClickAsync();
        await BrowserSite.Arrived(page, new Regex(Regex.Escape(chosen!.Split('#')[0]) + "$"));

        await page.GoBackAsync();
        await BrowserSite.Arrived(page, new Regex(@"/en/library\?topic=history$"));
        // The same subject, and the same collections under it.
        await Assertions.Expect(page.Locator("h1")).ToContainTextAsync("History");
        await Assertions.Expect(page.Locator($"#all-collections ~ * h3 a[href='{chosen}']")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task A_change_of_the_appearance_stays_on_the_page_with_its_choices()
    {
        if (!LibraryBrowserSite.HasCollections)
        {
            return;
        }

        const string Address = "/fa/compare/iran-china-rome?from=-200&to=700&item=roman-republic";
        var page = await site.Visitor(1280);
        await page.GotoAsync(Address);
        await page.Locator("details.site-settings > summary").ClickAsync();
        await page.Locator("form[action='/preferences/theme'] button[value='dark']").ClickAsync();
        await BrowserSite.Arrived(page, new Regex(Regex.Escape(Address) + "$"));

        Assert.Equal("dark", await page.Locator("html").GetAttributeAsync("data-theme"));
        await Assertions.Expect(page.Locator("#comparison-detail-title")).ToHaveTextAsync("جمهوری روم");
    }
}
