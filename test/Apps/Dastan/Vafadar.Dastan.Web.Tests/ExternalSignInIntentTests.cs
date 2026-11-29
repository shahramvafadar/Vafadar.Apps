using Vafadar.Dastan.People;
using Vafadar.Dastan.Web.Site;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// A sign-in through a provider ends as it began (review finding F03, ADR 0031): a visitor who began it to add the
/// provider to an account adds it to that account only, one who began it to sign in is signed in or chooses a
/// name and never adds it to an account that was signed in meanwhile, and a return that belongs to no challenge
/// of this browser, or to an older one, does nothing. The provider here keeps the visitor on its pages until the
/// test brings them back – as somebody who finishes at the provider later, after something else changed in another tab.
/// </summary>
public sealed class ExternalSignInIntentTests : IDisposable
{
    private const string Password = "a long pass phrase";
    private const string Account = "/en/account";
    private const string Forms = "/preferences/account";
    private readonly ExternalSite _site = new() { Deferred = true };

    public void Dispose() => _site.Dispose();

    private static (string, string)[] Fields(params (string, string)[] fields) => [.. fields, ("returnUrl", Account)];

    private static async Task<Page> Follow(Browser visitor, Page page)
    {
        for (var hops = 0; hops < 5 && page.Response.Headers.Location is { } next; hops++)
        {
            page = await visitor.Get(next.OriginalString);
        }

        return page;
    }

    private static Task<Page> Send(Browser visitor, string form, params (string, string)[] fields) =>
        visitor.Post($"{Forms}/{form}", Account, Fields(fields)).ContinueWith(sent => Follow(visitor, sent.Result)).Unwrap();

    private static Task<Page> Register(Browser visitor, string name) =>
        Send(visitor, "register", ("name", name), ("age", "on"), ("terms", "on"), ("password", Password), ("again", Password), ("website", string.Empty));

    private static Task<Page> SignIn(Browser visitor, string name) => Send(visitor, "sign-in", ("name", name), ("password", Password));

    private static Task<Page> SignOut(Browser visitor) => Send(visitor, "sign-out");

    // The visitor leaves for the provider; the challenge waits there.
    private static Task<Page> Leave(Browser visitor) => Send(visitor, "external", ("provider", "test"));

    // The visitor comes back from the provider with the challenge of the given number.
    private static async Task<Page> Return(Browser visitor, int challenge) => await Follow(visitor, await visitor.Get($"/test-provider/return/{challenge}"));

    private static bool SignedIn(Page page, string name) =>
        page.Html.Contains($"action=\"{Forms}/sign-out\"", StringComparison.Ordinal) && page.Main.Contains(name, StringComparison.Ordinal);

    // The account the provider's sign-in now belongs to, by its name, or nothing.
    private string? Owner()
    {
        using var store = PeopleStore.Open(Vafadar.Dastan.Tests.TestDatabase.For(_site.File), TimeProvider.System);
        return store.Accounts.SignInWith("test", _site.Subject!)?.Name;
    }

    [Fact]
    public async Task Adding_a_provider_ends_in_the_account_that_began_it()
    {
        var mina = _site.Visitor();
        await Register(mina, "Mina");

        await Leave(mina);
        var back = await Return(mina, 0);

        Assert.Equal("Mina", Owner());
        Assert.Contains("can be signed in that way", back.Main, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_provider_added_for_one_account_is_never_added_to_another_signed_in_meanwhile()
    {
        await Register(_site.Visitor(), "Sara");
        var browser = _site.Visitor();
        await Register(browser, "Mina");

        await Leave(browser);
        await SignOut(browser);
        await SignIn(browser, "Sara");
        var back = await Return(browser, 0);

        Assert.Null(Owner());
        Assert.True(SignedIn(back, "Sara"));
        Assert.Contains("did not come through", back.Main, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_sign_in_begun_signed_out_is_never_added_to_an_account_signed_in_meanwhile()
    {
        await Register(_site.Visitor(), "Mina");
        var browser = _site.Visitor();

        await Leave(browser);
        await SignIn(browser, "Mina");
        var back = await Return(browser, 0);

        Assert.Null(Owner());
        Assert.True(SignedIn(back, "Mina"));
    }

    [Fact]
    public async Task Adding_a_provider_after_signing_out_meanwhile_adds_it_nowhere_and_offers_no_new_account()
    {
        var browser = _site.Visitor();
        await Register(browser, "Mina");

        await Leave(browser);
        await SignOut(browser);
        var back = await Return(browser, 0);

        Assert.Null(Owner());
        Assert.DoesNotContain("Choose a name", back.Main, StringComparison.Ordinal);
        Assert.DoesNotContain(browser.Cookies.Keys, cookie => cookie == ExternalSignIn.PendingCookie);
    }

    [Fact]
    public async Task Of_two_challenges_only_the_later_one_comes_through()
    {
        var mina = _site.Visitor();
        await Register(mina, "Mina");

        await Leave(mina);
        await Leave(mina);

        Assert.Contains("did not come through", (await Return(mina, 0)).Main, StringComparison.Ordinal);
        Assert.Null(Owner());
        Assert.Contains("can be signed in that way", (await Return(mina, 1)).Main, StringComparison.Ordinal);
        Assert.Equal("Mina", Owner());
    }

    [Fact]
    public async Task A_return_that_was_used_once_does_nothing_the_second_time()
    {
        var visitor = _site.Visitor();

        await Leave(visitor);
        Assert.Contains("Choose a name", (await Return(visitor, 0)).Main, StringComparison.Ordinal);
        var again = await Return(visitor, 0);

        Assert.Contains("did not come through", again.Main, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_return_in_a_browser_that_began_no_challenge_does_nothing()
    {
        var mina = _site.Visitor();
        await Register(mina, "Mina");
        await Leave(_site.Visitor());

        var back = await Return(mina, 0);

        Assert.Null(Owner());
        Assert.Contains("did not come through", back.Main, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Adding_a_provider_asks_for_a_recent_sign_in()
    {
        var mina = _site.Visitor();
        await Register(mina, "Mina");
        _site.Clock.Now += TimeSpan.FromMinutes(20);

        var asked = await Leave(mina);

        Assert.Empty(_site.Waiting);
        Assert.Contains("Sign in again", asked.Main, StringComparison.Ordinal);

        await SignOut(mina);
        await SignIn(mina, "Mina");
        await Leave(mina);
        await Return(mina, 0);
        Assert.Equal("Mina", Owner());
    }

    [Fact]
    public async Task Taking_a_provider_away_asks_for_a_recent_sign_in_too()
    {
        var mina = _site.Visitor();
        await Register(mina, "Mina");
        await Leave(mina);
        await Return(mina, 0);
        _site.Clock.Now += TimeSpan.FromMinutes(20);

        var asked = await Send(mina, "unlink", ("provider", "test"));

        Assert.Contains("Sign in again", asked.Main, StringComparison.Ordinal);
        Assert.Equal("Mina", Owner());
    }

    [Fact]
    public async Task Signing_out_everywhere_does_not_make_an_old_sign_in_recent()
    {
        // Whoever holds an old session can end the others, but cannot so earn the right to add a way in.
        var mina = _site.Visitor();
        await Register(mina, "Mina");
        _site.Clock.Now += TimeSpan.FromMinutes(20);

        await Send(mina, "sign-out-everywhere");
        var asked = await Leave(mina);

        Assert.Empty(_site.Waiting);
        Assert.Contains("Sign in again", asked.Main, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_provider_that_answers_after_the_sign_in_grew_old_adds_nothing()
    {
        var mina = _site.Visitor();
        await Register(mina, "Mina");
        await Leave(mina);
        _site.Clock.Now += TimeSpan.FromMinutes(16);

        var back = await Return(mina, 0);

        Assert.Null(Owner());
        Assert.Contains("Sign in again", back.Main, StringComparison.Ordinal);
    }
}
