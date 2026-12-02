using System.Collections.Immutable;

namespace Vafadar.Dastan.Studio.Site.Assistance;

/// <summary>What a task of the assistance makes.</summary>
public enum AssistantKind
{
    /// <summary>A text for a field of a record: a proposal an editor accepts, changes or leaves.</summary>
    Text,

    /// <summary>A picture for a record.</summary>
    Picture,

    /// <summary>The text alternative of a picture, written after looking at it.</summary>
    Description,
}

/// <summary>
/// One task of the assistance (D-125): what it does, which service and model it uses unless the settings say
/// otherwise, and the prompt it starts with, which an editor may change before sending and the owner in the
/// settings.
/// </summary>
/// <param name="Id">The name of the task.</param>
/// <param name="Kind">What it makes.</param>
/// <param name="Provider">The service it uses by default.</param>
/// <param name="Model">The model it uses by default.</param>
/// <param name="Prompt">The prompt it starts with.</param>
/// <param name="Groups">The groups of records it is offered for.</param>
public sealed record AssistantTask(string Id, AssistantKind Kind, string Provider, string Model, string Prompt, ImmutableArray<string> Groups);

/// <summary>The tasks of the assistance, the services it knows and the prices it starts with.</summary>
public static class AssistantTasks
{
    /// <summary>The service of Anthropic: Claude, through the Messages API.</summary>
    public const string Anthropic = "anthropic";

    /// <summary>The service of OpenAI: pictures through the Images API, texts through the Responses API.</summary>
    public const string OpenAi = "openai";

    /// <summary>The services, in the order the settings show them.</summary>
    public static readonly ImmutableArray<string> Providers = [Anthropic, OpenAi];

    /// <summary>The model of Claude every text task starts with.</summary>
    public const string Claude = "claude-opus-5-5";

    /// <summary>The model of pictures the picture task starts with.</summary>
    public const string Painter = "gpt-image-2.6-sunburst";

    /// <summary>The fields of a record a text task may write, by the group of the record.</summary>
    public static readonly ImmutableDictionary<string, ImmutableArray<string>> Fields = new Dictionary<string, ImmutableArray<string>>
    {
        ["entities"] = ["label", "summary"],
        ["events"] = ["label", "summary", "telling"],
        ["relations"] = ["label"],
        ["media"] = ["label", "caption", "altText"],
        ["threads"] = ["label", "summary"],
    }.ToImmutableDictionary();

    /// <summary>Gets the tasks, in the order a page offers them.</summary>
    public static ImmutableArray<AssistantTask> All { get; } =
    [
        new("review", AssistantKind.Text, Anthropic, Claude, """
            Read the text of this field against the texts of its sources given below. Name every statement the
            sources do not support, and everything they say differently, in the notes. Then give the text corrected
            so that it says only what the sources support, keeping its length, its tone and the names as the
            collection writes them. When the text is right as it is, give it unchanged and say so in the notes.
            """, ["entities", "events", "relations", "media", "threads"]),
        new("translate", AssistantKind.Text, Anthropic, Claude, """
            Write the Persian text of this field for the Persian pages of Dastan, from its English text. When a
            Persian text is already there, read it against the English and improve it. Write natural literary
            Persian, not a word-for-word translation, and use the Persian names the collection already uses (given
            below). Keep the meaning exactly; add nothing.
            """, ["entities", "events", "relations", "media", "threads"]),
        new("shorten", AssistantKind.Text, Anthropic, Claude, """
            Make this text follow the rules of Dastan for titles and summaries. A title is the short name the
            record is best known by: lineage, an epithet after a comma, how long somebody reigned or a note in
            brackets belong to the summary, not to the title; prefer the better-known name (Iran rather than
            Sistan and Zabol). A summary is one or two plain sentences of what the record is. Say in the notes
            what was moved out of a title, so that it can be put into the summary.
            """, ["entities", "events", "relations", "threads"]),
        new("telling", AssistantKind.Text, Anthropic, Claude, """
            Write the telling of this step: what happens in it, told again in plain and vivid prose for a general
            reader, in three to five short paragraphs separated by an empty line. Tell only what the sources and
            the summary of the step say; invent no details, names or speeches. Do not tell what happens in later
            steps of the story.
            """, ["events"]),
        new("picture", AssistantKind.Picture, OpenAi, Painter, """
            A wide cinematic picture of {label}: {summary}
            Somewhat realistic – not a photograph of actors and not a painting –, with the light of a film, depth
            of field, a lens of about 50 mm and real textures of cloth, metal, skin, fur and feathers. The dress,
            arms and landscapes of the story's own time and place, not of another; the subject in the middle third,
            the left and right thirds calmer and darker. No text, letters, calligraphy, signature, watermark, logo,
            frame or border; no cartoon, comic, video game or 3D-render look; no modern objects; no copy of an
            existing painting.
            """, ["entities", "events"]),
        new("describe", AssistantKind.Description, Anthropic, Claude, """
            Write the text alternative of this picture for somebody who cannot see it: what it shows, plainly, in
            one to three sentences – who or what is where, what they do, the light and the place. Name only the
            record the picture was made for; do not guess other names. Do not begin with "A picture of".
            """, ["media"]),
    ];

    /// <summary>Returns the task of that name.</summary>
    public static AssistantTask? Named(string? id) => All.FirstOrDefault(task => task.Id == id);

    /// <summary>
    /// The prices a model starts with, in US dollars per million tokens that go in and come out. A model that is
    /// not named here has no price until the owner gives it one, and is not asked until then: the monthly limit
    /// counts what was spent.
    /// </summary>
    public static readonly ImmutableDictionary<string, (decimal In, decimal Out)> Prices = new Dictionary<string, (decimal, decimal)>
    {
        ["claude-opus-5-5"] = (4m, 20m),
        ["claude-sonnet-5-5"] = (2m, 10m),
        ["claude-haiku-5-5"] = (0.10m, 0.50m),
        ["gpt-image-2.6-sunburst"] = (8m, 30m),
        ["gpt-image-2.6-flare"] = (8m, 30m),
    }.ToImmutableDictionary(StringComparer.Ordinal);

    /// <summary>The sizes a picture can be made in: a wide head first.</summary>
    public static readonly ImmutableArray<string> Sizes = ["2560x1088", "1536x1024", "1024x1024", "1024x1536"];

    /// <summary>The qualities a picture can be made in.</summary>
    public static readonly ImmutableArray<string> Qualities = ["high", "medium", "low"];

    /// <summary>The limit a month starts with, in US dollars, before the owner sets one.</summary>
    public const decimal MonthlyLimit = 20m;
}
