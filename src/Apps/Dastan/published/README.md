# The released library – revision 1 (2026-11-29) and its corrections

This folder is a content folder of published revisions ([ADR 0009](../docs/adr/0009-published-revision.md)): what a
public site is given. The owner released everything the library held on 2026-11-29 (decision D-104):

```
samples/        revision 1 of each of the 51 collections, with its reviewed Persian beside it
comparisons/    the 7 comparisons, approved for the public, with their Persian
media/          the files of the project's own pictures and video
kinds.json      the list of kinds, and kinds.fa.json its Persian
```

* Every statement was marked reviewed by the owner's decision, not read against its sources one by one; each
  record of a review says so. The evidence of the claims is in `library/evidence`.
* Of the media, the project's own drawings and video are shown to everybody, and since 2026-11-30 120 paintings
  of the Metropolitan Museum (CC0, D-107). The eight other museum images are records
  with a link to their holder: their files are not fetched and their rights are not established for showing.
* The files here are written by the `revision` command and are never edited by hand. A correction is made in
  `library/`, reviewed, and published as revision 2 with `--previous` pointing to the file here
  ([content guide](../docs/content-guide.md), "For the editors: publishing a revision").
* Revision 2 (2026-11-30) of 22 collections: Ford Motor Company with the history of its headquarters (D-106), and
  twenty-one collections whose captions of pictures had the first letter of a name in lower case. The others are
  revision 1.
* The next revision (2026-12-02) of eight Shahnameh collections gives ten persons their painting as a wide head, on
  the owner's answer to R09 (D-116).
* The next revision (2026-12-02) of nine collections, with their translations and four comparisons: titles are
  short names; what they explained stands in the summary (D-119).
* The next revision (2026-12-02) of nineteen collections, with their translations: a name a telling mentions is shown
  from the stage that first names it (D-121).
* The next revision (2026-12-02) of eight Shahnameh collections: the ten wide heads show Dastan's own pictures, whose
  files lie in `media/` (D-123).
* The next revision (2026-12-02) of three collections takes out other names that repeated the title; the captions of
  the ten pictures in Persian name the site as Dastan (D-124).
* The next revision (2026-12-02) of 29 collections and the Persian of two more: the full tellings read against their
  sources and corrected, a few summaries and titles, the geological chart of 2026/06 for the end of the Cretaceous,
  and 18 new kinds (plan of the whole content, phase 1; decision L5 – published without being read statement by
  statement).
* The next revision (2026-12-03) of the eleven histories, completed from further sources, and revision 1 of the
  new collections of the Shahnameh and of the Persian works after Ferdowsi (plan of the whole content, phases 3–4;
  decision L5 – published without being read statement by statement).
* Look at it as the public gets it:

  ```powershell
  dotnet run --project src/Apps/Dastan/Vafadar.Dastan.Web --launch-profile release   # http://localhost:5230
  ```

  The profile runs in the Development environment, so that the style sheets are served, with the audience of the
  public. A faithful look is the published output run in Production ([operations](../docs/operations.md)).
* `ReleaseSiteTests` starts a site in the settings of the public on this folder and opens every collection and
  comparison in both languages.
