# Open problems – 2026-11-29

The owner asked on 2026-11-29 that every problem of the system and of the content met in the goal of
[the plan of the next goal](../plan-next-goal.md) be written down, to come back to later. This is that list. What
is done is in [the goal review](2026-11-28-goal-review.md) and [the content summary](../content-summary.md); this
page holds only what is open, with what was tried. When it was written nothing was released; since 2026-11-29 the
library is released (D-104), and what the owner is asked to deliver is listed in
[owner inputs](../owner-inputs/README.md) (2026-11-30).

## Content

### Statements without a quote

Counted by the content tool's `quotes` on 2026-11-29, after the World History Encyclopedia was taken in (45 more relations) – relations, events and statements with a date that have
neither a quote of their own nor, for a relation "during", the quoted dates of both ends:

| Collection | Without a quote | "During" shown by dates |
|---|---|---|
| China (`ancient-china`) | 89 | 32 |
| Egypt (`ancient-egypt`) | 92 | 13 |
| Rome (`ancient-rome`) | 77 | 65 |
| Iran (`ancient-iran`) | 78 | 52 |
| Mesopotamia (`ancient-mesopotamia`) | 12 | 5 |
| Greece (`ancient-greece`) | 15 | 6 |
| India (`ancient-india`) | 4 | 1 |
| Anatolia, Central Asia, Armenia | 2, 4, 4 | 3, 0, 0 |
| The Levant | 0 | 0 |
| The Shahnameh as a work (`shahnameh`) | 286 | – |
| The stories, the other works and myths | 1–35 each | – |

* **Who is without one.** In the histories most are memberOf of rulers without a page of their own (102
  pharaohs, the middle Han and Eastern Han emperors), successorOf of Han, Tang and Byzantine emperors, and
  participantIn and tookPlaceIn of events whose pages say the event but not who was in it or where. Their sources
  give them only as a list, a table or a heading.
* **What was tried for every one of them**, in this order: the sources they already cite; the own page of the
  ruler or event at Britannica, Livius and the Encyclopaedia Iranica; the Met's Heilbrunn Timeline; the pages that
  Wikipedia's footnotes lead to (Wikipedia only for finding); the quote of the same relation in another
  collection. A sentence that only implies the relation – a son of the founder, a king of Egypt without the
  house, a Sasanian king named without the period – was left out.
* **The Shahnameh as a work** (286): most are the holders of the office of king of Iran with the length of the
  reign, the houses of the characters and the 70 stories by name; their verses are in the 25 story collections
  and the work collection cites Ganjoor's index. To quote them, each needs the verse of its own section.

### Judgement calls an editor should read again

* **Relations "during" shown by dates** (177): the owner's rule of 2026-11-29 – no sentence, but the quoted
  dates of the event lie inside the quoted dates of the period. An editor may still want a sentence for some.
* **Structured lines**: eight successions rest on the line "Succeeded by" of the predecessor's Livius page, not
  on a sentence (Bahram III → Narseh, Ardashir III → Shapur III, Bahram IV → Yazdgard I, Valkash → Kavad I,
  Kavad I → Khusrau I, Otho → Vitellius, Commodus → Pertinax, Caracalla → Macrinus).
* **Short stubs of Livius**: "king of ancient Babylonia, ruled 559-556" (Neriglissar) and "last king of
  Babylonia" (Nabonidus) are taken as members of "The Neo-Babylonian kings" by their years.
* **Pronouns and lists in earlier quotes**: "he" on a person's own page, a "b." of a list for "son of" – kept
  in the working notes of the agents (see the goal review).
* **About 40 verses of the earlier stories** state one beat of a step that has several (the goal review).
* **Quotes copied between collections** (16): the same relation, same type and same ends, takes the quote of
  another collection, with its source added; for example Ferdowsi as the author of the Shahnameh in each story.

### Pictures and diagrams

* **The Aga Khan Museum** publishes its folios under CC BY-NC 4.0, which is not an established permission: its
  seven references wait for the owner's decision D2.
* **The Cambridge Shahnama Project** no longer exists; its pages cannot be referenced.
* **The diagram of the reigns** cuts long names with "…" (the alternative text keeps them whole); three reigns
  (Zahhak, Eskandar, the Ashkanians) belong to none of the four houses; 26 of the 50 reigns have a length.
* **The maps** have points and names only, no coastlines or borders, and only places with a position.
* **A diagram made today** stands in the lane of images of a history's chart, which therefore reaches to 2026
  (the goal review asks the owner).

### The Persian

* The Persian of every new record, relation and picture is a draft; the owner has not read it.

## Sources that could not be read

| Source | What happened | Relations waiting |
|---|---|---|
| Taylor & Francis open chapters (`api.taylorfrancis.com`, Major and Cook, *Ancient China*) | Only a PDF download; the environment's permission check refused the download, and it is not to be gone round | the relations citing chapters 9–11 |
| Oxford Classical Dictionary | Answers only behind a bot check, which is not to be passed | – |
| Chinese Text Project | Forbids automated reading of its pages; the annals of the Han emperors in the Book of Han were not read | Han parentage and succession |
| Britannica, the long article "ancient Egypt" | Each section shows a preview of about 600 characters | the pharaohs |
| Britannica search | A search with two words ("Khufu Egypt") answered without results; one word worked | – |
| Encyclopaedia Iranica | Answers slowly (about a minute for 50 articles) and moves many articles to new addresses | – |
| The Met collection API | Limited the reading after 70 objects; read again slowly | – |

The World History Encyclopedia (worldhistory.org) was taken in by the owner on 2026-11-29 as the last source of
[the work order](../content-work-order.md), articles with a named author only: 45 more relations rest on it.

Four more open sources were taken in by the owner on 2026-11-29 and tried:

* **Chinese Wikisource** (the Book of Han): 7 parentages and successions of the Western Han emperors in the text
  of their annals. The annals of the Later Han name no predecessor at an accession and were not used.
* **LacusCurtius and Perseus** (Suetonius): no sentence that states a remaining Roman relation.
* **De Imperatoribus Romanis**: its address (`roman-emperors.sites.luc.edu`) could not be opened in this
  environment; the old address `roman-emperors.org` now belongs to an unrelated site.
* **The British Museum and UCL's Digital Egypt**: UCL gives the pharaohs as lists under dynasty headings, not in
  sentences; the British Museum's search loads slowly and names mostly private persons of the same name.

To go on with them: the owner may allow the download from `api.taylorfrancis.com`, or put the three PDFs, or
texts the owner can read (the Book of Han, the Oxford Classical Dictionary), into a folder of the project.

## The system and the tools

* **The quote check does not judge meaning.** `quotes` finds the words in the copy; whether the sentence says the
  relation is the writer's judgement and the editor's review. A field "why this sentence" may help the review.
* **No command adds a source and a quote together.** In this goal it was done by scripts of the writer outside
  the repository (a source, the relation's `sourceIds`, the quote, the copy of the sentence). A command of the
  content tool would make it repeatable and safe; one index mix-up between two lists was caught only by
  printing the relations before writing.
* **The copies of the sources are excerpts.** `.local/sources/` holds the quoted sentences, not whole pages, so a
  later search in a copy finds nothing new; a new reading has to fetch the page again.
* **The same relation in several collections** is quoted separately; a shared quote, or a check that finds
  them, would save work.
* **Reading in the built-in browser**: a page can fetch only its own address (www and the bare domain differ),
  a script stops after 45 seconds unless it runs in the background, and a page may not send to the local
  machine; Wikipedia's interface answers across addresses.
* **Line endings**: the new SVG files are written with LF and Git warns that it will turn them into CRLF.
* **The tests of the site** take about two minutes (1,144); the content checks of all 57 files about as long.

## Decisions waiting for the owner

D1 (review and release of every collection), D2 (rights of pictures), the Persian, the family tree (B9), whether
a history's chart should leave out pictures made today, and a look at the new content in a browser – as in the
goal review.
