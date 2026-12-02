using System.Text.Json.Nodes;

namespace Vafadar.Dastan.Data.Tests;

/// <summary>
/// The full telling of a step (D-108) in every translation of the library has as many paragraphs as the English one
/// (G2, 2026-12-02): a reader who switches language finds the same paragraph in the same place, and a translation
/// that merged two paragraphs or left one out is found.
/// </summary>
public sealed class TellingParagraphTests
{
    [Fact]
    public void A_translated_telling_has_the_paragraphs_of_the_English_one()
    {
        var samples = Path.Combine(SampleFiles.App, "library", "samples");
        var wrong = new List<string>();
        foreach (var file in Directory.EnumerateFiles(samples, "*.json").Where(file => Path.GetFileName(file).Count(c => c == '.') == 1))
        {
            var events = JsonNode.Parse(File.ReadAllText(file))!["events"]?.AsArray() ?? [];
            foreach (var translation in Directory.EnumerateFiles(samples, Path.GetFileNameWithoutExtension(file) + ".*.json"))
            {
                var translated = JsonNode.Parse(File.ReadAllText(translation))!["events"];
                foreach (var step in events)
                {
                    var id = (string)step!["id"]!;
                    if ((string?)step["telling"] is not { } english || (string?)translated?[id]?["telling"] is not { } other)
                    {
                        continue;
                    }

                    var (a, b) = (english.Split("\n\n").Length, other.Split("\n\n").Length);
                    if (a != b)
                    {
                        wrong.Add($"{Path.GetFileName(translation)}, {id}: {b} paragraphs, English {a}");
                    }
                }
            }
        }

        Assert.True(wrong.Count == 0, "Tellings whose paragraphs differ from the English one:\n" + string.Join('\n', wrong));
    }
}
