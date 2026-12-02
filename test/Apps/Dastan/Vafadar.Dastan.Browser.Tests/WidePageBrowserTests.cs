using Microsoft.Playwright;

namespace Vafadar.Dastan.Browser.Tests;

/// <summary>
/// Every page on a large screen (D-108): one width for the whole site, and what is on a page takes that width.
/// The owner found, on 2026-11-30, a text broken into two lines in the middle of the page, a step of a story in a
/// box little more than half as wide as the page, and a comparison narrower than the page – which no earlier test
/// asked about: they asked whether a page is wider than its window, never whether it uses it.
/// </summary>
public sealed class WidePageBrowserTests(LibraryBrowserSite site) : IClassFixture<LibraryBrowserSite>
{
    // The things of a page that are held narrower than the page by a rule of their own, with the width they are
    // held to and where they stand. A form, the fields of a form and the pictures are left out: a box to type in
    // and a picture keep their own sizes. A part that is only as wide as its words (a button, a link, a chip) has
    // no width of its own and is not found.
    private const string HeldNarrow =
        """
        () => {
          const main = document.querySelector('main');
          const width = main.clientWidth - parseFloat(getComputedStyle(main).paddingLeft) - parseFloat(getComputedStyle(main).paddingRight);
          // The words of a wide head stand over its picture on half of it (D-114): text and picture take half the page each.
          const skip = 'form, fieldset, input, select, textarea, button, img, svg, video, picture, figure, dialog, canvas, [hidden], .sf-license-validation-banner, .identity.cinematic .identity-words';
          const found = [];
          for (const element of main.querySelectorAll('*')) {
            if (element.closest(skip)) continue;
            const style = getComputedStyle(element);
            if (style.display === 'none' || style.display.startsWith('inline')) continue;
            const max = style.maxWidth;
            if (max === 'none' || max.endsWith('%')) continue;
            const held = parseFloat(max);
            if (held + 1 < width) found.push(`${element.tagName.toLowerCase()}.${[...element.classList].join('.')} held to ${held}px of ${Math.round(width)}px`);
          }
          return found;
        }
        """;

    public static TheoryData<string> Pages => new()
    {
        "/en/",
        "/en/library",
        "/en/subject-ancient-iran",
        "/en/story-rostam-sohrab",
        "/en/story-rostam-sohrab/story",
        "/en/story-rostam-sohrab/story?step=1",
        "/en/story-rostam-sohrab/entity/character-rostam",
        "/en/story-rostam-sohrab/entity/character-rostam/connections",
        "/en/story-rostam-sohrab/gallery",
        "/en/story-rostam-sohrab/revisions",
        "/en/subject-ancient-iran/timeline",
        "/en/subject-ancient-iran/places",
        "/en/compare",
        "/en/compare/iran-china-rome",
        "/en/themes",
        "/en/search?q=rostam",
        "/en/saved",
        "/en/terms",
        "/fa/story-rostam-sohrab/story?step=1",
        "/fa/compare/iran-china-rome",
    };

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task On_a_large_screen_a_page_is_as_wide_as_every_other_and_uses_its_width(string address)
    {
        if (!LibraryBrowserSite.HasCollections)
        {
            return;
        }

        var page = await site.Visitor(width: 1920);
        var answer = await page.GotoAsync(address);
        Assert.True(answer is { Ok: true }, $"{address} answered {answer?.Status}.");

        // The page has the one width of every page: wider than the old page of 72 rem (1152 px), and not as wide as
        // the window, so that it stands in the middle. The head is a band across the window (UI handoff v1); what
        // stands in it begins where the page begins.
        var main = (await page.Locator("main").BoundingBoxAsync())!;
        var name = (await page.Locator(".wordmark").BoundingBoxAsync())!;
        Assert.InRange(main.Width, 1500, 1560);
        Assert.InRange(main.X + (main.Width / 2), 959, 961);
        var start = await page.EvaluateAsync<double>("parseFloat(getComputedStyle(document.querySelector('main')).paddingInlineStart)");
        var edge = address.StartsWith("/fa/", StringComparison.Ordinal) ? main.X + main.Width - start - name.Width : main.X + start;
        Assert.InRange(name.X, edge - 1, edge + 1);

        // Nothing on the page is held narrower than the page by a rule of its own.
        var held = await page.EvaluateAsync<string[]>(HeldNarrow);
        Assert.True(held.Length == 0, $"{address}: {string.Join("; ", held.Distinct().Take(10))}");
    }

    [Fact]
    public async Task A_step_read_on_its_own_takes_the_width_of_the_page()
    {
        if (!LibraryBrowserSite.HasCollections)
        {
            return;
        }

        var page = await site.Visitor(width: 1920);
        await page.GotoAsync("/en/story-rostam-sohrab/story?step=1#reading");
        var main = (await page.Locator("main").BoundingBoxAsync())!;
        var step = (await page.Locator(".reader-step").BoundingBoxAsync())!;
        var lead = (await page.Locator(".page-header .lead").BoundingBoxAsync())!;

        // The box of the step and the words below the title reach across the page, less its margins.
        Assert.True(step.Width >= main.Width - 64, $"The step is {step.Width} px wide on a page of {main.Width} px.");
        Assert.True(lead.Width >= main.Width - 64, $"The words below the title are {lead.Width} px wide on a page of {main.Width} px.");
    }
}
