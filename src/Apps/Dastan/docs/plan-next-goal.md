# The plan of the next goal – the rest of the poem, the meeting lands, other works, and their pictures

Written on 2026-11-28 on the owner's word, after [the next content plan](content-plan-next.md) was carried out to its
end. What the library holds at the start is summed up in [the summary of the content](content-summary.md). This
plan gathers everything that is left and can be done without the owner into one goal of many batches, in nine
parts:

| Part | What | Batches |
|---|---|---|
| **P** | Development the content asks for: the span of a story, a lane of placements, the poem's own records | P1–P4 |
| **Q** | The quality of what is there: quotes for the earlier stories and for the relations without one | Q1–Q4 |
| **S** | The rest of the Shahnameh: the heroic stories not yet told, the reigns with their lengths, the historical part | S1–S8 |
| **H** | The lands where the lanes meet: Central Asia and the Silk Road, Armenia, the Levant; the gaps of the eight histories | H1–H5 |
| **W** | Other works: Nezami, Attar, Kalila and Dimna | W1–W4 |
| **M** | Myths of the other lands: Gilgamesh, the Iliad | M1–M2 |
| **C** | Comparisons: Iran and Rome at war, the Silk Road, the thinkers, the lane of placements | C1–C4 |
| **I** | Pictures: references to the paintings of the manuscripts, and the project's own diagrams | I1–I3 |
| **R** | The review of everything new, and the report | R1–R2 |

About 35 batches; each is one working session. Nothing here is reviewed or released by who writes it; the review
and the release stay the owner's (backlog D1), as everything listed under "Not in this goal" below.

## Decisions for the owner, before the goal starts

Each decision has a recommendation; the goal follows the recommendation as a working default where the owner has
not answered, as the previous goal did with F2–F6, and names that in its report. A decision marked **asks first**
changes the format or the site in a way the owner should approve before it is built.

| # | Question | Options | Recommendation |
|---|---|---|---|
| K1 | **Closed 2026-11-29 – already in the code:** the collection page shows no span for a `StoryArc` subject ([status](status.md)). Originally: **The span in the head of a story page** – every story shows "940 CE to 1025 CE", the life of the poet, the only dated record of a story; a visitor may take it for the time of the story | (a) no span on the page of a story whose steps have no time; (b) the span labelled "the poet's life"; (c) as now | (a): a story of the poem has no time of its own, and the poet's years belong to the page of the poet and of the work. **Asks first** – shown with a picture before and after when the site may be started |
| K2 | **The poem's own records** – `dynasty-sasanian` and `place-baghdad` are each one record for the thing of history and the thing of the poem | (a) the poem's own identifiers, joined to history by `portrayalOf`, as the kings are; (b) one record as now | (a): one record, one thing (the rule of the review); the poem's Baghdad is no city of history |
| K3 | **A lane of placements in the comparisons** (ADR 0028 left it for later) | (a) a lane of its own, drawn in a style that cannot be read as history, with its heading; (b) placements on the pages of the names only, as now | (a), after K1: Rostam's placement beside the histories is what the chronology guidelines are for. **Asks first** – a change to the site |
| K4 | **The four open questions of [the content review](reviews/2026-11-28-content-review.md)** | 509 or 510 for the end of the Roman monarchy; 940 or a window 939–940 for Ferdowsi's birth; early mentions in the stories kept or rewritten; Major and Cook and Eno if a copy is at hand | 509 and 510 kept as the sources give them, each summary naming the other; the window 939–940, as Iranica allows; the passing mentions rewritten (Kabul and Sistan, Rakhsh, Siavash and Afrasiab), the descriptions that name a story's people by its title kept; the books left until a copy is at hand |
| K5 | **Which lands next** | Central Asia and the Silk Road, Armenia, the Levant; later Arabia before Islam, the steppe as a land of its own, Mesoamerica and the Andes | the first three: each meets two lanes or more of the library (Iran and China; Rome and Iran; Egypt, Mesopotamia and Rome) |
| K6 | **Which other works** | Nezami's Khosrow and Shirin and Layla and Majnun, Attar's Conference of the Birds, Kalila and Dimna; later the Thousand and One Nights | Khosrow and Shirin first – the same pair as in the Shahnameh, told again –, then Layla and Majnun, Kalila and Dimna (the poem tells its arrival) and Attar, all from Ganjoor |
| K7 | **Myths of the other lands** (F5 (a), now that placements exist) | Gilgamesh, the Iliad, the Osiris myth; or none yet | Gilgamesh and the Iliad, each as one story collection, if a translation free to quote is found; nothing is written from a translation that cannot be cited |
| K8 | **Pictures** | (a) references to the paintings of the manuscripts at their holders, not shown until their rights are the owner's (D2), and the project's own diagrams; (b) none yet | (a): a reference names the holder and shows nothing; the diagrams – family trees of the houses, the order of the reigns – are the project's own and can be shown |

## How every batch is done

As in [the next content plan](content-plan-next.md), "How every batch is done", and [the chronology
guidelines](content-chronology-guidelines.md): sources read in full (Livius, Ganjoor, Pleiades and the university
sites by fetching, Britannica and the Encyclopaedia Iranica page by page in the built-in browser), every dated
statement and every scene with a quote kept outside the repository, the content tool's `check` and `quotes` clean,
the library tests after each batch and the whole suite at the end of each part, one commit merged into `main` and
pushed per batch, the changelog and this plan's progress table written in the same commit. A batch of development
(part P and C4) is built whole – the code, its tests in English and Persian, the format page, an ADR where a rule
changes – as the rows of the backlog were. The site is started only on the owner's word; a batch that needs a look
in a browser names it and the goal goes on.

## Part P – development the content asks for

| Batch | What | Done when |
|---|---|---|
| P1 | **The span of a story** (K1): the head of a story page shows no span when no step and no record of its own has a time; the work and the poet keep theirs | tests of the page of a story with and without dated records, in English and Persian; the format page says it |
| P2 | **The poem's own records** (K2): the Sasanians of the poem and the poem's Baghdad get identifiers of their own in the Shahnameh and in Jamshid, Zahhak and Fereydun, joined to the history by `portrayalOf` where a source says so; a check of the content tool refuses one identifier used as a `Character`/narrative type in one collection and a history type in another | the check; `check` and `quotes` clean on every collection |
| P3 | **The four questions** (K4): the Roman years, Ferdowsi's window, the early mentions | `check` clean; the review's list answered |
| P4 | **The lane of placements** (K3): a comparison may show the placements of its collections in a lane of their own, drawn apart, with a heading that says what a placement is; no other lane changes | tests of the chart and the table in English and Persian; ADR 0028 amended; the comparison format page |

## Part Q – the quality of what is there

| Batch | What | Sources |
|---|---|---|
| Q1 | **Verses for the seven earlier stories**: every step of Jamshid, Zahhak and Fereydun, Salm, Tur and Iraj, Zal and Rudabeh, the seven labours, Rostam and Sohrab, Siavash and Forud gets a verse of its section as its quote, as the four later stories have, compared by the content tool (about 220 steps) | Ganjoor |
| Q2 | **Quotes for relations without one, Iran and Rome**: offices, membership and participation, each sentence read, a quote only where it says the relation (about 600 relations) | the sources already cited |
| Q3 | **The same for China, Egypt and the other histories** (about 500 relations) | the sources already cited |
| Q4 | **The Persian**: the glossary regenerated from the collections; every new name of the goal in it; the script that compares Persian and English run on the whole library | the collections |

## Part S – the rest of the Shahnameh

Each story is a collection of its own, made like Forud and Rostam and Esfandiar: every section of its Ganjoor text
read, a verse of the section as the quote of each scene, reading stages, characters with the identifiers the work
and the other stories give them. The stories are named in the work already (`story-*`).

| Batch | Story | Ganjoor | Why |
|---|---|---|---|
| S1 | Kay Kavus in Hamavaran, and the flight of Kavus (`story-kavus-hamavaran`) | kkavoos | between the seven labours and Sohrab; Sudabeh's land (`nativeOf`) |
| S2 | Kamus of Kashan and the Khaqan of Chin (`story-kamus`, `story-khaqan-chin`) | kamoos, khaghan | the war after Forud, before Akvan |
| S3 | The twelve combats (`story-davazdah-rokh`) | 12rokh | the great war collection begins after them |
| S4 | The seven labours of Esfandiar (`story-haft-khan-esfandiar`) | haftkhan-esfandyar | before Rostam and Esfandiar |
| S5 | Rostam and Shaghad (`story-rostam-shaghad`), the end of Rostam | shqad | roadmap 1.9 |
| S6 | **The reigns of the poem with their lengths**: each of the 50 reigns of the work carries the length the poem gives (`length`, backlog E2), quoted from its verse | every reign's section | the last content E2 waits for |
| S7 | **Eskandar and Ardashir**: Alexander of the poem and Ardashir I's rise (`story-reign-eskandar`, `story-reign-ardashir-i`) as stories, linked to the history (`portrayalOf` exists for Ardashir; Alexander where a source says so) | eskandar, ardeshir | where the poem meets the history of Iran |
| S8 | **The court of the Sasanians in the poem**: Bahram Gur, Mazdak, Bozorgmehr, chess and Kalila and Dimna, Khosrow and Shirin (`story-mazdak`, `story-bozorgmehr`, `story-chess`, `story-kalila-dimna`, `story-khosrow-shirin`) – roadmap 1.10; Mazdak of the poem beside Mazdak of history if a source gives him | bahgoor, anooshirvan, parviz | meets W1 (Nezami's Khosrow and Shirin) |

The names of the Ganjoor sections are those of the roadmap where it gives them (`kkavoos`, `12rokh`, `shqad`, `bahgoor`, `anooshirvan`, `parviz`); the others are found on Ganjoor before the batch begins.

## Part H – the lands where the lanes meet

Each is a history built as the eight are: framework, events, before writing where a source goes there, detail, and
places from Pleiades or GeoNames. Shared events take the identifiers they have in the other histories.

| Batch | Collection | What | Sources to try first |
|---|---|---|---|
| H1 | Central Asia (`central-asia`) | Bactria and Sogdiana, the Greco-Bactrians, the Xiongnu, the Yuezhi and Kushans, the Hephthalites, the Sogdian merchants, the Turkic khaganates to the Samanids | Livius, the Encyclopaedia Iranica (browser), Britannica |
| H2 | The Silk Road in Central Asia | Zhang Qian, Gan Ying, the routes and their cities (Samarkand, Bukhara, Merv, Dunhuang, Kashgar) as places and events, shared with China and Iran | Iranica, Britannica, Pleiades |
| H3 | Armenia (`armenia`) | the Orontids, the Artaxiads, Tigranes the Great, the Arsacids of Armenia, the settlement of Rhandeia (63 CE), the conversion, the partition of 387, the Mamikonians and Avarayr (451), to the Arab conquest | Livius, Iranica, Britannica |
| H4 | The Levant (`levant`) | Phoenicia and its cities, Israel and Judah, the Aramaean states, Carthage as Phoenicia's colony, to the Persian and Hellenistic rule – Bronze Age Ugarit and Byblos where a source gives years | Livius, Britannica, Pleiades |
| H5 | **The gaps of the eight histories**, one more try: Mazdak and Tansar (the Iranica article on the Khorramis), the Sasanian offices with holders; Horace; the middle emperors of the Jin and the Northern Wei; the Kassite and Assyrian kings between those named; Sumer and Akkad; the Mycenaeans; the Vedic period – each only where a page that can be read gives it | Iranica, Britannica, Livius, open books |

## Part W – other works

Each work is a collection like the Shahnameh – the poet, the making of the work, its parts and its people –,
followed by one story of it as a collection of its own. The base text is Ganjoor.

| Batch | What | Meets |
|---|---|---|
| W1 | Nezami's Khamsa as a work; the story of Khosrow and Shirin | S8 – the same pair in the Shahnameh; Khosrow II of history |
| W2 | Layla and Majnun | the Khamsa of W1 |
| W3 | Kalila and Dimna (Nasrollah Monshi) as a work and its frame story | the poem tells its arrival from India (S8); India |
| W4 | Attar's Conference of the Birds as a work and its frame story | |

## Part M – myths of the other lands

Only where a translation that may be quoted can be read: a story is written from its text, never from a summary of
it. A myth takes no year; a placement only where a source proposes one.

| Batch | Story | Meets | Text to try first |
|---|---|---|---|
| M1 | The epic of Gilgamesh | Mesopotamia: Uruk, Gilgamesh of the Sumerian king list | an open translation (ETCSL for the Sumerian poems; an open-access edition of the standard version) |
| M2 | The Iliad | Greece; Troy (Hisarlik) as a place of history beside the Troy of the poem | a translation in the public domain (Perseus) |

## Part C – comparisons

| Batch | Comparison | What |
|---|---|---|
| C1 | `iran-and-rome` | Iran and Rome at war, 53 BCE (Carrhae) to 628 (the peace after Khosrow II): the periods and the battles of both lanes in one span |
| C2 | `silk-road` | China, Central Asia and Iran (H1, H2), with the envoys and the cities where the lanes meet |
| C3 | `thinkers` | Confucius, Laozi, the Greek philosophers, Zoroaster's proposed dates as a placement, Mani and Mazdak – as far as sources date them; the people missing from the histories (Plato, Aristotle, Homer) written first where a page gives them |
| C4 | The comparisons with H3 and H4: Armenia joins `near-east`, the Levant joins `near-east` and `mediterranean` | the lanes as the collections give them |

## Part I – pictures

| Batch | What |
|---|---|
| I1 | **References to the paintings of the Shahnameh manuscripts** at their holders – the Shah Tahmasp folios (the Metropolitan Museum, the Aga Khan Museum), the Great Mongol Shahnameh pages that holders publish – each on the stage of the story it shows, as `media-met-452419` of the pilot; `permission_not_verified`, nothing shown (work order, part 6) |
| I2 | **The project's own diagrams**: the family trees of the houses of the poem (Sam to Rostam, the Kayanians, Fereydun's sons) and of history (the Achaemenids, the Sasanians), drawn as the pilot's diagrams are (`original_project_content`), each with what it shows and its sources |
| I3 | **Objects of the histories** – the Behistun relief, the Cyrus Cylinder, the terracotta army – as `Object` entities with their holders, the pictures of a history waiting for D2 |

## Part R – the review

| Batch | What |
|---|---|
| R1 | The review of everything the goal wrote, as N9 was: `check` and `quotes` on every file, Persian beside English, one record one thing, the shared identifiers, the stories' names before their stage |
| R2 | The report (`reviews/<day>-goal-review.md`), the summary of the content brought to its new state, the backlog and the roadmap |

## The order

P1–P3 and Q4 first (small, and they change what later batches write: the poem's own records, the span), then S in
the order of the poem, H1–H4 with C1, C2 and C4 after the lands they need, W and M, I, Q1–Q3 between the long batches,
P4 and C3 when K3 is answered, R last. A batch that waits for an answer of the owner is passed and named; the goal
goes on with the next.

## The goal, as it can be given

> Carry out `src/Apps/Dastan/docs/plan-next-goal.md` with the decisions K1–K8 as answered, or on their
> recommendations as working defaults where they are not: one batch at a time, each finished as "How every batch is
> done" says, committed, merged into `main` and pushed before the next. Follow `content-chronology-guidelines.md`
> throughout. Start the site only on the owner's word. Stop only when every batch is done or a decision only the
> owner can make is reached; report in Persian after each part.

## Not in this goal – the owner's

The review and release of every collection (backlog D1); the rights of pictures (D2); a mailbox, a host, the keys
(D3–D5); the owner's family tree (B9) and a second account (C2); a real phone, Safari, a screen reader, five first
visitors (C4, C5); the owner's photographs (C6); reading the Persian drafts and marking them reviewed.

## Progress

| Batch | Done | Note |
|---|---|---|
| P1 | 2026-11-28 | Found done: the page of a story collection shows no span since the owner's rule of 2026-11-28 ("the author's time is not the characters' time"), with its test; a history keeps its span. |
| P2 | 2026-11-28 | The Sasanians of the poem are `dynasty-sasaniyan` (beside `dynasty-ashkanian`), the poem's Baghdad is `place-baghdad-of-the-poem` (a city, no capital); Khotan of Bizhan and Manizheh is the land of Piran as in Forud and Siavash. A test of the library refuses an identifier with two types. No `portrayalOf` for the house: no sentence read says so. |
| P3 | 2026-11-28 | Ferdowsi born 939 or 940 in all twelve collections that name him (Iranica: he finished the poem "in his seventy-first year" on 8 March 1010, quoted); the Roman monarchy ends in 509 and its summaries name 510 and 507–505; the passing early names rewritten (Kabul and Sistan in Zal and Rudabeh, Rakhsh in the seven labours, Afrasiab in the first stage of Siavash). Major and Cook and Eno: no copy at hand. |
| S1 | 2026-11-28 | `kavus-in-hamavaran`: Kay Kavus and the king of Hamavaran, 27 scenes in six reading stages from the twelve sections – the march west, Sudabeh, the trap, Rostam and the three kings, the throne carried by eagles, the hunt of the seven champions; 27 verse quotes. Its subject is the work's `story-kavus-hamavaran`. |
| S2 | 2026-11-28 | `kamus-of-kashan` (16 scenes in seven stages, from the army's shame after Forud to Kamus in Rostam's lasso) and `the-khaqan-of-chin` (15 scenes in seven stages, from the revenge for Kamus to Rostam's return), each from all its sections, 31 verse quotes; their subjects are the work's `story-kamus` and `story-khaqan-chin`. The sections were read for their scenes and the names in them rather than verse by verse: each scene's verse stands in its section. |
| S3 | 2026-11-28 | `the-twelve-combats`: 16 scenes in seven stages from sections 2 to 38 – the four armies, Bizhan and Human, the letters, the pact, all eleven combats of champions and Gostaham's pursuit of Lahhak and Farshidvard, to Kay Khosrow on the field; 16 verse quotes. Siamak of Turan and Andariman of the combats are records of their own, apart from Kayumars' son and Arjasp's brother; Barman, Sepahram and Ruyin keep the identifiers of the earlier stories. |
| S4 | 2026-11-28 | `seven-labours-of-esfandiar`: 13 scenes in six stages from sections 2 to 15 – the two wolves, the lions, the dragon, the witch, the Simorgh (a bird of its own, not Zal's Simorgh), the snow, the deep water, the merchant's disguise and the fall of the Brazen Fortress; 13 verse quotes. |
| S5 | 2026-11-28 | `rostam-and-shaghad`: 10 scenes in five stages from sections 2 to 7 – the birth of Shaghad, the plot, the pits, the last arrow, the mourning and Faramarz's revenge, Rudabeh's grief; 10 verse quotes. The poet's preface (section 1) and Goshtasp's testament (section 8) are outside the story. |
| S6 | 2026-11-28 | 26 of the 49 reigns of the poem carry their length (`length` of the king's `holderOf`, backlog E2), each quoted from a verse of its own section, read from the first and last sections of every reign: Kayumars 30 years to Farrokhzad one month; four with a note where the poem counts in its own way (twice sixty, twenty less one) or adds months and days. Left without a length: the 23 whose sections read give no verse that plainly states the reign rather than an age (Tahmuras, Jamshid, Nowzar, Garshasp, Kay Kavus, Kay Khosrow, Lohrasp, Goshtasp, Bahman, Dara, Eskandar, Ormazd I, Shapur II, Yazdegerd I, Hormoz III, Piruz, Balash, Qobad, Kesra, Hormozd IV, Shiruy, Ardashir III, Farayin); the headings of Ganjoor that state some of them are not verse and were not used. |
| S8 | 2026-11-28 | In part: five stories of the Sasanian court, each a collection whose subject is the work's own story – `mazdak` (6 scenes, the reign of Qobad, section 2), `bozorgmehr` (8 scenes, sections 29–43 and 73–79 of Kesra's reign), `the-game-of-chess` (6 scenes, sections 63–71: the envoy of India, nard, Gav and Talkhand), `kalila-and-dimna` (3 scenes, section 72) and `khosrow-and-shirin` (6 scenes, sections 65–68 of Khosrow Parviz); 29 verse quotes. These long reigns were read for their scenes from the sections named, each scene's verse found in its section; the assemblies of Bozorgmehr are one scene. Mazdak of the poem has no record of history to portray: the history of Iran has none. |
| S7 | 2026-11-28 | `ardashir-and-his-sons` (10 scenes, the fourteen sections of Ardashir's reign: the poisoned cup, the minister's sacrifice, Shapur and Ormazd recognised at polo, the daughter of Mehrak) and `the-reign-of-eskandar` (12 scenes from sections 1–46: Roshanak, the four wonders of Kayd, Fur and the iron horsemen, Mecca, Qaydafeh, the water of life with Khezr, the wall of Gog and Magog, the speaking tree, death in Babylon); 22 verse quotes. Their subjects are the work's reigns. Like `place-baghdad-of-the-poem`, the poem's Babylon has an identifier of its own, `place-babylon-of-the-poem`, after the new test refused the history's identifier. No `portrayalOf` for Eskandar: no sentence read says the poem's Eskandar portrays Alexander. |
| S8 | 2026-11-28 | Done: `bahram-gur`, 11 scenes from the forty-six sections – the water-carrier and the miser, wine forbidden and allowed, the miller's daughters and Jamshid's treasure, two onagers with one arrow, the raid on the Khaqan, India in disguise, the Luri musicians, his death; 11 verse quotes. The Khaqan and Shangal of his time are records of their own, apart from those of Kay Khosrow's war. |
| H1–H4 | 2026-11-28 | From Livius: `central-asia` (Bactria, Sogdia, Chorasmia, Margiana, the Oxus, Maracanda, Ai Khanum and the Silk Road; the BMAC and the Graeco-Bactrian kingdom; Spitamenes, Diodotus, Euthydemus, Eucratides, Pharasmanes; 15 events from the Chorasmian era of 1292 BCE to the Arabs in Sogdia in 711; H2's Silk Road is part of it, with Zhang Qian's mission shared with China and the Kushans and Demetrius I shared with India), `armenia` (14 kings of the Orontids, the Artaxiads and the Arsacid line with their years, Artaxata and Tigranocerta, 10 events from the revolt against Darius to the end of the kingdom in 428, two events shared with Iran) and `levant` (Phoenicia, Tyre, Sidon, Byblos, Ugarit, Kition, Damascus, Carthage and Jerusalem, the Phoenician city states and the Carthaginian empire, 19 events from the Sea People to Aelia Capitolina, four shared with Rome, Iran and Mesopotamia); 97 quotes, all standing. A Pleiades identifier written for Artaxata without checking proved not to exist and was removed; no place of the three has a position. Left: the Hephthalites, the Xiongnu and the Kushan kings one by one, Israel and Judah (Livius has no pages read for them). |
| H5 | 2026-11-28 | Tried again, nothing closed: Livius has no page read for the Kassites, Akkad and Sargon, Sumer, Mycenae and Knossos, Homer, Plato, Aristotle, Mazdak, Horace, Hammurabi, Kanishka, the Hephthalites or Uruk; Britannica and Iranica were not tried again in this goal. The pages found for Zarathustra, Pythagoras, Heraclitus and Xenophon went to C3. |
| C1–C4 | 2026-11-28 | `iran-and-rome` (Iran and Rome, every period touching 53 BCE–628 CE and every war, battle, siege, conquest, treaty and revolt in it: 15 periods, 61 events), `silk-road` (China, Central Asia and Iran: 40 periods, 160 events), `thinkers` (26 lives of philosophers, historians, poets and teachers of faith of Greece, Rome, Iran and China, from Solon and Confucius to Ferdowsi and Avicenna, with a new kind of period, `lifetime`; Pythagoras and Xenophon added to Greece from Livius; Zarathustra left out, his dates being hypotheses), and Armenia and the Levant added as lanes of `near-east`, the Levant of `mediterranean`, without rebuilding their other lanes. |
| P4 | 2026-11-28 | A lane of hypothetical placements in comparisons (ADR 0028 addendum): an item may carry `placement` (basis, confidence, explanation and its translation); a lane holds only placements or none, refused otherwise; such a lane is drawn hatched and dotted in the still charts, the vertical chart and the script, its caption, legend and tooltips say it holds placements and every row names basis, confidence and explanation. First lane: the Shahnameh in `near-east`, the placed birth of Rostam (with a new event kind `birth`). | |
| Q4 | 2026-11-28 | The glossary regenerated from all 38 collections (Central Asia, Armenia, the Levant, the places and every collection of the Shahnameh added: about 210 names more); the comparison of Persian beside English run on the whole library: no entity without a Persian name except the pilot, which writes them inline; three spellings unified (بزرگمهر, انوشیروان, هفت‌خوان) and the name of the game of chess; five short names of a story keep following their English. | |
| W1–W2 | 2026-11-28 | `khamsa-of-nezami` (the poet, 1141–1209, the Khamsa and its five poems with the completion dates of de Blois, Iranica), `khosrow-and-shirin-of-nezami` (21 scenes from 100 sections of Ganjoor, each with a verse; five reading stages; the poem’s own records, its Khosrow joined to Khosrow II of history by `portrayalOf`) and `layla-and-majnun` (16 scenes from 35 sections, each with a verse; four reading stages). The story library takes another work than the Shahnameh. | |
| W3–W4 | 2026-11-28 | `kalila-and-dimna-of-monshi` (Nasrollah Monshi’s Persian version, Iranica; its frame story of the lion and the ox with the inquiry into Dimna: 12 scenes from 59 prose sections of Ganjoor, each quoting a sentence) and `conference-of-the-birds` (Attar, about 1145–1221, and the Manteq al-tayr; the journey of the birds: 17 scenes from Ganjoor, the assembly, the excuses, the hoopoe, the seven valleys and the thirty birds, each with a verse). Two kinds of story are added, `fable` and `allegory`. | |
| Q1 | 2026-11-28 | Every step of the seven earlier stories – Jamshid, Zahhak and Fereydun (35), Salm, Tur and Iraj (31), Zal and Rudabeh (34), the seven labours of Rostam (27), Rostam and Sohrab (30), Siavash (35) and Forud (32) – has a couplet of a section it already cites as its quote, 224 in all, compared by the content tool; no source was added and no collection changed. About forty couplets state one beat of a step that has several; they are listed in the working notes for the review. The quotes stay outside the repository. | |
| I3 | 2026-11-28 | Objects of the histories with their holders: the Behistun relief (Livius) on the rock of Behistun, the Cyrus Cylinder kept at the British Museum (its earlier statement "kept at Babylon" was wrong and is removed), and the terracotta army guarding the tomb of the first Qin emperor (Britannica). | |
| Q2–Q3 | 2026-11-28 | 624 relations of the histories got a quote from a source they already cite, where one sentence says the relation: Iran 214, Rome 208, China 102, Egypt 12, Mesopotamia 12, Anatolia 15, Greece 28, India 8, Central Asia 6, Armenia 10, the Levant 9. 902 remain without one: their sources give the relation only as a list, a table or a heading, or in two sentences (most memberOf, successorOf and during relations), and about 100 cite pages of which no local copy was kept. No relation was changed to make a quote fit. | |
| M1–M2 | 2026-11-28 | `gilgamesh-and-huwawa` (the Sumerian poem, version A, in the translation of the ETCSL: 12 scenes, each with a sentence of it; Gilgamesh of the poem lived in Uruk, from Livius) and `iliad` (Homer, the twenty-four books in the public-domain translation of Samuel Butler, 1898, at Perseus: one scene and one sentence each; Troy of the poem is possibly the same as Troy (Hisarlik) of history, from Livius). The standard Babylonian epic waits for an open translation that can be read (Gutenberg was unavailable). | |
| I1 | 2026-11-28 | 27 paintings of Shahnameh manuscripts at the Metropolitan Museum, Public Domain by its collection API, as references on the stages of eleven stories (Zal and Rudabeh, Rostam and Esfandiar, Forud, the seven labours, Siavash, Bahram Gur, the game of chess, Mazdak, the great war, Eskandar, Kamus) – external references only, nothing shown until delivery, visual description and the owner’s D2 are done. | |
| I2 | 2026-11-28 | Five family diagrams of the project (`original_project_content`, SVG, each line a parentOf relation of the collection, with an exact text alternative in English and Persian): the house of Sam to Rostam, Fereydun and his sons to Manuchehr, the Kayanians from Goshtasp, and the parents and children of the Achaemenid and Sasanian kings. A diagram is made today, so the chart of a history now shows it in its lane of images; the tests count the lanes of names apart from it. | |
| R1–R2 | 2026-11-28 | The review of the goal: `check` on 53 files and `quotes` on 3,597 quotes all clean, Persian beside English everywhere, one identifier one thing, the tests passing; six findings for the editors and one new development question (pictures made today on a history’s chart). The report is [the goal review](reviews/2026-11-28-goal-review.md); the summary of the content, the glossary, the backlog and the roadmap are brought to their new state. | |
| I1 (completed) | 2026-11-28 | All 251 objects of the Met’s Shahnama search read; 92 more Public Domain paintings placed on the stages of 21 stories (119 in all), and seven folios of the Shahnameh of Shah Tahmasp at the Aga Khan Museum as references – CC BY-NC 4.0 there, so `permission_not_verified` until the owner decides (D2). | |
| M1 (completed) | 2026-11-28 | `epic-of-gilgamesh`: the Babylonian epic of the twelve tablets in E. A. Wallis Budge’s public-domain description for the British Museum (1920, Internet Archive) – 16 scenes from the king of Erech to the spirit of Enkidu, each quoting a sentence; Erech of the epic taken for Uruk of history. | |
| M3–M5, W5 | 2026-11-28 | Beyond the plan, from the roadmap’s list of other works: `odyssey` (24 books, Butler at Perseus), `thousand-and-one-nights` (the frame story of Shahryar and Shahrazad in Burton’s translation, 9 scenes, with its Persian forerunner Hazar afsan after Iranica) and `ramayana` (Griffith’s six books, 16 scenes), each scene quoting its text. | |
| Q2–Q3 (continued), I2 (continued) | 2026-11-28 | 59 cited pages without a local copy fetched again (Livius, Indiana University, Washington): 40 more quoted relations, 862 left. A first map of the project: the 36 places of the history of Iran with positions, drawn from the collection. | |
| I2 (completed), Q2–Q3 (continued) | 2026-11-28 | A map of the places of each of the eleven histories, drawn from the positions of the collection (eight more places of Central Asia, Armenia and the Levant placed after Pleiades), and a diagram of the 50 reigns of the Shahnameh in the poem’s order, by house, with the 26 lengths the poem gives. The Britannica and Iranica pages cited by relations without a quote read in the built-in browser: 20 more quoted relations, 848 left in the histories; the Taylor & Francis chapters could not be fetched. |
| Q2–Q3 (continued) | 2026-11-28 | For every remaining relation of a ruler, family, founder, office and battle without a quote, the own Britannica page of the ruler or event looked up in the built-in browser: 107 relations rest on a sentence of such a page, added as a further source (58 pharaohs with their dynasty, the Sasanian kings, Han, Zhou and Achaemenid rulers, battles of Alexander), and the own page of every event within a period gave 27 more (the Punic wars in the Republic, Carrhae, Marathon and Thermopylae in the Persian wars, the fall of Assyria); the person pages of Livius gave 40 more (Seleucid and late Sasanian kings, eight successions from a "Succeeded by" line) and the Byzantine emperors' own Britannica pages 6 and the Livius pages of pharaohs and Ptolemies 18 and of battles 3, the Heilbrunn Timeline and individual Iranica articles 4, the Iranica, Britannica and Livius pages that Wikipedia's footnotes lead to 34, and the quote of the same relation in another collection 16; 606 left in the histories (the Oxford Classical Dictionary answers only behind a bot check, and the Chinese Text Project forbids automated reading). The Taylor & Francis chapters offer only a PDF download, which could not be fetched here. |
| Q2–Q3 (completed) | 2026-11-29 | Owner’s decision: a relation “during” without a sentence stands on the quoted dates of both ends when the event lies wholly inside the period; the content tool’s quotes counts them (177 in the histories) and leaves them out of the statements without a quote; 429 statements of the histories remain, each tried against every readable source. Every open problem of the content and the system is listed in reviews/2026-11-29-open-problems.md. |
| Q2–Q3 (continued) | 2026-11-29 | The World History Encyclopedia taken in by the owner as the last source of the work order (articles with a named author only): 44 more relations rest on one of its sentences (ten pharaohs, the Achaemenids, Qin and Han, Ur III, Byzantine and Tang successions, the Mauryas and Guptas, Hatshepsut); Chinese Wikisource (the Book of Han) gave 7 parentages and successions of the Western Han; 377 statements of the histories remain. |
| Q2–Q3 (closed by the owner) | 2026-11-29 | The owner closes Q2–Q3: 377 statements of the histories stay without a quote and the three Taylor & Francis chapters stay unread, each with its reason in reviews/2026-11-29-open-problems.md, to be taken up later with the editors. |
