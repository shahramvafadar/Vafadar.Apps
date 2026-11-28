# What the library holds – 2026-11-28

A summary of the real content of Dastan in [`library/`](../library/README.md), at the end of the work of
2026-11-23 to 2026-11-28: what is in it, how far it reaches, how it rests on its sources and what is not yet done.
How it was written is in [the content roadmap](content-roadmap.md), [the plan for the three
histories](content-plan-histories.md) and [the next content plan](content-plan-next.md); what comes next is
[the plan of the next goal](plan-next-goal.md). The counts are those of the files on this day.

**Nothing here is reviewed or released.** Every statement is a draft of the writer (`publicReleaseApproved` is
false in every file, every comparison item is `proposed`), and a public site shows none of it until the editors
have read it against its sources and published a revision (ADR 0009, backlog D1). The Persian beside every file is
a draft too.

## In numbers

| | |
|---|---|
| Collections | 21: 8 histories, the Shahnameh as a work, 11 of its stories, 1 of places people were at |
| Comparisons | 4: `iran-china-rome`, `near-east`, `mediterranean`, `asia` |
| Records (entities) | 1,976 |
| Relations | 2,981 |
| Statements about a record with a time or a quantity (facts) | 3,726 |
| Steps of the stories | 291, in 64 reading stages |
| Sources named | 1,083 |
| Quotes compared with their sources by the content tool | 2,332 – kept by the writer outside the repository (`.local/`), all standing |
| Languages | English and Persian for every record, relation, step and comparison item |
| Kinds | every record names its kinds (ADR 0029); 38 kinds in the timeline of Iran alone |

## The histories

Each history is a framework of periods, ruling houses and every ruler the sources give with years, then events,
then what came before writing, then people beyond rulers, works and places with positions (Pleiades, GeoNames).
Every dated statement rests on a quoted sentence of a page that gives the year.

| Collection | Reaches | Records | Relations | Sources mostly read |
|---|---|---|---|---|
| Iran (`ancient-iran`) | the first settlement at Susa, about 5000 BCE – the Ghaznavids, 1030 CE: Elam, Medes, Achaemenids, Seleucids, Arsacids, all 36 Sasanian rulers, the first Islamic centuries | 357 | 726 | Livius, Encyclopaedia Iranica (read in a browser), Pleiades |
| Rome (`ancient-rome`) | the Villanovan culture, 10th–9th century BCE – the death of Basil II, 1025 CE: kings, Republic, emperors, the West to 476, the East to Basil II | 349 | 643 | Livius, Britannica, Pleiades |
| China (`ancient-china`) | the first pottery, 10th millennium BCE – the Northern Song to 1025 CE: Xia as tradition, Shang, Zhou, Qin, Han, Three Kingdoms to Tang, the Five Dynasties | 257 | 371 | de Crespigny, Britannica, university pages, open books |
| Egypt (`ancient-egypt`) | the first dynasty, about 2900 BCE – the Arab conquest, 641 CE: 33 houses, 183 rulers, the Ptolemies, Roman and Byzantine Egypt | 261 | 415 | Britannica (the lists of pharaohs and dynasties), Pleiades |
| Mesopotamia (`ancient-mesopotamia`) | about 2200 BCE – the Seleucid epilogue: Old Babylon, Assyria, the Neo-Babylonian empire to Cyrus | 69 | 96 | Livius, Pleiades |
| Anatolia (`ancient-anatolia`) | the Hittite Old Kingdom, about 1650 BCE – Lydia and the fall of Sardis, about 547 BCE | 42 | 60 | Livius, Pleiades |
| Greece (`ancient-greece`) | the Archaic poleis – the Roman conquest, 146 BCE: the Persian wars, Athens and Sparta, Alexander | 60 | 70 | Livius, Pleiades |
| India (`ancient-india`) | the Indus civilization, about 2600 BCE – Harsha, 7th century CE: Mauryas, Kushans, Guptas | 32 | 38 | Livius, Britannica, Pleiades |

Myth and history are kept apart in time ([the chronology guidelines](content-chronology-guidelines.md)): a legend
placed in a history is labelled "(tradition)"; a character of a story has no year; Rostam's hypothetical placement
is a placement statement (ADR 0028), shown on his page apart and drawn by no view of time.

## The Shahnameh

**The work** (`shahnameh`, 190 records): the poet and the making of the poem, its dynasties and its 50 reigns in
order, its 77 characters with their houses, 70 stories by name, manuscripts and editions, its length as two counts
with their sources. Thirteen of the 29 Sasanian kings of the poem lead to the king of history they portray
(`portrayalOf`), each on a sentence of the Encyclopaedia Iranica: Ardashir I, Shapur I, Shapur II, Bahram IV,
Yazdegerd I, Bahram V, Hormozd III, Peroz, Kesra Anushirvan, Hormozd IV, Khosrow Parviz, Ardashir III and
Azarmidokht.

**The stories** – each a collection of its own, made from its sections on Ganjoor, with reading stages so that a
reader sees only what they have read:

| Story | Steps | Reading stages | Records |
|---|---|---|---|
| Jamshid, Zahhak and Fereydun (`jamshid-zahhak-fereydun`) | 35 | 6 | 40 |
| Salm, Tur and Iraj (`salm-tur-iraj`) | 31 | 6 | 34 |
| Zal and Rudabeh (`zal-and-rudabeh`) | 34 | 6 | 27 |
| The seven labours of Rostam (`haft-khan-rostam`) | 27 | 6 | 30 |
| Rostam and Sohrab (`rostam-and-sohrab`) | 30 | 5 | 39 |
| Siavash (`siavash`) | 35 | 6 | 47 |
| Forud (`forud`) | 32 | 6 | 38 |
| Akvan the demon (`akvan-the-demon`) | 8 | 4 | 10 |
| Bizhan and Manizheh (`bizhan-and-manizheh`) | 14 | 5 | 19 |
| The great war of Kay Khosrow (`great-war-of-kay-khosrow`) | 22 | 7 | 30 |
| Rostam and Esfandiar (`rostam-and-esfandiar`) | 23 | 7 | 22 |

The four latest stories carry a verse of its section as the quote of every scene, compared by the content tool;
the seven earlier ones were checked by hand when written and keep no quotes for the tool. No correspondence between
stories is stated (backlog E8): each tells a stretch of the poem of its own.

## Places and comparisons

* **Places people were at** (`places`, 23 records): ten universities and two organisations with their towns, so that
  "where you were" in an account has entries to choose. The owner's own institutions are still to be named.
* **The comparisons** put the histories side by side on one axis of years, every period and event with years taken
  from its collection with its sources: `iran-china-rome` (62 periods, 238 events), `near-east` (Iran, Egypt,
  Mesopotamia, Anatolia), `mediterranean` (Egypt, Greece, Rome) and `asia` (Iran, India, China). An event two
  histories share – the fall of Nineveh, the conquest of Egypt, the Persian wars – stands in both lanes.

## What was checked

The content tool's `check` reads every file as the site does; `quotes` finds every stored quote in its source; a
script compares every Persian label and summary with the English (3,059 records: present, and with the same
numbers); the library tests and the whole suite pass. The new content was looked at in a browser on 2026-11-28 in
English and Persian, light and dark, at the width of a phone and of a desktop. The reports:
[the content review](reviews/2026-11-28-content-review.md) and [the review of the new
histories](reviews/2026-11-28-new-histories-review.md).

## What is not there

* **Gaps no free source read closes** – listed in the progress table of [the next content plan](content-plan-next.md):
  Sumer and Akkad, the Kassites; the Neo-Hittite states and Urartu; the Minoans, Mycenaeans and the Dark Age of
  Greece; the Vedic period and India after Harsha; Chinese emperors between the founders of some houses; Mazdak and
  Tansar; sixteen Sasanian kings of the poem without a source that links them to history.
* **About 1,100 relations without a quote**: offices, membership, participation and places of events, whose
  sentences a search cannot tell apart from mere mentions.
* **Not yet written**: Rostam and Shaghad and the stories of the historical part of the poem; Central Asia and the
  Silk Road; Armenia; other works (Nezami, Attar, Kalila and Dimna); pictures of the manuscripts; the further
  comparisons of the roadmap.
* **The owner's**: the review and release of every collection (D1), the rights of pictures (D2), the Persian read by
  the owner, the family tree (B9) and the questions of [the content review](reviews/2026-11-28-content-review.md),
  "For the owner".
