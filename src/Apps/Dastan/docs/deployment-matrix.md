# Deployment matrix (2026-11-29)

Five ways the program is run, derived from `Program.cs`, the settings of [operations.md](operations.md) and the
Compose files – no new hosting platform. Secrets are named, never written: each is set in the environment of the
server (or a file only the server reads) by the owner. "–" means not used in that mode.

| | 1. Anonymous public reading | 2. Local / invited demonstration | 3. Accounts (private and family use) | 4. Editorial work | 5. Provider sign-in and mail |
|---|---|---|---|---|---|
| Program | site (`Dockerfile`) | site | site | tool of the editors (`Dockerfile.studio`, [operations-studio.md](operations-studio.md)) and the command `Vafadar.Dastan.Content` | site, added to 3 |
| Content | a published revision mounted read-only, or `Dastan__Published=true` with released revisions in the database | `Dastan__Audience=LocalDemonstration` may show drafts – never on an address everybody reaches | as 1 | the editors' store (`Studio__Store`) | as 3 |
| Required settings | `Dastan__Content` or `Dastan__Published` + `Dastan__Database`; `Dastan__TrustedProxies__*` behind a proxy; `Dastan__Operator__*` for the legal pages | `Dastan__Audience`, `Dastan__Content` | 1 + `Dastan__Database`, `Dastan__Photos`, `Dastan__Keys`; `Dastan__InvitationOnly` for a closed trial | `Studio__Store`, the editors' accounts (`store editor`) | 3 + `Dastan__SignIn__Google__ClientId/Secret`, `…Microsoft…`, `Dastan__Mail__Host/Port/Security/User/Password/From`, `Dastan__Operator__Site` (links in mail) |
| Secrets | `Dastan__Syncfusion__Key` (readable in pages by design) | same | 1 + the database password inside `Dastan__Database` | the store's database password; editors' passwords are typed | 3 + provider client secrets, SMTP password |
| Writable stores | none (`/tmp`) | none | PostgreSQL schemas `identity`, `personal`, `delivery`; the photo folder; the key folder | PostgreSQL schemas `editorial`, `published` | as 3; outbox in `delivery."Mail"` |
| Read-only | content, image | content | content | samples folder for media | as 3 |
| Database role | `dastan_site` when published from the database | – | `dastan_site` (`database grant site`) | `dastan_tool` (`database grant tool`) | `dastan_site` |
| Origin / proxy | HTTPS at the proxy; the site trusts only `Dastan__TrustedProxies__*`; HSTS and `Secure` cookies only through a trusted proxy | `127.0.0.1` only (Compose ports) | as 1; forms of accounts refuse plain HTTP | as 1, a separate address | redirect addresses `https://<site>/signin-google`, `/signin-microsoft` registered at the providers |
| Health | `/health` (alive = readers are served) | same | `/health` for routing; `/health/ready` for alerting on writes | the tool's own `/health` | as 3; mail backlog via the operator's `mail` command |
| Initialization | none; the site reads the collection when it starts and stops on a bad one | none | `database migrate` before start; first account, then `InvitationOnly` | `database migrate`; `store editor add` | as 3; provider clients and sender domain by the owner |
| Backup | the image tag and the revision number | – | database + photos + keys together ([operations.md](operations.md), "Backing up") | the same database dump | as 3 |
| Tried | locally (Compose `site`) | locally | trial container locally; restore drill in the test container | locally | **not tried**: no real provider client, no sender domain |

External gates: a host and an address, a certificate, real provider clients, an SMTP sender domain with its
records, and the Syncfusion key in the server's environment – all owner actions
([release candidate](reviews/2026-11-29-release-candidate.md)).
