# AGENTS.md – working rules for Dastan

The rules of the root [`AGENTS.md`](../../../AGENTS.md) apply here in full: Persian conversation with the owner,
an English repository, no attribution, the owner's Git identity, secrets, honest reporting, tests with every feature
and documentation in the same commit. Its rules about money, the ledger, MAUI, Android devices and Zanance's
documents concern Zanance and do not apply to Dastan. This file adds what the owner decided for Dastan; a new rule
for Dastan is added here in the same commit as the work it came with.

## 1. The app

* **Dastan** is a public visual discovery site, delivered as an installable website (PWA): ASP.NET Core Blazor Web
  App on .NET 10. First collection: a bounded arc of the Shahnameh, Rostam and Sohrab. The product name is shown
  untranslated; its Persian spelling is an open brand question.
* What it is: [`docs/product`](docs/product/README.md) (21 documents). The owner's decisions:
  [document 12](docs/product/12-decisions-questions-and-change-log.md). How and in which order it is built:
  [`docs/delivery-plan.md`](docs/delivery-plan.md). What is done and checked: [`docs/acceptance.md`](docs/acceptance.md).
* The first milestone is M0, a runnable local slice. Nothing is deployed, no account is created and no service is
  bought for M0.

## 2. The owner's rules for the work

* **No rework, no technical debt** – this has priority over an early demonstrable result (D-030). Read the governing
  specification documents of a phase in full before starting it. Record a decision that later work builds on as an
  ADR before code depends on it. Do not leave a shortcut behind with a note to fix it later; do it properly or record
  it as an open item in the plan.
* **Reuse, then extract, then extend** (D-029). Use a shared library where it fits as it is. Write a part that other
  apps can use as its own shared library, without texts and without Dastan's vocabulary. Extend an existing library
  only by adding to it; behaviour another app relies on changes only with that app's decision
  ([shared libraries backlog](../../../docs/libraries-backlog.md)).
* **Zanance is developed at the same time.** Touch shared files – the solution, package versions, root documents,
  shared tests – as little as possible and by adding lines. Work on `feature/dastan-<topic>` branches.
* **Merging does not wait for the owner** (D-038). Finished work whose build and tests pass is brought into `main`
  – by a pull request where one can be opened, otherwise by a merge commit of the branch, pushed after the merged
  state was built and tested; CI on `main` is checked once afterwards. Open pull requests are dealt with in the same
  way: merged when they are verified and change nothing another app was verified on, otherwise left with the
  reason written down. Everything is done under the owner's identity; nothing names a tool or an assistant.
* **Services run in containers** (D-034): a database and every other service that can run in a container uses
  Docker Desktop on the development machine, in one Compose project named `test`. Never start, stop, remove or prune
  anything of another project.
* **The site is started for looking only when the owner says so** (2026-11-23): no `dotnet run` of the site
  or of the tool of the editors, no launch profile and no browser on them, on one's own initiative. The automated
  tests – also those that start the site inside the test, and the browser tests – are not looking and run as
  before. What was not looked at for that reason is said so in the report and the documents.
* **Myth and history in time** (2026-11-28): legendary and mythological figures and events are placed in time only
  as [the chronology guidelines](docs/content-chronology-guidelines.md) say – narrative, literary, historical and
  hypothetical chronology kept apart, a legend's date marked as tradition, a hypothesis never written as a date of
  history. A hypothetical placement is written only as a dated statement marked with `placement`
  ([ADR 0028](docs/adr/0028-hypothetical-placement.md)) – never as a year in a summary or a date of a character –
  and no view of time draws it.
* **Everything of the library is released as revision 1** (2026-11-29, D-104): the owner released all 51
  collections, 7 comparisons, the kinds and the project's own media in `published/`, without a review statement by
  statement; the records of review say so. Never edit `published/` by hand. Content written or corrected later goes
  into `library/` and becomes public only through a review and the next revision, as ADR 0009 says.
* **One width, used whole** (2026-11-30, D-108): every page has the same width (`--measure-wide`, 96 rem), and
  what is on it – text, notes, cards, the step of a story, a comparison and its tools – takes that whole width.
  Only the fields of a form stay narrower. Do not hold a block of text to a column in the middle of a page, and do
  not give a grid of cards empty columns. Look at a changed page at 1,920 px as well, not only up to 1,280 px:
  `WidePageBrowserTests` asks it of every page, a person still has to look.
* **The head and the ways in** (2026-12-01, D-109): four public ways – Discover, Stories, Timelines, Collections –
  and a search field on every page; the private space behind one control. On a phone the ways are behind a menu
  button (a drawer), never a bar over the foot of the page. The start shows always the same five subjects (Cosmos,
  Life, History, Culture, People); a collection names its subject in `topic`, and a subject without a collection
  leads to the library saying that nothing is there yet. Keep the heights of a line at 1.9 (Persian) and 1.6 (Latin):
  the drawings lay out their boxes for them.
* **Decisions of 2026-12-01** (D-114): an important person may have a wide head (`cinematic`, with its picture); a
  graph is first shown readable, not whole; every page keeps the whole width, and a text with a picture shares the
  page half and half with it; marks of places close together are one mark that makes the map larger; a land keeps
  the colour of its lane in a comparison; a private page that cannot be shown says it may not be for the visitor.
* **Blanks between elements are written out** (2026-12-01, D-113): a text of blanks alone between two elements –
  `<text> </text>`, a leading blank inside an element before an expression – is left out of the page by the
  framework. Write `@(" ")` or put the blank inside a text that is not blank alone.
* **A choice on a chart of comparison** (2026-12-01, D-111): a bar or a callout chooses its item (`item=` in the
  address) for the panel beside the chart; it does not lead to the row of the table – the panel does. Every other
  choice of the chart keeps the item. Time runs from left to right in every language, and the chart says so.
* **A step is illustrated only by Dastan's own pictures** (2026-11-30, D-108): the reader of a story can show a step
  beside its illustration, but the pictures are made for Dastan later, as a separate task once the content is finished
  (backlog B11). Until then make no illustration yourself and do not link paintings of a museum or other found
  pictures to steps to fill the space.
* **A wide head shows Dastan's own picture of the person** (2026-12-02, D-117): the picture of a wide head is made for
  Dastan – the person itself, with what marks them – from a description and a prompt (owner input R10), never a found
  or museum picture. The owner makes the pictures; until a person has one, it has no picture and the ordinary head –
  do not fill the place with a museum painting. The ten persons of R09 have their own pictures (D-123); a new
  picture is taken in through `MediaIntake` as a JPEG of at most 2,400 px with sizes 480 and 1,200 and described
  after looking at it.
* **A title is a short name** (2026-12-02, D-119): the label of a record is the name it is known by – "Rostam",
  "Bahram son of Bahram", "Peroz III". Lineage added after a comma, an epithet, how long somebody reigned and any
  explanation belong to the summary, the line under the title. In English and the other languages a title prefers
  names a reader abroad knows – Iran rather than Sistan or Zabulistan, a regnal number where historians use one; a
  place keeps its own name on its own page. `EntityTitleTests` refuses a title with such an addition.
* **An empty place says why** (2026-11-30, D-105): where content is not there yet, the page says that this is no
  fault of the site and that the library is still growing (`ContentGrowing`); a reader who went on and finds no new
  step is told that they moved on and that this part is still being filled. A visitor must never have to wonder
  whether the site broke or there is simply nothing yet. Apply it to every new empty state.
* **A fact is completed from further sources** (2026-11-30, D-106): when a source gives only part of a fact (a seat
  without its date), look for other sources and complete it, each part with its own source; do not leave it
  incomplete and do not invent the missing part. What only the owner can give is listed in
  [owner inputs](docs/owner-inputs/README.md), each request with its number and the name its files get.
* **The author's time is not the characters' time** (2026-11-28): the life of a poet or writer and the making of
  the work are kept apart from the time of its characters and events. A scene of a story is something that happens
  in its own world – never the author's preface, dedication or life – and a story collection does not take the
  author's years as its span. Many writers tell of the same characters: what a character has of time or detail
  belongs to the character and its world, not to any one author.

## 3. Architecture

### What holds since 2026-11-19 (phase 19 of the delivery plan)

The owner decided that several choices of the demonstration do not carry the product (D-076 to D-080). Until
each step of phase 19 has rewritten the lines below that it concerns, **these rules win over any older line
of this file that says otherwise**:

* **No feature is added before phase 19 is done**, and nothing of it is left for later.
* **PostgreSQL**, one database with a schema for each part; a rule that must hold is a constraint or a lock
  of the database, never "look, then write" ([ADR 0015](docs/adr/0015-postgresql.md)). No new code for SQLite.
* **An account has a mail address**, required and confirmed, and is kept by ASP.NET Core Identity; mail
  leaves through an outbox ([ADR 0016](docs/adr/0016-identity-and-mail.md)). The older rule "never add a
  field about the person" still holds for everything else: no real name, no date of birth, no address of a
  machine.
* **Every node has a profile** – a picture and the facts its kind needs ([ADR 0017](docs/adr/0017-node-profile.md))
  – and two accounts can have several relationships ([ADR 0018](docs/adr/0018-relationships.md)).
* **A page is complete without its script, and is explored with it**: the server still answers with the
  whole page, and TypeScript in the browser moves, zooms, selects and opens
  ([ADR 0019](docs/adr/0019-interactive-layer.md)). "No script" is no longer a rule; "nothing is sent to a
  browser that its visitor may not see" is, as before.
  The script is TypeScript in `Vafadar.Dastan.Web/Scripts/src`; the build of the site checks and bundles it
  into `app.js` (needs Node; tools pinned in `Scripts/package-lock.json`, never an install script of a
  package). What is made lies in `obj/scripts` and is in no repository: there is no `wwwroot/app.js` to
  edit. Data for the browser has an address below
  the page it belongs to and is answered by the code of that page from the same projection – with a test
  that holds the answer against the page of the same visitor. The script has no texts of its own.
* **The graph** is Syncfusion EJ2 Diagram behind `DastanGraph` ([ADR 0020](docs/adr/0020-graph.md)); no type
  of the control reaches the domain or what is stored. **The timeline** is our own
  ([ADR 0021](docs/adr/0021-timeline.md)).
* What moves is tested in a real browser, and somebody looks at it: a test of the markup is not a look.

* Projects: `Vafadar.Dastan.Core` (domain, no infrastructure), `Vafadar.Dastan.Data` (reading and validating
  content), `Vafadar.Dastan.Web` (the site). Shared: `Vafadar.Core`, `Vafadar.Temporal`, `Vafadar.Web`. Dastan does
  not reference `Vafadar.Localization`, Zanance or MAUI.
* **One projection decides what a visitor sees.** Publication state and demo eligibility, then the reading boundary,
  are applied on the server before anything is counted, searched, laid out, suggested or serialized. Hiding in the
  browser is never the protection.
* The files in [`content/`](content) and in [`library/`](library/README.md) are editorial input with the whole
  story – `content/` the small pilot the tests are written against, which content work does not change;
  `library/` the collections written to be published (delivery plan, 25.1). They are never copied under a web
  root, never put into an image, never served as files and never cached by a service worker. Media reach the browser only through a route
  that checks the projection. The fixtures in `test/Apps/Dastan/Fixtures` are test data and never public.
* Time is never a `DateTime` unless it is an operational timestamp: story and historical time use `Vafadar.Temporal`.
  No date, precision or order is invented; unknown stays unknown.
* Charts are drawn by Dastan itself ([ADR 0008](docs/adr/0008-charts.md)): the layout is plain code in
  `Vafadar.Dastan.Core` with tests, the page writes it as SVG with places and sizes as attributes (no inline style,
  no script). How a chart is looked at – direction, scale, stretch of time – lives in the address and is changed by
  links. Time runs from left to right and from top to bottom in every language; only texts follow the language.
* A chart stands in a stage (`ChartStage`, D-040): the whole width of the page and the height of the window, with a
  "−" and a "+" at each of its four sides (`EdgeSteps`) that close and open the chart in that direction. Every
  step is a link to an address; a new chart says in ADR 0008 what its four sides mean. Class names of the stage
  begin with `stage-` – a short name like `step` belongs to the story already. A chart drawn around a name
  marks its box with `graph-focus`; the one script of the site brings it into sight, and nothing else may depend
  on that script.
* Everybody sees a collection only as a published revision ([ADR 0009](docs/adr/0009-published-revision.md),
  D-044). The rule lives in the checks of `Catalogue`, in the readers and in `Projection`; a page never decides by
  the audience what it shows. Reviewing a statement and publishing a revision are the editors' decisions – never
  mark content as reviewed or approved to make something visible. A revision is made with the `revision` command
  from the working file, carries the record of each review and its history (`publication.history`), and is never
  edited by hand; what a visitor is told of the history goes through `Projection.Revisions`, by reading stage.
  A disputed statement is marked with `DisputedMark` wherever a page or a chart shows a
  statement – a new view of statements uses it too; a withdrawn statement never reaches a `Catalogue`.
* An item that may not be shown is told to a page only as a `MediaReference` (`Projection.References`, the
  galleries): the catalogue record and the link to the holder. Never pass its `MediaItem` to a page, never load
  anything from the holder's server, and add a field to the reference only if a visitor may see it.
* Visitors have accounts in a third store ([ADR 0014](docs/adr/0014-visitor-accounts.md),
  `Vafadar.Dastan.People`, the setting `Dastan:Database` – a PostgreSQL database since step 19.3). It references neither the collections' readers nor the
  store of the editors, and nothing of it reaches a collection. An account is a name and what is kept of a
  password – never add a field about the person (a mail address, a real name, an address of a machine) without a
  decision of the owner and a line in the privacy matrix. A site without the setting must behave as it did
  before accounts. Answers never say whether a name exists. A password and a recovery code are never logged,
  never put into an address and never kept as they are. A change of the schema is a migration; the file of the
  store is never committed. A page asks `ReadingPreference.Read` and `SavedList.Read` for the reading position
  and the list – never a cookie itself: signed in they are the account's, and the cookies of the device are
  neither read nor changed. Nothing is taken from a device into an account without an act of the visitor. An
  invitation makes an account and nothing else (PRIV-006). What an act on a relationship may do and who may
  see it is asked of the rules in `Vafadar.Dastan.Core.Personal` – the store brings a rule object to where
  things stand; never write such a rule into a query or a page. Ask the scope before producing anything from
  a private item, a count included (PRIV-012), and never let a missing circle or a removed account widen an
  audience. A family tree does not exist for an account it is not shared with: answer "not found", never
  "refused". A record of a person says a name and years – add nothing to it without a decision of the owner
  (PRIV-003). Every change of a tree is recorded with who made it, in the same save as the change. A family is laid out
  by `TreeShapeLayout` and drawn by `TreeDrawing`, whatever its members are – never write a second layout or
  a second drawing for another kind of family. The file of a photograph is given by one address that asks
  its audience (`/photo/{id}`); never serve the folder of the photographs, never link a file by its name, and
  bring a file in through `MediaIntake` only – it reads what the file is from its content and takes out what
  an image says about its making. Answer "not found" for a photograph a viewer may not see. Whether something that was made public is shown
  is asked of the store with every request (`PublicTree`) – never keep "is public" as a fact of its own, and
  never let anybody agree for somebody else (D-053).
* The editors work in a store of their own ([ADR 0011](docs/adr/0011-editors-store.md), `Vafadar.Dastan.Store`):
  records as they are written in the file of a collection, each change kept with who, when, why, before and
  after. The website never references the store. What a record may say is decided by the readers – never add a
  rule to the store that the readers do not have, and never write to the store without reading the resulting
  collection with them. A change of the schema is a migration (`dotnet ef migrations add`); the file of a store
  is never committed.
* The tool of the editors (`Vafadar.Dastan.Studio`) is built by the rules of the site – server-rendered pages, no
  script, no style in a page, both languages – and shows a record as it is written, never an interpretation of
  it. Its forms are ordinary forms without a script: done leads back to the page, refused answers
  with the page, the reasons of the readers and the form as it was filled in; the tool checks only what a form
  needs to be understood and leaves every rule to the store. The form of the fields of a record (`RecordForm`) is
  made from the record as it is written and from `ContentVocabulary`; do not give the tool a description of a
  record of its own – a new field or value belongs to the readers and their vocabulary, and the form follows.
  A new entity or relation type is added in `Vocabulary.cs` with what it means; a relation type of the world
  outside a story also says between what kinds of thing it holds, and the readers refuse it elsewhere.
  **Accounts of visitors and private spaces are decided** (D-048 to D-055, 2026-11-18): a name and a password
  kept by the site, and Google or Microsoft as well; anybody may register and may invite others; a store of its
  own beside the site; all private spaces; a claim on a record is confirmed by who made the record; private
  things about living people become public only with the consent of everybody named; a tree has an owner who
  names who may change it; withdrawn consent hides at once and a closed account is deleted after 30 days. The
  rules are the library of ADR 0013 and are asked before anything is read for a viewer.
  **Do not wait for real content to show a gap** (D-047): what the product documents name as possible – kinds
  of things, relations, time, media, audiences – is supported before content needs it, each with its meaning
  and its tests; "it follows the content" is no longer a reason to leave a capability out.
  What a translation may translate is listed by the readers (`ContentVocabulary.Translated`); the texts of a record
  in the other languages are kept with the record in one act (`Put` with texts), never in an act of their own
  that could leave a record and its translation disagreeing. Without accounts it answers the machine it runs on only. With accounts (`Studio:Accounts`, step 11.7) it
  answers other machines: then every address but the page that signs in needs a sign-in, a request from another
  machine has to come encrypted, and an act is kept under the account – never under a name a form gives. A new
  page or address is behind the sign-in unless it is added to the short list in `StudioAccess`; do not add what
  shows anything of the store. A password is typed where a command asks for it and is never a word of a command,
  a setting or a file. Do not make the public site reference the tool or the store. On a server the tool is one container with
  the store on a volume ([operations of the tool](docs/operations-studio.md)); a change of a header, a cookie, the
  sign-in or what is open without one is checked with `eng/Check-Studio.ps1` against the running container.
* The site runs outside a developer's machine as one container without content
  ([ADR 0010](docs/adr/0010-running-the-site.md), [operations](docs/operations.md)). A change of a header, a
  cookie, a setting or of what the site serves is checked with `eng/Check-Site.ps1` against the container of
  `compose.site.yaml`, and a new setting is written into operations in the same commit. Never put content into
  the image and never widen what the site believes from a proxy.
* To look at the site as the public gets it, publish it (`dotnet publish`) and run the published output with
  `ASPNETCORE_ENVIRONMENT=Production` and `Dastan__Content` pointing to a published revision. `dotnet run` in
  the Production environment serves empty style sheets (static web assets are off there) – a page looked at
  that way was not looked at.
* Dates are stored in the Gregorian calendar (D-043); another calendar is a matter of display. Content is written
  apart from the software, by people and assistants who follow the official guide and tools (D-042): a format
  that changes is changed in its guide and its checks in the same commit. The guide is `docs/content-guide.md`, the
  formats `docs/collection-format.md` and `docs/comparison-format.md`, the command `Vafadar.Dastan.Content`
  (`check`, `vocabulary`, `template`, and `revision` for the editors). The command reads with the readers of the site and lists what they
  accept – a value is added in a reader, never in the command; a template is a file the readers accept.
* A comparison (`content/comparisons`, [format](docs/comparison-format.md)) has no reading stages and does not pass
  through a projection; the site keeps only the comparisons released to its audience. A year is written on a chart
  only when one year is stated – "about" and "between" stay what they are.
* A relationship keeps its type, direction, scope and source. Nothing is derived from proximity in a picture, a
  shared event or a similar name. Someone mentioned in an event is not present in it.
* The assistance (owner's word of 2026-12-02, D-125, [ADR 0034](docs/adr/0034-writing-and-drawing-assistance.md))
  lives in the tool of the editors only and calls the APIs of the services (Anthropic, OpenAI), never a
  command-line tool. What it brings back is a proposal: it is kept only when an editor accepts it, as their change
  with the model in the reason, and a changed statement or text alternative goes back to waiting for a review. It
  never records a review and never publishes. Nothing of the accounts of visitors – trees, photographs, names – is
  ever sent to a service. The keys are given by the owner on the page of settings, kept encrypted and shown by
  their last four characters only; they never appear in a file, a log, a test or an answer. Every request is kept
  with what it cost, and the monthly limit stops new ones. Tests use a service that sends nothing; the first real
  request is the owner's.

## 4. Languages

* Interface texts exist in **English and Persian** (D-031); the list is `VafadarLanguages` in
  [`Directory.Build.props`](Directory.Build.props) ([ADR 0011](../../../docs/adr/0011-languages-per-app.md)). Every
  text exists in each declared language as a real translation – never the English text in a Persian file.
* Dastan's texts are its own (D-032); they are not taken from another app or a shared library.
* Direction comes from the language, never from a test for Persian: Kurdish and Arabic must need translations only.
  Use logical CSS properties. Do not mirror a time axis, the direction of a relationship, Latin identifiers or
  numbers just because the page is right to left.
* The language of the interface and the language of the content are different things. A text shown in another
  language than the interface says so; a translation that is not reviewed is marked as such.

## 5. Checking the running app

Check every visible change before reporting it: English and Persian; light and dark; 360 px, 412 px, 1,280 px and
1,920 px; keyboard only. Report what was checked and how, what was not, and what failed. A simulated width is not a
phone, and a valid manifest is not an installation.

The journey is also checked by tests in a browser (`Vafadar.Dastan.Browser.Tests`, see the README): run them after a
change of a page, of the styles or of the headers of an answer. They are skipped without the browser container, so
a run in which they were skipped has checked nothing in a browser – say so. `DASTAN_BROWSER_ENGINE` names `firefox`
or `webkit` instead of Chromium; run those with `--max-threads 2`. A test opens its windows with
`BrowserSite.Visitor` and waits for a page with `BrowserSite.Arrived`: both hold what the three engines need.

## 6. Documentation duties

Update in the same commit as the change:

* [`docs/product/12-…`](docs/product/12-decisions-questions-and-change-log.md) – every decision of the owner as the
  next `D-…`, and the owning topic document when a behaviour changes;
* `docs/adr/` – every technical decision of the app (repository-wide ones in the root `docs/adr`);
* [`docs/acceptance.md`](docs/acceptance.md) – the status and evidence of M0-01 … M0-12;
* [`docs/delivery-plan.md`](docs/delivery-plan.md) – the phase reached and any change of the plan, with its reason;
* [`CHANGELOG.md`](CHANGELOG.md) – what a visitor or the owner can notice, in plain words;
* [`README.md`](README.md) – the status and the exact commands to build, run and test.
