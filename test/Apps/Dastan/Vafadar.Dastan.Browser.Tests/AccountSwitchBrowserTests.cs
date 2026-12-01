using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Vafadar.Dastan.Tests;

namespace Vafadar.Dastan.Browser.Tests;

/// <summary>
/// Two people on one device, one after the other (the acceptance checklist of the UI handoff v1, 2026-12-01):
/// after the first signs out and the second signs in, nothing of the first – not her name, not her private pages –
/// is shown again, not by Back, not by the history of the browser, not from what the browser keeps.
/// Two accounts: a site takes five new accounts an hour from one address.
/// </summary>
public sealed class AccountSwitchBrowserTests(AccountsBrowserSite site) : IClassFixture<AccountsBrowserSite>
{
    private const string Password = "a long pass phrase of a test";

    // Makes an account in a window of its own and leaves it signed in; returns its name and mail address.
    private async Task<(string Name, string Address)> Made(string who)
    {
        var page = await site.Visitor(375);
        var (name, address) = (AccountJourneyBrowserTests.NewName(who), MailCatcher.NewAddress(who.ToLowerInvariant()));
        await AccountJourneyBrowserTests.Ask(page, "en", name, address);
        await page.GotoAsync(await AccountJourneyBrowserTests.Link(address, "Confirm"));
        await page.Locator("main form button[type=submit]").ClickAsync();
        await BrowserSite.Arrived(page, new Regex(@"/account\?said=welcome$"));
        return (name, address);
    }

    private static async Task SignIn(IPage page, string address)
    {
        await page.GotoAsync("/en/account");
        await page.Locator("#sign-in-name").FillAsync(address);
        await page.Locator("#sign-in-password").FillAsync(Password);
        await page.Locator("form[action$='/sign-in'] button[type=submit]").ClickAsync();
        await BrowserSite.Arrived(page, new Regex(@"/account"));
    }

    [Fact]
    public async Task After_a_switch_of_accounts_nothing_of_the_first_is_shown_again()
    {
        MailCatcher.Needed();
        var (mina, minaAddress) = await Made("Mina");
        var (sara, saraAddress) = await Made("Sara");

        // One device: Mina signs in and looks at her private pages.
        var page = await site.Visitor(375);
        await SignIn(page, minaAddress);
        Assert.True(await AccountJourneyBrowserTests.SignedIn(page));
        foreach (var address in new[] { "/en/account", "/en/account/people", "/en/account/world" })
        {
            await page.GotoAsync(address);
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        Assert.Contains(mina, await page.ContentAsync(), StringComparison.Ordinal);

        // She signs out, and Sara signs in on the same device.
        await page.GotoAsync("/en/account");
        await page.Locator("form[action$='/sign-out'] button").ClickAsync();
        await BrowserSite.Arrived(page, new Regex(@"/account\?said=signed-out$"));
        await SignIn(page, saraAddress);
        Assert.Contains(sara, await page.ContentAsync(), StringComparison.Ordinal);

        // Back through everything Mina saw: each page is asked for again and is Sara's, or the browser shows none.
        for (var step = 0; step < 6; step++)
        {
            if (await page.GoBackAsync() is null)
            {
                break;
            }

            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            Assert.DoesNotContain(mina, await page.ContentAsync(), StringComparison.Ordinal);
        }

        // And nothing the browser keeps for the site holds her name.
        var kept = await page.EvaluateAsync<string>(
            """
            async () => {
              const texts = [];
              for (const name of await caches.keys()) {
                const cache = await caches.open(name);
                for (const request of await cache.keys()) {
                  texts.push(await (await cache.match(request)).text());
                }
              }
              return texts.join('\n');
            }
            """);
        Assert.DoesNotContain(mina, kept, StringComparison.Ordinal);
    }
}
