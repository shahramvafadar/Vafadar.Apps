using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Vafadar.Dastan.Core;
using Vafadar.Dastan.Web.Site;

namespace Vafadar.Dastan.Browser.Tests;

/// <summary>The site on the library of the repository: the collections that are written to be published.</summary>
public sealed class LibraryBrowserSite : BrowserSite
{
    /// <summary>Gets the folder of the library in the repository.</summary>
    public static string Library { get; } = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..", "..", "src", "Apps", "Dastan", "library"));

    /// <summary>Gets a value indicating whether the library holds a collection.</summary>
    public static bool HasCollections { get; } = Directory.Exists(Path.Combine(Library, "samples")) && Directory.EnumerateFiles(Path.Combine(Library, "samples"), "*.json").Any();

    /// <inheritdoc />
    protected override void Settings(IWebHostBuilder builder)
    {
        if (HasCollections)
        {
            builder.UseSetting("Dastan:Content", Library);
            builder.UseSetting("Dastan:Sample", string.Empty);
        }
    }
}

/// <summary>
/// The chart of time of a collection of many names in a browser (D-099): where many names share a lane, no name
/// lies over another name, over its own mark or over the mark of another – at the width of a phone least of all.
/// </summary>
public sealed class LibraryTimelineBrowserTests(LibraryBrowserSite site) : IClassFixture<LibraryBrowserSite>
{
    // What lies over what among the marks of the chart and their names; a name written inside its bar is meant to.
    private const string Counted =
        """
        host => {
          const hit = (a, b) => a.left < b.right - 1 && b.left < a.right - 1 && a.top < b.bottom - 1 && b.top < a.bottom - 1;
          const links = [...host.querySelectorAll('svg a.tlv-mark')];
          const shapes = links.map(link => [...link.querySelectorAll('rect.tlv-bar, circle.tlv-point, rect.tlv-frame-of-window')].map(shape => shape.getBoundingClientRect()));
          const names = links.map(link => { const name = link.querySelector('.tlv-name'); return name && name.textContent && !name.classList.contains('tlv-name-inside') ? name.getBoundingClientRect() : null; });
          const label = i => (links[i].querySelector('.tlv-name')?.textContent || links[i].getAttribute('aria-label') || '?').trim();
          const where = box => `[${Math.round(box.left)},${Math.round(box.top)} ${Math.round(box.width)}x${Math.round(box.height)}]`;
          let overName = 0, overOwn = 0, overOther = 0;
          const said = [];
          names.forEach((name, i) => {
            if (!name) return;
            names.forEach((other, j) => { if (other && j > i && hit(name, other)) { overName++; said.push(`name ${label(i)} ${where(name)} over name ${label(j)} ${where(other)}`); } });
            shapes.forEach((marks, j) => marks.forEach(mark => { if (hit(name, mark)) { if (i === j) { overOwn++; said.push(`name ${label(i)} ${where(name)} over its mark ${where(mark)}`); } else { overOther++; said.push(`name ${label(i)} ${where(name)} over the mark of ${label(j)} ${where(mark)}`); } } }));
          });
          return { marks: links.length, overName, overOwn, overOther, said: said.join('; ') };
        }
        """;

    [Theory]
    [InlineData("fa", 375)]
    [InlineData("en", 320)]
    [InlineData("fa", 360)]
    [InlineData("en", 375)]
    [InlineData("en", 390)]
    [InlineData("fa", 390)]
    [InlineData("fa", 1280)]
    public async Task Where_many_names_share_a_lane_no_name_lies_over_a_name_or_a_mark(string language, int width)
    {
        if (!LibraryBrowserSite.HasCollections)
        {
            return;
        }

        // The collection with the most names that have a time.
        var most = site.Services.GetRequiredService<DastanLibrary>().Collections
            .Select(collection => (collection.Collection, Names: collection.At(new ReadingLevel(0))?.Timeline().Subjects.Length ?? 0))
            .MaxBy(collection => collection.Names);
        if (most.Names <= 12)
        {
            return;
        }

        var page = await site.Visitor(width, graph: true);
        await page.GotoAsync($"/{language}/{most.Collection}/timeline?open=spans,people,events");
        var host = page.Locator("dastan-timeline");
        await Assertions.Expect(host).ToHaveAttributeAsync("data-state", "live", new() { Timeout = 30_000 });

        var counted = await host.EvaluateAsync<JsonElement>(Counted);
        Assert.True(counted.GetProperty("marks").GetInt32() > 12, "The chart of the collection with the most names has few marks.");
        var said = counted.GetProperty("said").GetString();
        Assert.True(counted.GetProperty("overName").GetInt32() == 0, said);
        Assert.True(counted.GetProperty("overOwn").GetInt32() == 0, said);
        Assert.True(counted.GetProperty("overOther").GetInt32() == 0, said);
        Assert.False(await page.EvaluateAsync<bool>("() => document.documentElement.scrollWidth > window.innerWidth"), await page.EvaluateAsync<string>(BrowserSite.WiderThanPage));
    }
}

/// <summary>
/// The map of a collection at the width of a phone: its stage is as high as the map, and what it shows first is
/// where the places are – not the western edge of the map.
/// </summary>
public sealed class LibraryPlacesBrowserTests(LibraryBrowserSite site) : IClassFixture<LibraryBrowserSite>
{
    [Theory]
    [InlineData("fa")]
    [InlineData("en")]
    public async Task On_a_phone_a_map_is_as_high_as_the_map_and_begins_where_its_places_are(string language)
    {
        if (!LibraryBrowserSite.HasCollections)
        {
            return;
        }

        var seen = 0;
        foreach (var collection in site.Services.GetRequiredService<DastanLibrary>().Collections)
        {
            if (collection.At(new ReadingLevel(0))?.Places().IsEmpty != false)
            {
                continue;
            }

            var page = await site.Visitor(375);
            await page.GotoAsync($"/{language}/{collection.Collection}/places");
            var frame = page.Locator(".stage-frame");
            if (await frame.Locator(".map-mark").CountAsync() == 0)
            {
                await page.CloseAsync();
                continue;
            }

            seen++;
            var measured = await frame.EvaluateAsync<JsonElement>(
                """
                frame => {
                  const shown = frame.getBoundingClientRect();
                  const middles = [...frame.querySelectorAll('.map-mark')].map(mark => { const box = mark.getBoundingClientRect(); return box.left + box.width / 2; }).sort((a, b) => a - b);
                  const middle = middles[Math.floor(middles.length / 2)];
                  const room = frame.querySelector('.places-room').getBoundingClientRect();
                  return { inSight: middle >= shown.left && middle <= shown.right, spare: Math.round(shown.height - room.height), wide: document.documentElement.scrollWidth > window.innerWidth };
                }
                """);
            Assert.True(measured.GetProperty("inSight").GetBoolean(), $"The map of {collection.Collection} begins away from its places.");
            Assert.True(measured.GetProperty("spare").GetInt32() <= 24, $"The stage of the map of {collection.Collection} is higher than the map.");
            Assert.False(measured.GetProperty("wide").GetBoolean());
            await page.CloseAsync();
        }

        Assert.True(seen > 0, "No collection of the library has a map.");
    }
}

/// <summary>
/// A chart of comparison with many events in a lane (D-113): what lasted on rows of its own above what happened
/// once, the names of events on three rows at most, events beyond them as points or, where too close to tell
/// apart, one mark with their number that makes the view larger around them – never a staircase of names.
/// </summary>
public sealed class LibraryComparisonDensityBrowserTests(LibraryBrowserSite site) : IClassFixture<LibraryBrowserSite>
{
    [Theory]
    [InlineData("fa", 1280)]
    [InlineData("en", 1280)]
    [InlineData("fa", 375)]
    public async Task The_events_of_a_lane_take_three_rows_of_names_and_the_rest_come_together(string language, int width)
    {
        if (!LibraryBrowserSite.HasCollections)
        {
            return;
        }

        var page = await site.Visitor(width, graph: true);
        await page.GotoAsync($"/{language}/compare/iran-china-rome?from=-200&to=700");
        var host = page.Locator("dastan-timeline");
        await Assertions.Expect(host).ToHaveAttributeAsync("data-state", "live", new() { Timeout = 30_000 });
        var view = host.Locator(".tlv-view").First;

        var rows = await view.EvaluateAsync<int[]>(
            """
            view => {
              const svg = view.querySelector('svg');
              const top = svg.getBoundingClientRect().top;
              const rules = [...svg.querySelectorAll('line.tlv-rule')].map(rule => rule.getBoundingClientRect().top - top).sort((a, b) => a - b);
              const names = [...svg.querySelectorAll('a.tlv-mark:not(.tlv-lasting) .tlv-name')].filter(name => name.textContent).map(name => Math.round(name.getBoundingClientRect().top - top));
              const lanes = rules.map((rule, index) => new Set(names.filter(y => y < rule && y >= (index > 0 ? rules[index - 1] : 0))).size);
              return lanes;
            }
            """);
        Assert.NotEmpty(rows);
        Assert.All(rows, count => Assert.InRange(count, 0, 3));

        // Where names are left out, the page says how to read them; a mark of several makes the view larger.
        var clusters = view.Locator("a.tlv-cluster");
        Assert.True(await clusters.CountAsync() > 0, "No events came together on this chart.");
        await Assertions.Expect(view.Locator("[data-view-unnamed]")).ToBeVisibleAsync();
        var before = await host.EvaluateAsync<double>("host => { const seen = host.views[0].seen; return seen.to - seen.from; }");
        await clusters.First.ClickAsync();
        var after = await host.EvaluateAsync<double>("host => { const seen = host.views[0].seen; return seen.to - seen.from; }");
        Assert.True(after < before, $"The view was {before} wide and is {after}.");
        Assert.False(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth > window.innerWidth"));
    }
}

/// <summary>
/// The map of places with many close together (D-114): marks too close to tell apart are one mark with their
/// number, nothing lies over anything, the mark makes the map larger there, and the map has no empty ground.
/// </summary>
public sealed class LibraryPlacesGroupBrowserTests(LibraryBrowserSite site) : IClassFixture<LibraryBrowserSite>
{
    private const string Seen =
        """
        map => {
          const shown = [...map.querySelectorAll('a.map-mark:not([display]) circle:not(.chart-hit), a.map-group circle:not(.chart-hit):not(.map-group-behind)')]
            .map(circle => { const box = circle.getBoundingClientRect(); return { x: box.left + box.width / 2, y: box.top + box.height / 2, r: box.width / 2 }; });
          let over = 0;
          for (let i = 0; i < shown.length; i++)
            for (let j = i + 1; j < shown.length; j++)
              if (Math.hypot(shown[i].x - shown[j].x, shown[i].y - shown[j].y) < shown[i].r + shown[j].r - 1) over++;
          return { over, groups: map.querySelectorAll('a.map-group').length, width: map.viewBox.baseVal.width };
        }
        """;

    [Theory]
    [InlineData("fa", 1280)]
    [InlineData("en", 768)]
    public async Task Places_close_together_are_one_mark_that_makes_the_map_larger(string language, int width)
    {
        if (!LibraryBrowserSite.HasCollections)
        {
            return;
        }

        var page = await site.Visitor(width);
        await page.GotoAsync($"/{language}/subject-ancient-iran/places");
        var map = page.Locator("svg.places-map");
        await Assertions.Expect(map.Locator("a.map-group").First).ToBeAttachedAsync();
        var before = await map.EvaluateAsync<System.Text.Json.JsonElement>(Seen);
        Assert.Equal(0, before.GetProperty("over").GetInt32());

        // No empty ground above and below the map on a screen wide enough for it.
        if (width >= 1280)
        {
            var spare = await page.EvaluateAsync<double>("() => { const frame = document.querySelector('.stage-frame'); return frame.clientHeight - document.querySelector('svg.places-map').getBoundingClientRect().height; }");
            Assert.InRange(spare, -2, 4);
        }

        await map.Locator("a.map-group").First.ClickAsync();
        var after = await map.EvaluateAsync<System.Text.Json.JsonElement>(Seen);
        Assert.True(after.GetProperty("width").GetDouble() < before.GetProperty("width").GetDouble());
        Assert.Equal(0, after.GetProperty("over").GetInt32());
        var whole = page.Locator("[data-places-tools] button");
        await Assertions.Expect(whole).ToBeVisibleAsync();
        await whole.ClickAsync();
        Assert.Equal(before.GetProperty("width").GetDouble(), (await map.EvaluateAsync<System.Text.Json.JsonElement>(Seen)).GetProperty("width").GetDouble(), 0.5);
        await Assertions.Expect(whole).ToBeHiddenAsync();
    }
}
