# Visual review of the whole site – 2026-12-01

The owner found the chart of a comparison disordered in a picture of the run of the checklist of the UI handoff and
asked that the whole system be looked at more thoroughly. This page is that look and what came of it (D-113).

## How it was looked at

282 pictures of one screen each (not of whole pages): 25 pages – the start, the library and a subject of it, a
collection and its timeline, places, comparisons, a story, its steps, a name with its connections and family,
gallery, evidence, a deep time, a company, search, themes, account, cookies and a page that is not there – in four
ways: Persian at 375 px, English at 768 px, Persian at 1280 px and English at 1280 px in the dark, the first three
screens of each. Four reviewers looked at one way each and listed what was wrong; each finding was checked against
the page or its code before it was corrected or kept here. The pictures are not part of the repository.

## Corrected (D-113)

| What was seen | Cause | Correction | Checked by |
|---|---|---|---|
| The chart of a comparison: periods and events on the same rows; the events at a side of the view piled into a staircase of twenty rows | every mark took the first row where its name had room | what lasted first, on rows of its own, then the events; their names on three rows at most; beyond them a point, and points too close to tell apart one mark with their number, which makes the view larger there; a sentence says so | `LibraryComparisonDensityBrowserTests` (three engines), pictures |
| The name of a bar that runs out of the view lay over its own bar | it was written at the side of the view | it stands before the bar | pictures |
| Sources glued together ("Senate – LiviusLivius", "…IranicaShahnameh") in the panel and every table | a blank written alone between two elements is left out by the framework; Latin titles in a Persian paragraph were reordered | one source a line | `TextJoinsTests` |
| "(به انگلیسی)" glued to the English title before it | the same blank | written out | – |
| "…to show here.This is no fault…", "48.2535° E– about there" | the same blank | written out | `TextJoinsTests` |
| "یافته‌ها برای «rostam»: ۱۸" drawn in the wrong order | a Latin search in a Persian sentence | what was searched for is isolated | `TextJoinsTests`, `EvidenceAndSearchTests` |
| No gap between the chart and its panel; "Earlier" touching the panel | `--space-5` does not exist, so the gap was void | the defined step; every custom property the sheet uses is now checked to be defined | `TextJoinsTests` |
| Facts of a card (four cards in a row) squeezed to a word or two a line | name and value side by side in a narrow card | the name above its value | pictures |
| "دانسته نیست" slanted | italic on Persian | upright in Persian | – |
| The name column of a table broken after every word while the state took half the width | the table shared the width by its content | name 34 %, time 26 %, state the rest, on a wide screen | pictures |
| "Explore the connections" much taller than "Keep in my list" beside it | the link was stretched to the height of the form and its margin | the actions are centred and the form has no margin | pictures |
| The list of steps right under "Read step by step"; a warning touching the first source | no space after a line of actions or a note | space added | pictures |
| The counts of the chips of a timeline in Latin digits on a Persian page | written without the digits of the language | the digits of the language | – |
| The field that narrows the list of names grey, without the look of a field | no style | the style of every field | pictures |
| Persian placeholder of the search at the far side of the field | an empty field that follows what is typed is left to right | right to left while empty on a Persian page | pictures |
| "Search for a name in this story" on a region and a company | the label spoke of a story | "in this collection" | – |
| A white explanatory map with tiny words as the picture of "Explore through pictures" on the dark start | the first picture of the library was taken | a picture before a diagram made today | – |
| The lone "–" before an edition on its own line in "The same world, told elsewhere" | dash and edition in one inline run | the edition on a line of its own | – |
| The legal pages: subheadings glued to the text above them; quoted names of cookies in the wrong order in Persian | no space above; quotes and full stop of a Latin name reordered | space above; each quoted name isolated | pictures |

## Not a fault of the code

* **A notice of a trial licence under the graphs** (connections, family): the control that draws them shows it when
  no licence key is set. The key is the owner's to enter (`Dastan__Syncfusion__Key`, operations guide); the test
  sites run without it.
* **"My space" leads to "Not here"** in the pictures: the test site of the library has no accounts, and the page
  of the account answers as a page that is not there – as intended. On a site with accounts the page is there.
* **A comparison picked by names looked like the hub**: the address of the pictures was wrong, not the page.

## Left for the owner (with pictures in the message of 2026-12-01)

The owner chose the same day; what was chosen and done is D-114.

* The width of lines of reading on a wide screen: every page takes the whole width by the owner's decision of
  2026-11-30 (D-108), so a paragraph on a screen of 1920 px runs to some 150 characters.
* A graph of a few wide cards on a tablet or a phone is drawn whole and so small that its words cannot be read.
* The numbered marks of places on a map lie over each other where places are close.
* The colour of a land on the cards of comparisons is the colour of its lane in that comparison, so one land has
  different colours on two cards.
* The cinematic header of important persons (D-110).

## Kept as it is, noted

* The end of a summary cut by the browser after three lines may end within a word; the whole text is on the page
  it leads to.
* On the start, Cosmos says "0 collections" while no collection of that subject exists yet.
* The footer says where the visitor is in the last story read; on a page of another collection it names that story.

## Commands and results

* `dotnet build` of the Web and Browser test projects with `-p:ContinuousIntegrationBuild=true`: no warning, no error.
* Web tests: 1,201 passed.
* Browser tests, whole suite: 482 in each engine – Chromium 481, WebKit 479 and one skipped, Firefox 478 and three
  skipped passed; the failures are time budgets judged on the development machine only (the largest tree in every
  engine, the small made-up family once in WebKit), each passing when run alone, as recorded before.
