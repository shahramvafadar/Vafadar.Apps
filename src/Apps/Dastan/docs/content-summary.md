# What the library holds – 2026-11-28

A summary of the real content of Dastan in [`library/`](../library/README.md), at the end of the goal of
[the plan of the next goal](plan-next-goal.md) (2026-11-28): what is in it, how far it reaches, how it rests on its
sources and what is not yet done. How it was written is in [the content roadmap](content-roadmap.md), [the plan for
the three histories](content-plan-histories.md), [the next content plan](content-plan-next.md) and the plan of the
next goal; the review of this goal is [the goal review](reviews/2026-11-28-goal-review.md). The counts are those of
the files on this day.

**Nothing here is reviewed or released.** Every statement is a draft of the writer (`publicReleaseApproved` is
false in every file, every comparison item is `proposed`), and a public site shows none of it until the editors
have read it against its sources and published a revision (ADR 0009, backlog D1). The Persian beside every file is
a draft too.

## In numbers

| | |
|---|---|
| Collections | 49: 11 histories, the Shahnameh as a work and 25 of its stories, Nezami's Khamsa as a work and two of its stories, Kalila and Dimna of Nasrollah Monshi, Attar's Conference of the Birds, two poems of Gilgamesh, the Iliad and the Odyssey, the Thousand and One Nights, the Ramayana, and 1 of places people were at |
| Comparisons | 7: `iran-china-rome`, `near-east`, `mediterranean`, `asia`, `iran-and-rome`, `silk-road`, `thinkers` |
| Records (entities) | 2,475 |
| Relations | 3,193 |
| Statements about a record with a time or a quantity (facts and dated statements) | 4,275 |
| Steps of the stories | 617 |
| Sources named | 2,279 |
| Quotes compared with their sources by the content tool | 4,034 – kept by the writer outside the repository (`.local/`), all standing |
| Pictures | 148 media items: 121 references to paintings of Shahnameh manuscripts at the Metropolitan Museum, 7 folios at the Aga Khan Museum (rights not established), drawn by the project 5 family diagrams, a map of the places of each of the 11 histories and a diagram of the 50 reigns of the Shahnameh, and the pilot's own 3 |
| Languages | English and Persian for every record, relation, step, picture and comparison item |
| Kinds | every record names its kinds (ADR 0029) |

## The histories

Each history is a framework of periods, ruling houses and every ruler the sources give with years, then events,
then what came before writing, then people beyond rulers, works and places with positions (Pleiades, GeoNames).
Every dated statement rests on a quoted sentence of a page that gives the year.

| Collection | Reaches | Records | Relations | Relations with a quote |
|---|---|---|---|---|
| Iran (`ancient-iran`) | the first settlement at Susa, about 5000 BCE – the Ghaznavids, 1030 CE | 359 | 728 | 595 |
| Rome (`ancient-rome`) | the Villanovan culture – the death of Basil II, 1025 CE | 349 | 643 | 490 |
| China (`ancient-china`) | the first pottery – the Northern Song to 1025 CE | 259 | 372 | 232 |
| Egypt (`ancient-egypt`) | the first dynasty, about 2900 BCE – the Arab conquest, 641 CE | 261 | 415 | 299 |
| Mesopotamia (`ancient-mesopotamia`) | about 2200 BCE – the Seleucid epilogue | 69 | 96 | 75 |
| Anatolia (`ancient-anatolia`) | the Hittite Old Kingdom – the fall of Sardis | 42 | 60 | 54 |
| Greece (`ancient-greece`) | the Archaic poleis – the Roman conquest, 146 BCE; Pythagoras and Xenophon added | 62 | 70 | 49 |
| India (`ancient-india`) | the Indus civilization – Harsha | 32 | 38 | 30 |
| Central Asia (`central-asia`) | Bactria and Sogdia to the Silk Road and the Samanids | 33 | 11 | 7 |
| Armenia (`armenia`) | the Orontids and Artaxiads between Rome and Persia | 34 | 41 | 37 |
| The Levant (`levant`) | the Phoenician cities, Damascus and Jerusalem to Rome | 31 | 10 | 10 |

The objects of the histories now stand as things with their holders: the Behistun relief on its rock, the Cyrus
Cylinder at the British Museum, the terracotta army at the tomb of the first Qin emperor. The family diagrams of the
Achaemenid and Sasanian kings are drawn from the collection's own parent relations, and every history has a map of
its places drawn from their positions – points and names only, without coastlines or borders.

Myth and history are kept apart in time ([the chronology guidelines](content-chronology-guidelines.md)): a character
of a story has no year; a placement in time is a placement statement (ADR 0028) and, in a comparison, stands in a
hatched lane of its own – first the placed birth of Rostam beside the Near East.

## The Shahnameh

**The work** (`shahnameh`, 190 records): the poet and the making of the poem, its dynasties and its 50 reigns in
order – 26 of them with their length, each in a verse – its characters with their houses, 70 stories by name,
manuscripts and editions. Thirteen Sasanian kings of the poem lead to the king of history they portray.

**The stories** – 25 collections, each made from its sections on Ganjoor, with reading stages so that a reader sees
only what they have read; every step of every story carries a verse of its section as its quote, compared by the
content tool:

* From Jamshid to Kay Khosrow: Jamshid, Zahhak and Fereydun; Salm, Tur and Iraj; Zal and Rudabeh; the seven labours
  of Rostam; Kay Kavus in Hamavaran; Rostam and Sohrab; Siavash; Forud; Kamus of Kashan; the Khaqan of Chin; Akvan
  the demon; Bizhan and Manizheh; the twelve combats; the great war of Kay Khosrow.
* To the end of the Kayanians: the seven labours of Esfandiar, Rostam and Esfandiar, Rostam and Shaghad.
* The historical part: the reign of Eskandar, Ardashir and his sons, Bahram Gur, Mazdak, Bozorgmehr, the game of
  chess, Kalila and Dimna, Khosrow and Shirin.

The poem's own records keep identifiers of their own (the Sasanians of the poem, its Baghdad and Babylon); a test
refuses one identifier used for two things. 121 paintings of manuscripts at the Metropolitan Museum and 7 folios of
the Shahnameh of Shah Tahmasp at the Aga Khan Museum stand on the stages of 22 stories as references, and three
family diagrams of the poem's houses and a diagram of its 50 reigns in order, by house and with the lengths the poem
gives, are drawn by the project.

## Other works and myths

* **Nezami** – the Khamsa as a work (the poet, 1141–1209, and its five poems with their completion dates), Khosrow and
  Shirin (21 scenes from 100 sections, its Khosrow portraying Khosrow II of history) and Layla and Majnun (16 scenes).
* **Kalila and Dimna of Nasrollah Monshi** – the lion and the ox and the inquiry into Dimna (12 scenes of prose).
* **Attar** – the Conference of the Birds: the assembly, the excuses, the hoopoe, the seven valleys and the thirty
  birds (17 scenes).
* **Gilgamesh** – the Sumerian poem Gilgamesh and Huwawa in the translation of the ETCSL (12 scenes), and the
  Babylonian epic of the twelve tablets in Budge's description for the British Museum, 1920 (16 scenes); Erech is
  taken for Uruk.
* **Homer** – the Iliad and the Odyssey, 24 scenes each, in Samuel Butler's translation as Perseus publishes it; the
  Troy of the poem is possibly the Troy (Hisarlik) of history.
* **The Thousand and One Nights** – the frame story of Shahryar and Shahrazad in Burton's translation (9 scenes), with
  its Persian forerunner, Hazar afsan, after Iranica.
* **The Ramayana** – the six books in Griffith's verse translation (16 scenes).

## Places and comparisons

* **Places people were at** (`places`, 23 records): universities and organisations with their towns.
* **The comparisons** put the histories side by side on one axis of years: `iran-china-rome`, `near-east` (now with
  Armenia, the Levant and the hatched lane of the Shahnameh), `mediterranean` (with the Levant), `asia`,
  `iran-and-rome` (the wars from Carrhae to 628), `silk-road` (China, Central Asia and Iran) and `thinkers` (26 lives
  of philosophers, historians, poets and teachers of faith).

## What was checked

The content tool's `check` reads every file as the site does (57 files, all in order); `quotes` finds every stored
quote in its source (4,034); a script compares every Persian label and summary with the English, and five short
names of a story keep following their English; the Data and Web tests pass. The goal's review is
[the goal review](reviews/2026-11-28-goal-review.md).

## What is not there

* **Every open problem** of the content and the system is listed in [the open problems](reviews/2026-11-29-open-problems.md).
* **Relations "during" stand on dates** (owner's decision, 2026-11-29): 177 relations that no sentence states
  count as shown because the quoted dates of the event lie inside the quoted dates of the period; the content
  tool says so. The World History Encyclopedia, taken in as the last source, gave 45 more and Chinese Wikisource 7; 377 statements of the
  histories remain without a quote.
* **606 relations of the histories without a quote** before that rule: their sources give them only as a list, a table or a heading,
  or in two sentences – most of them during relations (an event within a period, which no sentence names as such),
  memberOf of rulers without a page of their own and successorOf. On 2026-11-28 the Britannica and Iranica pages
  they cite were read in a browser (20 more quotes, with the Shahnameh), and then the own Britannica page of a ruler
  or event was looked up for every remaining ruler, family, founder, office, battle and event within a period: 134
  more relations rest on a sentence of such a page, which is added as a further source; the person pages of Livius
  gave 40 more and the Byzantine emperors' own Britannica pages 6 and the Livius pages of pharaohs and Ptolemies 18 and its battle pages 3, the Met's Heilbrunn Timeline and two individual Iranica articles 4, and the Iranica, Britannica and Livius
  pages that Wikipedia's footnotes lead to (Wikipedia only for finding, as the work order says) 34; 16 more relations
  take the quote of the same relation in another collection (the Seleucid and late Sasanian kings, and eight successions in the structured line "Succeeded by"
  of the predecessor's page, which an editor may want to look at again). The three open chapters at Taylor & Francis offer
  only a PDF download, which could not be fetched here; their relations wait for another source. The Oxford Classical Dictionary, also named in the work order, answers
  only behind a bot check and could not be read; the Chinese Text Project, named for China, forbids automated
  reading of its pages, so the annals of the Han emperors in the Book of Han were not read here either.
* **The Cambridge Shahnama Project**: its site no longer exists, so its pages cannot be referenced.
* **Gaps no free source read closes**: listed in the progress table of [the plan of the next goal](plan-next-goal.md).
* **The owner's**: the review and release of every collection (D1), the rights of pictures (D2), the Persian read by
  the owner, the family tree (B9), and a look at the new content in a browser.
