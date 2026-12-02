# 0034. Assistance in the tool of the editors: proposals from Claude, pictures from OpenAI, nothing kept without an editor

* Status: Accepted
* Date: 2026-12-02
* Origin: the owner's request of 2026-12-02 (D-125): make pictures through the API of OpenAI, and use Claude
  inside the tool to write and check content, with a prompt the editor can change, a proposal that replaces the
  text only when accepted, and settings for the keys and for which service each task uses. The API of each
  service is meant, not a command-line tool.

## Decision

**Where.** In the tool of the editors (`Vafadar.Dastan.Studio`) only. The site has no assistance, calls no service
and shows nothing a service wrote that an editor did not accept and publish.

**Tasks.** `AssistantTasks` names six: four text tasks – *review against the sources*, *Persian text*, *title and
summary by the rules* (D-119), *telling of a step* –, *picture* and *text alternative of a picture*. Each has a
service, a model and a prompt it starts with; the settings change all three, and an editor changes the prompt
before sending. Text tasks and the description use Claude (`claude-opus-5-5`, adaptive thinking) through the
official Anthropic client; pictures use `gpt-image-2.6-sunburst` through the Images API of OpenAI, called with
`HttpClient` because the .NET client of OpenAI does not yet name the options of these models. A text task may be
set to OpenAI too (Responses API); the picture task only to OpenAI.

**What is sent.** The prompt, then the field as it is, the record as the collection writes it, its Persian texts,
the saved texts of its sources (`Studio:Sources/<collection>/<source>.txt`, at most 40,000 characters each and
120,000 together), the Persian names of the collection for a Persian text, and the other steps of the story for a
step. A collection holds only what is to be published: nothing of the accounts of visitors, their family trees or
their photographs is in it, and the tool has no access to their store (ADR 0014).

**Proposal, not change.** What comes back is shown beside the text as it is, word by word (`TextDiff`): what goes
struck through, what comes underlined. Nothing is kept until an editor with the role of a writer accepts it – after
changing it, if they wish. It is then an ordinary change of the store under the editor's name, with a reason that
names the model; a statement whose text changed goes back to `source_backed_editorial_review_pending`, and a text
alternative to `draft_pending_visual_review`. The assistance never records a review and never publishes.

**Pictures.** A picture is made from a prompt that starts from the record (the look of R10), shown to the editor
from a folder of drafts (`Studio:Drafts`, by default the system's temporary folder; a draft is kept a day) under a
name nobody can guess, made again with another prompt, described by Claude after looking at it, and accepted: it
then goes through `MediaIntake` (sizes 480 and 1,200, no metadata) into a media item of the project's own
(`original_project_content`) that shows the record, with its texts in English and Persian, its text alternative a
draft and `demoRenderEligibility` false. The prompt is kept in the reason of the change that brought it in.

**Keys.** The owner gives the keys on the page of settings (`/assistance`). They are kept in the table
`editorial."AssistantSettings"` encrypted with the data protection of the tool (purpose
`Vafadar.Dastan.Studio.AssistantKeys`); a page shows only their last four characters, and no log, page or
exception carries one. The keys of the data protection lie in `Studio:Keys` (`/data/keys` in the image); without
it a restart makes the kept keys unreadable, which the page says, and they are given again. The role of the
database the site runs as has no table of the editorial schema.

**Cost.** Every request is kept in `editorial."AssistantUses"`: who, which task, which record, service, model,
tokens counted by the service, what it cost by the prices of the settings, and whether it answered. The page of
settings shows the requests of the month. A month stops at its limit (20 US dollars until the owner sets another):
when the requests of the month cost as much, no request is sent. A model without a price is not asked, so that the
limit counts every request; the prices of the known models are written in (Claude Opus 5.5 4/20, Sonnet 5.5 2/10,
Haiku 5.5 0.10/0.50, GPT Image 2.6 8/30 US dollars per million tokens in/out) and the owner corrects them. One
request may pass the limit by its own cost; the next is refused. An answer that reached the greatest length of a
request (16,000 tokens) is cut off: it is not shown as a proposal, the page says why, and what it cost is counted.
A request may take ten minutes; every failure of a service – a refusal, a broken connection – is said on the page
and kept, never a failure of the page.

**Who.** Settings: an editor with every role (the owner). Text tasks, pictures and accepting: a writer. Tests use a
service that sends nothing (`FakeAssistant`) and a stand-in for the HTTP service; no test costs anything. The first
real request is the owner's, after giving the keys.

## Consequences

* The tool needs to reach `api.anthropic.com` and `api.openai.com` when an editor asks; nothing else changes about
  where it may be reached from.
* A proposal is fallible: the reviews of the editors stay the only acts that make a statement reviewed.
* The prompts of the settings are the owner's to improve; the defaults of a later version reach every task whose
  setting was not changed, because a setting equal to the default is not kept.
* Not done: a log of what was sent and what came back (deliberately – only the accepted text is kept, as a change);
  the description of a picture already brought in uses its middle size, and a video is not described.
