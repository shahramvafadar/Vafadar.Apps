# Acceptance checklist of the UI handoff v1 – 2026-12-01

The owner asked on 2026-12-01 that the acceptance checklist of the UI handoff v1
(`Dastan_UI_Handoff_v1/docs/08_ACCEPTANCE_CHECKLIST.md`, outside the repository) be run. This page is that run. Each
item has one result – **Pass**, **Partly** (what passed and what is open), **Fail**, **Blocked** (with the cause) or
**Not applicable** (with the reason) – and the evidence it rests on. Where a test is named, it was opened and what
it asserts was read; a name alone was not taken as evidence.

## What was inspected

* Revision: `main` at `e53d9796` (D-111), with the corrections of this run (D-112).
* Environment: Windows 11, .NET SDK 10.0.404; browser tests in the Playwright container (Chromium, WebKit,
  Firefox) against the site in the test host; the library of 51 collections (`library/`) and the demonstration
  sample. No phone, no screen reader, no installation, no server – as before.
* Corrections made in this run because the checklist found them open (D-112): the comparison says that lanes at
  the same time did not therefore meet, descend from or influence one another; the chart with the panel open is
  checked by axe in both themes and both languages; a browser test checks that nothing moves where less motion is
  asked for; the dark theme is photographed on the journeys of the execution matrix.

## Repository and scope

| Item | Result | Evidence |
|---|---|---|
| Instructions and revision read before edits | Pass | `AGENTS.md` of the repository and of Dastan; each step started from the clean `main` it names (D-109, D-110, D-111) |
| Working-tree changes and concurrent work preserved | Pass | Each step began with a clean tree; nothing of other sessions was touched |
| Routes, components, styles, data and tests named by real paths | Pass | The rows of D-109, D-110, D-111 in [the decisions](../product/12-decisions-questions-and-change-log.md) name their components and tests |
| No unrelated migration, account policy or rewrite | Pass | Blazor static rendering, ADR 0008 (every choice is a link) kept; no change of accounts or storage |
| PostgreSQL, account e-mail, web/PWA, public/private boundaries consistent | Pass | Not changed by the handoff work; their tests pass (People, Data, Web) |
| Canonical logo reused; missing assets reported | Pass | The logo of D-082 is the one in the head; missing: pictures for the cinematic header (owner, D-110) |
| Added assets, fonts, dependencies with a known licence; no secrets | Pass | No new dependency; fonts are the self-hosted Inter and Vazirmatn under OFL (`wwwroot/fonts/*-OFL.txt`) |

## Visual system and shell

| Item | Result | Evidence |
|---|---|---|
| Every changed page type and state in light and dark | Pass | axe in both themes: `InstalledAppTests.No_view_breaks_a_rule_…` (14 views), `ChartTests.A_chart_breaks_no_rule_…` (now with the panel open), `FrameBrowserTests`, `DiscoverBrowserTests`; screenshots of both themes (below) |
| Navigation, content, tabs and footer distinct | Pass | Screenshots; head, page and footer have their own surfaces (D-109, the colours of the handoff) |
| Accents purposeful, meaning not by colour alone | Pass | The chosen item of a chart is framed and bold, not only coloured (D-111); review states carry words and marks (`DisputedMark`) |
| Type hierarchy without shrinking essential text | Pass | Reading text of the handoff (`0e1ff03d`); no text below the small step; the browser fit checks find no clipped text |
| Theme and language keep the meaningful context | Pass – checked in D-113 | The language link keeps path and query (`ComparisonDetailTests`, `SiteTests.The_other_language_is_one_link_away_…`); a change of the appearance on a comparison with a chosen item stays there (`ChecklistBrowserTests.A_change_of_the_appearance_stays_on_the_page_with_its_choices`) |
| Search, navigation, account entry, theme and language act | Pass | `SiteFrameTests`, `FrameBrowserTests` (menu, search, "My space", settings) |
| No floating element styled for the wrong theme | Pass – closed 2026-12-02 (D-118) | The panel and the chart are checked in the dark theme; the open menu of a phone, the private space and the settings are checked open in the dark theme for contrast and photographed (`FrameBrowserTests.An_open_control_of_the_head_is_readable_in_the_dark`) |

## Discovery and profiles

| Item | Result | Evidence |
|---|---|---|
| A search entry, limited starting points, a real onward way | Pass | Search field on every page, five subjects and one story to begin with (D-109, D-110), `TopicWaysTests` |
| Cards use canonical data, no false verification | Pass | The featured story is the first one of the library with a visible picture (D-110); review states come from the evidence manifest |
| Open a story or profile and come back with the context | Pass – checked in D-113 | `JourneyTests.From_the_start_to_an_entity_…_and_back`, `SevenJourneysBrowserTests` (`with=` kept over Back), `ChecklistBrowserTests.A_visitor_comes_back_to_the_library_as_it_was_narrowed` |
| Human and non-human profiles with facts of their kind and fallbacks | Pass | `NodeProfilePagesTests.The_page_of_an_entity_shows_the_facts_of_its_kind`, `…without_a_picture_or_a_fact_says_so` |
| Compact and cinematic headers readable with long names, no picture, focal points | Pass – closed 2026-12-02 (D-114–D-118) | A name of a sentence and one long word stay inside the compact and the wide head at 360 and 1280 px in both languages (`CinematicHeadBrowserTests.A_very_long_name_stays_inside_its_head`); a name longer than 32 letters is set a step smaller (`LibrarySiteTests`); without a picture the ordinary head; the band of the picture is chosen per person (D-115) |
| Cinematic headers only for suitable profiles | Pass – 2026-12-02 | Only beings, only by the editors (D-114); ten persons chosen by the owner (D-116, `LibraryCinematicHeadBrowserTests`); their own pictures are being made (D-117) |
| Local profile navigation has real destinations | Pass | The bar of the views of a name, ending with "Sources" (D-110), links only to views that exist |
| Interpretations, later depictions, reconstructions, documentary media labelled | Pass – closed 2026-12-02 (D-118) | Kinds and labels in the data (`MediaOfHistoryTests`); on the released site a museum painting says on its page and in its gallery that it was made long after the story, in both languages, and a map of the project says it was made today (`ReleaseSiteTests.A_shown_picture_says_…`). The 22 maps of the project are diagrams of today on purpose: points of places by their positions, without borders or a time they are drawn for, which `present_day_map` would need |
| Sources and uncertainty available without crowding the summary | Pass | `ProfilePageTests.Details_other_names_and_sources_are_folded_…`, `DisputedStatementTests` |

## Timeline, relationships and gallery

| Item | Result | Evidence |
|---|---|---|
| One shared scale for compatible clocks, a stated direction | Pass | `ComparisonTests`; direction said and drawn (`ComparisonDetailTests.The_chart_says_that_time_runs_…`, D-111) |
| Range, zoom/fit, lanes add/remove, selected details consistent | Pass | `ChartTests`, `CompareTrayBrowserTests`, `ComparisonDetailTests`, three engines (D-111) |
| Approximate dates, windows, durations, unknown ends, epochs keep their meaning | Pass | `TimelineViewsTests`, `ComparisonTests.What_is_stated_as_about_…`, `ComparisonPageTests.The_table_states_a_time_as_it_is_stated` |
| No civil year zero | Pass | `ComparisonTests.A_time_that_is_stated_to_the_year_…`, `TimelineLayoutTests`, `AskedTimeTests` |
| Story chronology never becomes historical chronology | Pass | `TimelineViewsTests.The_order_of_a_telling_has_a_view_…`, `HypotheticalPlacementReaderTests`, `PlacementPageTests` |
| Same time does not imply descent, contact or causation | Pass – corrected in this run | Was **Fail**: nothing said it. Now every comparison says so beside its chart, in the still and in the moving view (`ComparisonView`, `TimelineLive`, `ComparisonDetailTests.The_chart_says_that_the_same_time_is_no_contact`, `TimelineBrowserTests`: visible) |
| Graph and tree begin with a meaningful focus and typed relations | Pass | `GraphDataTests`, `ConnectionsPageTests`, `FamilyAndStoryPageTests.The_tree_opens_with_the_line_of_somebody_…` |
| Family, social, literary and biological relations distinguished | Partly | Kinds of kinship and of relationship are distinct (`FamilyTreesTests`, `SeveralRelationshipsTests`); a relation of a story uses the same types as a real one, told apart by the collection it is in, not by a type of its own |
| Keyboard and text alternatives reach the same information | Pass | Drawing and list equal (`ConnectionsPageTests`, `FamilyAndStoryPageTests`), every mark has its table row (`TimelineBrowserTests`), `GraphBrowserTests.The_keyboard_walks_the_cards…`, `JourneyTests.With_the_keyboard_alone…` |
| Galleries keep their context, captions, return to the selection | Pass | `GalleryAndMediaTests.The_page_of_an_item_returns_to_the_gallery_…`, `StoriesTimesPicturesTests`, `GalleryThemesTests` |
| Rights, provenance and representation kept | Pass | `GalleryAndMediaTests`, `NodeProfilePagesTests.A_picture_that_is_not_cleared_…`, the rights inventory of 2026-11-29 |

## Privacy and consent

| Item | Result | Evidence |
|---|---|---|
| Public, signed-in, owner, invited, unauthorized see only what they may | Pass | `RelationshipsAndCirclesTests`, `SeenAsTests`, `PeoplePagesTests`, `TreePersonPagesTests` |
| A pending reciprocal relation is not shown as confirmed | Pass | `RelationshipsAndCirclesTests.A_request_waits_for_the_other_side_…` (in the store; the page tests the accepted state) |
| Search and filters respect visibility | Pass | `AffiliationsTests`, `InstitutionsTests`, `AffiliationPagesTests` |
| Private family media and tagged persons follow approval rules | Pass | `PhotoAgreementTests`, `PhotoPermissionTests`, `PhotographsTests`, `AlbumsTests`, `PhotoPagesTests` |
| Authorization at the server, media and caches | Pass | `private, no-cache` / `no-store` on private answers (`MediaFiles`, `Photos`, `FreshPages`); `GalleryAndMediaTests`, `VisitorAccountTests`, `KeptOfflineTests`, `OfflineEpochBrowserTests.Pages_of_an_account_…_are_never_kept` |
| Account switch, sign-out, offline cache expose nothing of another | Pass – checked in D-113 | Sign-out starts a new cache generation (`service-worker.js`); account pages are never kept; `AccountSwitchBrowserTests` signs one account out and another in on one device, walks Back through the first one's private pages and reads every cache of the site: nothing of the first |
| Access denied explains the next step without leaking | Partly | Not-read and nonexistent answer the same page with ways on (`StatesTests`); private trees, persons and photographs answer a bare 404 without a next step such as asking for access |

## Responsive, language and accessibility

| Item | Result | Evidence |
|---|---|---|
| Narrow, tablet and desktop in both themes | Partly | 320–1920 px in browser tests, both themes; no tablet width is named on its own (768 px), and no real phone |
| Persian RTL and LTR, mixed scripts, long translations | Pass | Every browser test of the pages in English and Persian; mixed names in the chart and the panel (screenshots) |
| RTL does not reverse time or mirror the wrong things | Pass | Time from left to right in both languages, said and drawn (D-111); `time-ends` is `dir="ltr"` |
| Essential actions by touch and keyboard, 44 px | Pass | `JourneyTests.Every_view_fits_…` (44 px), `ChartTests` (keyboard, focus), `FrameBrowserTests` |
| Logical focus, visible focus, focus restored | Pass | `ChartTests.A_bar_and_a_callout_show_what_they_draw_…` (focus to the panel, Back), `JourneyTests` (skip link first) |
| Contrast and states on rendered surfaces | Pass | axe colour contrast in both themes on the views above; on people, photograph and tree pages at 412 px only |
| Text zoom and reflow | Pass – checked in D-113 | Narrow widths down to 320 px reflow without sideways scrolling; text at 200 % on seven pages in both languages fits its page, the head and headings uncut (`ChecklistBrowserTests.Text_made_twice_as_large_still_fits_its_page`) |
| Names, headings, landmarks, announcements | Pass (tool) | axe rules; no screen reader was used |
| Reduced motion respected | Pass – checked in this run | The shared rule of `vafadar.css`; now `FrameBrowserTests.Where_less_motion_is_asked_for_nothing_moves`; the scripts animate nothing |
| Loading, empty, error, partial, no image, no permission designed | Pass | `StatesTests`, `GalleryAndMediaTests.An_item_whose_file_is_missing…`, `ProfilePanelBrowserTests.A_profile_that_cannot_be_fetched_…` |

## Delivery and evidence

| Item | Result | Evidence |
|---|---|---|
| Build and tests run, commands and results recorded | Pass | Below |
| New tests address real risks | Pass | The checks added in D-109 to D-112 |
| Real screenshots told apart from the concept pictures | Pass | Real screenshots come from `ReviewScreenshots` and are never mixed with the references of the handoff |
| Deviations from the references explained | Pass | D-109 (the owner chose between four drawings), D-110 (no cinematic header yet), D-111 (time from left to right also in Persian) |
| Dataset size and responsiveness | Partly | `GraphSizeBrowserTests` (100 to 10,000 nodes), `WholeWayBrowserTests` (500 people); the time budgets are judged on the development machine only and fail by design in WebKit and Firefox |
| PWA behaviour affected by the change | Pass | The panel is taken from the same page asked for again, not from a cache; `InstalledAppTests`, `WorkerUpdateTests` unchanged and passing; no installation was observed (as before) |
| Each journey marked with evidence | Pass | The execution matrix below |
| Open defects and external actions reported | Pass | "Open after this run" below; no external action was taken |

## Execution matrix

| Journey | Result | Evidence |
|---|---|---|
| Discovery to a story or profile and back | Pass | `JourneyTests`, `SevenJourneysBrowserTests`; screenshots `start`, `library`, `entity` light and dark, 375 and 1280 px |
| Important-person profile | Pass – 2026-12-02 | The wide head of ten persons (D-116) is photographed on a wide screen and a phone; the compact profile in both themes |
| Non-human profile | Pass | `NodeProfilePagesTests` (facts of its kind, no picture) |
| Timeline comparison | Pass | `ChartTests`, `ComparisonDetailTests`, `TimelineBrowserTests` in three engines; panel on a phone below the chart; axe with the panel open; uncertain dates as stated |
| Relationship or family view | Pass | `FamilyTreeBrowserTests`, `RelationshipsBrowserTests`, `RelationshipsAndCirclesTests` (pending and accepted) |
| Private gallery and account transition | Partly | Server, media and cache rules tested; the same-device switch of two accounts is not |
| Shared controls and overlays | Partly | Focus, contrast and reduced motion checked; 200 % text not |

## Commands and results

* `dotnet build` of the Web and Browser test projects with `-p:ContinuousIntegrationBuild=true`: no warning, no error.
* Web tests: 1,196 passed.
* Browser tests of this run (`ChartTests`, `FrameBrowserTests`, `TimelineBrowserTests`, `ReviewScreenshots`) in
  Chromium, WebKit and Firefox, with `CompareTrayBrowserTests`: 106 passed in each engine. The whole browser suite of D-111 passed in Chromium
  (456) and in WebKit and Firefox except the time budget of the largest tree, as recorded.

## Open after this run

A visual review of the whole site followed the same day: [visual review](2026-12-01-visual-review.md) (D-113).

1. Cinematic header of important persons – built and given to ten persons (D-114–D-116); their own pictures are made by the owner from the prompts of R10 (D-117).
3. A private tree, person or photograph answers a bare "not found"; it could say how to ask for access – an
   owner decision, since saying more may tell that something exists.
4. Labels of later depictions, reconstructions and documentary media are checked in the data, not on a page.
5. No phone and no screen reader were used. (200 % text, a tablet width of 768 px, a switch of accounts, the way back to a narrowed library and a change of the appearance on a deep page were checked in D-113.)
7. A relation of a story has no type of its own distinct from a real one; it is told apart by its collection.
