# T-03 implementation notes — Bilingual infrastructure: language cookie, resources, dates
Task: [T-03](../04-planning/T-03-bilingual-infrastructure.md) · Features: F-11 · Decisions: D-009, D-014, D-025, **[D-026](../decisions/D-026-nds-texts-and-resource-files.md)** (new, accepted 2026-12-18)
Date: 2026-12-18 · Tests: [TC-07](../06-testing/TC-07-language-cookie-and-switch.md), [TC-08](../06-testing/TC-08-missing-key-check.md), [TC-09](../06-testing/TC-09-switch-keeps-form-values-keyboard.md), [TC-10](../06-testing/TC-10-saudi-date-format.md); TC-03, TC-04, TC-05 updated

## Decision taken in this task
| Decision | Choice (approved by the user, 2026-12-18) |
|---|---|
| [D-026](../decisions/D-026-nds-texts-and-resource-files.md) NDS texts and the resource files | NDS keeps its own `ar.json`/`en.json` (unchanged upstream files, D-024); our `resx` files hold our texts plus `Nds.*` copies of the NDS words our server markup needs; the missing-key check covers both pairs and the copies. Rejected: importing all 450 NDS words (manual re-import on every NDS update, inline script), and checking only the `resx` files (an NDS update could lose an English word unnoticed). |

## What was built
| Item | Where | Serves |
|---|---|---|
| Language cookie `lang=ar\|en` (1 year, `Secure`, `SameSite=Lax`, not `HttpOnly`, essential) and its culture provider; the `?culture=` provider of T-02 is removed; `Accept-Language` stays ignored | `Shared/Localization/LanguageCookie.cs`, `LocalizationSetup.cs` | D-014, BR-21, F-11.AC-01, AC-03 |
| `POST /language`: antiforgery-checked form, `ar`/`en` only, 303 back to the same page; return address limited to this site and percent-encoded | `Shared/Localization/LanguageEndpoint.cs`, `Program.cs` (`UseAntiforgery`, `MapLanguageSwitch`) | D-014, F-11.AC-02 |
| Language switch as a form post: the NDS `#mainnav-language` item with a `<button>` first child and a hidden form linked by `form="language-form"` | `Shared/Layout/_LanguageSwitch.cshtml` | F-11.AC-02, AC-09, AC-10 (AX-4, AX-6) |
| Unsaved form values, radio/checkbox/select state and scroll position kept across a switch (session storage, used once, same address only); passwords, hidden fields and files are never saved; `data-keep-on-switch="off"` opts a field or form out | `wwwroot/js/language-switch.js`, loaded by `_Layout.cshtml` | F-11.AC-02, D-014 |
| Validation messages in both languages: ASP.NET Core model-binding messages and data annotations (`ErrorMessage` and `Display(Name)` are resource keys) | `Shared/Localization/ValidationMessages.cs`, `LocalizationSetup.cs` | BR-22, AX-6, F-11.AC-05 |
| Resource files: 46 → 77 keys each (validation messages, `Nds.form.clear_input`, `Nds.form.show_password`, the sample form) | `Shared/Localization/SharedResource.ar.resx`, `.en.resx` | BR-22 |
| One date formatter: Gregorian `DD/MM/YYYY`, Saudi day, Western digits (as in the prototypes), independent of the request culture; `Html()` writes `<time datetime dir="ltr">` | `Shared/Time/SaudiDate.cs` | BR-13, F-11.AC-08 |
| Development-only sample form (text, textarea, select, radio, checkbox, password; server validation; today's date) | `Features/Dev/LanguageCheck.cshtml(.cs)`, `/dev/language-check`, 404 outside Development | TC-09 |
| Missing-key check (resx pair, NDS pair with plural rules, `Nds.` copies) | `tests/GeoAssets.Tests/Infrastructure/LanguageFiles.cs`, `Shared/Localization/LanguageFilesTests.cs` | TC-08, BR-22 |
| Tests | `Shared/Localization/LanguageSwitchTests.cs` (TC-07), `Shared/Time/SaudiDateTests.cs` (TC-10); TC-03 now uses the cookie, TC-04 allows `language-switch.js`, TC-05 covers the new dev page | D-020, D-021 |

## How to see it
| What | Command (repository root) |
|---|---|
| In Docker | `HTTP_PORT=8081 docker compose -f deploy/docker-compose.yml up -d --build` → `https://localhost:8443/`; the header's "English" button switches and is remembered |
| Sample form (Development) | as in the T-02 notes (`$env:ASPNETCORE_ENVIRONMENT='Development'` …), then `http://localhost:5080/dev/language-check` |
| Tests of this task | `dotnet test -- --filter-trait "TC=TC-07"` (and TC-08, TC-10) |

## Choices made inside the decisions (no new D-xxx needed)
- **The switch is a `<button>` plus a hidden form, not the canon's `<a>`.** D-014 requires a post. NDS styles `.nds-nav-item > *:first-child`, so the button stays the first child with the canon's classes and the form (hidden fields only) follows it, linked by the `form` attribute. The prototypes in `docs/03-design/ui/` still show a link (follow-up below); TC-03 leaves that item out of the prototype comparison and TC-07 checks it against the NDS canon.
- **Antiforgery on every page.** The token in the header form means every page sets the antiforgery cookie and is sent with `Cache-Control: no-cache, no-store`. Pages are per-user and dynamic anyway. A refused token gives a plain 400 (rare: an old page in the back cache after the antiforgery cookie expired).
- **Return address.** The server writes the current path and query; the script adds the `#fragment`. Only a path on this site is accepted; anything else returns to `/` (no open redirect, T-19).
- **Which values are kept.** Everything a user typed or chose, except passwords (never stored in the browser, F-13), hidden fields (antiforgery tokens, ids), and files (browsers cannot restore them). Values are matched by form id (or position) and field name, restored once, then deleted.
- **Western digits in Arabic dates.** BR-13 says Gregorian DD/MM/YYYY; the approved Arabic prototypes show `18/12/2026`. The formatter uses the invariant culture so `ar-SA` (Umm al-Qura) can never show a Hijri date.
- **Model-binding and data-annotation messages** are part of "all interface texts": without them ASP.NET Core writes English messages into Arabic forms.
- **NDS's own browser validation** stops an empty required field before the post and shows NDS's message, which follows the language through NDS's word files (D-026). The server messages stay for posts without JavaScript and for rules NDS does not know.

## Deviations from the plan
None. The plan's items are all built; the sample form page is an addition for the manual check (Development only, like `/dev/nds-check`).

## Verification (2026-12-18)
- `dotnet test`: 63 of 63 pass (TC-01: 4, TC-02: 2, TC-03: 8, TC-04: 20, TC-05: 3, TC-07: 12, TC-08: 5, TC-10: 9).
- Missing-key check: `Menu.Users` removed from the English file → TC-08 fails with "'Menu.Users' is in Arabic only"; restored → passes.
- Browser (Claude desktop app, Chromium): TC-09 steps 1–5 pass (values and scroll kept, password not, keyboard reach and visible focus, messages in both languages, `18/12/2026`).
- Docker, `HTTP_PORT=8081`: HTTP → 307 → HTTPS; `/` Arabic; `POST /language` → 303 with the one-year cookie; next page English; `/js/language-switch.js` 200; `/dev/language-check` 404; `/health` Healthy; 0 Error log lines.
- `dotnet run tools/trace-check.cs -- --strict`: exit 0; 10 TCs, no broken links. Progress 4 of 196 criteria (F-11.AC-01, AC-09, AC-10 now fully proved).

## Follow-ups for later tasks (not done here)
- **Prototypes (design pack):** change the language item in `partials/header-guest.html` and the admin/viewer headers to the button-plus-form markup (together with the T-02 menu-button follow-up), then run `check-ui.mjs`.
- **T-07 (done):** sign-in and sign-out must not delete the `lang` cookie; recheck TC-07 step 3 with real sign-in (F-11.AC-03 is partial until then). Put the switch on the sign-in page (F-11.AC-02).
- **Every feature task:** add texts only as resource keys; use `SaudiDate` for every date; use `ErrorMessage = "Validation.…"` and `Display(Name = "…")` keys; check its form with a language switch (TC-09 step 1).
- **T-17:** look at every screen in both languages for text written without a key (TC-08 cannot see it).
- **T-19:** the language cookie is functional, not tracking; the PDPL consent question stays a go-live item (D-014).
