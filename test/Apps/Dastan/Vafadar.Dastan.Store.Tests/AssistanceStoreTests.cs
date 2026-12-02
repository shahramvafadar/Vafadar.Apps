using Microsoft.EntityFrameworkCore;
using Vafadar.Dastan.Store;

namespace Vafadar.Dastan.Store.Tests;

/// <summary>
/// The settings of the assistance and the requests sent to its services (D-125): kept as they are given, taken
/// out to have their default again, and counted by what they cost.
/// </summary>
public sealed class AssistanceStoreTests : IDisposable
{
    private readonly WorkingCopy _copy = new();

    public void Dispose() => _copy.Dispose();

    [Fact]
    public void The_model_of_the_store_and_its_last_migration_agree()
    {
        using var context = new StoreContext(EditorialStore.Options("Host=design-time;Database=design-time"));
        Assert.False(context.Database.HasPendingModelChanges());
    }

    [Fact]
    public void A_setting_is_kept_changed_and_taken_out_again()
    {
        using (var store = _copy.Open())
        {
            Assert.Empty(store.AssistantSettings());
            store.SetAssistantSettings(new Dictionary<string, string?> { ["task:shorten:model"] = "claude-sonnet-5-5", ["limit:monthly"] = "20" }, "the owner");
            store.SetAssistantSettings(new Dictionary<string, string?> { ["limit:monthly"] = "15", ["task:shorten:model"] = null, ["not:there"] = null }, "the owner");
        }

        using var again = _copy.Open();
        Assert.Equal(new Dictionary<string, string> { ["limit:monthly"] = "15" }, again.AssistantSettings());
    }

    [Fact]
    public void A_request_is_kept_with_what_it_cost_and_counted_from_a_moment_on()
    {
        using var store = _copy.Open();
        store.KeepAssistantRequest(new AssistantRequest("Mina", "shorten", "anthropic", "claude-opus-5-5", WorkingCopy.Collection, "character-rostam", 1000, 200, 0.008m, "answered"));
        _copy.Clock.Advance(TimeSpan.FromDays(40));
        store.KeepAssistantRequest(new AssistantRequest("Mina", "picture", "openai", "gpt-image-2.6-sunburst", WorkingCopy.Collection, "character-rostam", 50, 6000, 0.1804m, "answered"));
        store.KeepAssistantRequest(new AssistantRequest("Mina", "picture", "openai", "gpt-image-2.6-sunburst", null, null, 0, 0, 0m, "failed", new string('x', 3000)));

        Assert.Equal(0.1884m, store.AssistantSpent(DateTime.MinValue));
        Assert.Equal(0.1804m, store.AssistantSpent(_copy.Clock.GetUtcNow().UtcDateTime.AddDays(-1)));
        var recent = store.AssistantRequests(_copy.Clock.GetUtcNow().UtcDateTime.AddDays(-1));
        Assert.Equal(["failed", "answered"], recent.Select(use => use.Outcome));
        Assert.Equal(2000, recent[0].Problem!.Length);
    }
}
