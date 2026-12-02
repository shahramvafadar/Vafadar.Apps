using System.Collections.Immutable;
using System.Globalization;
using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;
using Vafadar.Dastan.Store;

namespace Vafadar.Dastan.Studio.Site.Assistance;

/// <summary>
/// The settings of the assistance as the store keeps them, with the defaults of what it does not keep
/// (D-125). The keys of the services are kept encrypted with the keys of the tool's data protection: the
/// database holds no key in the open, and a page shows only the last four characters of one.
/// </summary>
public sealed class AssistantSettings
{
    /// <summary>The purpose the keys of the services are encrypted for; nothing else can read them.</summary>
    internal const string Purpose = "Vafadar.Dastan.Studio.AssistantKeys";

    private readonly ImmutableSortedDictionary<string, string> _kept;
    private readonly IDataProtector _protector;

    private AssistantSettings(ImmutableSortedDictionary<string, string> kept, IDataProtector protector) => (_kept, _protector) = (kept, protector);

    /// <summary>Reads the settings the store keeps.</summary>
    public static AssistantSettings Read(EditorialStore store, IDataProtectionProvider protection)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(protection);
        return new AssistantSettings(store.AssistantSettings(), protection.CreateProtector(Purpose));
    }

    /// <summary>Returns the name under which the key of a service is kept.</summary>
    public static string KeyName(string provider) => $"key:{provider}";

    /// <summary>Returns the name under which a setting of a task is kept: <c>provider</c>, <c>model</c> or <c>prompt</c>.</summary>
    public static string TaskName(string task, string part) => $"task:{task}:{part}";

    /// <summary>Returns the name under which a price of a model is kept: <c>in</c> or <c>out</c>.</summary>
    public static string PriceName(string model, string part) => $"price:{model}:{part}";

    /// <summary>The name of the monthly limit.</summary>
    public const string LimitName = "limit:monthly";

    /// <summary>The name of the size of a picture.</summary>
    public const string SizeName = "picture:size";

    /// <summary>The name of the quality of a picture.</summary>
    public const string QualityName = "picture:quality";

    /// <summary>Encrypts a key of a service so that the store can keep it.</summary>
    public string Protect(string key) => _protector.Protect(key);

    /// <summary>Returns the key of a service; nothing when none is kept or the one kept can no longer be read.</summary>
    public string? Key(string provider)
    {
        if (!_kept.TryGetValue(KeyName(provider), out var kept))
        {
            return null;
        }

        try
        {
            return _protector.Unprotect(kept);
        }
        catch (CryptographicException)
        {
            // The keys of the tool's data protection changed (Studio:Keys was not kept): the key must be given again.
            return null;
        }
    }

    /// <summary>Returns whether a key is kept that can no longer be read.</summary>
    public bool KeyUnreadable(string provider) => _kept.ContainsKey(KeyName(provider)) && Key(provider) is null;

    /// <summary>Returns the last four characters of the key of a service, to tell which one is kept; nothing without one.</summary>
    public string? KeyEnd(string provider) => Key(provider) is { Length: > 8 } key ? key[^4..] : null;

    /// <summary>Returns the service a task uses.</summary>
    public string Provider(AssistantTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return _kept.GetValueOrDefault(TaskName(task.Id, "provider")) is { } kept && AssistantTasks.Providers.Contains(kept) ? kept : task.Provider;
    }

    /// <summary>Returns the model a task uses.</summary>
    public string Model(AssistantTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return _kept.GetValueOrDefault(TaskName(task.Id, "model")) ?? task.Model;
    }

    /// <summary>Returns the prompt a task starts with.</summary>
    public string Prompt(AssistantTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return _kept.GetValueOrDefault(TaskName(task.Id, "prompt")) ?? Normalized(task.Prompt);
    }

    /// <summary>Returns the prices of a model per million tokens; nothing for a model without a price.</summary>
    public (decimal In, decimal Out)? Price(string model)
    {
        var given = (Number(_kept.GetValueOrDefault(PriceName(model, "in"))), Number(_kept.GetValueOrDefault(PriceName(model, "out"))));
        if (given is ({ } input, { } output))
        {
            return (input, output);
        }

        return AssistantTasks.Prices.TryGetValue(model, out var known) ? (given.Item1 ?? known.In, given.Item2 ?? known.Out) : null;
    }

    /// <summary>Gets the most the requests of one month may cost, in US dollars.</summary>
    public decimal Limit => Number(_kept.GetValueOrDefault(LimitName)) ?? AssistantTasks.MonthlyLimit;

    /// <summary>Gets the size pictures are made in.</summary>
    public string Size => _kept.GetValueOrDefault(SizeName) is { } size && AssistantTasks.Sizes.Contains(size) ? size : AssistantTasks.Sizes[0];

    /// <summary>Gets the quality pictures are made in.</summary>
    public string Quality => _kept.GetValueOrDefault(QualityName) is { } quality && AssistantTasks.Qualities.Contains(quality) ? quality : AssistantTasks.Qualities[0];

    /// <summary>Gets the models that have a price, the known ones and those the owner gave one.</summary>
    public ImmutableArray<string> PricedModels =>
        [.. AssistantTasks.Prices.Keys.Concat(_kept.Keys.Where(name => name.StartsWith("price:", StringComparison.Ordinal)).Select(name => name[6..name.LastIndexOf(':')]))
            .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    /// <summary>Reads a number written with a point; nothing for what is not one or is below zero.</summary>
    public static decimal? Number(string? written) =>
        decimal.TryParse(written?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value >= 0 ? value : null;

    // The prompts are written indented in the source; the text an editor sees has the lines of the paragraph joined.
    internal static string Normalized(string prompt) =>
        string.Join("\n", prompt.Replace("\r\n", "\n", StringComparison.Ordinal).Split("\n\n").Select(paragraph => string.Join(' ', paragraph.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)))).Trim();
}
