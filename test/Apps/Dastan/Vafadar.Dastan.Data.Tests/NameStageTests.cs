using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Vafadar.Dastan.Data.Tests;

/// <summary>
/// A summary or a picture of the library names no record that a reader meets only at a later stage (D-121, carried
/// beyond the tellings in batch 1.2 of the plan of the whole content): the page of a record shown at stage 1 would
/// otherwise give away a name the story keeps for stage 4. The work and the story themselves may name the people
/// of their title – "Rostam and Sohrab" – as the review of 2026-11-28 decided (K4).
/// </summary>
public sealed class NameStageTests
{
    [Fact]
    public void A_summary_or_a_picture_names_no_record_of_a_later_stage()
    {
        var samples = Path.Combine(SampleFiles.App, "library", "samples");
        var wrong = new List<string>();
        foreach (var file in Directory.EnumerateFiles(samples, "*.json").Where(file => Path.GetFileName(file).Count(c => c == '.') == 1))
        {
            var collection = JsonNode.Parse(File.ReadAllText(file))!;
            var entities = collection["entities"]?.AsArray().Select(node => node!).ToList() ?? [];
            var named = entities
                .Where(entity => ((string?)entity["label"])?.Length >= 4)
                .Select(entity => (Id: (string)entity["id"]!, Stage: Stage(entity), Pattern: new Regex(@"\b" + Regex.Escape((string)entity["label"]!) + @"\b")))
                .ToList();
            var texts = entities
                .Where(entity => (string?)entity["type"] is not ("Work" or "NarrativeArc"))
                .Select(entity => ((string)entity["id"]!, Stage(entity), (string?)entity["summary"] ?? ""))
                .Concat((collection["media"]?.AsArray() ?? []).Select(item => (
                    (string)item!["id"]!,
                    Stage(item),
                    string.Join(' ', new[] { "label", "caption", "altText" }.Select(key => item[key] is JsonValue value && value.TryGetValue<string>(out var text) ? text : "")))));
            foreach (var (id, stage, text) in texts)
            {
                foreach (var name in named.Where(name => name.Id != id && name.Stage > stage && name.Pattern.IsMatch(text)))
                {
                    wrong.Add($"{Path.GetFileName(file)}, {id} (stage {stage}) names {name.Id} (stage {name.Stage})");
                }
            }
        }

        Assert.True(wrong.Count == 0, "Texts that name a record of a later stage:\n" + string.Join('\n', wrong));
    }

    private static int Stage(JsonNode node) => (int?)node["spoilerLevel"] ?? 0;
}
