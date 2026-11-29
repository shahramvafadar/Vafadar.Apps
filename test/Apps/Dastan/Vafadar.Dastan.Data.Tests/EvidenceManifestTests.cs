using System.Text.Json.Nodes;

namespace Vafadar.Dastan.Data.Tests;

/// <summary>
/// The evidence manifest (ADR 0033 §4, review F09): the identity of a claim does not depend on the order of an
/// array, its hash changes with what it asserts and not with its review or sources, an approval given to other
/// content is stale, a fact without sources of its own is entity-level only, and an entry is matched only when its
/// words stand in a saved copy – a missing copy is not available, never matched. The collection is the pilot of the
/// tests; quotes and copies are test data.
/// </summary>
public sealed class EvidenceManifestTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "dastan-evidence-" + Guid.NewGuid().ToString("N"));
    private readonly JsonObject _pilot = (JsonObject)JsonNode.Parse(File.ReadAllText(Path.Combine(SampleFiles.Content, "samples", "shahnameh-pilot.json")))!;

    public EvidenceManifestTests() => Directory.CreateDirectory(Path.Combine(_folder, "copies"));

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private string Written(JsonObject collection)
    {
        var file = Path.Combine(_folder, "pilot.json");
        File.WriteAllText(file, collection.ToJsonString());
        return file;
    }

    [Fact]
    public void Every_kind_of_claim_has_an_identity_that_an_array_in_another_order_does_not_change()
    {
        var claims = EvidenceManifest.Claims(_pilot);
        var reordered = (JsonObject)_pilot.DeepClone();
        var relations = reordered["relations"]!.AsArray();
        var last = relations[^1]!.DeepClone();
        relations.RemoveAt(relations.Count - 1);
        relations.Insert(0, last);
        var again = EvidenceManifest.Claims(reordered);

        Assert.Contains(claims, claim => claim.Kind == "summary");
        Assert.Contains(claims, claim => claim.Kind == "relation");
        Assert.Contains(claims, claim => claim.Kind == "event");
        Assert.Equal(claims.Length, claims.Select(claim => claim.Id).Distinct().Count());
        Assert.Equal(claims.Select(claim => (claim.Id, claim.Hash)).Order(), again.Select(claim => (claim.Id, claim.Hash)).Order());
        // Where it stands has changed; what it is has not.
        Assert.NotEqual(claims.Single(claim => claim.Id.EndsWith("/relation/" + (string)last["id"]!, StringComparison.Ordinal)).Pointer, again.Single(claim => claim.Id.EndsWith("/relation/" + (string)last["id"]!, StringComparison.Ordinal)).Pointer);
    }

    [Fact]
    public void The_hash_follows_what_is_asserted_and_not_its_review_its_sources_or_the_order_of_its_keys()
    {
        var relation = _pilot["relations"]!.AsArray()[0]!;
        var hash = EvidenceManifest.Hash(relation);

        var reviewed = relation.DeepClone();
        reviewed["reviewStatus"] = "reviewed";
        reviewed["sourceIds"] = new JsonArray("another-source");
        var reordered = new JsonObject(relation.AsObject().Reverse().Select(pair => KeyValuePair.Create(pair.Key, pair.Value?.DeepClone())));
        var changed = relation.DeepClone();
        changed["type"] = "enemy_of";

        Assert.Equal(hash, EvidenceManifest.Hash(reviewed));
        Assert.Equal(hash, EvidenceManifest.Hash(reordered));
        Assert.NotEqual(hash, EvidenceManifest.Hash(changed));
    }

    [Fact]
    public void An_approval_of_other_content_is_stale_and_one_of_the_same_content_holds()
    {
        var file = Written(_pilot);
        var claim = EvidenceManifest.Claims(_pilot).First(candidate => candidate.Kind == "relation");
        var other = EvidenceManifest.Claims(_pilot).Last(candidate => candidate.Kind == "relation");
        var previous = new JsonObject
        {
            ["claims"] = new JsonArray(
                new JsonObject { ["id"] = claim.Id, ["approvedHash"] = claim.Hash },
                new JsonObject { ["id"] = other.Id, ["approvedHash"] = new string('0', 64) }),
        };

        var report = EvidenceManifest.Read(file, null, null, previous);

        Assert.False(report.Claims.Single(found => found.Claim.Id == claim.Id).Stale);
        Assert.True(report.Claims.Single(found => found.Claim.Id == other.Id).Stale);
        Assert.Equal(1, report.Stale);

        // Written again, the approval is carried with its hash, and still says that it is stale.
        using var output = new StringWriter();
        EvidenceManifest.Write(report, _pilot, previous, output);
        var written = (JsonObject)JsonNode.Parse(output.ToString())!;
        var line = written["claims"]!.AsArray().Single(found => (string)found!["id"]! == other.Id)!;
        Assert.True((bool)line["stale"]!);
        Assert.Equal(EvidenceManifest.CandidateHash(file), (string)written["candidateHash"]!);
    }

    [Fact]
    public void An_entry_is_matched_only_where_its_words_stand_in_a_saved_copy()
    {
        var relation = EvidenceManifest.Claims(_pilot).First(candidate => candidate.Kind == "relation" && !candidate.Sources.IsEmpty);
        var source = relation.Sources[0];
        var quotes = Path.Combine(_folder, "pilot.quotes.json");
        File.WriteAllText(quotes, new JsonObject
        {
            ["formatVersion"] = QuoteCheck.FormatVersion,
            ["quotes"] = new JsonArray(new JsonObject { ["record"] = relation.Record, ["sourceId"] = source, ["quote"] = "the words the source says" }),
        }.ToJsonString());
        var file = Written(_pilot);

        // No copy here: not available, never matched.
        Assert.Equal("no-copy", EvidenceManifest.Read(file, quotes, Path.Combine(_folder, "copies")).Claims.Single(found => found.Claim.Id == relation.Id).Evidence);

        File.WriteAllText(Path.Combine(_folder, "copies", source + ".txt"), "Something else entirely.");
        Assert.Equal("not-found", EvidenceManifest.Read(file, quotes, Path.Combine(_folder, "copies")).Claims.Single(found => found.Claim.Id == relation.Id).Evidence);

        File.WriteAllText(Path.Combine(_folder, "copies", source + ".txt"), "As we read: The words the source says, in its own page.");
        var matched = EvidenceManifest.Read(file, quotes, Path.Combine(_folder, "copies")).Claims.Single(found => found.Claim.Id == relation.Id);
        Assert.Equal("matched", matched.Evidence);
        Assert.Equal("quotation", matched.Support);
    }

    [Fact]
    public void A_fact_without_sources_of_its_own_rests_on_its_entity_only()
    {
        var collection = (JsonObject)_pilot.DeepClone();
        var entity = collection["entities"]!.AsArray().First(candidate => candidate!["sourceIds"] is JsonArray { Count: > 0 })!;
        entity["facts"] = new JsonArray(
            new JsonObject { ["fact"] = "role", ["text"] = "Champion" },
            new JsonObject { ["fact"] = "role", ["text"] = "King", ["sourceIds"] = entity["sourceIds"]!.DeepClone() });

        var report = EvidenceManifest.Read(Written(collection), null, null);
        var facts = report.Claims.Where(found => found.Claim.Kind == "fact" && found.Claim.Record == (string)entity["id"]!).ToList();

        Assert.Equal(["entity-level", "cited"], facts.Select(found => found.Support));
        Assert.EndsWith("/fact/role", facts[0].Claim.Id, StringComparison.Ordinal);
        Assert.EndsWith("/fact/role#2", facts[1].Claim.Id, StringComparison.Ordinal);
    }

    [Fact]
    public void A_broken_file_is_reported_unusable_and_broken_quotes_or_a_doubled_approval_carry_nothing()
    {
        var broken = Path.Combine(_folder, "broken.json");
        File.WriteAllText(broken, "{ \"datasetId\": ");
        var report = EvidenceManifest.Read(broken, null, null);
        Assert.NotEmpty(report.FormatProblems);
        Assert.Empty(report.Claims);

        var file = Written(_pilot);
        var quotes = Path.Combine(_folder, "pilot.quotes.json");
        File.WriteAllText(quotes, "[ not json");
        var claim = EvidenceManifest.Claims(_pilot).First(candidate => candidate.Kind == "relation");
        var previous = new JsonObject
        {
            ["claims"] = new JsonArray(
                new JsonObject { ["id"] = claim.Id, ["approvedHash"] = claim.Hash },
                new JsonObject { ["id"] = claim.Id, ["approvedHash"] = new string('0', 64) }),
        };

        var read = EvidenceManifest.Read(file, quotes, null, previous);
        Assert.Equal(0, read.Matched);
        Assert.Equal(0, read.Stale);
        Assert.Null(EvidenceManifest.Parse(quotes));
    }
}
