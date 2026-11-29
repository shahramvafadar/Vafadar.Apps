using System.Net;
using System.Text.RegularExpressions;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// The stable introduction of a record tells nothing of a later stage (review F04, ADR 0033 §1). Four endings the
/// review found told in an opening summary are held against every surface that shows the entity – its page with
/// its description for other sites, its data for the browser, and the search – before the boundary, and the
/// ending is found once the reader has gone so far. Prose is judged by editors; these cases keep the known ones
/// from coming back.
/// </summary>
public sealed class StagedTextTests(LibrarySite site) : IClassFixture<LibrarySite>
{
    public static TheoryData<string, string, string, int, string> Endings => new()
    {
        // collection, entity, words of the ending that must not be told early, stage of the ending, what the later stage tells
        { "akvan-the-demon", "character-rostam", "kills Akvan|cuts it off|head of Akvan", 3, "The death of Akvan" },
        { "bizhan-and-manizheh", "story-bizhan-manizheh", "rescue|merchant|lifts the stone|draws Bizhan out", 4, "The stone lifted" },
        { "great-war-of-kay-khosrow", "character-afrasiab", "to death|is killed|captured|caught", 5, "The death of Afrasiab" },
        { "rostam-and-esfandiar", "character-bahman", "entrust|dying|to be raised", 6, "last will" },
    };

    [Theory]
    [MemberData(nameof(Endings))]
    public async Task An_ending_is_told_by_no_surface_before_its_stage_and_by_the_page_after_it(string collection, string entity, string ending, int stage, string later)
    {
        if (LibrarySite.Collections.FirstOrDefault(file => Path.GetFileNameWithoutExtension(file) == collection) is not { } file)
        {
            return;
        }

        // A collection is addressed by what it is about.
        var subject = System.Text.Json.JsonDocument.Parse(File.ReadAllText(file)).RootElement.GetProperty("subjectId").GetString();

        var told = new Regex(ending, RegexOptions.IgnoreCase);
        var visitor = site.Visitor();
        var page = await visitor.Get($"/en/{subject}/entity/{entity}");
        var data = await visitor.Get($"/en/{subject}/entity/{entity}/profile.json");
        var name = Regex.Match(page.Html, "<h1[^>]*>(.*?)</h1>", RegexOptions.Singleline).Groups[1].Value;
        var found = await visitor.Get($"/en/{subject}/search?q={Uri.EscapeDataString(Regex.Replace(name, "<[^>]+>", string.Empty).Trim())}");

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.DoesNotMatch(told, page.Html);
        Assert.DoesNotMatch(told, data.Html);
        Assert.DoesNotMatch(told, found.Html);
        Assert.DoesNotContain(later, page.Html, StringComparison.Ordinal);
        Assert.DoesNotContain(later, (await visitor.Get($"/en/{subject}/story")).Html, StringComparison.Ordinal);

        // Read so far by the reader's own act, the story tells what that stage tells.
        await visitor.ReadTo(stage, collection: subject!);
        var after = await visitor.Get($"/en/{subject}/story");
        Assert.Contains(later, after.Html, StringComparison.Ordinal);
    }
}
