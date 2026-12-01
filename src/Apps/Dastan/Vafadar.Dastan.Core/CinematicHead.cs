namespace Vafadar.Dastan.Core;

/// <summary>
/// The wide head of the page of an important person (D-114, from the UI handoff v1): the picture of the profile
/// across the page, the name over it. A wide head shows a band of a picture; the editors say which part of it
/// matters, so that a face is not cut.
/// </summary>
/// <param name="Vertical">Which band of the picture is shown: top, upper, middle, lower or bottom.</param>
/// <param name="Horizontal">Which side of the picture stays in sight on a narrow screen: left, center or right.</param>
public sealed record CinematicHead(string Vertical, string Horizontal)
{
    /// <summary>Gets the bands a wide head may show, from the top of the picture to its bottom.</summary>
    public static IReadOnlyList<string> Bands { get; } = ["top", "upper", "middle", "lower", "bottom"];

    /// <summary>Gets the sides that may stay in sight.</summary>
    public static IReadOnlyList<string> Sides { get; } = ["left", "center", "right"];

    /// <summary>Reads what the editors wrote – a band, and a side after a blank if any – or nothing when it is not understood.</summary>
    /// <param name="written">What the record says, such as "upper" or "upper left".</param>
    /// <returns>The head, or nothing.</returns>
    public static CinematicHead? Parse(string written)
    {
        var parts = written.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length is < 1 or > 2 || !Bands.Contains(parts[0]) || (parts.Length == 2 && !Sides.Contains(parts[1])))
        {
            return null;
        }

        return new CinematicHead(parts[0], parts.Length == 2 ? parts[1] : "center");
    }
}
