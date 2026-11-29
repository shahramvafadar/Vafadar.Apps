using Microsoft.Playwright;

namespace Vafadar.Dastan.Browser.Tests;

/// <summary>
/// The tray of what is chosen to compare (journey 2 of the review): a ticked name stays in sight with its
/// collection while the list is narrowed, a button in the tray takes it out again, and the count says how many of
/// how many are chosen.
/// </summary>
public sealed class CompareTrayBrowserTests(LibraryBrowserSite site) : IClassFixture<LibraryBrowserSite>
{
    [Fact]
    public async Task A_ticked_name_stays_in_the_tray_while_the_list_is_narrowed_and_is_taken_out_from_there()
    {
        if (!LibraryBrowserSite.HasCollections)
        {
            return;
        }

        var page = await site.Visitor(width: 375);
        await page.GotoAsync("/en/compare#choose");
        var boxes = page.Locator("form[data-compare-pick] input[name='pick']");
        Assert.True(await boxes.CountAsync() >= 2, "The library offers fewer than two names to compare.");

        // Every collection open, so that the first box can be ticked as a visitor would.
        await page.EvaluateAsync("() => document.querySelectorAll('form[data-compare-pick] details').forEach(fold => fold.open = true)");
        var first = boxes.First;
        var label = (await page.Locator($"label[for='{await first.GetAttributeAsync("id")}']").InnerTextAsync()).Trim();
        await first.CheckAsync();

        var tray = page.Locator("[data-compare-chosen] button");
        await Assertions.Expect(tray).ToHaveCountAsync(1);
        Assert.StartsWith(label, (await tray.First.InnerTextAsync()).Trim(), StringComparison.Ordinal);
        await Assertions.Expect(page.Locator("[data-compare-count]")).ToContainTextAsync("1");

        // Narrowed to a word that is not in its name, the name is out of the list and still in the tray.
        await page.Locator("[data-compare-filter]").FillAsync("zzzz-no-such-name");
        await Assertions.Expect(first).ToBeHiddenAsync();
        await Assertions.Expect(tray).ToHaveCountAsync(1);

        await page.Locator("[data-compare-filter]").FillAsync(string.Empty);
        await tray.First.ClickAsync();
        await Assertions.Expect(tray).ToHaveCountAsync(0);
        Assert.False(await first.IsCheckedAsync());
        Assert.False(await page.EvaluateAsync<bool>("() => document.documentElement.scrollWidth > window.innerWidth"));
    }
}
