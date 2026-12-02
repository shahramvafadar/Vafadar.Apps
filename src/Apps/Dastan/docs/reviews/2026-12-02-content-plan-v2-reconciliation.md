# The library against content plan version 2 – 2026-12-02

Batch 0.1 of [the plan of the whole content](../plan-content-complete.md): the owner's content plan of 2026-11-30
(`E:\_eBooks\Dastan_Content_Plan_v2`, outside the repository) read against what `library/` holds. The plan is a
commissioning plan, not data: nothing of it is copied into a collection, and a match below says only that the
library has a record of that name, not that the pack is done. The matching was done by a script over the labels and
other names of every record of the 51 collections (normalized, without accents); every hit was looked at, and the
false ones (Iran or the Shahnameh found first in a story collection) are counted as the library's record of the work
or land.

## What of the plan the library already touches

| Part of the plan | Packs | Packs the library touches | Where |
|---|---|---|---|
| Cosmos and Earth (`CE`) | 65 | 4 | the end of the Cretaceous (CE-042, CE-043); Vesuvius in Rome (CE-051); settlement in Iran (CE-052) |
| Life and humans (`LH`) | 68 | 1 | Central Asia as a region (LH-062) – no organism, no hominin |
| History and culture to about 1500 (`HC`) | 95 | 49 | the eleven histories, the Shahnameh and the other works |
| Modern history (`MH`) | 71 | 3 | names only (Tehran as a place, "Iran") |

| Candidates of the plan | Count | In the library |
|---|---|---|
| People | 442 | 64 – rulers, writers and thinkers of the ancient histories and of the Persian works (Narmer to Attar) |
| Organisms and groups | 170 | 0 |
| Spine stops | 32 | 0 as stops; the Cretaceous, Iran–China–Rome and Barbad's world have material |
| Discovery trails | 33 | 0 as trails; the library has three threads of its own (Rostam and Sohrab) |

### By production batch

| Batch | Title | Packs touched / packs | What it means for this goal |
|---|---|---|---|
| Q-001 | Editorial foundation | – | this report and batch 0.2 |
| Q-002 | The spine | – | phase 5 (5.1–5.2) |
| Q-003 | Cosmic origins | 0 / 5 | 5.3 |
| Q-004 | Changing Earth and early life | 0 / 9 | 5.5–5.6 |
| Q-005 | Dinosaurs | 1 / 4 | 5.8–5.9, beside the end of the Cretaceous |
| Q-006 | Human origins | 0 / 8 | 5.11–5.12 |
| Q-007 | Ice, movement and art | 0 / 3 | 5.13 |
| Q-008 | Food production | 0 / 1 | 5.14 |
| Q-009 | Ancient history enriched | 6 / 7 | largely there; phase 3 closes the gaps, 8.5 the comparisons |
| Q-010 | Barbad | 1 / 1 | 4.13 – Khosrow II, Ctesiphon and the Shahnameh are there, Barbad is not |
| Q-011 | Bridge to today | 0 / 7 | 7.8 |
| Q-012 | Earth and biodiversity in depth | 2 / 76 | 5.7, 5.10; most of it a later goal (L1) |
| Q-013 | Early societies in parallel | 17 / 29 | the Near East, Egypt, China, India, Greece are there; the Americas, Africa, Nubia not – 6.5–6.8 |
| Q-014 | Religions, ideas, classical networks | 9 / 13 | thinkers and rulers there; the faiths as histories not – 6.10 |
| Q-015 | Connected worlds to 1500 | 18 / 48 | Iran, Byzantium, the Tang there to 1030; after it nothing – 6.1–6.4, 6.9 |
| Q-016 – Q-020 | Early modern to today, organisations | 3 / 71 | Ford 1903–1927 only; phase 7, bounded (L11) |
| Q-021 – Q-023 | Planets, Earth systems, ecology | 0 / 17 | a later goal (L1) |

## The plan's data contract beside the format of the library

| The plan asks | The library has | Consequence |
|---|---|---|
| A supported assertion with its source and a passage | every statement with `sourceIds`; quotes kept outside the repository and compared by `quotes` | agrees |
| The original expression of a time before it is converted | `sourceText` beside a time | agrees |
| Approximate points, occurrence windows, actual durations, relative sequences | `occurrence` with `approximate`, `occurrenceWindow`, `period`, narrative order of a story; `AgePosition` with a reference (BP 1950 or a year) and a basis | agrees |
| Ga, Ma and ka as scales; BP from 1950, b2k from 2000 | ages in years, thousands, millions and billions of years from a reference | agrees; b2k as a reference year 2000 |
| A minimum or maximum age as a one-sided bound | no such kind; an occurrence window needs both ends | **gap** – for rock art, oldest fossils; to be built with 2.2 or written as a window only where a source gives both ends |
| Formal boundaries with the edition of the chart | the chart cited as a source with its version | agrees; 1.10 pins version 2026/06 |
| A comparison across deep time | a depth of time has an axis of its own (`TimeAxis.Depth`): the moving views of a comparison and of a collection draw it apart from the calendar, the still chart lists it in a table of its axis; the stretch of a comparison is stated in calendar years | agrees with L4 (each scale apart) – corrected by 2.2; a comparison of deep time alone has an empty calendar chart, to be looked at with 5.15 |
| A taxon, a specimen, a locality and a reconstruction kept apart; a lineage that is no genealogy | `NaturalSubject` for every subject of nature, `foundIn` to a place; parent relations only between beings | **gap** – 2.1 (decision L3, asks first) |
| A historical person and a literary portrayal kept apart | `Person` and `Character` joined by `portrayalOf` | agrees |
| A work, manuscript, edition, translation | `Work`, `Object`, `editionOf`, `translationOf` | agrees; performance and recording have no type – needed only in 7.7 |
| An organization, product, building, renamed name | `Company`, `Brand`, `Product`, `Place`, other names | agrees |
| A reconstruction, simulation, later artwork or AI illustration labelled as such | five kinds of a picture of history (E3); the project's own pictures labelled (D-117, D-118) | agrees for history; checked for nature in 2.5 |
| Claim kinds (observation, interpretation, model, reported tradition) | review states and `placement`; the kind is said in words | partly – the summary says it; no field |
| Same time, same place, documented contact kept apart | every comparison says same time is no contact (D-112) | agrees |
| A superseded assertion kept as provenance | `disputed` and `withdrawn` statements | agrees |

Where the plan and the documents of the repository differ, the repository decides: the plan's source roles and
certainty fields are not added as fields; its "AI illustration" is the project's own picture of D-117, labelled as
the site labels it.

## Corrections to the batches of the plan of the whole content

* **2.1 and everything that needs organisms and fossils** wait for the owner's answer to L3: the first animals,
  dinosaurs, mammals, the human relatives and the first farmers (5.7–5.12, 5.14) are written only after it. The
  spine, the cosmos, the solar system, the early and the frozen Earth and the ice and journeys (5.1–5.6, 5.13) stand
  on `NaturalSubject`, `Place`, `Object`, `Event` and `Period`, as the end of the Cretaceous does, and are not held.
* **2.2** was found built (corrected by batch 2.2): depths of time stand on an axis of their own.
* **A one-sided bound of age** is added to 2.2.
* **4.13 Barbad** has its context in the library already; only Barbad himself is new.
* **Phase 3** stays as planned: the ancient histories are the part of the plan the library holds most of.

## The library against the rules of today (batch 0.2)

A script read all 51 collections and their Persian on 2026-12-02 (2,509 records, 617 steps, 158 media items) for
every rule of the table "What changed since the content was written" in the plan.

| Rule | Found | Batch |
|---|---|---|
| A collection names its subject (D-109) | all 51 | – |
| A record has kinds (D-103) | all 2,509 | – |
| A step has a telling in English and Persian with the same paragraphs (D-108, D-120) | all 617 | – |
| A picture is shown no earlier than what it depicts and names (D-121 for pictures) | no picture before its record; no caption or text alternative names a later record | – |
| A summary names no record of a later stage (D-121 for summaries) | 21: most are the work or a story naming its own hero by the title (kept by K4 of the earlier goal); to read: Sudabeh in the summary of Hamavaran, Rostam in Zal's, Siavash in Kay Kavus's, Talkhand in India's, Turan in Arjasp's, Siamak of Turan in Gorazeh's, Tahmuras and Kaveh in the story of Jamshid | 1.2 |
| A title is a short name (D-119) | the test passes; seven titles with a comma to read again: "Rivniz, prince of the house of Kavus" (two Rivniz kept apart by it), "King of Iran, in the poem", "The divided empire, west", and four that are lists or a year (Salm, Tur and Iraj; Jamshid, Zahhak and Kaveh, Fereydun; the alliance of Caesar, Crassus and Pompey; Model A (1927)) | 1.1 |
| The glossary follows the titles | 18 of its 1,537 names are titles D-119 replaced (Peroz, son of Yazdgard III; Troy (Hisarlik); Wuhou (Wu Zhao) …); 20 give another Persian than the library now has (کوروش دوم (کوروش بزرگ) against کوروش بزرگ, چین (Qin) against دولت چین …); the names of Ford, the Cretaceous, places and many events were never in it | 1.1 |
| The chart of geological time in its current version | the end of the Cretaceous cites version 2024/12 | 1.10 |

Phase 1 starts from these counts.
