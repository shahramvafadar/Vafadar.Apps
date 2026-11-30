using System.Net;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Hosting;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// The demonstration site in which the project's own diagram is the illustration of the second step, and that step
/// is told in full. Test data: the owner has the stories illustrated for Dastan later (D-108); until then no step of
/// the library has an illustration.
/// </summary>
public sealed class IllustratedSite : DemoSite
{
    /// <summary>The telling of the second step in this test.</summary>
    public const string Telling = "Test data: the first paragraph of the second step.\n\nTest data: the second paragraph of the second step.";

    private readonly string _content = Path.Combine(Path.GetTempPath(), "dastan-illustrated-" + Guid.NewGuid().ToString("N"), "content");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Dastan:Content", _content);
        if (Directory.Exists(_content))
        {
            return;
        }

        var app = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..", "..", "src", "Apps", "Dastan"));
        var copies = Path.GetDirectoryName(_content)!;
        foreach (var folder in new[] { "content", Path.Combine("docs", "product") })
        {
            foreach (var file in Directory.EnumerateFiles(Path.Combine(app, folder), "*", SearchOption.AllDirectories))
            {
                var copy = Path.Combine(copies, Path.GetRelativePath(app, file));
                Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
                File.Copy(file, copy, overwrite: true);
            }
        }

        var path = Path.Combine(_content, "samples", "shahnameh-pilot.json");
        var sample = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        var diagram = sample["media"]!.AsArray().Select(node => node!.AsObject()).First(item => (string?)item["id"] == "media-dastan-family-illustration");
        diagram["depictedEventIds"] = new JsonArray("event-02");
        var step = sample["events"]!.AsArray().Select(node => node!.AsObject()).First(item => (string?)item["id"] == "event-02");
        step["telling"] = Telling;
        File.WriteAllText(path, sample.ToJsonString());
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (Directory.Exists(Path.GetDirectoryName(_content)))
        {
            Directory.Delete(Path.GetDirectoryName(_content)!, recursive: true);
        }
    }
}

/// <summary>A step read on its own, told in full and beside its illustration (D-108).</summary>
public sealed class StepIllustrationTests(IllustratedSite site) : IClassFixture<IllustratedSite>
{
    private const string Story = "story-rostam-sohrab";

    [Fact]
    public async Task A_step_with_an_illustration_of_the_project_is_told_in_full_beside_it()
    {
        // The illustration belongs to the third part of the story; the reader reads that far.
        var visitor = site.Visitor();
        await visitor.Post("/preferences/reading", $"/en/{Story}/story", ("collection", Story), ("level", "2"), ("returnUrl", $"/en/{Story}/story?step=2"));
        var step = await visitor.Get($"/en/{Story}/story?step=2");

        Assert.Equal(HttpStatusCode.OK, step.Status);
        Assert.Contains("reader-step with-picture", step.Html, StringComparison.Ordinal);
        Assert.Contains("media-dastan-family-illustration/file", step.Html, StringComparison.Ordinal);
        Assert.Contains("<figcaption>", step.Html, StringComparison.Ordinal);
        Assert.Contains("<p>Test data: the first paragraph of the second step.</p>", step.Html, StringComparison.Ordinal);
        Assert.Contains("<p>Test data: the second paragraph of the second step.</p>", step.Html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_step_without_one_takes_the_whole_width_and_the_list_of_steps_keeps_the_summaries()
    {
        var other = await site.Visitor().Get($"/en/{Story}/story?step=1");
        Assert.Contains("class=\"card reader-step\"", other.Html, StringComparison.Ordinal);
        Assert.DoesNotContain("reader-picture", other.Html, StringComparison.Ordinal);

        var list = await site.Visitor().Get($"/en/{Story}/story");
        Assert.DoesNotContain("Test data: the first paragraph", list.Html, StringComparison.Ordinal);
        Assert.DoesNotContain("reader-picture", list.Html, StringComparison.Ordinal);
    }
}
