# 0032. What the service worker keeps belongs to a generation of the visitor's state

* Status: Accepted
* Date: 2026-11-29
* Origin: review of 2026-11-28, finding F10 (a stale reading-state risk; no leak of private pages was found)
* Extends: [ADR 0007](0007-installable-app.md) (the installable app) and D-064 (pages read before)

## Context

The worker kept public pages marked `Dastan-Keep: page` in one cache `dastan-read-1`, and the images of a
collection under `/media/` whenever they were answered. A form of `/preferences/` deleted that cache. An answer
that was on its way when the state changed – a page of another tab, an image – arrived afterwards and was put
into the cache again, made for the state before: the reading position before it was lowered, or the visitor
before signing in. `OfflineEpochBrowserTests` reproduced both on 2026-11-29 (page and image kept after the
change) by holding the answer at the door of the site until the test had changed the reading position.

## Decision

1. **A generation.** The state the kept pages belong to has a random generation, stored in the cache
   `dastan-state` under `/service-worker/generation`. The pages of a generation lie in `dastan-read-<generation>`;
   only the current one is read, for a page without a connection and for the list of kept pages.
2. **Every change of state begins a new one.** A request to `/preferences/` passes the worker: it writes a new
   generation before the request and again when it is answered, and removes the caches of every other
   generation. This covers the reading position, the language, signing in and out, and the agreement to keep
   pages. The button that forgets kept pages writes a new generation first, then removes them. Turning keeping
   off removes the worker and every `dastan-` cache (as before); a worker that finds no generation begins one.
3. **An answer is kept only in the generation it was asked in.** The worker notes the generation when the
   request leaves and keeps the answer only when that is still the current one when it arrives; when the
   generation changes while it is written, that cache is removed. A copy that slips in at the same moment lies
   in a cache no page reads.
4. **Images need the site's word, like pages.** The site marks an image of a collection `Dastan-Keep: file`
   only after the route of the media asked the projection, for a visitor who is not signed in and agreed to
   keeping pages (`KeptOffline`). The worker keeps no image of a collection without it. Styles, scripts and
   fonts are files of the site, not of a visitor's state, and are kept as before, within the generation.
5. **Releases.** A new worker keeps the current generation and its pages; it removes old shells as before.

Pages of an account, of a person, of a tree, photographs of visitors (`/photo/`), searches and forms are never
marked and never kept. What a device already downloaded, or what another program saved, cannot be removed by
the site; the page of kept pages says what this device keeps and lets the visitor forget it.

## Consequences

* A delayed answer can no longer restore the state before a change; a page read after the change is kept.
* Every form of the preferences passes the worker on its way (network-first, unchanged otherwise).
* Tests: `OfflineEpochBrowserTests` (a page and an image held across a change of the reading position in
  another tab, and that pages of an account and photographs are never kept) in Chromium, Firefox and WebKit;
  `KeptOfflineTests` for the server's marks; `InstalledAppTests` and `WorkerUpdateTests` updated for the cache
  `dastan-state`.
