using System.Net;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Vafadar.Dastan.Data.Tests;
using Vafadar.Dastan.Store;
using Vafadar.Dastan.Store.Tests;
using Vafadar.Dastan.Studio.Site.Assistance;

namespace Vafadar.Dastan.Studio.Tests;

public sealed partial class Desk
{
    /// <summary>
    /// Sends a form of a page that was just answered – one an act put on the page, such as the form that accepts a
    /// proposal –, as a browser does, with the inputs the form stands at and the given ones changed.
    /// </summary>
    public async Task<StudioPage> SubmitOn(StudioPage page, string form, params (string Name, string Value)[] fields)
    {
        var markup = Forms().Matches(page.Html).Select(match => match.Value).Single(candidate => candidate.Contains($"name=\"_handler\" value=\"{form}\"", StringComparison.Ordinal));
        var action = WebUtility.HtmlDecode(Action().Match(markup).Groups[1].Value);
        var changed = fields.Select(field => field.Name).ToHashSet(StringComparer.Ordinal);
        return await Post($"/en/{action}", [.. Standing(markup).Where(input => !changed.Contains(input.Name)), .. fields]);
    }
}

/// <summary>
/// A service of assistance that sends nothing and costs nothing: it keeps what it was asked and answers what the
/// test says.
/// </summary>
internal sealed class FakeAssistant : IAssistantClient
{
    public List<(string Provider, string Model, string Key, string System, string Text, AssistantImage? Image)> Written { get; } = [];

    public List<(string Model, string Prompt, string Size, string Quality)> Drawn { get; } = [];

    public string Answer { get; set; } = "<proposal>A proposed text.</proposal><notes>Nothing to say.</notes>";

    public byte[] Picture { get; set; } = RealImages.Jpeg(1536, 1024);

    public AssistantException? Failure { get; set; }

    public bool Cut { get; set; }

    public Task<AssistantAnswer> Write(string provider, string model, string key, string system, string text, AssistantImage? image, CancellationToken cancel)
    {
        Written.Add((provider, model, key, system, text, image));
        return Failure is { } failure ? Task.FromException<AssistantAnswer>(failure) : Task.FromResult(new AssistantAnswer(Answer, 1000, 200, Cut: Cut));
    }

    public Task<AssistantPicture> Draw(string provider, string model, string key, string prompt, string size, string quality, CancellationToken cancel)
    {
        Drawn.Add((model, prompt, size, quality));
        return Task.FromResult(new AssistantPicture(Picture, 100, 4000));
    }
}

/// <summary>
/// The assistance of the tool (D-125): keys kept encrypted and shown by their end only; proposals that change
/// nothing until an editor accepts them, and then wait for a review; pictures that become items of the project's
/// own, shown to nobody; and a month that stops at its limit. No test sends a request anywhere.
/// </summary>
public sealed partial class StudioAssistanceTests : IDisposable
{
    private const string Collection = Studio.Collection;
    private const string AnthropicKey = "sk-ant-test-0123456789abcdefWXYZ";
    private const string OpenAiKey = "sk-openai-test-0123456789abcdQRST";
    private const string Rostam = $"/en/{Collection}/assist/entities/character-rostam";

    private readonly FakeAssistant _assistant = new();
    private readonly string _sources = Path.Combine(Path.GetTempPath(), "dastan-sources-" + Guid.NewGuid().ToString("N"));
    private readonly Studio _studio;
    private readonly Desk _desk;

    public StudioAssistanceTests()
    {
        Directory.CreateDirectory(Path.Combine(_sources, Collection));
        File.WriteAllText(Path.Combine(_sources, Collection, "src-ganjoor-s02.txt"), "THE VERSES OF THE SOURCE");
        _studio = new Studio
        {
            Replacing = services => services.Replace(ServiceDescriptor.Singleton<IAssistantClient>(_assistant)),
            Settings = new Dictionary<string, string>
            {
                ["Studio:Sources"] = _sources,
                ["Studio:Drafts"] = Path.Combine(_sources, "drafts"),
            },
        };
        _desk = new Desk(_studio);
    }

    public void Dispose()
    {
        _desk.Dispose();
        _studio.Dispose();
        Directory.Delete(_sources, recursive: true);
    }

    private Task<StudioPage> GiveKeys(string? anthropic = AnthropicKey, string? openai = OpenAiKey) =>
        _desk.Submit("/en/assistance", "keys", ("key-anthropic", anthropic ?? string.Empty), ("key-openai", openai ?? string.Empty), ("Keys.By", "the owner"));

    private Task<StudioPage> Ask(string task, string field, string language = "en", string? prompt = null) =>
        _desk.Submit($"{Rostam}?task={task}", "ask", ("field", field), ("language", language), ("prompt", prompt ?? "Make it shorter."), ("Asking.By", "a writer"));

    [Fact]
    public async Task A_key_is_kept_encrypted_and_shown_by_its_last_four_characters_only()
    {
        var page = await GiveKeys();

        Assert.EndsWith("assistance?done=keys", page.Arrived, StringComparison.Ordinal);
        Assert.Contains("A key is kept; it ends with WXYZ.", page.Text, StringComparison.Ordinal);
        Assert.Contains("A key is kept; it ends with QRST.", page.Text, StringComparison.Ordinal);
        Assert.DoesNotContain(AnthropicKey, page.Html, StringComparison.Ordinal);
        using var store = _studio.Store();
        var kept = store.AssistantSettings();
        Assert.DoesNotContain(AnthropicKey, kept["key:anthropic"], StringComparison.Ordinal);
        Assert.DoesNotContain("WXYZ", kept["key:anthropic"], StringComparison.Ordinal);

        // Removed, it is gone.
        var removed = await _desk.Submit("/en/assistance", "keys", ("key-anthropic-remove", "yes"), ("Keys.By", "the owner"));
        Assert.Contains("No key is kept.", removed.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task What_is_not_a_key_is_refused()
    {
        var page = await GiveKeys(anthropic: "my key with spaces in it", openai: null);

        Assert.Null(page.Arrived);
        Assert.Contains("The key of Anthropic (Claude) is not a key", page.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Without_a_key_nothing_is_sent_and_the_page_says_why()
    {
        var page = await _desk.Get($"{Rostam}?task=shorten");
        var asked = await Ask("shorten", "summary");

        Assert.Contains("The key of this service has not been given", page.Text, StringComparison.Ordinal);
        Assert.Contains("The key of this service has not been given", asked.Text, StringComparison.Ordinal);
        Assert.Empty(_assistant.Written);
        using var store = _studio.Store();
        Assert.Empty(store.AssistantRequests(DateTime.MinValue));
    }

    [Fact]
    public async Task A_proposal_changes_nothing_until_it_is_accepted_and_is_then_the_change_of_the_editor()
    {
        await GiveKeys();
        _assistant.Answer = "<proposal>A warrior who searches for his horse.</proposal><notes>Shorter, same meaning.</notes>";

        var page = await Ask("shorten", "summary");

        // The request: the prompt of the editor, the record, and the saved text of its source; Claude by default.
        var (provider, model, key, system, text, _) = Assert.Single(_assistant.Written);
        Assert.Equal(("anthropic", "claude-opus-5-5", AnthropicKey), (provider, model, key));
        Assert.StartsWith("Make it shorter.", text, StringComparison.Ordinal);
        Assert.Contains("\"id\": \"character-rostam\"", text, StringComparison.Ordinal);
        Assert.Contains("THE VERSES OF THE SOURCE", text, StringComparison.Ordinal);
        Assert.Contains("<proposal>", system, StringComparison.Ordinal);

        // The proposal beside the text as it is: what goes and what comes.
        Assert.Contains("Shorter, same meaning.", page.Text, StringComparison.Ordinal);
        Assert.Matches("<del>[^<]*corrected", page.Main);
        Assert.Matches("<ins>[^<]*searches", page.Main);
        using (var store = _studio.Store())
        {
            Assert.Equal("A corrected summary.", (string?)store.Record(Collection, "entities", "character-rostam")!.Body["summary"]);
            var use = Assert.Single(store.AssistantRequests(DateTime.MinValue));
            Assert.Equal(("shorten", "answered", "a writer", 0.008m), (use.Task, use.Outcome, use.By, use.Cost));
        }

        // Accepted – changed a little first –, it is the change of the editor, with the model named.
        var accepted = await _desk.SubmitOn(page, "accept", ("text", "A warrior who searches for his lost horse."), ("Accepting.By", "a writer"), ("Accepting.Reason", "Proposed by claude-opus-5-5 (shorten), read and accepted."));

        Assert.EndsWith("record/entities/character-rostam?done=changed", accepted.Arrived, StringComparison.Ordinal);
        using var after = _studio.Store();
        Assert.Equal("A warrior who searches for his lost horse.", (string?)after.Record(Collection, "entities", "character-rostam")!.Body["summary"]);
        var change = after.History(Collection, "entities", "character-rostam").Last();
        Assert.Equal(("a writer", "Proposed by claude-opus-5-5 (shorten), read and accepted."), (change.By, change.Reason));
    }

    [Fact]
    public async Task An_accepted_text_of_a_reviewed_statement_waits_for_a_review_again()
    {
        await GiveKeys();
        using (var store = _studio.Store())
        {
            Assert.Equal("reviewed", (string?)store.Record(Collection, "relations", "relation-01")!.Body["reviewStatus"]);
        }

        const string Relation = $"/en/{Collection}/assist/relations/relation-01";
        var asked = await _desk.Submit($"{Relation}?task=shorten", "ask", ("field", "label"), ("language", "en"), ("prompt", "Shorter."), ("Asking.By", "a writer"));
        var accepted = await _desk.SubmitOn(asked, "accept", ("text", "Part of"), ("Accepting.By", "a writer"), ("Accepting.Reason", "Accepted."));

        Assert.EndsWith("?done=changed", accepted.Arrived, StringComparison.Ordinal);
        using var after = _studio.Store();
        var relation = after.Record(Collection, "relations", "relation-01")!.Body;
        Assert.Equal(("Part of", "source_backed_editorial_review_pending"), ((string?)relation["label"], (string?)relation["reviewStatus"]));
        Assert.Null(relation["review"]);
    }

    [Fact]
    public async Task A_persian_text_is_written_from_the_english_and_kept_in_the_translation()
    {
        await GiveKeys();
        _assistant.Answer = "<proposal>پهلوانی که در پی اسبش است.</proposal>";

        var page = await Ask("translate", "summary", prompt: "Write it in Persian.");

        var text = Assert.Single(_assistant.Written).Text;
        Assert.Contains("<english>\nA corrected summary.\n</english>", text, StringComparison.Ordinal);
        Assert.Contains("<persian-names>", text, StringComparison.Ordinal);
        Assert.Contains("lang=\"fa\"", page.Main, StringComparison.Ordinal);

        var accepted = await _desk.SubmitOn(page, "accept", ("text", "پهلوانی که در پی اسبش است."), ("Accepting.By", "a writer"), ("Accepting.Reason", "Accepted."));

        Assert.EndsWith("?done=changed", accepted.Arrived, StringComparison.Ordinal);
        using var store = _studio.Store();
        Assert.Equal("پهلوانی که در پی اسبش است.", (string?)store.Texts(Collection, "entities", "character-rostam").Single(texts => texts.Language == "fa").Texts["summary"]);
        Assert.Equal("A corrected summary.", (string?)store.Record(Collection, "entities", "character-rostam")!.Body["summary"]);
    }

    [Fact]
    public async Task A_month_that_spent_its_limit_sends_nothing_more()
    {
        await GiveKeys();
        await _desk.Submit("/en/assistance", "limits", ("limit", "0.005"), ("size", "2560x1088"), ("quality", "high"), ("Limits.By", "the owner"));

        await Ask("shorten", "summary");
        var stopped = await Ask("shorten", "summary");

        Assert.Single(_assistant.Written);
        Assert.Contains("The requests of this month cost as much as the limit allows", stopped.Text, StringComparison.Ordinal);
        var settings = await _desk.Get("/en/assistance");
        Assert.Contains("The requests of this month cost $0.008 so far; the limit is $0.005.", settings.Text, StringComparison.Ordinal);

        // The next month starts again.
        _studio.Clock.Advance(TimeSpan.FromDays(31));
        await Ask("shorten", "summary");
        Assert.Equal(2, _assistant.Written.Count);
    }

    [Fact]
    public async Task A_model_without_a_price_is_not_asked_until_it_has_one()
    {
        await GiveKeys();
        await _desk.Submit("/en/assistance", "tasks",
        [
            .. AssistantTasks.All.SelectMany(task => new[] { ($"{task.Id}-provider", task.Provider), ($"{task.Id}-model", task.Id == "shorten" ? "claude-future-9" : task.Model), ($"{task.Id}-prompt", "A prompt.") }),
            ("Tasks.By", "the owner"),
        ]);

        var refused = await Ask("shorten", "summary");
        Assert.Contains("has no price", refused.Text, StringComparison.Ordinal);
        Assert.Empty(_assistant.Written);

        await _desk.Submit("/en/assistance", "limits", ("limit", "20"), ("size", "2560x1088"), ("quality", "high"), ("price-0-model", "claude-future-9"), ("price-0-in", "1"), ("price-0-out", "2"), ("Limits.By", "the owner"));
        await Ask("shorten", "summary");
        var (_, model, _, _, _, _) = Assert.Single(_assistant.Written);
        Assert.Equal("claude-future-9", model);
        using var store = _studio.Store();
        Assert.Equal(0.0014m, store.AssistantRequests(DateTime.MinValue).Single().Cost);
    }

    [Fact]
    public async Task A_failure_of_the_service_is_said_and_kept_and_changes_nothing()
    {
        await GiveKeys();
        _assistant.Failure = new AssistantException("Anthropic: overloaded");

        var page = await Ask("shorten", "summary");

        Assert.Contains("The service did not answer: Anthropic: overloaded", page.Text, StringComparison.Ordinal);
        using var store = _studio.Store();
        var use = Assert.Single(store.AssistantRequests(DateTime.MinValue));
        Assert.Equal(("failed", 0m), (use.Outcome, use.Cost));
    }

    [Fact]
    public async Task An_answer_cut_off_at_its_greatest_length_is_no_proposal_but_its_cost_counts()
    {
        await GiveKeys();
        _assistant.Cut = true;
        _assistant.Answer = "<proposal>A text that stops in the mid";

        var page = await Ask("shorten", "summary");

        Assert.Contains("was cut off", page.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("stops in the mid", page.Text, StringComparison.Ordinal);
        using var store = _studio.Store();
        var use = Assert.Single(store.AssistantRequests(DateTime.MinValue));
        Assert.Equal("failed", use.Outcome);
        Assert.True(use.Cost > 0m);
    }

    [Fact]
    public async Task A_picture_is_made_looked_at_described_and_accepted_as_an_item_of_the_project_shown_to_nobody()
    {
        await GiveKeys();
        const string Picture = $"/en/{Collection}/picture/entities/character-rostam";
        var form = await _desk.Get(Picture);
        Assert.Contains("A wide cinematic picture of Rostam: A corrected summary.", form.Html, StringComparison.Ordinal);

        var made = await _desk.Submit(Picture, "draw", ("prompt", "Rostam at dusk, wide."), ("Drawn.By", "a writer"));

        Assert.Equal(("gpt-image-2.6-sunburst", "Rostam at dusk, wide.", "2560x1088", "high"), Assert.Single(_assistant.Drawn));
        var draft = DraftAddress().Match(made.Html).Groups[1].Value;
        var shown = await _studio.Get(draft);
        Assert.Equal(HttpStatusCode.OK, shown.Status);
        Assert.Equal(HttpStatusCode.NotFound, (await _studio.Get("/picture-drafts/" + new string('0', 32))).Status);

        // Claude looks at the picture and drafts its text alternative in both languages.
        _assistant.Answer = "<english>Rostam stands on a plain at dusk.</english><persian>رستم هنگام غروب در دشتی ایستاده است.</persian>";
        var described = await _desk.SubmitOn(made, "describe", ("Looking.By", "a writer"));
        Assert.NotNull(Assert.Single(_assistant.Written).Image);
        Assert.Contains("Rostam stands on a plain at dusk.", described.Html, StringComparison.Ordinal);

        var accepted = await _desk.SubmitOn(described, "accept", ("id", "media-dastan-character-rostam"),
            ("label-en", "Rostam"), ("label-fa", "رستم"), ("caption-en", "A picture made for Dastan of Rostam."), ("caption-fa", "تصویری از رستم."),
            ("altText-en", "Rostam stands on a plain at dusk."), ("altText-fa", "رستم هنگام غروب در دشتی ایستاده است."),
            ("kind", "later_artwork_of_literary_narrative"), ("source", "src-ganjoor-s02"), ("Accepting.By", "a writer"), ("Accepting.Reason", "A picture made with gpt-image-2.6-sunburst, looked at and accepted."));

        Assert.EndsWith("record/media/media-dastan-character-rostam?done=added", accepted.Arrived, StringComparison.Ordinal);
        using var store = _studio.Store();
        var item = store.Record(Collection, "media", "media-dastan-character-rostam")!.Body;
        Assert.Equal(("original_project_content", "draft_pending_visual_review", false), ((string?)item["rights"]!["status"], (string?)item["altTextStatus"], (bool)item["demoRenderEligibility"]!["allowed"]!));
        Assert.Equal("""["character-rostam"]""", item["depictedEntityIds"]!.ToJsonString());
        Assert.Equal(2, item["sizes"]!.AsArray().Count);
        Assert.Equal("رستم هنگام غروب در دشتی ایستاده است.", (string?)store.Texts(Collection, "media", "media-dastan-character-rostam").Single(texts => texts.Language == "fa").Texts["altText"]);
        Assert.Contains("Prompt (gpt-image-2.6-sunburst): Rostam at dusk, wide.", store.History(Collection, "media", "media-dastan-character-rostam").Single().Reason, StringComparison.Ordinal);

        // The picture that waited is gone; what the two requests cost is counted.
        Assert.Equal(HttpStatusCode.NotFound, (await _studio.Get(draft)).Status);
        Assert.Equal(["describe", "picture"], store.AssistantRequests(DateTime.MinValue).Select(use => use.Task));
    }

    [Fact]
    public async Task The_settings_and_the_pages_of_the_assistance_are_there_in_both_languages_and_linked_from_a_record()
    {
        var record = await _studio.Get($"/fa/{Collection}/record/entities/character-rostam");
        var settings = await _studio.Get("/fa/assistance");
        var picture = await _studio.Get($"/en/{Collection}/picture/relations/relation-01");

        Assert.Contains($"{Collection}/assist/entities/character-rostam", record.Links);
        Assert.Contains($"{Collection}/picture/entities/character-rostam", record.Links);
        Assert.Contains("تنظیمات دستیار", settings.Text, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, picture.Status);
    }

    [Fact]
    public void A_comparison_of_two_texts_gives_both_back()
    {
        var parts = TextDiff.Words("The king sends Rostam away.", "The old king sends Rostam.");

        Assert.Equal("The king sends Rostam away.", string.Concat(parts.Where(part => part.Kind != "added").Select(part => part.Text)));
        Assert.Equal("The old king sends Rostam.", string.Concat(parts.Where(part => part.Kind != "removed").Select(part => part.Text)));
        Assert.Contains(parts, part => part is { Kind: "added", Text: "old " });
    }

    [Fact]
    public void An_answer_without_marks_is_the_proposal_itself()
    {
        Assert.Equal(new AssistantProposal("Plain text.", null), AssistantDesk.Read("  Plain text. "));
        Assert.Equal(new AssistantProposal("New.", "Why."), AssistantDesk.Read("Sure.\n<proposal>\nNew.\n</proposal>\n<notes>Why.</notes>"));
    }

    [GeneratedRegex("src=\"(/picture-drafts/[0-9a-f]{32})\"")]
    private static partial Regex DraftAddress();
}
