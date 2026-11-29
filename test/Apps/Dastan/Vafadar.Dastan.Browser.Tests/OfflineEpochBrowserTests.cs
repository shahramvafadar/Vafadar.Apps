using Microsoft.Playwright;

namespace Vafadar.Dastan.Browser.Tests;

/// <summary>
/// What the service worker keeps belongs to the state of the visitor it was fetched in (review finding F10,
/// ADR 0032): a page or an image whose answer was on its way while the reading position changed in another tab
/// is not kept, while one fetched afterwards is. The site holds the answer at its door until the test has changed
/// the state, so the order is the same every time.
/// </summary>
public sealed class OfflineEpochBrowserTests(BrowserSite site) : IClassFixture<BrowserSite>
{
    private const string Story = BrowserSite.Story;
    private const string Image = $"/media/{Story}/media-dastan-family-illustration/file";

    // Every address any cache of the site holds, with the name of its cache.
    private static Task<string[]> Kept(IPage page) => page.EvaluateAsync<string[]>(
        """
        async () => {
            const all = [];
            for (const name of await caches.keys()) {
                for (const request of await (await caches.open(name)).keys()) all.push(name + ' ' + new URL(request.url).pathname);
            }
            return all.sort();
        }
        """);

    private static bool Holds(string[] kept, string path) => kept.Any(entry => entry.EndsWith(" " + path, StringComparison.Ordinal));

    // A visitor who agreed to reading without a connection, on a page the worker controls.
    private async Task<IPage> Controlled()
    {
        var page = await site.Visitor(width: 375, readTo: 2, offline: true);
        await page.GotoAsync($"/en/{Story}");
        await page.EvaluateAsync("() => navigator.serviceWorker.ready");
        await page.ReloadAsync();
        await page.WaitForFunctionAsync("() => !!navigator.serviceWorker.controller");
        return page;
    }

    // Moves the reading position through the form of the page, as the visitor would – a request that passes the worker.
    private static Task ChangeReading(IPage page, string level) => page.EvaluateAsync(
        """
        async level => {
            const form = document.querySelector("form[action='/preferences/reading']");
            const fields = new FormData(form);
            fields.set('level', level);
            await fetch('/preferences/reading', { method: 'POST', body: new URLSearchParams(fields), redirect: 'manual' });
        }
        """,
        level);

    [Fact]
    public async Task A_page_on_its_way_while_the_reading_position_changes_is_not_kept()
    {
        var page = await Controlled();
        var other = await page.Context.NewPageAsync();

        var gate = site.Hold($"/en/{Story}/story");
        var arriving = other.GotoAsync($"/en/{Story}/story");
        await gate.Arrived;
        await ChangeReading(page, "1");
        gate.Release();
        await arriving;
        await other.WaitForLoadStateAsync(LoadState.Load);

        Assert.False(Holds(await Kept(page), $"/en/{Story}/story"), "A page fetched before the reading position changed was kept.");

        // Fetched now, in the state that holds now, it is kept – the worker still keeps pages.
        await other.ReloadAsync();
        await page.WaitForFunctionAsync(
            $"async () => {{ for (const name of await caches.keys()) {{ if (await (await caches.open(name)).match('/en/{Story}/story')) return true; }} return false; }}");
    }

    [Fact]
    public async Task An_image_on_its_way_while_the_reading_position_changes_is_not_kept()
    {
        var page = await Controlled();
        var other = await page.Context.NewPageAsync();
        await other.GotoAsync($"/en/{Story}");

        var gate = site.Hold(Image);
        var loaded = other.EvaluateAsync<bool>(
            "address => new Promise(done => { const image = new Image(); image.onload = () => done(true); image.onerror = () => done(false); image.src = address; document.body.append(image); })",
            Image);
        await gate.Arrived;
        await ChangeReading(page, "1");
        gate.Release();
        await loaded;

        Assert.False(Holds(await Kept(page), Image), "An image fetched before the reading position changed was kept.");
    }

    [Fact]
    public async Task Pages_of_an_account_and_photographs_of_visitors_are_never_kept()
    {
        var page = await Controlled();

        await page.GotoAsync("/en/account");
        await page.GotoAsync($"/en/{Story}/story");
        await page.WaitForFunctionAsync(
            $"async () => {{ for (const name of await caches.keys()) {{ if (await (await caches.open(name)).match('/en/{Story}/story')) return true; }} return false; }}");

        var kept = await Kept(page);
        Assert.False(Holds(kept, "/en/account"));
        Assert.DoesNotContain(kept, entry => entry.Contains(" /photo/", StringComparison.Ordinal));
    }
}
