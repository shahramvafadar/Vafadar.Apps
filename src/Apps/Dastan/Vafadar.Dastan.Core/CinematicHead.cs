namespace Vafadar.Dastan.Core;

/// <summary>
/// The wide head of the page of an important person (D-114, from the UI handoff v1): the picture of the profile
/// across the page, the name over it. A wide head shows a band of a picture; the editors say which part of it
/// matters, so that a face is not cut – of a page of a manuscript, the painting and not the text around it.
/// </summary>
/// <param name="Vertical">Where the band shown lies, from the top of the picture (0) to its bottom (100), in steps of five.</param>
/// <param name="Horizontal">Which side of the picture stays in sight on a narrow screen: left, center or right.</param>
public sealed record CinematicHead(int Vertical, string Horizontal)
{
    /// <summary>Gets the words for a band and where each lies (D-114): top, upper, middle, lower and bottom.</summary>
    public static IReadOnlyDictionary<string, int> Bands { get; } = new Dictionary<string, int>(StringComparer.Ordinal)
    {
        ["top"] = 0,
        ["upper"] = 25,
        ["middle"] = 50,
        ["lower"] = 75,
        ["bottom"] = 100,
    };

    /// <summary>Gets the sides that may stay in sight.</summary>
    public static IReadOnlyList<string> Sides { get; } = ["left", "center", "right"];

    /// <summary>
    /// Reads what the editors wrote – a band, as a word or as a number from 0 to 100 in steps of five (D-115), and
    /// a side after a blank if any – or nothing when it is not understood.
    /// </summary>
    /// <param name="written">What the record says, such as "upper", "35" or "upper left".</param>
    /// <returns>The head, or nothing.</returns>
    public static CinematicHead? Parse(string written)
    {
        var parts = written.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length is < 1 or > 2 || (parts.Length == 2 && !Sides.Contains(parts[1])))
        {
            return null;
        }

        int band;
        if (Bands.TryGetValue(parts[0], out var named))
        {
            band = named;
        }
        else if (!int.TryParse(parts[0], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out band) || band > 100 || band % 5 != 0)
        {
            return null;
        }

        return new CinematicHead(band, parts.Length == 2 ? parts[1] : "center");
    }
}
