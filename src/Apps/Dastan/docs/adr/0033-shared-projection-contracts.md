# 0033. Shared contracts of the projection: staged text, reading state, media ownership, claims, identity, navigation

* Status: Accepted
* Date: 2026-11-29
* Origin: review of 2026-11-28 (F04, F07, F08, F09, F11), stage 2 of the corrective work. The visitor interface
  (prompt 02) and the editorial work (prompt 03) both build on these contracts; neither changes one without
  changing this record.

Each contract names what exists already, what is added, and who owns it. "Owner" is the part of the code that
decides; every other part consumes its answer and never decides again.

## 1. Staged text

**Contract.** The `summary` of a record is its *stable introduction*: true and safe at the record's own
`spoilerLevel`, as the format already demands ("as far as the stage of the entity tells"). Everything a later
stage discloses is stated in a level-gated record: a fact or dated statement with its own `spoilerLevel`, a name
with a level, a relation, an event. The projection already drops those until the boundary (`Projection`), so
every surface that shows an entity – profile, card, search excerpt, inspector, recommendation, metadata
(`og:description`), JSON of the browser, the kept offline copy – shows only what the boundary allows, without a
filter of its own and without hiding text in the browser.

**No new field.** A staged summary field was considered and rejected: the level-gated records already carry
later disclosures with sources and review state, and a second prose channel would duplicate them without
evidence. A useful profile is never hidden because its biography contains an ending; the ending moves into the
record that tells it.

**Owner.** Content: the editors (prompt 03) keep summaries stable; `content check` cannot judge prose, so the
stable-introduction rule is enforced by editorial reading and by regression tests of known endings
(`StagedTextTests`). Code: `Projection` alone decides visibility.

## 2. Reading state

**Contract.** Two different things, never derived from each other:

* the *reading boundary* (`ReadingPreference`, D-016): how far the visitor allowed the site to tell. It changes
  only by an explicit act – the reading control or the explicit "go on to the next part" of the reader, both a
  `POST /preferences/reading`. Signed in it is the account's; otherwise the device's cookie.
* the *position* in a story: the step in the address (`?step=N`). It is a destination, not a permission. A step
  beyond the boundary, a removed or invalid step, or a shared address with a later step is answered with the
  last step the visitor may read and the explicit way on – never with the later step.

Scrolling, prefetching, opening a profile or another device never moves the boundary.

**Owner.** `Visitor`/`ReadingPreference` and the story page (prompt 02).

## 3. Media ownership

**Contract.** A picture is identified by its owning collection and its media identifier – the pair the route
`/media/{collection}/{id}/file` already uses. A card or profile picture of an entity of another collection is
resolved through *that* collection's projection at the visitor's boundary for that collection
(`MediaRef(Collection, MediaId)`), and delivered only through the checked media route. A `MediaReference` (an
item that may not be shown) is never turned into an image; it stays a link to the holder. Two collections may
use the same local media identifier for different items.

**Owner.** `DastanLibrary` resolves a `MediaRef` to what a visitor may see; shared components (`NodeCard`,
`ProfilePicture`, the cards of Discover) take the owning collection explicitly (prompt 02).

## 4. Claims and evidence

**Contract.** An independently reviewable claim has a stable identity that does not depend on array order:

| Claim | Identity |
|---|---|
| entity summary | `{dataset}/entity/{entityId}/summary` |
| fact | `{dataset}/entity/{entityId}/fact/{fact}` (+ `#{n}` for the n-th fact of the same name) |
| dated statement | `{dataset}/entity/{entityId}/dated/{key}` |
| relation | `{dataset}/relation/{relationId}` |
| event | `{dataset}/event/{eventId}` |
| comparison item | `{comparison}/item/{key}` |

A JSON pointer may locate it; it is not its identity. The *claim hash* is the SHA-256 of the normalized asserted
content (the text, value or time, the participants and the type – not review state, not sources), so changing a
claim changes its hash, and an approval or evidence entry bound to the old hash becomes *stale*. The manifest
lies beside the collection, never inside it, and records the candidate file's hash separately: nothing hashes
itself. Evidence has a *support type* (quotation, table, inscription, museum record, structured data, editorial
inference) and a review state; a matching sentence is not by itself support for a date or relation.

Reports keep four separate states: format and references; quotation/structured matching; coverage (missing,
stale, disputed, inaccessible); semantic review and publication readiness.

**Owner.** `Vafadar.Dastan.Data` (claims, hashing, manifest reader) and the content tool (prompt 03).

## 5. Entity identity

**Contract (unchanged, restated).** Entities are collection-scoped. Two records are connected only by a sourced
`portrayalOf` relation, a collection `correspondence`, or an exact shared identifier (`identifiers` with
`match: exact`) – never by a matching label or a raw local identifier. A narrative character and a historical
person stay two entities.

## 6. Navigation and discovery reads

**Contract.** Shareable addresses carry what is looked at (collection, entity, step, range, lanes, selection,
filters) and never credentials, tokens or private profile data. A page reached by Back shows the same state.
Discovery reads are bounded: a stable order, a page size, and a continuation; visibility and blocking are
applied before anything is counted, faceted or paged.

**Owner.** The pages and `Vafadar.Dastan.People` for private search (prompt 02).

## Ownership of files

| Area | Files | Owner |
|---|---|---|
| projection, reading, media resolution | `Projection.cs`, `Visitor.cs`, `DastanLibrary`, shared components | prompt 02 |
| summaries, facts, events, media records, threads | `library/**` | prompt 03 |
| claim identity, hashing, manifest, coverage | `Vafadar.Dastan.Data/Evidence*`, content tool | prompt 03 |

## Compatibility

No format version changes: §1, §2, §5 use existing fields; §3 adds code only; §4 adds a manifest file beside the
collections, which the site does not read.
