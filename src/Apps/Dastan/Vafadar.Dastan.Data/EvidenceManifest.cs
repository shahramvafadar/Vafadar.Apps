using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Vafadar.Dastan.Data;

/// <summary>
/// One claim of a collection that an editor can review on its own (ADR 0033 §4): its identity, which does not
/// depend on the order of an array, the place it stands in the file, and the hash of what it asserts.
/// </summary>
/// <param name="Id">The identity: <c>{dataset}/entity/{id}/summary</c>, <c>…/fact/{name}</c>, <c>…/dated/{key}</c>, <c>{dataset}/relation/{id}</c>, <c>{dataset}/event/{id}</c>, <c>{comparison}/item/{key}</c>.</param>
/// <param name="Pointer">Where it stands in the file now (a JSON pointer): a way to find it, not its identity.</param>
/// <param name="Kind">summary, fact, dated, relation, event or item.</param>
/// <param name="Record">The identifier a file of quotes names it by: the relation, event, dated key or comparison item; the entity for a summary or fact.</param>
/// <param name="Hash">The SHA-256 of the normalized asserted content: without review state, sources and stage.</param>
/// <param name="Sources">The sources it cites itself, or – for a summary or a fact without its own – those of its entity.</param>
/// <param name="OwnSources">Whether those sources are the claim's own, rather than the entity's that stand behind every fact of it.</param>
/// <param name="Review">The review state the file gives it.</param>
public sealed record Claim(string Id, string Pointer, string Kind, string Record, string Hash, ImmutableArray<string> Sources, bool OwnSources, string Review);

/// <summary>A claim with what supports it.</summary>
/// <param name="Claim">The claim.</param>
/// <param name="Support">quotation, table, inscription, museum-record, structured-data (an evidence entry), cited (its own sources only), entity-level (only its entity's sources), none.</param>
/// <param name="Evidence">The state of its evidence entry: matched, not-found (the words are not in the saved copy), no-copy (the copy is not available here), none.</param>
/// <param name="Stale">Whether an approval of it was given to other content than it has now.</param>
public sealed record ClaimEvidence(Claim Claim, string Support, string Evidence, bool Stale);

/// <summary>
/// What the evidence of a collection comes to, in four states that are never folded into one (ADR 0033 §4):
/// whether the file is usable, whether its evidence entries match their saved sources, how much of it is covered,
/// and how much of it was reviewed. A count of matched quotes says nothing about the claims that have none.
/// </summary>
/// <param name="Dataset">The collection or comparison.</param>
/// <param name="CandidateHash">The SHA-256 of the file as it is (line endings as LF): the candidate these claims belong to.</param>
/// <param name="FormatProblems">What makes the file unusable for the site; empty when it is usable.</param>
/// <param name="Claims">Every claim with its support.</param>
public sealed record EvidenceReport(string Dataset, string CandidateHash, ImmutableArray<string> FormatProblems, ImmutableArray<ClaimEvidence> Claims)
{
    /// <summary>Gets how many claims have an evidence entry whose words stand in the saved source.</summary>
    public int Matched => Claims.Count(claim => claim.Evidence == "matched");

    /// <summary>Gets how many evidence entries were not found in their saved source.</summary>
    public int NotFound => Claims.Count(claim => claim.Evidence == "not-found");

    /// <summary>Gets how many claims have an evidence entry whose source copy is not available here: not verified, not false.</summary>
    public int Inaccessible => Claims.Count(claim => claim.Evidence == "no-copy");

    /// <summary>Gets how many claims cite sources of their own but have no evidence entry.</summary>
    public int CitedOnly => Claims.Count(claim => claim.Support == "cited");

    /// <summary>Gets how many claims rest only on the sources of their entity: background, not precise evidence.</summary>
    public int EntityLevelOnly => Claims.Count(claim => claim.Support == "entity-level");

    /// <summary>Gets how many claims cite nothing at all.</summary>
    public int Missing => Claims.Count(claim => claim.Support == "none");

    /// <summary>Gets how many claims were approved for content they do not have any more.</summary>
    public int Stale => Claims.Count(claim => claim.Stale);

    /// <summary>Gets how many claims the editors marked as disputed.</summary>
    public int Disputed => Claims.Count(claim => claim.Claim.Review.Contains("disputed", StringComparison.OrdinalIgnoreCase));

    /// <summary>Gets how many claims an editor reviewed or approved, and whose approval still holds.</summary>
    public int Reviewed => Claims.Count(claim => !claim.Stale && EvidenceManifest.IsReviewed(claim.Claim.Review));
}

/// <summary>
/// The evidence manifest of a collection (ADR 0033 §4): every independently reviewable claim with its identity,
/// the hash of its content, its sources and its support. It lies beside the collections, never inside one – so
/// nothing hashes itself –, and it is made again from the files: what it says of a quotation is only that the
/// supplied words stand in the saved copy, not that they prove the claim. Copies of sources that may not be
/// published stay outside the repository; without them an entry is reported as not available, not as matched.
/// </summary>
public static class EvidenceManifest
{
    /// <summary>The version of the manifest.</summary>
    public const string FormatVersion = "dastan-evidence-0.1";

    // What a claim's hash leaves out: who reviewed it, what it cites, from which stage it is shown, where its
    // picture is. Changing any of these does not change what the claim asserts.
    private static readonly string[] NotAsserted = ["reviewStatus", "review", "sourceIds", "sources", "spoilerLevel", "picture", "cinematic"];

    // The kinds of evidence an entry may say it is; a quotation unless it says otherwise.
    private static readonly string[] Supports = ["quotation", "table", "inscription", "museum-record", "structured-data"];

    /// <summary>Returns whether a review state counts as reviewed by an editor.</summary>
    public static bool IsReviewed(string review) =>
        review is "reviewed" or "approved" || review.StartsWith("reviewed", StringComparison.Ordinal) || review.StartsWith("approved", StringComparison.Ordinal);

    /// <summary>Returns the claims of a collection or a comparison file.</summary>
    public static ImmutableArray<Claim> Claims(JsonObject file)
    {
        ArgumentNullException.ThrowIfNull(file);
        var claims = ImmutableArray.CreateBuilder<Claim>();
        if (Text(file["datasetId"]) is { } dataset)
        {
            Entities(file, dataset, claims);
            foreach (var (group, kind) in new[] { ("relations", "relation"), ("events", "event") })
            {
                var index = 0;
                foreach (var record in file[group] as JsonArray ?? [])
                {
                    if (Text(record?["id"]) is { } id)
                    {
                        claims.Add(new($"{dataset}/{kind}/{id}", $"/{group}/{index}", kind, id, Hash(record!), Ids(record!["sourceIds"]), true, Review(record!)));
                    }

                    index++;
                }
            }
        }
        else if (Text(file["id"]) is { } comparison)
        {
            // A comparison: each period and event of a lane is an item with a key of its own.
            var laneIndex = 0;
            foreach (var lane in file["lanes"] as JsonArray ?? [])
            {
                foreach (var group in new[] { "periods", "events" })
                {
                    var index = 0;
                    foreach (var item in lane?[group] as JsonArray ?? [])
                    {
                        if (Text(item?["key"]) is { } key)
                        {
                            claims.Add(new($"{comparison}/item/{key}", $"/lanes/{laneIndex}/{group}/{index}", "item", key, Hash(item!), Ids(item!["sourceIds"]), true, Review(item!)));
                        }

                        index++;
                    }
                }

                laneIndex++;
            }
        }

        return claims.ToImmutable();
    }

    private static void Entities(JsonObject file, string dataset, ImmutableArray<Claim>.Builder claims)
    {
        var index = 0;
        foreach (var entity in file["entities"] as JsonArray ?? [])
        {
            if (Text(entity?["id"]) is not { } id)
            {
                index++;
                continue;
            }

            var sources = Ids(entity!["sourceIds"]);
            var review = Review(entity);
            var asserted = new JsonObject { ["type"] = entity["type"]?.DeepClone(), ["label"] = entity["label"]?.DeepClone(), ["summary"] = entity["summary"]?.DeepClone() };
            claims.Add(new($"{dataset}/entity/{id}/summary", $"/entities/{index}/summary", "summary", id, Hash(asserted), sources, false, review));

            var seen = new Dictionary<string, int>(StringComparer.Ordinal);
            var factIndex = 0;
            foreach (var fact in entity["facts"] as JsonArray ?? [])
            {
                var name = Text(fact?["fact"]) ?? "fact";
                var n = seen[name] = seen.GetValueOrDefault(name) + 1;
                var own = Ids(fact!["sourceIds"]);
                claims.Add(new($"{dataset}/entity/{id}/fact/{name}{(n > 1 ? $"#{n}" : string.Empty)}", $"/entities/{index}/facts/{factIndex}", "fact", id, Hash(fact), own.IsEmpty ? sources : own, !own.IsEmpty, Review(fact, review)));
                factIndex++;
            }

            var datedIndex = 0;
            foreach (var dated in entity["dated"] as JsonArray ?? [])
            {
                if (Text(dated?["key"]) is { } key)
                {
                    var own = Ids(dated!["sourceIds"]);
                    claims.Add(new($"{dataset}/entity/{id}/dated/{key}", $"/entities/{index}/dated/{datedIndex}", "dated", key, Hash(dated), own.IsEmpty ? sources : own, !own.IsEmpty, Review(dated, review)));
                }

                datedIndex++;
            }

            index++;
        }
    }

    /// <summary>
    /// Returns the SHA-256 of what a record asserts: its JSON with the keys sorted and without what is not asserted
    /// (review state, sources, stage, picture), written without spaces – the same content gives the same hash
    /// whatever the order of its keys or the layout of the file.
    /// </summary>
    public static string Hash(JsonNode record)
    {
        ArgumentNullException.ThrowIfNull(record);
        var normalized = Normalize(record, top: true);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(normalized?.ToJsonString() ?? "null")));
    }

    private static JsonNode? Normalize(JsonNode? node, bool top) => node switch
    {
        JsonObject record => new JsonObject(record
            .Where(pair => !top || !NotAsserted.Contains(pair.Key, StringComparer.Ordinal))
            .OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => KeyValuePair.Create(pair.Key, Normalize(pair.Value, top: false)))),
        JsonArray list => new JsonArray([.. list.Select(item => Normalize(item, top: false))]),
        JsonValue value when value.TryGetValue<string>(out var text) => JsonValue.Create(text.Normalize(NormalizationForm.FormC).Trim()),
        _ => node?.DeepClone(),
    };

    /// <summary>Returns the SHA-256 of a file with its line endings as LF: the candidate its claims belong to.</summary>
    public static string CandidateHash(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(File.ReadAllText(path).ReplaceLineEndings("\n"))));
    }

    /// <summary>
    /// Reads a collection or comparison with its evidence: the entries of its file of quotes, compared with the saved
    /// copies of the sources, and the approvals of an earlier manifest, which hold only for the same content.
    /// </summary>
    /// <param name="path">The file of the collection or comparison.</param>
    /// <param name="quotes">The file of quotes, or nothing when there is none.</param>
    /// <param name="copies">The folder of the saved copies (<c>{source id}.txt</c>), or nothing when it is not available here.</param>
    /// <param name="previous">The earlier manifest, or nothing.</param>
    public static EvidenceReport Read(string path, string? quotes, string? copies, JsonObject? previous = null)
    {
        ArgumentNullException.ThrowIfNull(path);
        var check = ContentCheck.File(path);
        if (Parse(path) is not { } file)
        {
            // A file that is not JSON has no claims to report; it is named as not usable, never a crash.
            var problems = check.Problems.IsEmpty ? ["The file is not a JSON object."] : check.Problems;
            return new(Path.GetFileNameWithoutExtension(path), CandidateHash(path), problems, []);
        }

        var dataset = Text(file["datasetId"]) ?? Text(file["id"]) ?? Path.GetFileNameWithoutExtension(path);

        // The evidence entries, by the record they name.
        var entries = new Dictionary<string, List<(string Source, string Words, string Support)>>(StringComparer.Ordinal);
        if (quotes is not null && Parse(quotes) is { } stated)
        {
            foreach (var entry in stated["quotes"] as JsonArray ?? [])
            {
                if (Text(entry?["record"]) is { } record && Text(entry?["sourceId"]) is { } source && Text(entry?["quote"]) is { Length: > 0 } words)
                {
                    var support = Text(entry?["support"]) is { } said && Supports.Contains(said, StringComparer.Ordinal) ? said : "quotation";
                    (entries.TryGetValue(record, out var list) ? list : entries[record] = []).Add((source, words, support));
                }
            }
        }

        var approved = (previous?["claims"] as JsonArray ?? [])
            .Select(claim => (Id: Text(claim?["id"]), Approved: Text(claim?["approvedHash"])))
            .Where(claim => claim.Id is not null && claim.Approved is not null)
            .GroupBy(claim => claim.Id!, StringComparer.Ordinal)
            .Where(same => same.Select(claim => claim.Approved).Distinct(StringComparer.Ordinal).Count() == 1) // a claim named twice with two approvals carries none over
            .ToDictionary(same => same.Key, same => same.First().Approved!, StringComparer.Ordinal);

        var saved = new Dictionary<string, string?>(StringComparer.Ordinal);
        string? Copy(string source)
        {
            if (!saved.TryGetValue(source, out var text))
            {
                var file = copies is null ? null : Path.Combine(copies, source + ".txt");
                saved[source] = text = file is not null && File.Exists(file) ? QuoteCheck.Plain(File.ReadAllText(file)) : null;
            }

            return text;
        }

        var claims = ImmutableArray.CreateBuilder<ClaimEvidence>();
        foreach (var claim in Claims(file))
        {
            // An entry supports a claim of the record it names, through a source the claim cites. A summary or a
            // fact is not supported by an entry of its entity: an entity is no statement.
            var mine = claim.Kind is "summary" or "fact"
                ? []
                : (entries.GetValueOrDefault(claim.Record) ?? []).Where(entry => claim.Sources.Contains(entry.Source)).ToList();
            string support, evidence;
            if (mine.Count > 0)
            {
                var states = mine.Select(entry => Copy(entry.Source) is not { } copy ? "no-copy" : copy.Contains(QuoteCheck.Plain(entry.Words), StringComparison.Ordinal) ? "matched" : "not-found").ToList();
                evidence = states.Contains("matched") ? "matched" : states.Contains("not-found") ? "not-found" : "no-copy";
                support = mine[0].Support;
            }
            else
            {
                evidence = "none";
                support = claim.Sources.IsEmpty ? "none" : claim.OwnSources ? "cited" : "entity-level";
            }

            var stale = approved.TryGetValue(claim.Id, out var given) && given != claim.Hash;
            claims.Add(new(claim, support, evidence, stale));
        }

        return new(dataset, CandidateHash(path), check.Problems, claims.ToImmutable());
    }

    /// <summary>
    /// Writes the manifest: the candidate, the sources it names, and one claim on a line, so that a change of one
    /// claim is one changed line. An approval of an earlier manifest is carried over with its hash, stale or not.
    /// </summary>
    public static void Write(EvidenceReport report, JsonObject file, JsonObject? previous, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(file);
        ArgumentNullException.ThrowIfNull(output);
        var approved = (previous?["claims"] as JsonArray ?? [])
            .Where(claim => Text(claim?["approvedHash"]) is not null && Text(claim?["id"]) is not null)
            .ToDictionary(claim => Text(claim!["id"])!, claim => claim!["approvedHash"]!.DeepClone(), StringComparer.Ordinal);
        var sources = new JsonObject();
        foreach (var source in (file["sources"] as JsonArray ?? []).Where(source => Text(source?["id"]) is not null))
        {
            sources[Text(source!["id"])!] = new JsonObject
            {
                ["url"] = source["url"]?.DeepClone(),
                ["accessedAt"] = source["accessedAt"]?.DeepClone(),
                ["kind"] = source["kind"]?.DeepClone(),
            };
        }

        output.Write("{\n");
        output.Write($"  \"formatVersion\": {JsonValue.Create(FormatVersion).ToJsonString()},\n");
        output.Write($"  \"dataset\": {JsonValue.Create(report.Dataset).ToJsonString()},\n");
        output.Write($"  \"candidateHash\": {JsonValue.Create(report.CandidateHash).ToJsonString()},\n");
        output.Write($"  \"sources\": {sources.ToJsonString()},\n");
        output.Write("  \"claims\": [\n");
        for (var i = 0; i < report.Claims.Length; i++)
        {
            var (claim, support, evidence, stale) = report.Claims[i];
            var line = new JsonObject
            {
                ["id"] = claim.Id,
                ["pointer"] = claim.Pointer,
                ["hash"] = claim.Hash,
                ["sources"] = new JsonArray([.. claim.Sources.Select(source => (JsonNode)JsonValue.Create(source))]),
                ["ownSources"] = claim.OwnSources,
                ["support"] = support,
                ["evidence"] = evidence,
                ["review"] = claim.Review,
            };
            if (approved.TryGetValue(claim.Id, out var hash))
            {
                line["approvedHash"] = hash;
                line["stale"] = stale;
            }

            output.Write("    " + line.ToJsonString() + (i < report.Claims.Length - 1 ? ",\n" : "\n"));
        }

        output.Write("  ]\n}\n");
    }

    private static string Review(JsonNode record, string? inherited = null) => Text(record["reviewStatus"]) ?? inherited ?? "unstated";

    /// <summary>
    /// Reads a file as a JSON object, or returns nothing when it is missing, not JSON or not an object – a broken
    /// file of quotes or an earlier manifest is then simply not there, and a broken collection is reported unusable.
    /// </summary>
    /// <param name="path">The file.</param>
    public static JsonObject? Parse(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            return JsonNode.Parse(File.ReadAllText(path)) as JsonObject;
        }
        catch (System.Text.Json.JsonException)
        {
            return null;
        }
    }

    private static string? Text(JsonNode? node) => node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    private static ImmutableArray<string> Ids(JsonNode? node) => [.. (node as JsonArray ?? []).Select(Text).OfType<string>()];
}
