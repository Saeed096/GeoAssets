# D-025 — Language of the layout shell in T-02, before the bilingual infrastructure (T-03)
Status: Accepted (approved by the user, 2026-12-18)
Date: 2026-12-18
Related: F-11 (AC-01, AC-04, AC-10); T-02, T-03; D-009, D-014; architecture §2 "Language"

## Context
- T-02 "Done when": the empty layout renders identically to the prototypes **in Arabic (RTL) and English (LTR)**.
- T-03 builds the real language mechanism: the language cookie and `POST /language` (D-014), resource files for all texts, the missing-key check, keeping form input on a switch.
- The prototypes switch language in the browser with `lang-toggle.js` and `data-en` attributes. Architecture §2 says the server sets `lang` and `dir` and texts come from `ar`/`en` resource files.
- So T-02 needs some way to show English before T-03 exists, without building T-03 early or writing code that T-03 throws away.

## Options considered
### Option A — Server-side culture now, cookie later (recommended)
- How: ASP.NET Core request localization with Arabic as the default and English supported. The layout writes `lang`/`dir` from the current culture. The few shell texts (brand, skip link, menus, language switch, sign-out) go into the first `ar`/`en` resource files. Until T-03, the language is chosen by a `?culture=en` query string only; the header's language link uses it. T-03 replaces the query string with the cookie and `POST /language` and adds the rest of the texts and checks.
- Pros: the same mechanism T-03 extends (architecture §2), nothing thrown away except one provider line; English can be tested automatically in T-02.
- Cons: until T-03 the choice is not remembered (BR-21 / F-11.AC-03 are T-03's, not claimed here).
### Option B — Keep the prototype's browser-side swap (`lang-toggle.js`, `data-en`) until T-03
- Pros: zero server work; looks the same.
- Cons: against architecture §2 and D-014 (server sets `lang`/`dir`); all `data-en` markup is removed again in T-03; NDS's own texts would not follow, because the server page starts in Arabic only.
### Option C — Arabic only in T-02; move the English check to T-03
- Pros: smallest T-02.
- Cons: breaks T-02 "Done when" (needs a plan change, CHG-xx); LTR layout problems would be found a task later.

## Decision
Option A: the server sets the culture (Arabic default, English by `?culture=en` until T-03), the layout takes `lang`/`dir` from it, and the shell texts start the `ar`/`en` resource files.

## Rationale
It meets T-02 "Done when" with the mechanism T-03 keeps, so no work is done twice, and it follows architecture §2 and D-014.

## Consequences
- T-02 claims F-11.AC-04 (RTL/LTR) for the shell only, as `(partial)`. F-11.AC-01/AC-03 (default and remembered choice) stay with T-03.
- T-03 removes the query-string provider, adds the cookie and `POST /language`, and moves the language link to a form post.
