# Dastan – status (2026-12-02)

One table, six states kept apart (prompt 04 of the review of 2026-11-28). No row is "done" as a whole: a row is
as far as its weakest state. *Implemented* means in the code on `main`; *verified* means automated tests passed at
the commit named below; *looked at* means a person or the review screenshots looked; *content reviewed* and
*released* are the editors' acts; *operationally ready* means it can be run as the operations guide says.

Verified on `main` on 2026-12-02, after the titles of D-119. Local runs that day: Core 492, Data 642, Web 1,206,
People 343, Store 150, Studio 198 – all passed; browser in Chromium 510, of which 509 passed and the time budget of the
largest tree failed under the load of the whole suite and passed alone (timing budgets are recorded, not enforced).
Firefox and WebKit last ran the whole suite on 2026-12-01 (488 each, only timing budgets failed); the browser tests
added since were run in Chromium. CI on `main` is checked once after the merge.

| Area | Implemented | Verified | Looked at | Content reviewed | Operationally ready | Released |
|---|---|---|---|---|---|---|
| Photo consent across blocks and concurrent acts (F01, F02, ADR 0030) | yes | yes – PostgreSQL, barriers | – | – | yes | no |
| Purge of an objector's account | as before | yes (current behaviour) | – | – | owner decision open | no |
| External sign-in bound to intent (F03, ADR 0031) | yes | yes – staged provider | – | – | needs real provider clients (owner) | no |
| Offline cache generations (F10, ADR 0032) | yes | yes – three engines | – | – | yes | no |
| 375 px library timeline (F05) | yes | yes – 320/360/375/390 px, both languages | screenshots | – | yes | no |
| Shared projection contracts (ADR 0033) | yes | yes | – | – | – | – |
| Assistance in the tool of the editors (ADR 0034, D-125) | yes | yes – a service that sends nothing, a stand-in for OpenAI | – | – | needs the owner's keys and reach to the two services | no |
| Stable introductions in 35 stories (F04) | yes | known endings (`StagedTextTests`) | – | released by decision D-104, not read statement by statement | – | yes – revision 1 |
| Curated start and library page (F08) | yes | yes | screenshots | – | yes | no |
| Reader: explicit way on, later step answered | yes | yes | screenshots | – | yes | no |
| Reader: a part that adds no step says the reader moved on (D-105) | yes | yes | – | – | yes | no |
| Empty places say content is still coming (D-105) | yes – twelve pages | yes | – | – | yes | no |
| Cross-collection pictures (F07) | yes | yes | – | – | yes | no |
| Comparisons offered by explicit lane reference | yes | yes | – | released by decision D-104, not read statement by statement | yes | yes – revision 1 |
| Picker tray, alias narrowing | yes | yes – three engines | screenshots | – | yes | no |
| Bounded site search (F11, part) | yes | yes | – | – | yes | no |
| Institution search paging (F11, part) | yes – one row per term, stable order, 20 a page, circles read at once | yes | – | – | yes | no |
| Evidence manifest, four states (F09) | yes | yes | – | 5,020 of 11,860 claims marked reviewed by D-104 (manifests refreshed 2026-11-30) | – | – |
| Trails of Rostam and Sohrab | content | checker | – | released by decision D-104, not read statement by statement | – | yes – revision 1 |
| Ford Motor Company 1903–1927, with its headquarters to 2025 | content | checker, 53 quotes matched, second review; headquarters from three further sources (D-106) | – | released by decision D-104; the three dated statements of the headquarters read on their pages | – | yes – revision 2 |
| Captions of pictures in 21 collections | content | names with their capital letter again | – | – | – | yes – revision 2 |
| What the owner is asked to deliver | [owner inputs](owner-inputs/README.md), R01–R08 | – | – | – | – | – |
| End of the Cretaceous (deep time) | content | checker, 20 quotes matched, second review | – | released by decision D-104, not read statement by statement | – | yes – revision 1 |
| Museum images (121 CC0) | 120 paintings taken in, three sizes; one folio of text stays a reference (D-107) | content checker | – | rights metadata verified; each described after looking at it | yes | yes – next revision |
| The head, the menu of a phone and the ways in by subject (D-109) | four ways, search field, "My space", menu drawer on a phone; five subjects on the start, `library?topic=`; `topic` in all 51 collections | `SiteFrameTests`, `TopicWaysTests`, `FrameBrowserTests` (three engines) | – | the subjects were chosen by the editors' tool, not reviewed one by one by the owner | yes | yes – revision of all 51 |
| The panel beside a chart of comparison (D-111) | a choice on the chart (`item=`) shown beside it, kept by the other choices; the way of time said and drawn | `ComparisonDetailTests`, `ChartTests`, `TimelineBrowserTests` (three engines) | – | – | yes | no |
| Acceptance checklist of the UI handoff v1 (D-112) | run; same time said to be no contact; reduced motion and the open panel checked | [review of 2026-12-01](reviews/2026-12-01-ui-handoff-acceptance.md) | screenshots, both themes | – | – | – |
| Owner's choices on the visual review (D-114) | wide head of a person, readable graph on a narrow screen, marks of places together, private "not here" | `CinematicHeadBrowserTests`, `GraphBrowserTests`, `LibraryPlacesGroupBrowserTests`, `NodeProfilePagesTests`, `ProfileFactsReaderTests` | pictures | ten Shahnameh persons have one (D-116); the paper of the folio shows at the sides | yes | no |
| Visual review of the whole site (D-113) | chart of time with levels of detail, joins of text, cards, tables, fields; checks of the checklist | `LibraryComparisonDensityBrowserTests`, `TextJoinsTests`, `AccountSwitchBrowserTests`, `ChecklistBrowserTests` (three engines) | 282 pictures, four reviewers | – | yes | no |
| Full tellings of the steps (617, D-108) | `telling` in all 35 stories, English and Persian; an illustration beside a step is possible, none is there yet (B11) | content checker, `StepTellingTests` | – | written from the saved source texts; not yet reviewed by a person | yes | yes – next revision |
| Ten wide heads (D-115, D-116, D-123) | ten persons of the Shahnameh open with Dastan's own picture of them, band per picture (the museum paintings of D-116 were their heads until D-123) | `LibraryCinematicHeadBrowserTests` | photographed | released by the owner's answer to R09 | yes | yes – next revision of eight collections |
| Pictures of Dastan's own for the wide heads (D-117, D-123) | ten pictures made by the owner, taken in and described | `LibraryCinematicHeadBrowserTests` | photographed | given on the owner's word | yes | yes – next revision of eight collections |
| Long names and the open checks of the checklist (D-118) | long names set smaller; open menus checked dark; kind of picture on a page | `CinematicHeadBrowserTests`, `FrameBrowserTests`, `ReleaseSiteTests` | photographed | – | yes | no |
| Titles are short names (D-119) | 44 titles corrected in both languages, other names kept in `names` | `EntityTitleTests` | – | released by decision, next revision of nine collections | yes | yes |
| Saved source texts (G3) | 137 Ganjoor files that held their text two to seven times hold it once | evidence: 2,663 quotes matched | – | – | local only | – |
| Readiness apart from liveness | yes | yes – database away and back | – | – | yes | no |
| Backup and restore of database, photos and keys (F06) | runbook | drill passed in the test container | – | – | not tried on a server | – |
| Release and withdrawal by restart | as before | single collection; several not tried | – | – | yes | – |
| Five-person user test | protocol | – | **not run** | – | – | – |

## Reconciled on 2026-11-29

* "Every row of development is done" (backlog of 2026-11-28) was wrong as a current statement; the backlog now
  points here.
* K1 of the next goal (a story header showing the poet's lifetime) was already handled in code: the collection
  page does not show the span of a `StoryArc` subject. K1 is closed, not reimplemented.
* Comparisons in a site that reads from the database are released and withdrawn in the store like collections
  (`store comparison release|withdraw`); the sentence that they were read from the folder is corrected.
* The library is now 51 collections and 7 comparisons (not 21 and 4). Later on 2026-11-29 the owner released all of
  them as revision 1 (D-104, `published/`); no site is deployed. The publication state of a deployed database was not inspected – there is none.
