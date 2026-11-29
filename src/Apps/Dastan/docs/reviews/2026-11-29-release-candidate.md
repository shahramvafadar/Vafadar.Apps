# Release candidate and owner actions – 2026-11-29

What would become public if the owner and the editors decided to release, what it rests on, and what only the
owner can do. When written, nothing was released. **Later the same day the owner released the whole library as
revision 1 (D-104, [`published/`](../../published/README.md)) – more than the smallest set proposed below.** Actions 2
and 3 are settled by that decision; the kinds were corrected after a second review (two kinds of deep time added).
No host exists, so nothing is deployed.

## The candidate

* **Program:** `main` after the merge of `feature/dastan-photo-consent` (commit named in the merge). Changes:
  ADR 0030–0033, the curated start and library page, the reader's explicit way on, cross-collection pictures,
  comparisons offered by explicit lane reference, the picker tray, bounded site search, readiness, the evidence
  manifest. Status per area: [status.md](../status.md).
* **Content proposed for a first release** (the smallest set that makes the three journeys work):
  * *Rostam and Sohrab* – 5 stages, 30 steps, three trails; stable introductions reviewed for early disclosure.
  * *Iran–China–Rome* comparison with the regional collections of Iran, China and Rome it names, and the focused
    question of [journeys.md](../journeys.md).
  * Pictures: the project's own drawings that the collections already deliver; museum images only after their
    files are fetched (see below).
* **Evidence:** `library/evidence/*.evidence.json` – for the proposed set, the editors see every claim with its
  hash, its sources and whether a quotation matched; nothing is reviewed yet.
* **Localized copy:** English and Persian for every changed page; Persian texts of the collections are drafts.
* **Views:** screenshots of the changed pages in both languages at 375 and 1280 px were taken with
  `ReviewScreenshots` into `artifacts/dastan-review-2026-11-29` (not committed).
* **Questions still open:** the list "For the editors" in [the spoiler review](2026-11-29-spoiler-review.md); the
  nine new kinds of the Ford collection; the purge decision below.

## What was verified, and what was not

* Passed locally on 2026-11-29: People tests, Web tests, Data and Core tests, the browser suite in Chromium,
  Firefox and WebKit (functional tests), the restore drill, the content check of the whole library (exit 0).
* Measured, not enforced: the timing budgets of the browser suite. On this machine, while builds and other work
  ran beside them, three timing tests exceeded their budgets (a drawing usable after 5.7 s against 5 s; one step
  among 100 people in 410 ms against 300 ms); CI records them (`DASTAN_BUDGETS=record`). No budget is made a gate
  until quiet, repeated runs on the CI machine support a number.
* Not run: the five-person user test; a restore on a server; real provider sign-in; real mail delivery;
  withdrawal of one collection among several on a database-published site.

## Owner actions (each with its reason)

1. **Decide the purge of an objector's account** (ADR 0030): keep as is, withdraw the photograph on purge
   (recommended), or keep an anonymous restriction. Reason: it is a decision about personal data, not a bug.
2. **Approve or correct the nine new kinds** added with the Ford collection (`library/kinds.json`). Reason: the
   list of kinds is the editors'.
3. **Review the proposed release set as an editor** – the stable introductions, the trails, the comparison
   references – and publish a revision only if satisfied. Reason: only the editors review and release.
4. **Decide whether to fetch the 121 CC0 museum images** into the content (several megabytes each) or to keep
   them as references for now. Reason: repository/storage size and a download from an outside source.
5. **Enter the Syncfusion key** in the server's environment (`Dastan__Syncfusion__Key`). Reason: without it the
   vendor's licence notice covers the graph; the key is the owner's and is never written into the repository.
6. **Register provider clients and a mail sender** when accounts go online: Google and Microsoft clients with
   their redirect addresses, and an SMTP sender domain with its records. Reason: they need the owner's accounts.
7. **Run the user test** with five people ([user-test.md](../user-test.md), now six tasks) and write down what
   happened. Reason: no automated test replaces it.
8. **Choose a host, an address and a certificate**, and run the backup and restore once on that server. Reason:
   spending and accounts are the owner's; the drill so far ran only in the test container.
