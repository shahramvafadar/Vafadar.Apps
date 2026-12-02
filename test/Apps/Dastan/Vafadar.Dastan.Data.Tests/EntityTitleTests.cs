using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Vafadar.Dastan.Data.Tests;

/// <summary>
/// The rule of the titles (the owner's word of 2026-12-02, D-119), asked of every record of the library in both
/// languages: the label of a record is its short name. Lineage, an epithet added after a comma, how long somebody
/// reigned or a note in brackets belong to its summary – the line under the title –, not to the title itself.
/// </summary>
public sealed class EntityTitleTests
{
    // An addition after a comma or in brackets; "Bahram son of Ormazd" without a comma is a name of the poem.
    // Two brackets stay: "(tradition)" on a date a legend gives, which a chart of time shows by its title alone
    // (the rule of myth and history in time), and a year that tells two products of one name apart.
    private static readonly Regex English = new(@", (who|which|whom|whose|son of|daughter of|wife of|the )|\((?!tradition\)|\d{4}\))", RegexOptions.IgnoreCase);
    private static readonly Regex Persian = new(@"، ?(که|پسر|دختر|همسر|واپسین)|\((?!روایت\)|[۰-۹]{4}\))");

    [Fact]
    public void A_title_of_the_library_is_a_name_without_an_explanation()
    {
        var samples = Path.Combine(SampleFiles.App, "library", "samples");
        var wrong = new List<string>();
        foreach (var file in Directory.EnumerateFiles(samples, "*.json"))
        {
            var persian = file.EndsWith(".fa.json", StringComparison.Ordinal);
            var entities = JsonNode.Parse(File.ReadAllText(file))!["entities"];
            var labels = persian
                ? entities?.AsObject().Select(pair => (Id: pair.Key, Label: (string?)pair.Value?["label"])) ?? []
                : entities!.AsArray().Select(entity => (Id: (string)entity!["id"]!, Label: (string?)entity["label"]));
            foreach (var (id, label) in labels)
            {
                if (label is not null && (persian ? Persian : English).IsMatch(label))
                {
                    wrong.Add($"{Path.GetFileName(file)}, {id}: \"{label}\"");
                }
            }
        }

        Assert.True(wrong.Count == 0, "Titles that carry an explanation – it belongs to the summary:\n" + string.Join('\n', wrong));
    }

    [Fact]
    public void Another_name_of_a_record_of_the_library_is_not_its_title_again()
    {
        // The other names (D-119) are what else a record is called: the title repeated among them says nothing more.
        var samples = Path.Combine(SampleFiles.App, "library", "samples");
        var wrong = new List<string>();
        foreach (var file in Directory.EnumerateFiles(samples, "*.json").Where(file => Path.GetFileName(file).Count(c => c == '.') == 1))
        {
            foreach (var entity in JsonNode.Parse(File.ReadAllText(file))!["entities"]!.AsArray())
            {
                var label = (string)entity!["label"]!;
                if (entity["names"]?.AsArray().Any(name => (string?)name!["name"] == label) == true)
                {
                    wrong.Add($"{Path.GetFileName(file)}, {(string)entity["id"]!}: \"{label}\"");
                }
            }
        }

        Assert.True(wrong.Count == 0, "Records whose other names repeat their title:\n" + string.Join('\n', wrong));
    }
}
