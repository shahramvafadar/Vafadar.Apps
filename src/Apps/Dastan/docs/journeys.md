# Visitor journeys – current state (2026-11-29)

The three public journeys and the private one that the review of 2026-11-28 asked to work together (prompts 02 and
03). Each names its entry, its steps, what keeps it safe and what is still open. "Works" means implemented and
covered by automated tests at the commit named in the status record; looking at it with people is the user test
([user-test.md](user-test.md)), which has not been run.

## 1. Discover a story, meet its characters, continue safely

* **Entry.** The start offers three ways in; the first is a story to read from its first step
  (`{story}/story?step=1#reading`), with its stable introduction (ADR 0033 §1).
* **Reading.** One step at a time; at the last step the reader may read, "Go on to the next part" moves the
  reading boundary by one stage – an explicit `POST /preferences/reading` – and returns to the next step. A step in
  an address beyond the boundary shows the last readable step and says so (ADR 0033 §2). Opening a character or a
  profile, scrolling, or Back never move the boundary.
* **Continuation.** Rostam and Sohrab has three trails (threads) of seven or eight stops, each answering one
  question; every note is safe at the stage of its stop.
* **Safety.** 35 staged stories were reviewed for early disclosures in both languages (review record
  `reviews/2026-11-29-spoiler-review.md`); `StagedTextTests` hold four known endings against page, description,
  browser data and search.
* **Open.** Trails for the other stories; a "next thread" offered at the end of a reading.

## 2. What happened elsewhere at the same time

* **Entry.** The second way in of the start, and the comparisons a collection names (a collection page offers
  only the comparisons whose lanes name it).
* **A focused question for Iran–China–Rome: did the three know of each other?** Start at
  `compare/iran-china-rome?from=-200&to=700`. Documented contact, each a sourced item of the comparison:
  Zhang Qian's journey west; the battle of Carrhae (Rome and Parthia); Gan Ying's journey toward Da Qin; the men
  who called themselves Roman envoys at the Han court in 166; the Sui and Khusrau II exchanging embassies; Yazdgard
  III's embassy to the Tang in 638. Everything else on the chart only happened at the same time: standing side by
  side is not a relation, and the chart says so. A narrative order is never placed on calendar years;
  hypothetical placements have their own lane.
* **Choosing one's own.** The picker keeps what is chosen in a tray while the list is narrowed (aliases count),
  with removal and the limit of eight said aloud.
* **Open.** The questions are written here, not yet offered by the page itself.

## 3. Follow an image into its connected world

* **Entry.** The third way in of the start: the first picture of the library this visitor may see, leading to
  its collection's gallery.
* **Ownership.** A card or profile picture of another collection is resolved through that collection's
  projection and served by its checked media route (ADR 0033 §3).
* **Open.** 121 museum images with verified CC0 metadata have no local files yet and are not delivered
  (`reviews/2026-11-29-media-rights-inventory.md`); the image journey therefore mostly shows the project's own
  drawings until the files are fetched.

## 4. The private journey

Invite, a mutually accepted relationship, a profile and a tree, a shared photograph, tag approval, objection and
revocation are unchanged in design. What changed on 2026-11-29: blocking never shows a photograph to more people,
agreements belong to one showing even when acts arrive together (ADR 0030), and adding a provider to an account
is bound to that account (ADR 0031). The existing account and family-tree browser journeys pass.
