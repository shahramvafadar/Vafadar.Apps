using System.Collections.Immutable;
using System.Text.Encodings.Web;
using System.Text.Json;
using Vafadar.Dastan.Data;

namespace Vafadar.Dastan.Content;

/// <summary>
/// The commands of the writers of content (D-042). A person reads the plain answers; an assistant asks for
/// <c>--json</c> and gets the same answer as data. The answer of a command is also its exit code: 0 when all is
/// well, 1 when a content file cannot be used, 2 when the command itself was not understood.
/// </summary>
public static class ContentCommands
{
    /// <summary>The exit code when everything asked for is in order.</summary>
    public const int Done = 0;

    /// <summary>The exit code when a content file cannot be used.</summary>
    public const int NotUsable = 1;

    /// <summary>The exit code when the command was not understood.</summary>
    public const int NotUnderstood = 2;

    private const string Usage = """
        The command of the writers of Dastan's content. The guide is src/Apps/Dastan/docs/content-guide.md.

          check <file or folder>… [--json]
              Reads each file exactly as the site reads it and says whether the site can use it. A folder
              stands for every content file in it; a translation is checked with the file it translates.

          vocabulary [collection|comparison|kinds] [--json]
              Lists every field that takes one of a fixed set of values, with the values. "kinds" is the
              list of kinds of a content root (kinds.json), whose keys a record names in its field kinds.

          template collection|subject|comparison <id> [--out <file>]
              Writes the smallest file of that kind the site accepts, to start from. Never over a file.
              "collection" tells a story; "subject" is about a company, a club, a person and tells none.

          quotes <collection> --quotes <file> --sources <folder> [--json]
              Compares the passages the statements of a collection rest on with their sources. The file of
              quotes names for each passage the record, the source and the words quoted; the folder holds a
              copy of each source as plain text, <source id>.txt. Both are the writer's own and belong to no
              collection. Says which quotes are not in their source, which sources have no copy and how many
              statements have no quote. A relation "during" without a quote of its own stands on the quoted
              dates of both ends when the event lies wholly inside the period. Asks no address of the network
              and changes nothing.

          evidence <content root> --quotes <folder> --sources <folder> [--out <folder>] [--require <percent>] [--json]
              The evidence manifest (ADR 0033): every claim of every collection and comparison of the root –
              summaries, facts, dated statements, relations, events, items – with its identity, the hash of
              what it asserts, its sources and its support. Reports four states apart: whether each file is
              usable; how many evidence entries match their saved copy, and how many copies are not here; how
              far the claims are covered – by an entry, by their own sources only, by their entity’s only, by
              nothing, stale, disputed; and how many were reviewed. With --out it writes one manifest per file
              and carries approvals over by their hash. Exits 1 only when a file is not usable, or when
              --require is given and fewer than that percent of the statements have a matched entry: a gate
              that is asked for. The copies may not be published; without them an entry is not matched.

          revision <file> --number <n> --date <yyyy-MM-dd> --out <file> [--previous <file>] [--note <text>]
              For the editors: makes a published revision out of their working file – numbered, with the
              history of the revisions before and what this one changes. Refuses a file in which a statement
              is not reviewed or a review is not recorded. Never over a file.

          reports forget <database> [--kept-days <n> | --looked-at-before <yyyy-MM-dd>]
              For whoever runs the site: deletes the reports of visitors that an editor looked at more than
              90 days ago – or another number of days, or before a day that is named. A report nobody has
              looked at is never deleted. Places visitors proposed that an editor decided before that
              day are deleted the same way; one nobody has decided never is. Says how many were deleted.
              Nothing runs it by itself.

          photos sizes <folder>
              For whoever runs the site: makes the smaller size of every photograph of the visitors that has
              none yet – those that were brought in before the site made sizes. The folder is the folder
              "media" inside the folder of the photographs. Says how many were made; changes no photograph.

        """ + StoreCommands.Usage + EditorCommands.Usage + OperatorCommands.Usage + """

        Exit code: 0 in order, 1 a content file cannot be used, 2 the command was not understood.
        """;

    private static readonly JsonWriterOptions Json = new() { Indented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Runs a command.</summary>
    /// <param name="arguments">The words of the command.</param>
    /// <param name="output">Where the answer is written.</param>
    /// <param name="today">The day a template is written on.</param>
    /// <returns>The exit code.</returns>
    /// <param name="time">The clock of the store; the system's when nothing is given.</param>
    /// <param name="secret">Asks for a text that is not shown while it is typed – a password; nothing when nobody can be asked.</param>
    public static int Run(IReadOnlyList<string> arguments, TextWriter output, DateOnly today, TimeProvider? time = null, Func<string, string?>? secret = null)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        ArgumentNullException.ThrowIfNull(output);

        var json = arguments.Contains("--json", StringComparer.Ordinal);
        var words = arguments.Where(argument => argument != "--json").ToList();
        return words switch
        {
            ["check", _, ..] => Check(words[1..], output, json),
            ["vocabulary"] => Vocabulary(null, output, json),
            ["vocabulary", "collection" or "comparison" or "kinds"] => Vocabulary(words[1], output, json),
            ["template", "collection" or "subject" or "comparison", _] => Template(words[1], words[2], null, output, today),
            ["template", "collection" or "subject" or "comparison", _, "--out", _] => Template(words[1], words[2], words[4], output, today),
            ["quotes", _, "--quotes", _, "--sources", _] => Quotes(words[1], words[3], words[5], output, json),
            ["quotes", _, "--sources", _, "--quotes", _] => Quotes(words[1], words[5], words[3], output, json),
            ["revision", _, ..] => Revision(words[1], words[2..], output),
            ["evidence", _, ..] => Evidence(words[1], words[2..], output, json),
            ["reports", "forget", _, "--looked-at-before", _] => ForgetReports(words[2], words[4], output),
            ["photos", "sizes", _] => PhotoSizesOf(words[2], output),
            ["reports", "forget", _] => ForgetReports(words[2], today.AddDays(-ReportsKeptDays).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), output),
            ["reports", "forget", _, "--kept-days", _] => int.TryParse(words[4], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var days) && days <= 36500
                ? ForgetReports(words[2], today.AddDays(-days).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), output)
                : NotAsked(output),
            ["notices" or "people" or "database" or "mail", ..] => OperatorCommands.Run(words, output, time ?? TimeProvider.System) ?? NotAsked(output),
            ["store", "editor" or "editors", ..] => EditorCommands.Run(words[1..], output, time ?? TimeProvider.System, secret) ?? NotAsked(output),
            ["store", ..] => StoreCommands.Run(words[1..], output, time ?? TimeProvider.System) ?? NotAsked(output),
            _ => NotAsked(output),
        };
    }

    /// <summary>
    /// How many days a report of a visitor is kept after an editor looked at it, when whoever runs the site
    /// names no other number (step 16.11): long enough to come back to it, not longer than it is of use.
    /// </summary>
    public const int ReportsKeptDays = 90;

    private static int ForgetReports(string folder, string day, TextWriter output)
    {
        if (!DateOnly.TryParseExact(day, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var before))
        {
            output.WriteLine($"{day} is no day; write it as 2026-11-18.");
            return NotUnderstood;
        }

        if (OperatorCommands.Delivered(folder, output) is not { } database)
        {
            return NotUsable;
        }

        var forgotten = new ReportBox(database).Forget(before);
        output.WriteLine($"Deleted {forgotten} report(s) that were looked at before {day}.");

        // What visitors write to the editors is kept as long as it is of use, whatever it is: a place that
        // was proposed and decided before that day goes the same way (D-085).
        var proposals = new ProposalBox(database).Forget(before);
        output.WriteLine($"Deleted {proposals} proposed place(s) that were decided before {day}.");
        return 0;
    }

    private static int PhotoSizesOf(string folder, TextWriter output)
    {
        if (!Directory.Exists(folder))
        {
            output.WriteLine($"{folder}: there is no such folder.");
            return NotUsable;
        }

        output.WriteLine($"Made {PhotoSizes.MakeMissing(folder)} smaller size(s).");
        return 0;
    }

    private static int Quotes(string collection, string quotes, string sources, TextWriter output, bool json)
    {
        if (!Directory.Exists(sources))
        {
            output.WriteLine($"{sources}: there is no such folder.");
            return NotUsable;
        }

        var report = QuoteCheck.Compare(collection, quotes, sources);
        if (json)
        {
            Write(output, writer =>
            {
                writer.WriteStartObject();
                writer.WriteBoolean("inOrder", report.InOrder);
                writer.WriteNumber("compared", report.Compared);
                writer.WriteNumber("found", report.Found);
                writer.WriteNumber("statementsWithoutQuote", report.WithoutQuote);
                writer.WriteNumber("shownByDates", report.ShownByDates);
                writer.WriteStartArray("problems");
                foreach (var problem in report.Problems)
                {
                    writer.WriteStringValue(problem);
                }

                writer.WriteEndArray();
                writer.WriteStartArray("sourcesWithoutCopy");
                foreach (var source in report.WithoutCopy)
                {
                    writer.WriteStringValue(source);
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
            });
            return report.InOrder ? Done : NotUsable;
        }

        foreach (var problem in report.Problems)
        {
            output.WriteLine(problem);
        }

        foreach (var source in report.WithoutCopy)
        {
            output.WriteLine($"{source}: the folder holds no copy ({source}.txt); its quotes were not compared.");
        }

        output.WriteLine($"{report.Found} of {report.Compared} quote(s) stand in their source. {report.WithoutQuote} statement(s) of the collection have no quote.");
        if (report.ShownByDates > 0)
        {
            output.WriteLine($"{report.ShownByDates} relation(s) \"during\" stand on the quoted dates of both ends.");
        }
        return report.InOrder ? Done : NotUsable;
    }

    // The evidence of a content root, in four states (ADR 0033 §4).
    private static int Evidence(string root, IReadOnlyList<string> rest, TextWriter output, bool json)
    {
        var given = new Dictionary<string, string>(StringComparer.Ordinal);
        for (var i = 0; i + 1 < rest.Count; i += 2)
        {
            given[rest[i]] = rest[i + 1];
        }

        if (rest.Count % 2 != 0 || given.Keys.Any(key => key is not ("--quotes" or "--sources" or "--out" or "--require"))
            || !given.TryGetValue("--quotes", out var quotes) || !given.TryGetValue("--sources", out var copies) || !Directory.Exists(root))
        {
            return NotAsked(output);
        }

        double? required = null;
        if (given.TryGetValue("--require", out var asked))
        {
            if (!double.TryParse(asked, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var percent) || percent is < 0 or > 100)
            {
                return NotAsked(output);
            }

            required = percent;
        }

        var files = new[] { "samples", "comparisons" }
            .Select(folder => Path.Combine(root, folder))
            .Where(Directory.Exists)
            .SelectMany(folder => Directory.EnumerateFiles(folder, "*.json"))
            .Where(file => !Path.GetFileNameWithoutExtension(file).Contains('.', StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .ToList();
        var reports = new List<EvidenceReport>();
        foreach (var file in files)
        {
            var name = Path.GetFileNameWithoutExtension(file);
            var document = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(file)) as System.Text.Json.Nodes.JsonObject ?? [];
            var target = given.TryGetValue("--out", out var folder) ? Path.Combine(folder, name + ".evidence.json") : null;
            var previous = target is not null && File.Exists(target) ? System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(target)) as System.Text.Json.Nodes.JsonObject : null;
            var report = EvidenceManifest.Read(file, Path.Combine(quotes, name + ".quotes.json"), Path.Combine(copies, name), previous);
            reports.Add(report);
            if (target is not null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                using var writer = new StringWriter(System.Globalization.CultureInfo.InvariantCulture);
                EvidenceManifest.Write(report, document, previous, writer);
                File.WriteAllText(target, writer.ToString());
            }
        }

        // A statement is what a source can say in a sentence or a row: relations, events, dated statements, items.
        static bool Statement(ClaimEvidence claim) => claim.Claim.Kind is "relation" or "event" or "dated" or "item";
        var statements = reports.SelectMany(report => report.Claims).Where(Statement).ToList();
        var matchedShare = statements.Count == 0 ? 100.0 : 100.0 * statements.Count(claim => claim.Evidence == "matched") / statements.Count;
        var unusable = reports.Where(report => !report.FormatProblems.IsEmpty).ToList();
        var passed = unusable.Count == 0 && (required is not { } least || matchedShare >= least);
        var invariant = System.Globalization.CultureInfo.InvariantCulture;
        if (json)
        {
            Write(output, writer =>
            {
                writer.WriteStartObject();
                writer.WriteNumber("files", reports.Count);
                writer.WriteNumber("unusableFiles", unusable.Count);
                writer.WriteNumber("claims", reports.Sum(report => report.Claims.Length));
                writer.WriteNumber("statements", statements.Count);
                writer.WriteNumber("matched", reports.Sum(report => report.Matched));
                writer.WriteNumber("notFound", reports.Sum(report => report.NotFound));
                writer.WriteNumber("inaccessible", reports.Sum(report => report.Inaccessible));
                writer.WriteNumber("citedOnly", reports.Sum(report => report.CitedOnly));
                writer.WriteNumber("entityLevelOnly", reports.Sum(report => report.EntityLevelOnly));
                writer.WriteNumber("missing", reports.Sum(report => report.Missing));
                writer.WriteNumber("stale", reports.Sum(report => report.Stale));
                writer.WriteNumber("disputed", reports.Sum(report => report.Disputed));
                writer.WriteNumber("reviewed", reports.Sum(report => report.Reviewed));
                writer.WriteNumber("statementsMatchedPercent", Math.Round(matchedShare, 1));
                writer.WriteBoolean("passed", passed);
                writer.WriteEndObject();
            });
            return passed ? Done : NotUsable;
        }

        output.WriteLine("1. Format and references");
        output.WriteLine($"   {reports.Count - unusable.Count} of {reports.Count} files usable by the site");
        foreach (var report in unusable)
        {
            output.WriteLine($"   {report.Dataset}: {string.Join("; ", report.FormatProblems)}");
        }

        output.WriteLine("2. Evidence entries against the saved copies");
        output.WriteLine($"   matched {reports.Sum(report => report.Matched)}, not found {reports.Sum(report => report.NotFound)}, copy not available here {reports.Sum(report => report.Inaccessible)}");
        output.WriteLine("3. Coverage of the claims");
        output.WriteLine($"   claims {reports.Sum(report => report.Claims.Length)}, statements among them {statements.Count}; statements with a matched entry {matchedShare.ToString("0.0", invariant)} %");
        output.WriteLine($"   own sources only {reports.Sum(report => report.CitedOnly)}, the entity's sources only {reports.Sum(report => report.EntityLevelOnly)}, no source {reports.Sum(report => report.Missing)}, stale {reports.Sum(report => report.Stale)}, disputed {reports.Sum(report => report.Disputed)}");
        output.WriteLine("4. Review");
        output.WriteLine($"   reviewed and still holding {reports.Sum(report => report.Reviewed)} of {reports.Sum(report => report.Claims.Length)}; a matched entry is no review");
        if (required is { } gate)
        {
            output.WriteLine(passed ? $"The gate of {gate.ToString(invariant)} % holds." : $"The gate of {gate.ToString(invariant)} % does not hold.");
        }

        return passed ? Done : NotUsable;
    }

    private static int NotAsked(TextWriter output)
    {
        output.WriteLine(Usage);
        return NotUnderstood;
    }

    private static int Check(IReadOnlyList<string> paths, TextWriter output, bool json)
    {
        var reports = new List<ContentReport>();
        foreach (var path in paths)
        {
            if (Directory.Exists(path))
            {
                var files = ContentCheck.FilesOf(path);
                if (files.IsEmpty && ContentCheck.IsContentRoot(path))
                {
                    // A content root that is not written into yet: nothing the site could not use.
                    reports.Add(new ContentReport(Path.GetFullPath(path), ContentCheck.EmptyRoot, [], [("collections", "0"), ("comparisons", "0")]));
                }
                else if (files.IsEmpty)
                {
                    reports.Add(new ContentReport(Path.GetFullPath(path), null, [$"{path}: the folder holds no content file."], []));
                }

                reports.AddRange(files.Select(ContentCheck.File));
            }
            else
            {
                reports.Add(ContentCheck.File(path));
            }
        }

        // A translation and the file it translates are one check.
        reports = [.. reports.DistinctBy(report => (report.File, string.Join('\n', report.Problems)))];
        if (json)
        {
            Write(output, writer =>
            {
                writer.WriteStartObject();
                writer.WriteBoolean("usable", reports.TrueForAll(report => report.IsUsable));
                writer.WriteStartArray("files");
                foreach (var report in reports)
                {
                    writer.WriteStartObject();
                    writer.WriteString("file", report.File);
                    writer.WriteString("format", report.Format);
                    writer.WriteBoolean("usable", report.IsUsable);
                    writer.WriteStartArray("problems");
                    foreach (var problem in report.Problems)
                    {
                        writer.WriteStringValue(problem);
                    }

                    writer.WriteEndArray();
                    writer.WriteStartArray("notices");
                    foreach (var notice in report.Notices)
                    {
                        writer.WriteStringValue(notice);
                    }

                    writer.WriteEndArray();
                    writer.WriteStartObject("summary");
                    foreach (var (name, value) in report.Summary)
                    {
                        writer.WriteString(name, value);
                    }

                    writer.WriteEndObject();
                    writer.WriteEndObject();
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
            });
        }
        else
        {
            foreach (var report in reports)
            {
                output.WriteLine($"{report.File}{(report.Format is null ? null : $"  ({report.Format})")}");
                if (report.IsUsable)
                {
                    output.WriteLine(report.Format == ContentCheck.EmptyRoot
                        ? "  In order, and empty: the folder holds no collection and no comparison yet."
                        : "  In order: the site can use this file.");
                    foreach (var (name, value) in report.Summary)
                    {
                        output.WriteLine($"    {name}: {value}");
                    }

                    foreach (var notice in report.Notices)
                    {
                        output.WriteLine($"  Notice: {notice}");
                    }
                }
                else
                {
                    output.WriteLine($"  Not usable: {report.Problems.Length} {(report.Problems.Length == 1 ? "problem" : "problems")}.");
                    for (var index = 0; index < report.Problems.Length; index++)
                    {
                        output.WriteLine($"    {index + 1}. {report.Problems[index]}");
                    }
                }

                output.WriteLine();
            }
        }

        return reports.TrueForAll(report => report.IsUsable) ? Done : NotUsable;
    }

    private static int Vocabulary(string? kind, TextWriter output, bool json)
    {
        var kinds = new List<(string Name, string Format, ImmutableArray<ContentChoices> Fields)>();
        if (kind is null or "collection")
        {
            kinds.Add(("collection", PilotSample.SchemaVersion, ContentVocabulary.Collection));
        }

        if (kind is null or "comparison")
        {
            kinds.Add(("comparison", ComparisonSample.FormatVersion, ContentVocabulary.Comparison));
        }

        if (kind is null or "kinds")
        {
            kinds.Add(("kinds", KindsFile.FormatVersion, ContentVocabulary.Kinds));
        }

        if (json)
        {
            Write(output, writer =>
            {
                writer.WriteStartObject();
                foreach (var (name, format, fields) in kinds)
                {
                    writer.WriteStartObject(name);
                    writer.WriteString("format", format);
                    writer.WriteStartArray("fields");
                    foreach (var field in fields)
                    {
                        writer.WriteStartObject();
                        writer.WriteString("field", field.Field);
                        writer.WriteString("meaning", field.Meaning);
                        writer.WriteStartArray("values");
                        foreach (var value in field.Values)
                        {
                            writer.WriteStartObject();
                            writer.WriteString("name", value.Name);
                            if (value.Note is not null)
                            {
                                writer.WriteString("note", value.Note);
                            }

                            writer.WriteEndObject();
                        }

                        writer.WriteEndArray();
                        writer.WriteEndObject();
                    }

                    writer.WriteEndArray();
                    writer.WriteEndObject();
                }

                writer.WriteEndObject();
            });
        }
        else
        {
            foreach (var (name, format, fields) in kinds)
            {
                output.WriteLine(name == "kinds" ? $"The list of kinds, kinds.json of a content root ({format})" : $"The file of a {name} ({format})");
                output.WriteLine();
                foreach (var field in fields)
                {
                    output.WriteLine($"  {field.Field}");
                    output.WriteLine($"    {field.Meaning}");
                    foreach (var value in field.Values)
                    {
                        output.WriteLine($"      {value.Name}{(value.Note is null ? null : $"  – {value.Note}")}");
                    }

                    output.WriteLine();
                }
            }
        }

        return Done;
    }

    private static int Template(string kind, string id, string? file, TextWriter output, DateOnly today)
    {
        string text;
        try
        {
            text = kind switch
            {
                "collection" => ContentTemplates.Collection(id, today),
                "subject" => ContentTemplates.Subject(id, today),
                _ => ContentTemplates.Comparison(id, today),
            };
        }
        catch (ArgumentException refused)
        {
            output.WriteLine(refused.Message);
            return NotUnderstood;
        }

        if (file is null)
        {
            output.WriteLine(text);
            return Done;
        }

        if (File.Exists(file))
        {
            output.WriteLine($"{file} exists; a template is never written over a file.");
            return NotUnderstood;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file))!);
        File.WriteAllText(file, text + Environment.NewLine);
        output.WriteLine($"Written: {Path.GetFullPath(file)}");
        output.WriteLine("Every text that begins with REPLACE is a place for content. Check the file when it is filled.");
        return Done;
    }

    private static int Revision(string file, IReadOnlyList<string> options, TextWriter output)
    {
        // Every option is a name and a value; each is given once.
        var given = new Dictionary<string, string>(StringComparer.Ordinal);
        for (var index = 0; index < options.Count; index += 2)
        {
            if (index + 1 >= options.Count || options[index] is not ("--number" or "--date" or "--out" or "--previous" or "--note") || !given.TryAdd(options[index], options[index + 1]))
            {
                return NotAsked(output);
            }
        }

        if (!given.TryGetValue("--number", out var numbered) || !int.TryParse(numbered, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var number)
            || !given.TryGetValue("--date", out var dated) || !DateOnly.TryParseExact(dated, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var day)
            || !given.TryGetValue("--out", out var target))
        {
            return NotAsked(output);
        }

        if (File.Exists(target))
        {
            output.WriteLine($"{target} exists; a revision is never written over a file.");
            return NotUnderstood;
        }

        var result = ContentRevision.Make(new RevisionRequest(file, number, day, given.GetValueOrDefault("--previous"), given.GetValueOrDefault("--note")));
        if (result.Json is null)
        {
            output.WriteLine($"No revision: {result.Problems.Length} {(result.Problems.Length == 1 ? "reason" : "reasons")}.");
            for (var index = 0; index < result.Problems.Length; index++)
            {
                output.WriteLine($"  {index + 1}. {result.Problems[index]}");
            }

            return NotUsable;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(target))!);
        File.WriteAllText(target, result.Json + Environment.NewLine);
        output.WriteLine($"Written: {Path.GetFullPath(target)}");
        output.WriteLine($"Revision {number} of {dated}: {result.Changes.Added} added, {result.Changes.Changed} changed, {result.Changes.Removed} removed against the revision before.");
        output.WriteLine("A translation is a file of its own: put the reviewed ones beside the revision, under its name. Check the revision where it will lie.");
        return Done;
    }

    private static void Write(TextWriter output, Action<Utf8JsonWriter> write)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, Json))
        {
            write(writer);
        }

        output.WriteLine(System.Text.Encoding.UTF8.GetString(stream.ToArray()));
    }
}
