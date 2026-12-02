# What the owner is asked to deliver – and how

Everything the project still needs from the owner that is information, a file or a decision – not code. Each
request has a number (`R01` …). The number is the key: a file, a folder or a message that carries it is matched to
its request without guessing, however many files arrive. Written on 2026-11-30 on the owner's request; a request
that is answered is marked here with the day, not deleted.

## How to deliver

* **Files** go into the folder `.local/inbox/` at the root of the repository (`E:\_eBooks\Sample\.local\inbox\`),
  one folder per request: `.local/inbox/R01/`, `.local/inbox/R03/` … The folder `.local` is never committed, so
  files whose rights are not settled and private documents stay on the machine.
* **The name of a file** begins with what the request names for it. Where a list names every file – the pictures –
  the name is given in the list, column "file name to give it": the identifier of the record, such as
  `media-met-451411.jpg`. Where it does not, the name is `R<number>-<short name>.<ending>`, for example
  `R03-major-cook-chapter-09.pdf`. Letters, digits and hyphens only; no spaces.
* **Text** – addresses, corrections, answers – goes either into the chat, beginning with the number of the request
  ("R06-2: …"), or into a file of the request's folder as described there.
* **Secrets** – keys, passwords, client secrets – are never sent in the chat or put into the inbox. The owner
  enters them where the request says, and writes in the chat only "R04-1 done".
* When a request is delivered, a line in the chat is enough ("R01 is in the inbox"); the files are then taken from
  there, checked against the list, and every one that does not match its list is named.

## R01 – The 121 pictures of the Metropolitan Museum (CC0)

The list is [`R01-museum-images.csv`](R01-museum-images.csv): collection, record, what the picture shows, the
museum's page and the address of the image file. Their rights are checked (Public Domain, CC0); only the files are
missing, so the pages show a catalogue record and a link instead of the picture.

* **Either** the owner allows the download in one sentence ("R01: download the 121 images") – then the files are
  fetched from the addresses of the list, nothing else.
* **Or** the owner downloads each file from its museum page (the button "Download" there, the largest size) and
  saves it as `.local/inbox/R01/<file name of the list>`, for example `.local/inbox/R01/media-met-451411.jpg`.

Afterwards each picture is sized for the site and gets a written description of what it shows (now a placeholder
"pending image review"); then the collections are published as their next revision.

## R02 – Eight pictures whose permission is not established

The list is [`R02-images-without-permission.csv`](R02-images-without-permission.csv): seven folios of the Aga Khan
Museum, published there under CC BY-NC 4.0 (not commercial use only), and one of the University of Michigan
Museum of Art. They stay references with a link until the owner decides (decision D2 of the open problems):

* `R02-1`: may pictures under CC BY-NC be shown on the site? (Yes / no / only with a written permission.)
* If a museum gives a permission: its letter or mail as `.local/inbox/R02/<media id>.permission.pdf` (or `.eml`),
  and the picture, if it sends one, as `.local/inbox/R02/<media id>.jpg`.

## R03 – Texts that could not be read here

Sources that relations of the histories wait for ([open problems](../reviews/2026-11-29-open-problems.md),
"Sources that could not be read"). Only what the owner may legally use:

| Name of the file | What |
|---|---|
| `R03-major-cook-chapter-09.pdf`, `-10`, `-11` | Major and Cook, *Ancient China*, the open chapters 9–11 at Taylor & Francis (`api.taylorfrancis.com`) – or the sentence "R03: download the three chapters" |
| `R03-book-of-han-<emperor>.txt` | The annals of the Han emperors in the Book of Han, if a readable copy is at hand (one file per emperor) |
| `R03-ocd-<entry>.pdf` | Entries of the Oxford Classical Dictionary, if the owner has access |
| `R03-gilgamesh-standard.pdf` | An open translation of the Standard Babylonian Epic of Gilgamesh (the collection now follows the Sumerian poem only) |
| `R03-eno-<title>.pdf` | Robert Eno's open readers on early China, if a copy is at hand |

## R04 – Keys and accounts the owner enters personally

Never sent; entered by the owner, then "R04-n done" in the chat.

| | What | Where it is entered |
|---|---|---|
| `R04-1` | The Syncfusion licence key, for the control that draws the graphs (without it the control puts a notice over the page) | the setting `Dastan__Syncfusion__Key` of the host, see [operations](../operations.md); locally the git-ignored `Directory.Secrets.props` |
| `R04-2` | Sign-in through Google: client id and client secret of an OAuth client of the owner's Google account | the settings of the host, `Dastan__SignIn__Google__ClientId` and `…__ClientSecret`, see [operations](../operations.md) |
| `R04-3` | Sign-in through Microsoft: the same for an app registration in Microsoft Entra | `Dastan__SignIn__Microsoft__ClientId` and `…__ClientSecret` |
| `R04-4` | The mail sender (SMTP): host, port, user, password of the sending service | `Dastan__Mail__Host` and the other mail settings of [operations](../operations.md) |

## R05 – The operator, for the imprint and the privacy notice

The settings of [before publication](../legal/before-publication.md), section 1. Delivered as
`.local/inbox/R05/R05-operator.txt`, one line per setting, `name = value`:

```text
Dastan__Operator__Street = …
Dastan__Operator__Town = …
Dastan__Operator__Country = …
Dastan__Operator__Phone = …          (may be left out)
Dastan__Operator__Host = …           (the company whose machines the site runs on, with its address)
Dastan__Operator__Network = …        (for example Cloudflare, if used)
Dastan__Operator__Mailer = …         (the company that sends the mail, with its address)
Dastan__Operator__Authority = …      (the data protection authority of the owner's Land, with its address)
```

## R06 – Decisions (answered in the chat: "R06-3: …")

| | Question | Recommendation |
|---|---|---|
| `R06-1` | When an account that objected to a photograph is purged for good, what happens to the photograph? | The photograph is withdrawn with the purge, so the objection outlives the account |
| `R06-2` | The chart of a history reaches to 2026 because a map drawn today stands in its lane of images. Leave drawings made today out of that lane? | Leave them out of the chart; they stay in the gallery |
| `R06-3` | A lane of placements in the comparisons (K3): figures of legend placed beside the histories, drawn so that they cannot be read as history | Yes, after R01, as its own lane with its own heading |
| `R06-4` | The family tree of the owner (B9): build it, with whose data? | Only when the owner gives the data; a person who lives is asked first |
| `R06-5` | The host: where the site runs | A provider in Germany or the EU; the choice decides R05 |
| `R06-6` | The restore drill on that host (backup of database, photographs and keys, restored on a fresh machine) | Run it once before the site is public |
| `R06-7` | The user test with five people ([protocol](../user-test.md)): who, and when | Five readers who do not know the project, one at a time |

## R07 – The Persian, read by the owner

The Persian of the library is a draft that has not been read by a reader whose language it is. Corrections are
delivered as `.local/inbox/R07/R07-persian-corrections.csv` with the columns
`collection, record, field, now, corrected` – for example
`ford-motor-company, subject-ford-motor-company, label, …, …`. When the record identifier is not known, the address of
the page is enough.

## R08 – Corrections of the content

The same form for any other fact the owner finds wrong or incomplete: `.local/inbox/R08/R08-content-corrections.csv`
with `collection, record, field, now, corrected, source` – a source (an address or a book with its page) for every
correction, since a statement of the site rests on its source.

## R10 – Pictures of Dastan's own for the wide heads

The owner does not want museum paintings as wide heads (2026-12-02): each of the ten persons gets a picture made for
Dastan, inspired by the tradition but no copy of a found picture. [R10-wide-head-pictures.md](R10-wide-head-pictures.md)
describes each person and what the picture shows; [R10-prompts.md](R10-prompts.md) has the complete prompt of each,
with size, composition and the settings of the tools. The owner makes these ten with a tool for images, as a sample
(2026-12-02), and puts them into `.local/inbox/R10/`; the museum paintings stay their heads until then. Every other
person has no picture of its own and the ordinary head until one is made for it (D-117).

## Answered

* **R09** (2026-12-02): the owner chose all ten persons of [R09-wide-heads.csv](R09-wide-heads.csv). Each has its
  painting as the picture of its profile and as its wide head, with the band of the list; the eight collections are
  published as their next revision. The paper of the folio still shows at the sides of most heads; a picture cut to
  its painting is a further step, not yet asked for. Decision D-116.
* **R01** (2026-11-30): the owner allowed the download. All 121 files were fetched from the addresses of the
  list and taken in; 120 paintings are described and shown. One record is a folio of text without a painting
  (`media-met-699516`) and stays a reference. The originals lie in `.local/inbox/R01/`. Decision D-107.
