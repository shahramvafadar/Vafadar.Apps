# Dastan – status (2026-11-29)

One table, six states kept apart (prompt 04 of the review of 2026-11-28). No row is "done" as a whole: a row is
as far as its weakest state. *Implemented* means in the code on `main`; *verified* means automated tests passed at
the commit named below; *looked at* means a person or the review screenshots looked; *content reviewed* and
*released* are the editors' acts; *operationally ready* means it can be run as the operations guide says.

Verified at the branch `feature/dastan-photo-consent` merged into `main` on 2026-11-29 (see the release candidate
record for the commit). Local runs on 2026-11-29: Core 492, Data 626, People 342, Store 150, Studio 198, Web 1,164 (with the
restore drill) – all passed; browser 427 per engine: Chromium 427 passed, Firefox 424 passed and 3 skipped, WebKit
426 passed and 1 skipped (the documented cases where an engine cannot be put offline for a service worker);
timing budgets recorded, not enforced. CI on `main` is checked once after the merge.

| Area | Implemented | Verified | Looked at | Content reviewed | Operationally ready | Released |
|---|---|---|---|---|---|---|
| Photo consent across blocks and concurrent acts (F01, F02, ADR 0030) | yes | yes – PostgreSQL, barriers | – | – | yes | no |
| Purge of an objector's account | as before | yes (current behaviour) | – | – | owner decision open | no |
| External sign-in bound to intent (F03, ADR 0031) | yes | yes – staged provider | – | – | needs real provider clients (owner) | no |
| Offline cache generations (F10, ADR 0032) | yes | yes – three engines | – | – | yes | no |
| 375 px library timeline (F05) | yes | yes – 320/360/375/390 px, both languages | screenshots | – | yes | no |
| Shared projection contracts (ADR 0033) | yes | yes | – | – | – | – |
| Stable introductions in 35 stories (F04) | yes | known endings (`StagedTextTests`) | – | released by decision D-104, not read statement by statement | – | yes – revision 1 |
| Curated start and library page (F08) | yes | yes | screenshots | – | yes | no |
| Reader: explicit way on, later step answered | yes | yes | screenshots | – | yes | no |
| Cross-collection pictures (F07) | yes | yes | – | – | yes | no |
| Comparisons offered by explicit lane reference | yes | yes | – | released by decision D-104, not read statement by statement | yes | yes – revision 1 |
| Picker tray, alias narrowing | yes | yes – three engines | screenshots | – | yes | no |
| Bounded site search (F11, part) | yes | yes | – | – | yes | no |
| Institution search paging (F11, part) | yes – one row per term, stable order, 20 a page, circles read at once | yes | – | – | yes | no |
| Evidence manifest, four states (F09) | yes | yes | – | 0 of 11,857 claims reviewed | – | – |
| Trails of Rostam and Sohrab | content | checker | – | released by decision D-104, not read statement by statement | – | yes – revision 1 |
| Ford Motor Company 1903–1927 | content | checker, 53 quotes matched, second review | – | released by decision D-104, not read statement by statement | – | yes – revision 1 |
| End of the Cretaceous (deep time) | content | checker, 20 quotes matched, second review | – | released by decision D-104, not read statement by statement | – | yes – revision 1 |
| Museum images (121 CC0) | records only | – | – | rights metadata verified | files not fetched | no |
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
