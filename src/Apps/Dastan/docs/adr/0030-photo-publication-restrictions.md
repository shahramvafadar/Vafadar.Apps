# 0030. A photograph's publication restrictions outlive the social acts of others, under the lock of the photograph

* Status: Accepted (the purge of an objector's account is an open decision of the owner, see below)
* Date: 2026-11-29
* Origin: review of 2026-11-28, findings F01 and F02 (`docs/reviews`), prompt 01 of the corrective work

## Context

A photograph of a visitor has an owner and an audience (`Scope`), and tags that say whom it shows
(`PhotoTags`). A tag carries two different things: **identification** (the photograph shows this account) and,
when the photograph is shown to everybody, a **publication restriction** – the person has not agreed
(`Everybody` false, D-053) or objects (`Objection`, D-059). A photograph shown to everybody is *held back* –
seen by its owner and the people it names only – while any such restriction stands (`IsHeld`).

The review found two source-level scenarios, reproduced on 2026-11-29 by `PhotoPermissionTests` against
PostgreSQL before the repair (six of nine new tests failed):

1. `Block` deleted every tag of the other account on the photographs of either, objections included. Blocking
   whoever objected, or being blocked by them, or blocking somebody named who had not agreed, made a held
   photograph public at once.
2. `AgreeToEverybody` read the photograph and the tag without a lock. A concurrent `SharePhoto` to private
   (which resets agreements, "an agreement belongs to one showing") could commit first; the agreement was then
   written afterwards and inherited by the next public showing. Likewise `Block` took only the account and pair
   locks, so an objection arriving at the same moment could be deleted by it.

## Decision

1. **Every act that writes a photograph's tags or audience holds the lock `photo:<id>`** for its whole
   decision and write: `SharePhoto`, `TagPhoto`, `UntagPhoto`, `AnswerTag`, `AgreeToEverybody`,
   `ObjectToPhoto`, `WithdrawObjection`, `RemovePhoto` and `Block` (which takes the photo locks of every
   photograph of the two accounts, after `account` and `pair`, in the order of ADR 0022, *before* it decides).
   What such an act reads is therefore what holds when it writes; the second of two acts on a photograph waits
   for the first, then reads its result. No new column, no generation counter: the transition that matters
   (the audience changing under an agreement) always goes through a writer that holds the same lock, so a
   row version would add nothing a lock does not already give.
2. **A block never broadens an audience.** `Block` deletes only tags that restrict nothing: an identification
   tag the person agreed to, or one on a photograph not shown to everybody. A tag that restricts publication
   (`Restricts`: an objection, at any audience; or a person named on a photograph shown to everybody who has
   not agreed) stays – it is that person's word, not something the two "showed together".
3. **While a block stands, the person is not in the audience of a held photograph** (`Asked`): their tag holds
   it back, but neither they nor the owner see the other's photograph through it. Unblocking restores their
   view of what their tag still holds; it restores nothing that the block deleted.
4. **Owners cannot remove a restriction by an ordinary act.** `UntagPhoto` refuses an objection (as before);
   showing the photograph to fewer people resets agreements (one showing) and keeps objections, which hold
   again when it is shown to everybody.

### Writers and readers (inventory of 2026-11-29)

| Writer | Effect on audience / restrictions | Lock |
|---|---|---|
| `AddPhoto` | new photograph, no tags | `account` |
| `SharePhoto` | audience; leaving Public resets every `Everybody` | `photo` |
| `TagPhoto` | adds an identification tag (Proposed; owner's own Approved) | `pair`, `photo` |
| `UntagPhoto` | removes the owner's tag; refuses an objection and a tag the person removed | `photo` |
| `AnswerTag` | Approved / Removed; removing also withdraws `Everybody` | `photo` |
| `AgreeToEverybody` | sets or withdraws `Everybody`; agreeing only while Public | `photo` |
| `ObjectToPhoto` / `WithdrawObjection` | adds/turns a tag into an objection / removes it | `photo` |
| `RemovePhoto` | deletes photograph, tags (cascade) and pictures that used it | `photo` |
| `Block` | ends relationships, circles, trees; deletes only non-restricting tags | `account`, `pair`, `photo` of each |
| `Unblock` | removes the block; restores nothing | none needed (only narrows nothing) |
| Operator restriction (`IsRestricted`) | narrows to the owner only | `restrictions` |
| `Close` | the account counts as closed everywhere it is read | `account` |
| `Purge` | deletes closed accounts; their tags cascade (see the open decision) | none |

Every way a photograph is read – its file and derivatives (`/photo/{id}`), a profile's life (`LifeOf`), a
gallery or album (`AlbumsShown`), recent shares, the owner's list, the lists of who is asked – goes through
`Shown`, which asks `Rule(...).MayOpen` with the current tags before anything is produced.

### Transitions

| From | Act | To | Restriction after |
|---|---|---|---|
| Public, B named, not agreed (held) | A blocks B / B blocks A | held; B not in audience | B's tag stands |
| Public, B objects (held) | either blocks the other | held; B not in audience | objection stands |
| Public, B agreed | either blocks | Public, B not named | none (B had agreed) |
| Private/Circle, B named | either blocks | same audience, B not named | none (nothing was public; reviewed again on 2026-11-29: the owner may untag a person who has not agreed at any time, so a block opens no way the owner did not have – only an objection outlives an untag) |
| Private/Circle, B objects | either blocks | same audience | objection stands for the next Public |
| Public, B agrees ∥ A shares Private | (concurrent) | Private, `Everybody` false | the next Public asks B again |
| Public → Circle → Public with B's agreement | sequential | held again | B is asked again |
| Any, block in force | Unblock | B sees again what B's tag holds | nothing deleted comes back |

## Open decision of the owner: an objector's account is purged

`Purge` deletes a closed account 30 days after closing (or at once on request, Article 17 GDPR), and its tags
go with it by cascade – objections included. A photograph held back only by that objection becomes public
again. The test `A_closed_account_objects_to_nothing_and_its_objection_goes_with_it` states this as current
behaviour. Choosing otherwise is a decision about retention of personal data, not a bug fix, so it is not
changed here. Alternatives:

* **A – keep as is.** Erasure is complete; the photograph returns to the audience its owner chose. A person
  who wants the restriction must keep the account open.
* **B (recommended) – withdraw instead of release.** When a purge removes a standing objection on a public
  photograph, the photograph's audience is lowered to its owner only, without keeping any trace of who
  objected; the owner is told that a photograph was withdrawn and may show it again by an explicit act. No
  personal data is retained; the owner's later act is deliberate. Needs one step in `Purge` (no schema
  change) and a notice text in six languages.
* **C – keep an anonymous restriction.** Replace the objector by an anonymous marker that holds the photograph
  back until the owner lowers or removes it. Retains a fact derived from a deleted person; needs a schema
  change and a retention statement in the privacy matrix.

It does not block a release of anonymous public reading. It blocks a release of account-enabled photo sharing
only if the owner wants B or C.

## Consequences

* Blocking and objections now meet the invariant "no social act of another person broadens an audience".
* A blocked person may still withdraw their own objection (it needs no view of the photograph).
* `Block` takes one advisory lock per photograph of the two accounts (at most 2 × 200).
* Tests: `PhotoPermissionTests` (sequential, both block directions, unblock, Public→Circle→Public, and three
  concurrent orders with barriers on independent connections); the existing `BlockingTests`,
  `PhotoAgreementTests`, `PhotoObjectionTests` and `TogetherTests` still pass.
