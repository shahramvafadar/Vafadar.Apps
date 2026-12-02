using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using Vafadar.Dastan.Store;

namespace Vafadar.Dastan.Studio.Site.Assistance;

/// <summary>Why a request to a service was not sent or not answered; a page says it in its language.</summary>
public enum AssistantProblem
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>The owner has not given the key of the service.</summary>
    NoKey,

    /// <summary>A key is kept that can no longer be read: the keys of the tool changed.</summary>
    KeyUnreadable,

    /// <summary>The model has no price, so the monthly limit could not count it.</summary>
    NoPrice,

    /// <summary>The requests of this month cost as much as the limit allows.</summary>
    Limit,

    /// <summary>The service declined the request.</summary>
    Declined,

    /// <summary>The answer reached the greatest length of a request and was cut off.</summary>
    Cut,

    /// <summary>The service could not be reached or answered with an error.</summary>
    Failed,
}

/// <summary>What a request came to.</summary>
/// <typeparam name="T">What the service answered.</typeparam>
/// <param name="Answer">The answer; nothing when there is a problem.</param>
/// <param name="Problem">The problem.</param>
/// <param name="Said">What the service said about the problem, when it said something.</param>
public sealed record AssistantOutcome<T>(T? Answer, AssistantProblem Problem = AssistantProblem.None, string? Said = null)
    where T : class;

/// <summary>A text an editor is to read: what the service proposes and what it says about it.</summary>
/// <param name="Proposal">The proposed text of the field.</param>
/// <param name="Notes">What the service said beside it.</param>
public sealed record AssistantProposal(string Proposal, string? Notes);

/// <summary>
/// Sends the requests of the assistance (D-125) for an editor: with the key and the model of the settings,
/// only while the month has not spent its limit, and keeps every request with what it cost. It changes no
/// record: what it brings back is a proposal, which becomes a change only when an editor accepts it.
/// </summary>
public sealed partial class AssistantDesk(EditorialStore store, IDataProtectionProvider protection, IAssistantClient client, TimeProvider time, IOptions<StudioOptions> options)
{
    // The texts of the sources are long; so much of each, and of all together, goes with a request.
    private const int SourceLength = 40_000;
    private const int SourcesLength = 120_000;

    private AssistantSettings? _settings;

    /// <summary>Gets the settings as the store keeps them now.</summary>
    public AssistantSettings Settings => _settings ??= AssistantSettings.Read(store, protection);

    /// <summary>Gets the first moment of this month, in universal time, from which the limit counts.</summary>
    public DateTime MonthStart
    {
        get
        {
            var now = time.GetUtcNow().UtcDateTime;
            return new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        }
    }

    /// <summary>Gets what the requests of this month cost so far, in US dollars.</summary>
    public decimal Spent => store.AssistantSpent(MonthStart);

    /// <summary>Returns why a task cannot be sent now; <see cref="AssistantProblem.None"/> when it can.</summary>
    public AssistantProblem Ready(AssistantTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        var provider = Settings.Provider(task);
        if (Settings.KeyUnreadable(provider))
        {
            return AssistantProblem.KeyUnreadable;
        }

        if (Settings.Key(provider) is null)
        {
            return AssistantProblem.NoKey;
        }

        if (Settings.Price(Settings.Model(task)) is null)
        {
            return AssistantProblem.NoPrice;
        }

        return Spent >= Settings.Limit ? AssistantProblem.Limit : AssistantProblem.None;
    }

    /// <summary>Asks for a text, and keeps the request.</summary>
    public async Task<AssistantOutcome<AssistantAnswer>> Write(AssistantTask task, string by, string? collection, string? record, string system, string text, AssistantImage? image, CancellationToken cancel = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        if (Ready(task) is not AssistantProblem.None and var problem)
        {
            return new(null, problem);
        }

        var (provider, model) = (Settings.Provider(task), Settings.Model(task));
        try
        {
            var answer = await client.Write(provider, model, Settings.Key(provider)!, system, text, image, cancel).ConfigureAwait(false);
            if (answer.Cut)
            {
                // A text cut off in the middle is no proposal: it is not shown, but what it cost is counted.
                Keep(task, by, collection, record, provider, model, answer.InputTokens, answer.OutputTokens, "failed", "The answer was cut off at the greatest length of a request.");
                return new(null, AssistantProblem.Cut);
            }

            Keep(task, by, collection, record, provider, model, answer.InputTokens, answer.OutputTokens, answer.Declined ? "refused" : "answered", null);
            return answer.Declined || answer.Text.Length == 0 ? new(null, AssistantProblem.Declined) : new(answer);
        }
        catch (AssistantException failed)
        {
            Keep(task, by, collection, record, provider, model, 0, 0, "failed", failed.Message);
            return new(null, AssistantProblem.Failed, failed.Message);
        }
        catch (HttpRequestException failed)
        {
            Keep(task, by, collection, record, provider, model, 0, 0, "failed", failed.Message);
            return new(null, AssistantProblem.Failed, failed.Message);
        }
        catch (TaskCanceledException failed) when (!cancel.IsCancellationRequested)
        {
            Keep(task, by, collection, record, provider, model, 0, 0, "failed", "The service did not answer in time.");
            return new(null, AssistantProblem.Failed, failed.Message);
        }
    }

    /// <summary>Asks for a picture, and keeps the request.</summary>
    public async Task<AssistantOutcome<AssistantPicture>> Draw(AssistantTask task, string by, string collection, string record, string prompt, CancellationToken cancel = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        if (Ready(task) is not AssistantProblem.None and var problem)
        {
            return new(null, problem);
        }

        var (provider, model) = (Settings.Provider(task), Settings.Model(task));
        try
        {
            var picture = await client.Draw(provider, model, Settings.Key(provider)!, prompt, Settings.Size, Settings.Quality, cancel).ConfigureAwait(false);
            Keep(task, by, collection, record, provider, model, picture.InputTokens, picture.OutputTokens, "answered", null);
            return new(picture);
        }
        catch (Exception failed) when (failed is AssistantException or HttpRequestException or FormatException || (failed is TaskCanceledException && !cancel.IsCancellationRequested))
        {
            Keep(task, by, collection, record, provider, model, 0, 0, "failed", failed.Message);
            return new(null, AssistantProblem.Failed, failed.Message);
        }
    }

    private void Keep(AssistantTask task, string by, string? collection, string? record, string provider, string model, long input, long output, string outcome, string? problem)
    {
        var (perIn, perOut) = Settings.Price(model) ?? (0m, 0m);
        var cost = decimal.Round(((input * perIn) + (output * perOut)) / 1_000_000m, 6);
        store.KeepAssistantRequest(new AssistantRequest(by, task.Id, provider, model, collection, record, input, output, cost, outcome, problem));
    }

    // --- what goes with a request ---

    /// <summary>The instructions every text task is sent with: who it writes for, and how it answers.</summary>
    public static string Instructions(string language) => $"""
        You help the editors of Dastan, a site that tells stories, myths and history from their sources, with
        pictures and a chart of time. You are given one field of one record of a collection, the record itself,
        and what else is needed. You write proposals; an editor reads every proposal and decides. Never say that
        something was reviewed or checked by a person.

        Answer with the new text of the field between <proposal> and </proposal>, in {language}, as plain text
        without Markdown; paragraphs are separated by an empty line. Put what you have to say about it – what you
        changed and why, what the sources do not support, what an editor should check – between <notes> and
        </notes>, in English. Write nothing outside these two.
        """;

    /// <summary>The instructions the description of a picture is sent with.</summary>
    public const string DescriptionSystem = """
        You help the editors of Dastan, a site that tells stories, myths and history from their sources. You are
        given a picture that was made for one record, and the record. An editor reads what you write and decides.

        Answer with the text alternative in English between <english> and </english>, and the same in natural
        Persian between <persian> and </persian>, as plain text. Write nothing outside these two.
        """;

    /// <summary>
    /// Writes the request of a text task: the prompt of the editor, then the field as it is, the record, its texts
    /// in Persian, the texts of its sources and – for a step – the other steps of the story. Nothing private goes
    /// with it: a collection holds only what is to be published.
    /// </summary>
    public string Request(string prompt, string collection, string group, JsonObject record, string field, string language)
    {
        ArgumentNullException.ThrowIfNull(record);
        var persian = store.Texts(collection, group, (string)record["id"]!).Where(text => text.Language == "fa").Select(text => text.Texts).FirstOrDefault();
        var english = (string?)record[field] ?? string.Empty;
        var current = language == "fa" ? (string?)persian?[field] ?? string.Empty : english;
        var written = new StringBuilder();
        written.Append(prompt.Trim()).Append("\n\n");
        written.Append(CultureInfo.InvariantCulture, $"<field name=\"{field}\" language=\"{language}\">\n{current}\n</field>\n\n");
        if (language == "fa")
        {
            written.Append(CultureInfo.InvariantCulture, $"<english>\n{english}\n</english>\n\n");
        }

        written.Append(CultureInfo.InvariantCulture, $"<record group=\"{group}\">\n{record.ToJsonString(Indented)}\n</record>\n\n");
        if (persian is not null)
        {
            written.Append(CultureInfo.InvariantCulture, $"<persian-texts>\n{persian.ToJsonString(Indented)}\n</persian-texts>\n\n");
        }

        if (language == "fa")
        {
            written.Append("<persian-names>\n").AppendJoin('\n', Names(collection)).Append("\n</persian-names>\n\n");
        }

        if (group == "events")
        {
            written.Append("<steps-of-the-story>\n");
            foreach (var step in store.Records(collection, "events"))
            {
                var body = store.Record(collection, "events", step.Id)?.Body;
                written.Append(CultureInfo.InvariantCulture, $"{(string?)body?["order"]?.ToString() ?? "?"}. {step.Label}{(step.Id == (string?)record["id"] ? " (this step)" : string.Empty)}: {(string?)body?["summary"]}\n");
            }

            written.Append("</steps-of-the-story>\n\n");
        }

        written.Append(Sources(collection, record));
        return written.ToString();
    }

    /// <summary>Writes the request of the description of a picture: the prompt and the record the picture was made for.</summary>
    public static string DescriptionRequest(string prompt, string label, string? summary) =>
        $"{prompt.Trim()}\n\n<record>\n{label}{(string.IsNullOrWhiteSpace(summary) ? string.Empty : ": " + summary)}\n</record>";

    // The English and Persian names of the entities, so that a Persian text calls them as the collection does.
    private IEnumerable<string> Names(string collection)
    {
        foreach (var entity in store.Records(collection, "entities"))
        {
            if (store.Texts(collection, "entities", entity.Id).FirstOrDefault(text => text.Language == "fa").Texts?["label"] is JsonValue name)
            {
                yield return $"{entity.Label} = {name}";
            }
        }
    }

    // The sources of a record, each with its title and – where the tool was told the folder of their saved texts –
    // what it says.
    private string Sources(string collection, JsonObject record)
    {
        var ids = (record["sourceIds"] as JsonArray ?? []).Select(id => (string?)id).OfType<string>().Distinct(StringComparer.Ordinal).ToList();
        if (ids.Count == 0)
        {
            return string.Empty;
        }

        var written = new StringBuilder("<sources>\n");
        var left = SourcesLength;
        foreach (var id in ids)
        {
            var source = store.Record(collection, "sources", id)?.Body;
            written.Append(CultureInfo.InvariantCulture, $"<source id=\"{id}\" title=\"{(string?)source?["title"]}\" url=\"{(string?)source?["url"]}\">\n");
            if (SourceText(collection, id) is { } text && left > 0)
            {
                var part = text.Length > Math.Min(SourceLength, left) ? text[..Math.Min(SourceLength, left)] + "\n[…]" : text;
                left -= part.Length;
                written.Append(part).Append('\n');
            }
            else
            {
                written.Append("(The text of this source is not at hand.)\n");
            }

            written.Append("</source>\n");
        }

        return written.Append("</sources>\n").ToString();
    }

    // The saved text of a source (Studio:Sources/<collection>/<source>.txt), as the evidence of the content uses it.
    private string? SourceText(string collection, string source)
    {
        if (options.Value.Sources is not { Length: > 0 } folder || !SafeName().IsMatch(collection) || !SafeName().IsMatch(source))
        {
            return null;
        }

        var file = Path.Combine(folder, collection, source + ".txt");
        return File.Exists(file) ? File.ReadAllText(file) : null;
    }

    /// <summary>Reads what a service answered to a text task: the proposal between its marks, and the notes.</summary>
    public static AssistantProposal Read(string answer)
    {
        ArgumentNullException.ThrowIfNull(answer);
        var proposal = Between(answer, "proposal");
        var notes = Between(answer, "notes");
        return new AssistantProposal(proposal ?? (notes is null ? answer.Trim() : string.Empty), notes);
    }

    /// <summary>Reads the text alternative in both languages.</summary>
    public static (string? English, string? Persian) ReadDescription(string answer) => (Between(answer, "english"), Between(answer, "persian"));

    private static string? Between(string text, string mark)
    {
        var match = Regex.Match(text, $"<{mark}>(.*?)</{mark}>", RegexOptions.Singleline, TimeSpan.FromSeconds(1));
        return match.Success ? match.Groups[1].Value.Trim() : null;
    }

    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    [GeneratedRegex("^[A-Za-z0-9][A-Za-z0-9._-]{0,199}$")]
    private static partial Regex SafeName();
}
