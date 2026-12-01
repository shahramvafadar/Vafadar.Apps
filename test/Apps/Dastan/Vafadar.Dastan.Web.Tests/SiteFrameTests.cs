using System.Net;
using System.Text.RegularExpressions;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// The frame of every page (step 20.5, ADR 0024; D-109): the four public ways – Discover, the stories, the
/// timelines and the collections –, a search to type in, the private space behind one control, the menu of a
/// phone, and the language and the appearance behind one control. And the page of the parts, which exists on a
/// machine of development only.
/// </summary>
public sealed class SiteFrameTests : IDisposable
{
    private const string Password = "a long pass phrase";
    private const string Story = "story-rostam-sohrab";
    private readonly AccountsSite _site = new();

    public void Dispose() => _site.Dispose();

    private static string Nav(Page page) => Regex.Match(page.Html, "<nav class=\"site-nav\".*?</nav>", RegexOptions.Singleline).Value;

    private static string Space(Page page) => Regex.Match(page.Html, "<details class=\"site-space\">.*?</details>", RegexOptions.Singleline).Value;

    private static string Menu(Page page) => Regex.Match(page.Html, "<details class=\"site-menu\">.*?</details>", RegexOptions.Singleline).Value;

    private static string[] Links(string html) => [.. Regex.Matches(html, "<a (?:class=\"[^\"]*\" )?href=\"([^\"]*)\"").Select(match => match.Groups[1].Value)];

    private static string[] Ways(Page page) => Links(Nav(page));

    private static string? Current(Page page) => Regex.Match(Nav(page), "<a href=\"([^\"]*)\" aria-current=\"page\"").Groups[1] is { Success: true } way ? way.Value : null;

    private static string Words(string html) => Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]+>", " ")), "\\s+", " ").Trim();

    [Theory]
    [InlineData("en", "Discover Stories Timelines Collections")]
    [InlineData("fa", "کاوش روایت‌ها خط زمان مجموعه‌ها")]
    public async Task The_four_public_ways_are_one_list_and_the_menu_of_a_phone_holds_the_same(string language, string names)
    {
        var page = await _site.Visitor().Get($"/{language}/");

        Assert.Equal(["./", "library", "compare", "themes"], Ways(page));
        Assert.Equal(names, Words(Nav(page)));
        Assert.Equal("./", Current(page));

        // Each way carries its drawing as decoration: the words name it.
        Assert.Equal(4, Regex.Matches(Nav(page), "<svg class=\"icon\"[^>]*aria-hidden=\"true\"").Count);

        // The menu of a phone holds the same four ways, then the private space; its button is named.
        Assert.Equal(["./", "library", "compare", "themes", "account", "saved", "account"], Links(Menu(page)));
        Assert.Contains("<span class=\"visually-hidden\">", Regex.Match(Menu(page), "<summary>.*?</summary>", RegexOptions.Singleline).Value, StringComparison.Ordinal);

        // The search can be typed in on every page, and sends its words to the search of the site.
        foreach (var address in new[] { "", "library", $"{Story}/entity/character-rostam" })
        {
            var form = Regex.Match((await _site.Visitor().Get($"/{language}/{address}")).Html, "<form class=\"site-search\".*?</form>", RegexOptions.Singleline).Value;
            // This site has one collection: the search of the head is the search of that collection.
            Assert.Contains($"action=\"{Story}/search\"", form, StringComparison.Ordinal);
            Assert.Contains("name=\"q\"", form, StringComparison.Ordinal);
            Assert.Matches("<label class=\"visually-hidden\" for=\"site-q\">", form);
        }

        // What was kept has its place in the private space, and says that it is empty and how it is filled.
        var saved = await _site.Visitor().Get($"/{language}/saved");
        Assert.Equal(HttpStatusCode.OK, saved.Status);
        Assert.Matches("<a href=\"saved\" aria-current=\"page\">", Space(saved));
        Assert.Matches("<summary aria-current=\"page\">", Space(saved));
    }

    [Fact]
    public async Task The_way_a_page_lies_on_is_marked_and_a_page_of_a_collection_lies_on_none()
    {
        var visitor = _site.Visitor();

        Assert.Equal("library", Current(await visitor.Get("/en/library")));
        Assert.Equal("library", Current(await visitor.Get("/en/library?topic=history")));
        Assert.Equal("compare", Current(await visitor.Get("/en/compare/iran-china-rome")));
        Assert.Equal("themes", Current(await visitor.Get("/en/themes")));
        Assert.Null(Current(await visitor.Get("/en/search?q=rostam")));
        Assert.Null(Current(await visitor.Get($"/en/{Story}/entity/character-rostam")));
        Assert.Null(Current(await visitor.Get("/en/privacy")));

        // The page of the account is the account's, not the private space.
        var account = await visitor.Get("/en/account");
        Assert.Null(Current(account));
        Assert.Matches("<a class=\"account-link\" href=\"account\" aria-current=\"page\">", Space(account));
    }

    [Fact]
    public async Task Who_signed_in_is_led_to_their_people_and_shown_their_name_and_how_many_wait()
    {
        async Task<Browser> Signed(string name)
        {
            var visitor = _site.Visitor();
            await visitor.Post("/preferences/account/register", "/en/account", ("name", name), ("age", "on"), ("terms", "on"), ("password", Password), ("again", Password), ("returnUrl", "/en/account"));
            return visitor;
        }

        var (mina, sara) = (await Signed("Mina"), await Signed("Sara"));
        var start = await mina.Get("/en/");
        Assert.Equal(["account/world", "saved", "account"], Links(Space(start)));
        Assert.Contains("<bdi>Mina</bdi>", Regex.Match(Space(start), "<summary.*?</summary>", RegexOptions.Singleline).Value, StringComparison.Ordinal);
        Assert.Matches("<summary aria-current=\"page\">", Space(await mina.Get("/en/account/trees")));

        // Somebody asks: the way to the private space leads to who waits and says how many – on its control too.
        await mina.Post("/preferences/people/ask", "/en/account/people", ("name", "Sara"), ("kind", "friend"), ("returnUrl", "/en/account/people"));
        var asked = await sara.Get("/en/");
        Assert.Equal(["account/world#waiting", "saved", "account"], Links(Space(asked)));
        Assert.Equal("Sara 1 – 1 waiting My World 1 – 1 waiting Saved Sara", Words(Space(asked)));
        Assert.Contains("<span class=\"count\" aria-hidden=\"true\">1</span>", Menu(asked), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_site_without_accounts_has_no_private_people_and_no_account()
    {
        using var site = new DemoSite();
        var page = await site.Visitor().Get("/en/");

        Assert.Equal(["./", "library", "compare", "themes"], Ways(page));
        Assert.Equal(["saved"], Links(Space(page)));
        Assert.DoesNotContain("account-link", page.Html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("en", "Language and appearance", "/fa/")]
    [InlineData("fa", "زبان و ظاهر", "/en/")]
    public async Task The_language_and_the_appearance_stand_together_behind_one_control_that_needs_no_script(string language, string name, string other)
    {
        var page = await _site.Visitor().Get($"/{language}/");
        var settings = Regex.Match(page.Html, "<details class=\"site-settings\">.*?</details>", RegexOptions.Singleline).Value;

        Assert.StartsWith(name, Words(Regex.Match(settings, "<summary>.*?</summary>", RegexOptions.Singleline).Value), StringComparison.Ordinal);
        Assert.Contains($"href=\"{other}\"", settings, StringComparison.Ordinal);
        Assert.Contains("action=\"/preferences/theme\"", settings, StringComparison.Ordinal);
        Assert.Equal(3, Regex.Matches(settings, "name=\"theme\" value=\"(auto|light|dark)\"").Count);

        // They stand nowhere else: the ways are ways, and these are settings.
        Assert.DoesNotContain("hreflang", Nav(page), StringComparison.Ordinal);
        Assert.Single(Regex.Matches(page.Html, "action=\"/preferences/theme\""));
    }

    [Fact]
    public async Task The_page_of_the_parts_shows_every_part_on_a_machine_of_development()
    {
        var page = await _site.Visitor().Get("/en/parts?chip=2");

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Contains("noindex", page.Html, StringComparison.Ordinal);
        foreach (var part in new[] { "class=\"identity is-", "class=\"identity-mark mark-record\"", "class=\"view-bar\"", "class=\"node-card tall\"", "class=\"chips\"", "class=\"state state-waiting\"", "class=\"state state-nothing\"", "class=\"state state-failed\"", "id=\"parts-audience-choice\"" })
        {
            Assert.Contains(part, page.Html, StringComparison.Ordinal);
        }

        // A state that went wrong is said at once; a filter that is set says so without its colour.
        Assert.Matches("<div class=\"state state-failed\" role=\"alert\">", page.Html);
        Assert.Single(Regex.Matches(page.Html, "<a class=\"chip\" href=\"[^\"]*\" aria-current=\"true\">"));

        // The view that is shown is marked, and the choice of an audience shows what is chosen.
        Assert.Single(Regex.Matches(Regex.Match(page.Html, "<nav class=\"view-bar\".*?</nav>", RegexOptions.Singleline).Value, "aria-current=\"page\""));
        Assert.Matches("<option value=\"circle-2\" selected", page.Html);

        // The page carries no style of its own: the policy of the site would not let it.
        Assert.DoesNotContain(" style=\"", page.Main, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_site_that_runs_for_anybody_has_no_page_of_the_parts()
    {
        using var site = new PublicSite();

        Assert.Equal(HttpStatusCode.NotFound, (await site.Visitor().Get("/en/parts")).Status);
    }
}
