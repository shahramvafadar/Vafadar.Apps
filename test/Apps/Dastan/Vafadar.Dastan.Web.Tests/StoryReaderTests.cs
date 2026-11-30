using System.Net;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// The story read one step at a time (D-095): a step is an address, the reader sees where they are among the steps
/// they may read, and a step beyond the reading position is no step.
/// </summary>
public sealed class StoryReaderTests(DemoSite site) : IClassFixture<DemoSite>
{
    private const string Story = "story-rostam-sohrab";

    [Fact]
    public async Task The_list_of_steps_offers_to_read_them_one_at_a_time()
    {
        var page = await site.Visitor().Get($"/en/{Story}/story");

        Assert.Contains("Read step by step", page.Main, StringComparison.Ordinal);
        Assert.Contains($"{Story}/story?step=1#reading", page.Links);
    }

    [Fact]
    public async Task A_step_is_read_on_its_own_with_where_it_stands_and_the_way_on_and_back()
    {
        var visitor = site.Visitor();
        await visitor.ReadTo(4);
        var first = await visitor.Get($"/en/{Story}/story?step=1");
        var second = await visitor.Get($"/en/{Story}/story?step=2");

        Assert.Equal(HttpStatusCode.OK, first.Status);
        Assert.Contains("id=\"reading\"", first.Html, StringComparison.Ordinal);
        Assert.Matches("Step 1 of \\d+", first.Main);
        Assert.DoesNotContain("Previous step", first.Main, StringComparison.Ordinal);
        Assert.Contains($"{Story}/story?step=2#reading", first.Links);
        Assert.Contains($"{Story}/story?step=1#reading", second.Links);
        Assert.Contains("Next step", second.Main, StringComparison.Ordinal);
        Assert.Contains("All the steps", second.Main, StringComparison.Ordinal);
    }

    // The number of the last step a visitor may read now, from the list of the steps.
    private static async Task<int> LastStep(Browser visitor) =>
        System.Text.RegularExpressions.Regex.Matches((await visitor.Get($"/en/{Story}/story")).Html, "id=\"step-(\\d+)\"").Max(found => int.Parse(found.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture));

    [Fact]
    public async Task A_step_beyond_the_reading_position_is_answered_with_the_last_step_the_reader_may_read()
    {
        // ADR 0033 §2: a step in an address is a destination, not a permission.
        var visitor = site.Visitor();
        var last = await LastStep(visitor);
        var readable = await visitor.Get($"/en/{Story}/story?step={last}");

        var page = await visitor.Get($"/en/{Story}/story?step=99");

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Contains("id=\"reading\"", page.Html, StringComparison.Ordinal);
        Assert.Contains("beyond where you chose to read", page.Main, StringComparison.Ordinal);
        Assert.Equal(Heading(readable), Heading(page));
        Assert.Equal(last, await LastStep(visitor));
    }

    [Fact]
    public async Task At_the_last_step_the_reader_goes_on_only_by_their_own_act_and_comes_to_the_next_step()
    {
        var visitor = site.Visitor();
        var last = await LastStep(visitor);
        var at = await visitor.Get($"/en/{Story}/story?step={last}");

        Assert.Contains("Go on to the next part", at.Main, StringComparison.Ordinal);
        Assert.Contains("action=\"/preferences/reading\" class=\"reader-go-on\"", at.Html, StringComparison.Ordinal);

        // Asking for the next step, or opening anything else, moves nothing.
        await visitor.Get($"/en/{Story}/story?step={last + 1}");
        Assert.Equal(last, await LastStep(visitor));

        // The act: the reading position moves by one stage, and the reader is sent to the step after this one.
        // What is posted is what the form of the page holds – its own address to come back to included.
        var form = System.Text.RegularExpressions.Regex.Match(at.Html, "class=\"reader-go-on\">.*?</form>", System.Text.RegularExpressions.RegexOptions.Singleline).Value;
        string Field(string name) => System.Net.WebUtility.HtmlDecode(System.Text.RegularExpressions.Regex.Match(form, $"name=\"{name}\" value=\"([^\"]*)\"").Groups[1].Value);
        Assert.Equal($"/en/{Story}/story?step={last + 1}&went={Field("level")}#reading", Field("returnUrl"));
        var moved = await visitor.Post("/preferences/reading", $"/en/{Story}/story?step={last}", ("collection", Field("collection")), ("level", Field("level")), ("returnUrl", Field("returnUrl")));

        Assert.EndsWith($"/en/{Story}/story?step={last + 1}&went={Field("level")}#reading", moved.Response.Headers.Location!.OriginalString, StringComparison.Ordinal);
        Assert.True(await LastStep(visitor) > last);
        var next = await visitor.Get($"/en/{Story}/story?step={last + 1}");
        Assert.DoesNotContain("beyond where you chose to read", next.Main, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Going_on_to_a_part_that_adds_no_step_says_that_the_reader_moved_on_and_that_content_is_still_to_come()
    {
        // Owner direction D-105: a reader who went on and finds no new step must not wonder whether the site broke.
        var visitor = site.Visitor();
        var last = await LastStep(visitor);
        var at = await visitor.Get($"/en/{Story}/story?step={last}");
        var level = int.Parse(System.Text.RegularExpressions.Regex.Match(at.Html, "name=\"level\" value=\"(\\d+)\"").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);

        // Sent back with the stage the reader stands at now: they did move on, and this part adds no step yet.
        var came = await visitor.Get($"/en/{Story}/story?step=99&went={level - 1}");
        Assert.Contains($"You have moved on to part {level}", came.Main, StringComparison.Ordinal);
        Assert.Contains("no fault of the site", came.Main, StringComparison.Ordinal);
        Assert.DoesNotContain("beyond where you chose to read", came.Main, StringComparison.Ordinal);
        Assert.Equal(Heading(at), Heading(came));

        // A stage the reader has not reached is no going on: the address only names a step beyond.
        var named = await visitor.Get($"/en/{Story}/story?step=99&went={level}");
        Assert.Contains("beyond where you chose to read", named.Main, StringComparison.Ordinal);
        Assert.DoesNotContain("You have moved on", named.Main, StringComparison.Ordinal);
    }

    private static string Heading(Page page) =>
        System.Text.RegularExpressions.Regex.Match(page.Html, "<h2 id=\"reading-step\">(.*?)</h2>", System.Text.RegularExpressions.RegexOptions.Singleline).Groups[1].Value;
}
