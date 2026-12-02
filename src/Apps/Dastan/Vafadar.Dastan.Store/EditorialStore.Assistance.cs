using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;

namespace Vafadar.Dastan.Store;

/// <summary>One request to a service of assistance, as it is to be kept (D-125).</summary>
/// <param name="By">Who asked.</param>
/// <param name="Task">The task.</param>
/// <param name="Provider">The service.</param>
/// <param name="Model">The model.</param>
/// <param name="CollectionId">The collection of the record, when the task was about one.</param>
/// <param name="RecordId">The record.</param>
/// <param name="InputTokens">The tokens that went in.</param>
/// <param name="OutputTokens">The tokens that came out.</param>
/// <param name="Cost">What it cost, in US dollars.</param>
/// <param name="Outcome"><c>answered</c>, <c>refused</c> or <c>failed</c>.</param>
/// <param name="Problem">What went wrong.</param>
public sealed record AssistantRequest(string By, string Task, string Provider, string Model, string? CollectionId, string? RecordId, long InputTokens, long OutputTokens, decimal Cost, string Outcome, string? Problem = null);

public sealed partial class EditorialStore
{
    /// <summary>Returns the settings of the assistance that are kept, by their name; a setting not kept has its default.</summary>
    public ImmutableSortedDictionary<string, string> AssistantSettings() =>
        _context.AssistantSettings.AsNoTracking().ToImmutableSortedDictionary(setting => setting.Name, setting => setting.Value, StringComparer.Ordinal);

    /// <summary>
    /// Keeps settings of the assistance in one step: a value is set, nothing takes the setting out so that it has
    /// its default again. The store keeps what it is given; a key comes encrypted from the tool.
    /// </summary>
    public void SetAssistantSettings(IReadOnlyDictionary<string, string?> settings, string by)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentException.ThrowIfNullOrWhiteSpace(by);
        using var step = _context.Database.BeginTransaction();
        Lock("assistance");
        var now = _time.GetUtcNow().UtcDateTime;
        foreach (var (name, value) in settings)
        {
            var held = _context.AssistantSettings.Find(name);
            if (value is null)
            {
                if (held is not null)
                {
                    _context.AssistantSettings.Remove(held);
                }
            }
            else if (held is null)
            {
                _context.AssistantSettings.Add(new AssistantSetting { Name = name, Value = value, UpdatedAt = now, UpdatedBy = by });
            }
            else if (held.Value != value)
            {
                (held.Value, held.UpdatedAt, held.UpdatedBy) = (value, now, by);
            }
        }

        _context.SaveChanges();
        step.Commit();
    }

    /// <summary>Keeps a request that was sent to a service of assistance, with what it cost.</summary>
    public void KeepAssistantRequest(AssistantRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        _context.AssistantUses.Add(new AssistantUse
        {
            At = _time.GetUtcNow().UtcDateTime, By = request.By, Task = request.Task, Provider = request.Provider, Model = request.Model,
            CollectionId = request.CollectionId, RecordId = request.RecordId, InputTokens = request.InputTokens, OutputTokens = request.OutputTokens,
            Cost = request.Cost, Outcome = request.Outcome, Problem = request.Problem is { Length: > 2000 } said ? said[..2000] : request.Problem,
        });
        _context.SaveChanges();
        _context.ChangeTracker.Clear();
    }

    /// <summary>Returns the requests sent since a moment, the newest first.</summary>
    public ImmutableArray<AssistantUse> AssistantRequests(DateTime since) =>
        [.. _context.AssistantUses.AsNoTracking().Where(use => use.At >= since).OrderByDescending(use => use.Number)];

    /// <summary>Returns what the requests since a moment cost together, in US dollars.</summary>
    public decimal AssistantSpent(DateTime since) =>
        _context.AssistantUses.AsNoTracking().Where(use => use.At >= since).Sum(use => (decimal?)use.Cost) ?? 0m;
}
