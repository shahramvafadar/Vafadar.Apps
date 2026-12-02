using System.Text.RegularExpressions;

namespace Vafadar.Dastan.Studio.Site.Assistance;

/// <summary>A piece of a comparison of two texts: kept, taken out or put in.</summary>
/// <param name="Kind"><c>same</c>, <c>removed</c> or <c>added</c>.</param>
/// <param name="Text">The words, with the spaces between them.</param>
public sealed record DiffPart(string Kind, string Text);

/// <summary>
/// Compares two texts word by word, so that an editor sees what a proposal changes (D-125). Two texts too long
/// to compare word by word are shown as one taken out and the other put in.
/// </summary>
public static partial class TextDiff
{
    // Words times words: what a comparison may cost before it gives up the detail.
    private const long Largest = 4_000_000;

    /// <summary>Returns the parts of the comparison of a text and the text that is to replace it.</summary>
    public static IReadOnlyList<DiffPart> Words(string before, string after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        var (a, b) = (Split(before), Split(after));
        if ((long)a.Length * b.Length > Largest)
        {
            return [new("removed", before), new("added", after)];
        }

        // The longest run of words both texts have, in order, counted from the end.
        var common = new int[a.Length + 1, b.Length + 1];
        for (var i = a.Length - 1; i >= 0; i--)
        {
            for (var j = b.Length - 1; j >= 0; j--)
            {
                common[i, j] = a[i] == b[j] ? common[i + 1, j + 1] + 1 : Math.Max(common[i + 1, j], common[i, j + 1]);
            }
        }

        var parts = new List<DiffPart>();
        var (x, y) = (0, 0);
        while (x < a.Length || y < b.Length)
        {
            if (x < a.Length && y < b.Length && a[x] == b[y])
            {
                Add(parts, "same", a[x]);
                (x, y) = (x + 1, y + 1);
            }
            else if (y < b.Length && (x == a.Length || common[x, y + 1] >= common[x + 1, y]))
            {
                Add(parts, "added", b[y++]);
            }
            else
            {
                Add(parts, "removed", a[x++]);
            }
        }

        return parts;
    }

    // Adds a word to the last part when it is of the same kind.
    private static void Add(List<DiffPart> parts, string kind, string word)
    {
        if (parts.Count > 0 && parts[^1].Kind == kind)
        {
            parts[^1] = parts[^1] with { Text = parts[^1].Text + word };
        }
        else
        {
            parts.Add(new DiffPart(kind, word));
        }
    }

    // A word with the space after it, so that the parts put together give the text again.
    private static string[] Split(string text) => [.. Word().Matches(text).Select(match => match.Value)];

    [GeneratedRegex(@"\S+\s*|\s+")]
    private static partial Regex Word();
}
