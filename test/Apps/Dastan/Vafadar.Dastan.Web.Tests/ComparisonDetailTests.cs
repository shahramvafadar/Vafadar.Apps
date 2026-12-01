using System.Net;
using System.Text.RegularExpressions;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// The tools of a comparison of the UI handoff v1 (D-111): the way time runs, said in words in every language, and
/// beside the chart the panel of what is chosen on it – chosen by the address, kept by the other choices of the
/// chart, and leading on to the page its lane is about.
/// </summary>
public sealed class ComparisonDetailTests(DemoSite site) : IClassFixture<DemoSite>
{
    private const string Address = "compare/iran-china-rome";

    internal static string Panel(Page page) =>
        Regex.Match(WebUtility.HtmlDecode(page.Html), "<aside class=\"comparison-detail\".*?</aside>", RegexOptions.Singleline).Value;

    [Theory]
    [InlineData("en", "Time runs from left to right", "Earlier", "Later")]
    [InlineData("fa", "جهت زمان: از چپ به راست", "قدیمی‌تر", "جدیدتر")]
    public async Task The_chart_says_that_time_runs_from_left_to_right_in_every_language(string language, string said, string earlier, string later)
    {
        var page = await site.Visitor().Get($"/{language}/{Address}");

        Assert.Contains(said, page.Main, StringComparison.Ordinal);
        // The two ends are drawn from left to right even on a page that is read from right to left.
        Assert.Contains($"<span class=\"time-ends\" dir=\"ltr\" aria-hidden=\"true\"><span>{earlier}</span><span class=\"time-arrow\"></span><span>{later}</span></span>", WebUtility.HtmlDecode(page.Html), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("en", "does not mean they met, descended from or influenced")]
    [InlineData("fa", "هم‌زمان بودن دو چیز به این معنا نیست که با هم دیدار کرده‌اند")]
    public async Task The_chart_says_that_the_same_time_is_no_contact(string language, string said)
    {
        var page = await site.Visitor().Get($"/{language}/{Address}");

        Assert.Contains(said, WebUtility.HtmlDecode(page.Main), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Without_a_choice_the_panel_says_how_to_choose_and_a_bar_leads_to_its_choice()
    {
        var page = await site.Visitor().Get($"/en/{Address}");
        var panel = Panel(page);

        Assert.Contains("id=\"comparison-detail\"", panel, StringComparison.Ordinal);
        Assert.Contains("Choose a period or an event on the chart", panel, StringComparison.Ordinal);
        // A bar of the chart chooses its period, at the panel; nothing is drawn as chosen yet.
        Assert.Contains($"{Address}?item=parthian#comparison-detail", page.Links);
        Assert.DoesNotContain("aria-current=\"true\" class=\"tl-bar", page.Html, StringComparison.Ordinal);
        Assert.DoesNotMatch("data-key=\"[^\"]+\" aria-current=\"true\"", page.Html);
    }

    [Fact]
    public async Task A_chosen_period_is_shown_beside_the_chart_with_its_lane_time_state_and_sources()
    {
        var page = await site.Visitor().Get($"/en/{Address}?item=parthian");
        var panel = Panel(page);

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Contains("Iran", panel, StringComparison.Ordinal);
        Assert.Matches("<h2 id=\"comparison-detail-title\" tabindex=\"-1\">(<bdi>)?Parthian \\(Arsacid\\) empire(</bdi>)?</h2>", panel);
        Assert.Contains("247 BCE", panel, StringComparison.Ordinal);
        Assert.Contains("224 CE", panel, StringComparison.Ordinal);
        Assert.Contains("Suggested by the editors", panel, StringComparison.Ordinal);
        Assert.Contains("No source recorded", panel, StringComparison.Ordinal);

        // It is drawn as chosen on the chart, and nothing else is.
        // The chart is in the page in both of its directions; in each, this one is chosen and nothing else.
        Assert.Equal(["parthian", "parthian"], Regex.Matches(page.Html, "data-key=\"([^\"]+)\" aria-current=\"true\"").Select(match => match.Groups[1].Value));

        // Its row in the table, and choosing nothing; a lane about no page of the site offers no page to open.
        Assert.Contains($"{Address}?item=parthian#item-parthian", page.Links);
        Assert.Contains($"{Address}#comparison-detail", page.Links);
        Assert.DoesNotContain("Open its page", panel, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_other_choices_of_the_chart_keep_what_is_chosen()
    {
        var page = await site.Visitor().Get($"/en/{Address}?item=carrhae");

        Assert.Contains("Battle of Carrhae", Panel(page), StringComparison.Ordinal);
        Assert.Contains($"{Address}?view=across&item=carrhae", page.Links);
        Assert.Contains(page.Links, link => link.StartsWith($"{Address}?scale=", StringComparison.Ordinal) && link.EndsWith("&item=carrhae", StringComparison.Ordinal));

        // Another bar chooses its own item instead.
        Assert.Contains($"{Address}?item=parthian#comparison-detail", page.Links);
    }

    [Theory]
    [InlineData("?item=no-such-item")]
    [InlineData("?item=")]
    public async Task An_item_the_comparison_does_not_hold_chooses_nothing(string query)
    {
        var page = await site.Visitor().Get($"/en/{Address}{query}");

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Contains("Choose a period or an event on the chart", Panel(page), StringComparison.Ordinal);
        // The language of the page may keep the whole address; the tools of the chart do not carry a choice that is none.
        Assert.DoesNotContain(page.Links, link => link.StartsWith($"{Address}?view=", StringComparison.Ordinal) && link.Contains("item=", StringComparison.Ordinal));
    }

    [Fact]
    public async Task In_persian_the_panel_speaks_persian()
    {
        var page = await site.Visitor().Get($"/fa/{Address}?item=parthian");
        var panel = Panel(page);

        Assert.Contains("منابع", panel, StringComparison.Ordinal);
        Assert.Contains("نمایش در جدول", panel, StringComparison.Ordinal);
        Assert.Contains("لغو انتخاب", panel, StringComparison.Ordinal);
    }
}

/// <summary>The panel beside a comparison of names the visitor chose (D-111): it leads to the page of the name.</summary>
public sealed class ChosenNamesDetailTests(LibrarySite site) : IClassFixture<LibrarySite>
{
    [Fact]
    public async Task On_a_comparison_of_chosen_names_the_panel_leads_to_the_page_of_the_name()
    {
        Assert.SkipWhen(LibrarySite.Collections.Count == 0, "The library holds no collection.");
        const string pick = "pick=subject-ancient-iran%2Fdynasty-achaemenid";
        var chart = await site.Visitor().Get($"/en/compare?{pick}");
        var choose = chart.Links.First(link => link.Contains("item=", StringComparison.Ordinal) && link.EndsWith("#comparison-detail", StringComparison.Ordinal));

        var page = await site.Visitor().Get("/en/" + WebUtility.HtmlDecode(choose)[..choose.IndexOf('#', StringComparison.Ordinal)]);
        var panel = ComparisonDetailTests.Panel(page);

        Assert.True(panel.Contains("Open its page", StringComparison.Ordinal), panel);
        Assert.Contains("href=\"subject-ancient-iran/entity/dynasty-achaemenid\"", panel, StringComparison.Ordinal);
        // The choice of names stays with the choice on the chart.
        Assert.Contains(page.Links, link => link.Contains(pick, StringComparison.Ordinal) && link.Contains("item=", StringComparison.Ordinal) && link.Contains("view=across", StringComparison.Ordinal));
    }
}
