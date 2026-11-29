using System.Net;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// What a device may keep for a time without a connection (step 17.5, D-064): public pages a visitor who is
/// not signed in was given – and nothing of an account or a private space. The site marks such an answer; the
/// service worker keeps only what is marked.
/// </summary>
public sealed class KeptOfflineTests : IDisposable
{
    private const string Password = "a long pass phrase";
    private const string Story = "story-rostam-sohrab";
    private readonly PhotosSite _site = new();

    public void Dispose() => _site.Dispose();

    // Somebody who said yes to pages being kept on the device (row 18.8): without it nothing is.
    private async Task<Browser> Reader()
    {
        var visitor = _site.Visitor();
        await visitor.Post("/preferences/offline", "/en/cookies", ("answer", "on"), ("returnUrl", "/en/cookies"));
        return visitor;
    }

    private static string? Kept(Page page) => page.Response.Headers.TryGetValues("Dastan-Keep", out var values) ? string.Join(',', values) : null;

    [Theory]
    [InlineData("/en/")]
    [InlineData("/fa/")]
    [InlineData("/en/story-rostam-sohrab")]
    [InlineData("/fa/story-rostam-sohrab/timeline")]
    [InlineData("/en/compare/iran-china-rome")]
    public async Task A_public_page_may_be_kept_by_the_device_of_who_read_it(string address)
    {
        var page = await (await Reader()).Get(address);

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Equal("page", Kept(page));
        Assert.Null(Kept(await _site.Visitor().Get(address)));
    }

    [Theory]
    [InlineData("/en/account")]
    [InlineData("/en/search?q=rostam")]
    [InlineData("/en/saved")]
    [InlineData("/en/no-such-page")]
    [InlineData("/en/story-rostam-sohrab/entity/no-such-entity")]
    [InlineData("/health")]
    [InlineData("/preview.png")]
    [InlineData("/robots.txt")]
    [InlineData("/service-worker.js")]
    [InlineData("/app.css")]
    public async Task What_is_no_public_page_that_was_found_is_not_kept(string address)
    {
        var page = await (await Reader()).Get(address);

        Assert.Null(Kept(page));
    }

    [Fact]
    public async Task Nothing_is_kept_for_somebody_who_is_signed_in_and_nothing_of_their_private_spaces()
    {
        var mina = await Reader();
        await mina.Post("/preferences/account/register", "/en/account", ("name", "Mina"), ("age", "on"), ("terms", "on"), ("password", Password), ("again", Password), ("returnUrl", "/en/account"));
        var id = System.Text.RegularExpressions.Regex.Match((await mina.Get("/en/account/people")).Html, "href=\"people/([a-f0-9]{32})\"").Groups[1].Value;

        // Her name stands on every page she is given: none of them is kept, public or not.
        Assert.Null(Kept(await mina.Get($"/en/{Story}")));
        Assert.Null(Kept(await mina.Get("/en/")));
        foreach (var address in new[] { "/en/account", "/en/account/people", "/en/account/trees", "/en/account/photos", $"/en/people/{id}" })
        {
            Assert.Equal(HttpStatusCode.OK, (await mina.Get(address)).Status);
            Assert.Null(Kept(await mina.Get(address)));
        }

        // The page of a person is not kept for a stranger either.
        var stranger = await Reader();
        Assert.Equal(HttpStatusCode.OK, (await stranger.Get($"/en/people/{id}")).Status);
        Assert.Null(Kept(await stranger.Get($"/en/people/{id}")));
        Assert.Equal("page", Kept(await stranger.Get($"/en/{Story}")));
    }

    [Theory]
    [InlineData("en", "Forget these pages")]
    [InlineData("fa", "فراموش‌کردن این صفحه‌ها")]
    public async Task The_page_of_the_list_can_say_what_the_device_keeps_and_says_nothing_until_the_script_finds_something(string language, string forget)
    {
        var page = await _site.Visitor().Get($"/{language}/saved");

        // Hidden as it comes from the site: only the script of the site, in the browser, knows what is kept.
        Assert.Matches("<section data-kept-pages hidden aria-labelledby=\"kept-title\">", page.Html);
        Assert.Contains(forget, page.Main, StringComparison.Ordinal);
        Assert.Contains("data-kept-forgotten hidden", page.Html, StringComparison.Ordinal);
        Assert.Contains("<button type=\"button\" class=\"action secondary\" data-kept-forget>", page.Html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_script_of_the_site_forgets_what_the_device_keeps_when_the_visitor_says_so()
    {
        var visitor = _site.Visitor();
        var address = System.Text.RegularExpressions.Regex.Match((await visitor.Get("/en/")).Html, "<script src=\"(app[^\"]*\\.js)\"").Groups[1].Value;

        var script = await visitor.Get($"/en/{address}");

        // The script is built from TypeScript and made small (ADR 0019): what it does is tried in a browser; here
        // it is the script of the site, it names the cache of the read pages and the place on the page, and it
        // forgets by deleting that cache.
        Assert.Equal(System.Net.HttpStatusCode.OK, script.Status);
        Assert.Contains("\"dastan-read-\"", script.Html, StringComparison.Ordinal);
        Assert.Contains("\"dastan-state\"", script.Html, StringComparison.Ordinal);
        Assert.Contains("[data-kept-pages]", script.Html, StringComparison.Ordinal);
        Assert.Contains("caches.delete(", script.Html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_image_of_a_collection_is_marked_like_its_page_and_nothing_else_of_media_is()
    {
        const string image = $"/media/{Story}/media-dastan-family-illustration/file";
        var reader = await Reader();
        await reader.ReadTo(2);
        var visitor = _site.Visitor();
        await visitor.ReadTo(2);

        var given = await reader.Get(image);

        // Answered after the projection was asked, for somebody who agreed: kept like the page it stands on.
        Assert.Equal(HttpStatusCode.OK, given.Status);
        Assert.Equal("file", Kept(given));
        Assert.Null(Kept(await visitor.Get(image)));

        // An image this reader may not see is no answer, and nothing is marked.
        var hidden = await (await Reader()).Get(image);
        Assert.NotEqual(HttpStatusCode.OK, hidden.Status);
        Assert.Null(Kept(hidden));
    }

    [Fact]
    public async Task A_form_is_not_kept()
    {
        var visitor = _site.Visitor();

        var answer = await visitor.ReadTo(1);

        Assert.Null(Kept(answer));
    }
}
