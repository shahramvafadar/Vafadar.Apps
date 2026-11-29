# 0031. A sign-in through a provider is bound to what began it and to the account that began it

* Status: Accepted
* Date: 2026-11-29
* Origin: review of 2026-11-28, finding F03 (a source-level scenario, not a demonstrated account takeover)

## Context

`POST /preferences/account/external` sends the visitor to Google or Microsoft with the provider and an optional
invitation in the challenge properties. Before this decision the callback (`/external/done`) decided what to do
by whoever was signed in **when the visitor came back**: if a session existed, the provider was linked to that
account; otherwise the visitor was signed in or offered a new account. Reproduced on 2026-11-29 by
`ExternalSignInIntentTests` with a provider that holds the visitor at its pages (eight of nine tests failed):

* begun by account A to add a provider, finished after the same browser signed in as B: linked to **B**;
* begun signed out, finished after signing in (another tab): linked to that account;
* begun to add a provider, finished after signing out: offered to make a **new** account with it;
* two challenges, or a return used twice: each could complete;
* a sliding 30-day sign-in cookie could add or remove a way into the account at any time.

## Decision

1. **The intent travels with the challenge.** The challenge carries `dastan.intent` (`sign-in` or `link`) and,
   for `link`, the id and security stamp of the account signed in when it began. The properties are protected
   by the provider's handler (OAuth `state`) and come back unchanged.
2. **The callback carries out that intent only.**
   * `link`: only while the same account with the same stamp is signed in; otherwise nothing is attached and
     no account is offered. Linking keeps its old rules (one provider of a kind per account, one account per
     provider identity, no automatic merge by mail address).
   * `sign-in`: only while nobody is signed in; an account signed in meanwhile gets nothing.
3. **One challenge per browser, used once.** A random value is put both into the challenge and into the
   cookie `dastan.visitor.external-intent` (HttpOnly, SameSite=Lax, Secure on HTTPS, 10 minutes, path `/`).
   A return completes only when they match; a matching return deletes the cookie. A return of an older
   challenge leaves the later one waiting; a second use of a return, or a return in a browser that began no
   challenge, does nothing. The provider's own correlation cookie and the 10-minute `Arriving` cookie still
   apply.
4. **Recent sign-in for changes of the ways in.** A sign-in now records the moment it was made
   (`dastan.visitor.signed-at` in the session cookie; renewal of the sliding cookie keeps it). Adding a
   provider, taking one away and setting a password require a sign-in within 15 minutes
   (`AccountDesk.Recently`); otherwise the account page says `sign-in-again`. A session issued before this
   change carries no moment and counts as old. The last way into an account is still kept (`Unlink`).
   Corrected on 2026-11-29 after a second review: only an act that proves who the visitor is (a password, a
   recovery code, a token sent to the address of the account, a provider) makes the moment new
   (`AccountDesk.SignIn`); an act that proves nothing – signing out everywhere, setting a password, confirming a
   new address – issues the sign-in again with the moment it had (`AccountDesk.Reissue`). Adding a provider asks
   for the recent sign-in again when the provider answers, not only when the visitor leaves for it.

The cookie is strictly necessary for the security of signing in, carries no personal data and is not used for
anything else.

## Consequences

* Mandatory confirmed mail, verified-provider-address handling, account uniqueness and the refusal of
  automatic mail-only merges are unchanged.
* Somebody who signed in long ago signs out and in again before changing how the account is entered.
* Tests: `ExternalSignInIntentTests` (A→B, signed-out→signed-in, signed-in→signed-out, two challenges, replay,
  foreign browser, ordinary success, recent sign-in for link and unlink); the existing
  `ExternalSignInPagesTests` and `MadeUpProviderTests` (cancellation, already-linked identity, last way in)
  pass unchanged.
