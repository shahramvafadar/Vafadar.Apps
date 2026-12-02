using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;

namespace Vafadar.Dastan.Studio.Site.Assistance;

/// <summary>
/// The pictures that were made and wait for an editor (D-125): one file each under a name nobody can guess,
/// shown to the editor from the tool and brought into the collection only when accepted. A picture that waited a
/// day is taken out the next time one is made.
/// </summary>
public sealed partial class PictureDrafts(IOptions<StudioOptions> options, TimeProvider time)
{
    /// <summary>The address under which the tool shows a waiting picture.</summary>
    public const string Address = "/picture-drafts";

    private static readonly TimeSpan Kept = TimeSpan.FromDays(1);

    private string Folder => options.Value.Drafts is { Length: > 0 } folder ? folder : Path.Combine(Path.GetTempPath(), "dastan-studio-drafts");

    /// <summary>Keeps a picture and returns the name it waits under.</summary>
    public string Keep(byte[] picture)
    {
        ArgumentNullException.ThrowIfNull(picture);
        Directory.CreateDirectory(Folder);
        foreach (var old in Directory.EnumerateFiles(Folder, "*.jpg"))
        {
            if (time.GetUtcNow().UtcDateTime - System.IO.File.GetLastWriteTimeUtc(old) > Kept)
            {
                System.IO.File.Delete(old);
            }
        }

        var name = Guid.NewGuid().ToString("N");
        System.IO.File.WriteAllBytes(Path.Combine(Folder, name + ".jpg"), picture);
        return name;
    }

    /// <summary>Returns the file of a waiting picture; nothing for a name that is none or a picture that is gone.</summary>
    public string? FileOf(string? name) =>
        name is not null && Name().IsMatch(name) && System.IO.File.Exists(Path.Combine(Folder, name + ".jpg")) ? Path.Combine(Folder, name + ".jpg") : null;

    /// <summary>Takes a waiting picture out.</summary>
    public void Discard(string? name)
    {
        if (FileOf(name) is { } file)
        {
            System.IO.File.Delete(file);
        }
    }

    [GeneratedRegex("^[0-9a-f]{32}$")]
    private static partial Regex Name();
}
