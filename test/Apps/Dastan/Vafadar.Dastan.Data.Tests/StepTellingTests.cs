using Vafadar.Dastan.Core;

namespace Vafadar.Dastan.Data.Tests;

/// <summary>
/// A step told in full (D-108): the optional <c>telling</c> of an event, in paragraphs separated by an empty
/// line, beside its short summary. The owner asked for steps of several paragraphs, so that a long story is read
/// in a reasonable number of steps.
/// </summary>
public sealed class StepTellingTests
{
    private const string Telling = "Test data: the first paragraph of the step.\n\nTest data: the second paragraph of the step.";

    [Fact]
    public void A_step_without_a_telling_has_only_its_summary()
    {
        var step = SampleFiles.Read().Find(new EventId("event-03"))!;

        Assert.Null(step.Telling);
        Assert.False(string.IsNullOrWhiteSpace(step.Summary.Resolve("en").Value));
    }

    [Fact]
    public void A_step_with_a_telling_keeps_it_whole_with_its_paragraphs()
    {
        var step = SampleFiles.Read(sample => sample.Record("events", "event-03")["telling"] = Telling).Find(new EventId("event-03"))!;

        Assert.Equal(Telling, step.Telling!.Resolve("en").Value);
        Assert.Equal(2, step.Telling.Resolve("en").Value.Split("\n\n").Length);
    }

    [Fact]
    public void A_telling_is_among_the_texts_a_translation_may_translate()
    {
        Assert.Contains("telling", ContentVocabulary.Translated.Single(texts => texts.Group == "events").Fields);
    }
}
