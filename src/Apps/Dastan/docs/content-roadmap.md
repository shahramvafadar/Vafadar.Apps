# Content roadmap – the passes after the first

The first pass of real content is in `library/` (backlog B1 to B8 and B10, 2026-11-23/24): three histories (Iran,
China, Rome to about 100 CE), their comparison, the Shahnameh as a work, the stories of Rostam and Sohrab and of
Siavash, and a small collection of places people were at. This page plans what comes after it, in passes that are
done one after another, each finished – checked, committed, merged – before the next begins. It was written on
2026-11-24 on the owner's word; the owner decides the order and may strike or add a pass at any time.

The passes below are done. What comes next is planned in [the plan of the whole content](plan-content-complete.md)
of 2026-12-02.

Every pass follows [the work order](content-work-order.md) and [the guide](content-guide.md): a source read for
every statement, never more exact than the source, own words, a story with an order and no dates, nothing reviewed
or released by the writer. The sizes are there to say how deep a pass goes, not a target.

## What the first pass taught

* **Sources that can be read.** Encyclopaedia Iranica, Britannica and the Metropolitan Museum refuse automated
  reading; Iranica can be read in a browser, page by page. Livius, the Pleiades gazetteer, GeoNames, ROR, Ganjoor
  (and its API), university pages and open-access books (Routledge, Indiana University) can be read and their text
  compared with a quote. China lacks a Livius; its histories rest on university pages and two open books.
* **Checking every quote against its page** before writing found what a summary of a page would have hidden: 3 of
  447 passages for Iran and 12 of 92 passages of PDF books for China did not match and were left out.
* **What the formats cannot say yet** – see "Development the content needs" below.
* **Where sources are thin**, a collection is smaller rather than filled: China has 8 events, the Roman kings have no
  years, the Shahnameh has no three parts, the London manuscript of 1276 is missing.

## Pass 0 – closing the first pass (the owner)

| # | What | Who | Size |
|---|---|---|---|
| 0.1 | Looking at the eight collections on the site, in English and Persian, light and dark, on a phone (backlog C1, C3) | the owner, with the writer | one sitting per collection |
| 0.2 | Reading the statements against their sources and recording the review, one collection at a time – the Shahnameh and its two stories first, then the histories (D1) | the owner or an editor | about a week per collection |
| 0.3 | Reading the Persian drafts and correcting names and wording; then `review: reviewed` | the owner | an evening per collection |
| 0.4 | The owner's family tree (B9) and a second, made-up account (C2) | the owner | one sitting |
| 0.5 | The owner's own institutions added to the places | the owner names them, the writer adds them | an hour |

Nothing of the later passes waits for this one, but a review found here changes how the next pass is written: read
the first review before starting pass 2.

## Pass 1 – the stories of the Shahnameh, in the order of the poem

The collection of the work already names twenty stories and fifty reigns. Each story becomes a collection of its
own, written like Rostam and Sohrab: every section of its Ganjoor text read, 20 to 35 steps, reading stages, its
characters with the identifiers the work and the other stories give them.

| # | Story | Ganjoor | Why here |
|---|---|---|---|
| 1.1 | Jamshid, Zahhak and Kaveh, Fereydun | jamshid, zahak, fereydoon | the opening of the poem; the first great change of kings |
| 1.2 | Fereydun's sons: Salm, Tur and Iraj | fereydoon | the beginning of the war of Iran and Turan |
| 1.3 | Zal and Rudabeh, the birth of Rostam | manoochehr | the house of Sam, before Rostam |
| 1.4 | The seven labours of Rostam | kkavoos/sh5–sh11 | Rostam's journey; the story the work names first |
| 1.5 | Forud | forood | follows Siavash; Forud is already in two collections |
| 1.6 | Bizhan and Manizheh | bizhan | a story of its own between Iran and Turan |
| 1.7 | The twelve combats and the great war of Kay Khosrow | 12rokh, mahmood | the end of the war of Iran and Turan |
| 1.8 | Rostam and Esfandiar | esfandyar | with 1.9, the end of Rostam |
| 1.9 | Rostam and Shaghad | shqad | |
| 1.10 | Bahram Gur; Khosrow and Shirin; Bozorgmehr and chess | bahgoor, parviz, anooshirvan | the historical part, where it meets pass 2 |

Done: 1.1 on 2026-11-27 (`library/samples/jamshid-zahhak-fereydun.json`, 35 steps in six reading stages, from Jamshid taking the throne to the crowning of Fereydun, with its Persian; not yet looked at in a browser). Done: 1.2 on 2026-11-27 (`library/samples/salm-tur-iraj.json`, 31 steps in six reading stages, from the birth of the three sons to the death of Fereydun, with its Persian; not yet looked at in a browser). Done: 1.3 on 2026-11-27 (`library/samples/zal-and-rudabeh.json`, 34 steps in six reading stages, from the birth of Zal to Sam's visit to the young Rostam, with its Persian; not yet looked at in a browser). Done: 1.4 on 2026-11-27 (`library/samples/haft-khan-rostam.json`, 27 steps in six reading stages; it takes in the whole war of Mazandaran, sections 1 to 17, since the seven labours make sense only with the king's capture before them and his victory after; with its Persian; not yet looked at in a browser). Done: 1.5 on 2026-11-27 (`library/samples/forud.json`, 32 steps in six reading stages, from the army given to Tus to Piran’s return to Khotan; it shares its people with the Siavash collection, and keeps the two warriors named Rivniz apart; with its Persian; not yet looked at in a browser). Done: 1.6 to 1.8 on 2026-11-28 by [the next content plan](content-plan-next.md), batch G5 – Bizhan and Manizheh (15 scenes), Akvan the demon (9, a story the list above did not name), the great war of Kay Khosrow (23, drawn from groups of its 47 sections) and Rostam and Esfandiar (24), each with a verse of its section as the quote of every scene. Done on 2026-11-28 by [the plan of the next goal](plan-next-goal.md), part S: 1.9 and 1.10 and the stories between – 14 more, every step of all 25 stories with a verse of its section.

Alongside each: `spoilerPolicy.correspondences` between stories where a reader of one has certainly read a stage
of another (Siavash before Forud; Rostam and Sohrab before Rostam and Esfandiar), and the same Persian review as
pass 0. Read on 2026-11-28 for the eleven stories (backlog E8): none is stated, because each story tells a stretch of
the poem of its own and no stage of one retells a stage of another.

About 10 collections, each 30–50 records and 20–35 steps. One collection a session.

## Pass 2 – the histories into late antiquity

The histories are carried further – forward to a common horizon, back before their beginning, in more detail, and then reviewed – by [the content plan for the three histories](content-plan-histories.md) of 2026-11-27. Done on 2026-11-28: phases A to D of that plan – Iran to 1030, Rome and China to 1025, each reaching back before writing, first details, and the review, whose report is [the content review of 2026-11-28](reviews/2026-11-28-content-review.md); the look in a browser (D5) waits for the owner. The next goal – closing the gaps of the three histories and adding Egypt, Mesopotamia, Anatolia, Greece and India – is planned in [the next content plan](content-plan-next.md). Done on 2026-11-28: part G as far as no decision of the owner is needed (G1–G4, G6) and part N on the recommendations of F2–F5 – Egypt, Mesopotamia, Anatolia, Greece and India, the regional comparisons near-east, mediterranean and asia, and the review, [the review of the new histories](reviews/2026-11-28-new-histories-review.md); G5, G7 and the look in a browser wait for the owner.

Each history goes on to about 650–700 CE, the span the first comparison was drawn for, and meets the historical part
of the Shahnameh.

| # | What | Meets |
|---|---|---|
| 2.1 | Iran: the Sasanians, 224–651 – every king, Ctesiphon, the wars with Rome, Mazdak, the end under Yazdegerd III | the Sasanian kings of the poem: a `portrayalOf` relation from each character to the king of history, only where a source says so |
| 2.2 | Iran in the first Islamic centuries to the Ghaznavids – the Samanids and the time of Ferdowsi | Abu Mansur, Daqiqi, Mahmud of Ghazni of the work collection |
| 2.3 | Rome: the Antonines to Diocletian and Constantine; the end of the West (476); the eastern empire to Heraclius (641) | Shapur I and Valerian, Khosrow II and Heraclius on the Iranian side |
| 2.4 | China: the Three Kingdoms, the Jin, the Northern and Southern dynasties, the Sui, the Tang to about 700 | the Silk Road; envoys between the Tang and the last Sasanians |
| 2.5 | The comparison brought to 700 CE, with the events where the lanes meet | |

About 4 collections of 100–150 records each, and the comparison.

Done: 2.1 on 2026-11-27 (`library/samples/ancient-iran.json` goes on to 651: the Arsacid kings after 105 CE, the Sasanian house, its office and period, all 36 rulers of the Livius list of Sasanian kings with their reigns – the three who were not Sasanians said so –, Sasan and Pâpak, Mani and Kartir, the Roman emperors of the wars, 9 places and 32 events, from Livius with places from Pleiades; with its Persian; not yet looked at in a browser). Where Livius pages differ on a year (the Romans in Ctesiphon in 164 or 165 and 197 or 198, the Arabs in Ctesiphon in 636 or 637, Nehavand in 641 or 642, the death of Kavad II, the reign of Shahrbaraz, the death of Gordian III) the window of both is written and the summary says so. Left out for want of a page that could be read: Iranica and Britannica refuse automated reading, so the Sasanian administration, Tansar and the Avesta, the Lakhmids, the Hephthalite wars in detail and the parents of Valkaš and Kavad I (Livius contradicts itself) wait for a source; a `portrayalOf` from the kings of the Shahnameh waits for a source that states it. Done: 2.3 on 2026-11-27 (`library/samples/ancient-rome.json` goes on to 641: 74 emperors from Hadrian to Heraclius with their reigns, the houses of the Antonines, the Severans, Constantine, Valentinian and Theodosius, the first tetrarchy, the divided empire in the west to 476, offices for the emperors in the west and the east, Zenobia, 3 places and 28 events, all from Livius with places from Pleiades; with its Persian; not yet looked at in a browser). Left out for want of a Livius page: Libius Severus (461–465) and Zeno (474–491), so the succession in the west and the east has two gaps; Odoacer, Theodoric, Attila and Belisarius have no pages and are named only in summaries. Done: 2.4 on 2026-11-27 (`library/samples/ancient-china.json` goes on to 705: the Later Han emperors from Emperor Shang to Emperor Xian with their births, reigns and deaths from de Crespigny’s chronology, the Three Kingdoms and their founders, the Jin and its founder, the Sixteen Kingdoms, the Northern Wei and Xiaowendi, the Southern Dynasties and Wudi of Liang, the Sui and the Tang with their first emperors, Wuhou and Zhongzong, Xuanzang, Jiankang and 24 events; Britannica read page by page in a browser, the others fetched; with its Persian; not yet looked at in a browser). Where the sources differ – the end of the Three Kingdoms (265 or 280), the Northern Wei (534/535, or unifying the north in 439) – the summary says so. Left out: the emperors between the founders of each house (the Jin after Wudi, the Northern Wei but Xiaowendi, the southern dynasties but Wudi of Liang, the last Sui emperor Gongdi); the Tang after 705. Pass 2.5, done in part on 2026-11-27: the comparison holds every period and event of the three histories that has years – 37 periods and 150 events, Iran to 651, Rome to 641 and China to 705, with the sources and the Persian of their collections. Left out: Awan and Šimaški (no years), a period that begins and ends in the same year, a dynasty with the years of a period already there. All three lanes now reach the seventh century; what is left are the gaps named above. 32 people of the histories have no year at all, because their sources give none.

## Pass 3 – the neighbours

| # | Collection | Why |
|---|---|---|
| 3.1 | Greece to Alexander – the city states, the Persian wars from their side, Athens and Sparta | Marathon, Thermopylae, Salamis and Plataea are already events of Iran: the same identifiers |
| 3.2 | Egypt from the Late Period to the Ptolemies and Cleopatra | Cambyses, Alexander, Cleopatra are already in two collections |
| 3.3 | India: the Mauryas, the Kushans, the Guptas | the Shahnameh's chess and Kalila and Dimna come from India |
| 3.4 | Central Asia and the Silk Road: the Sogdians, the Xiongnu, the Kushans | ties the China and Iran lanes together |
| 3.5 | Armenia between Rome and Iran | Tiridates and the settlement of 63 CE are in two collections already |

About 5 collections of 60–120 records.

Done on 2026-11-28 by [the next content plan](content-plan-next.md), part N: Greece (3.1, carried to the Roman
conquest), Egypt (3.2, from the beginning to the Arab conquest of 641), India (3.3, in part), and two that were not
in this list, Mesopotamia and Anatolia. Done on 2026-11-28 by [the plan of the next goal](plan-next-goal.md), part H: 3.4 Central Asia, 3.5 Armenia and the
Levant.

## Pass 4 – other works

The format of a work and its stories serves any literature. Candidates, one work collection each and then a story
or two of it:

* Nezami's Khamsa – Khosrow and Shirin (the same pair as in the Shahnameh, told again), Layla and Majnun.
* Attar's Conference of the Birds.
* Kalila and Dimna – a book the Shahnameh tells the arrival of.
* The Thousand and One Nights.
* Further away, if the owner wants them: the Iliad and the Odyssey; the Ramayana.

Each needs its own base text that can be read and cited (Ganjoor for the Persian works).

Done on 2026-11-28 by [the plan of the next goal](plan-next-goal.md), parts W and M: Nezami's Khamsa with Khosrow and
Shirin and Layla and Majnun, Kalila and Dimna of Nasrollah Monshi, Attar's Conference of the Birds, Gilgamesh and
Huwawa and the Iliad. Done the same day: the Babylonian Epic of Gilgamesh, the Odyssey, the frame story of the Thousand and One Nights and
the Ramayana.

## Pass 5 – pictures

* **References** to the paintings of the Shahnameh manuscripts that their holders publish – the Shah Tahmasp
  folios at the Aga Khan Museum and the Metropolitan Museum, the Baysonghori pages through Cambridge – each at the
  stage of what it shows (work order, part 6). The rights stay the owner's (D2).
* **The project's own pictures**: maps of the reigns of the poem and of the empires, family trees of the houses,
  timelines – made as diagrams of today, like the pilot's two items.

Done on 2026-11-28 by [the plan of the next goal](plan-next-goal.md), part I: 27 paintings at the Metropolitan Museum
as references, five family diagrams, and the objects of the histories with their holders. The same day: all 251 Shahnama objects of the Met read (121 on the stages), seven Aga Khan Museum folios as references
whose rights wait for D2; the Cambridge Shahnama Project no longer exists online. A first map of the project as well: the places of the history of Iran by their positions. Maps of the other histories and of the reigns of the poem follow the same way.

## Pass 6 – comparisons

* The kings of the Shahnameh's historical part against the Sasanian kings of history (after 2.1). Begun on
  2026-11-28 as links rather than a comparison: 13 of the 29 Sasanian kings of the poem lead to the king of history
  they portray (`portrayalOf`), each on a sentence of the Encyclopaedia Iranica.
* Iran and Rome at war, 53 BCE to 628 CE.
* Thinkers of the same centuries: Confucius, Laozi, the Greek philosophers, as far as sources date them.
* The Silk Road: who reached whom, from Zhang Qian to Gan Ying and beyond.

Done on 2026-11-28: three regional comparisons beside `iran-china-rome` – `near-east`, `mediterranean` and
`asia` ([the review of the new histories](reviews/2026-11-28-new-histories-review.md)). The others – Iran and Rome at war, the Silk Road and the
thinkers – were done by [the plan of the next goal](plan-next-goal.md), part C. What the library holds now is summed up in
[the summary of the content](content-summary.md).

## Development the content needs

These are changes of the software or of a format; the writer of content does not make them (work order, part 1).
Each is a row for the development backlog when the owner wants it.

| What | Seen in |
|---|---|
| A reign known only by its length ("thirty-seven years"), without years | the Roman kings; the reigns of the Shahnameh ("Kayumars thirty years") |
| A picture of a history: a relief, a coin, a bronze as a media reference (`depictedContext` knows only stories and diagrams) – built on 2026-11-26: five kinds of a picture of a history ([format](collection-format.md), "What kind of picture an item is") | the Behistun relief, the Cyrus Cylinder, the terracotta army |
| A check that reads every source of a collection and compares a stored quote with it, kept with the collection – built on 2026-11-26: the command `quotes` ([content guide](content-guide.md)); the quotes and the copies of the sources are kept by the writer, outside the repository | done by hand for this pass; worth a command of the content tool |
| Quantities of a work as dated statements in the generator of the writer (verses, volumes) – the format has it; written by hand on 2026-11-26 | the length of the Shahnameh (50,000 or 60,000 couplets) |
| A relation of a person to the land they come from, in a story ("Sudabeh of Hamavaran") – built on 2026-11-26: the type `nativeOf` | Siavash |
| A chart of a history that leaves out the pictures made today: a family diagram of 2026 stretches the lane of images, and the axis, to the present – built on 2026-12-02 (D-122) | the chart of Iran with the diagrams of the Achaemenid and Sasanian kings ([the goal review](reviews/2026-11-28-goal-review.md)) |

## How long

One collection of a history or a story is a long working session: reading and checking the sources takes most of
it, writing and checking the file the rest. Pass 1 is about ten sessions, pass 2 four or five, pass 3 five, pass 4
and 6 as many as the owner chooses. Pass 0 is the owner's and sets the pace of everything after it: content that is
written faster than it is reviewed waits unreleased.
