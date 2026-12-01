using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Vafadar.Dastan.Core;
using Vafadar.Dastan.Web.Site;
using Vafadar.Core.Text;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// The ways in by subject (D-109): the start shows always the same five subjects, each leading to the library under
/// it; the library shows the collections of a subject alone, says when a subject has none yet, and every collection
/// of the library names its subject.
/// </summary>
public sealed class TopicWaysTests : IClassFixture<LibrarySite>
{
    private readonly LibrarySite _site;

    public TopicWaysTests(LibrarySite site) => _site = site;

    private static string[] Collections(Page page) =>
        [.. Regex.Matches(page.Main, "<article class=\"card feature\">.*?<h3><a href=\"([^\"]+)\"", RegexOptions.Singleline).Select(match => match.Groups[1].Value)];

    [Theory]
    [InlineData("en", "Cosmos Life History Culture People")]
    [InlineData("fa", "کیهان زندگی تاریخ فرهنگ مردم")]
    public async Task The_start_shows_the_five_subjects_in_their_order_each_with_how_many_collections_it_has(string language, string names)
    {
        if (LibrarySite.Collections.Count == 0)
        {
            return;
        }

        var page = await _site.Visitor().Get($"/{language}/");
        var list = Regex.Match(page.Main, "<ul class=\"topic-list\".*?</ul>", RegexOptions.Singleline).Value;

        Assert.Equal(["library?topic=cosmos", "library?topic=life", "library?topic=history", "library?topic=culture", "library?topic=people"],
            Regex.Matches(list, "<a href=\"([^\"]+)\"").Select(match => match.Groups[1].Value));
        Assert.Equal(names, string.Join(' ', Regex.Matches(list, "<span class=\"topic-name\">([^<]+)</span>").Select(match => WebUtility.HtmlDecode(match.Groups[1].Value))));

        // The counts are of the collections a visitor finds under the subject: together, all of them.
        var library = _site.Services.GetRequiredService<DastanLibrary>();
        var counts = Regex.Matches(list, "<span class=\"topic-count\">([^<]+)</span>").Select(match => int.Parse(Digits.ToAscii(WebUtility.HtmlDecode(match.Groups[1].Value).Split(' ')[0]), System.Globalization.CultureInfo.InvariantCulture)).ToList();
        Assert.Equal(library.Collections.Length, counts.Sum());
    }

    [Fact]
    public void Every_collection_of_the_library_names_its_subject()
    {
        var library = _site.Services.GetRequiredService<DastanLibrary>();

        Assert.All(library.Collections, collection => Assert.NotNull(collection.Topic));
    }

    [Fact]
    public async Task The_library_under_a_subject_shows_its_collections_alone_and_leads_back_to_all()
    {
        if (LibrarySite.Collections.Count == 0)
        {
            return;
        }

        var library = _site.Services.GetRequiredService<DastanLibrary>();
        var visitor = _site.Visitor();
        var all = Collections(await visitor.Get("/en/library"));
        var history = await visitor.Get("/en/library?topic=history");

        Assert.Equal(HttpStatusCode.OK, history.Status);
        Assert.Equal(
            library.Collections.Where(collection => collection.Topic == CollectionTopic.History).Select(collection => collection.Collection).Order(StringComparer.Ordinal),
            Collections(history).Order(StringComparer.Ordinal));
        Assert.True(Collections(history).Length < all.Length, "The subject shows fewer collections than the whole library.");
        Assert.Contains("<h1>History – the library</h1>", history.Main, StringComparison.Ordinal);
        Assert.Contains("href=\"library\"", history.Main, StringComparison.Ordinal);

        // A word that names no subject shows the whole library.
        Assert.Equal(all, Collections(await visitor.Get("/en/library?topic=gossip")));
    }

    [Theory]
    [InlineData("en", "Nothing of the library is under this subject yet.")]
    [InlineData("fa", "هنوز چیزی از کتابخانه در این موضوع نیست.")]
    public async Task A_subject_without_a_collection_says_that_nothing_is_there_yet(string language, string said)
    {
        if (_site.Services.GetRequiredService<DastanLibrary>().Collections.Any(collection => collection.Topic == CollectionTopic.Cosmos))
        {
            return;
        }

        var page = await _site.Visitor().Get($"/{language}/library?topic=cosmos");

        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Contains(said, WebUtility.HtmlDecode(page.Main), StringComparison.Ordinal);
        Assert.Empty(Collections(page));
    }
}
