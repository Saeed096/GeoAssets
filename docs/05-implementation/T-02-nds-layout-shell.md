# T-02 implementation notes — NDS layout shell and NDS JavaScript loading
Task: [T-02](../04-planning/T-02-nds-layout-shell.md) · Features: F-11, F-12 · Decisions: D-003, D-004, D-006, D-009, **D-024, D-025** (new, accepted 2026-12-18)
Date: 2026-12-18 · Tests: [TC-03](../06-testing/TC-03-layout-shell-matches-prototypes.md), [TC-04](../06-testing/TC-04-nds-files-served-from-pinned-source.md), [TC-05](../06-testing/TC-05-development-aids-off-outside-development.md), [TC-06](../06-testing/TC-06-shell-keyboard-zoom-and-phone.md)

## Decisions taken in this task
| Decision | Choice (approved by the user, 2026-12-18) |
|---|---|
| [D-024](../decisions/D-024-nds-javascript-bundles.md) NDS JS (closes D-001 open point 1) | Upstream's prebuilt bundles from the pinned commit `779e1b2` (`nds-main`, `nds-delegated`, `nds-extras`), stored in `design-system/assets/js/`, hashes recorded and tested. Reason found while preparing: our `_js/` copy lacks `nds-sidemenu.js`, so no option worked without upstream files, and only this one is upstream's tested build. |
| [D-025](../decisions/D-025-shell-language-before-t03.md) Language before T-03 | The server sets the culture (Arabic default; `?culture=en` until T-03); the layout writes `lang`/`dir`; shell texts are the first `ar`/`en` resource entries. |

## What was built
| Item | Where | Serves |
|---|---|---|
| Layout: skip link, header, side menu for signed-in users, `#main-content`; `lang`/`dir` from the request culture | `Shared/Layout/_Layout.cshtml`, used by `Features/_ViewStart.cshtml` | F-11.AC-04, AX-4, D-025 |
| Guest header; administrator and viewer header (one partial, name and role differ); brand; language switch; NDS menu button | `Shared/Layout/_HeaderGuest.cshtml`, `_HeaderSignedIn.cshtml`, `_Brand.cshtml`, `_LanguageSwitch.cshtml`, `_NavToggler.cshtml` | prototype partials `header-guest`, `site-header-admin`, `site-header-viewer` |
| Side menu by role: viewers get Dashboard and Assets only (BR-1, visual; T-07 enforces it) | `Shared/Layout/_SideMenu.cshtml`, `ShellUser.cs` | `side-menu-admin`, `side-menu-viewer`; F-01.AC-10 (partial) |
| Request localization (ar default, en), Arabic written as Arabic in the HTML | `Shared/Localization/LocalizationSetup.cs` | D-025, BR-21, BR-22 |
| Shell texts in Arabic and English (46 keys each) | `Shared/Localization/SharedResource.ar.resx`, `.en.resx` | BR-22, F-11.AC-05 (partial) |
| Home and error pages in the shell (error page: no details, F-13.AC-07 kept) | `Features/Index.cshtml`, `Features/Error.cshtml` | replaces the T-01 placeholders |
| NDS files served at `/lib/nds/` from `design-system/assets/` | `GeoAssets.Web.csproj` (linked static web assets + a build copy into git-ignored `wwwroot/lib/nds/`), `Program.cs` (`MapStaticAssets`), `deploy/Dockerfile`, `.dockerignore` | D-024 |
| Upstream bundles and their hashes | `design-system/assets/js/`, `design-system/README.md` "Added later (… T-02 / D-024)" | D-024 |
| Development only: a configured fake user to see the admin/viewer shell; a page with an NDS modal and tabs | `Shared/Development/DevelopmentShellUser.cs`, `Features/Dev/NdsCheck.cshtml` | manual checks (TC-06); off outside Development (TC-05) |
| Tests | `tests/GeoAssets.Tests/Shared/Layout/` (TC-03, TC-04, TC-05), `Infrastructure/MarkupSkeleton.cs`, `Infrastructure/TestShellUser.cs` | D-020, D-021 |

## How to see it
| What | Command (repository root) |
|---|---|
| Guest shell in Docker | `docker compose -f deploy/docker-compose.yml up -d --build` → `https://localhost:8443/`; English: `https://localhost:8443/?culture=en` |
| Administrator or viewer shell. **T-07 removed this fake user: sign in instead, see the [T-07 notes](T-07-sign-in-and-access-control.md)** | PowerShell: `$env:ASPNETCORE_ENVIRONMENT='Development'; $env:Database__MigrateOnStart='false'; $env:DevelopmentShell__Role='admin'; $env:ASPNETCORE_URLS='http://localhost:5080'; dotnet run --project src/GeoAssets.Web --no-launch-profile` → `http://localhost:5080/` (`viewer` for the viewer shell). The shell needs no database; `/health` does. |
| NDS modal and tabs check (Development only) | `http://localhost:5080/dev/nds-check` |
| Tests of this task | `dotnet test -- --filter-trait "TC=TC-03"` (and TC-04, TC-05) |

## Choices made inside the decisions (no new D-xxx needed)
- **The prototypes' menu button was missing; T-02 adds it.** The prototype headers have no `ul.nds-nav-minimal`, which `design-system/ui-shell/main-nav.md` lists as required. Without it, below 960 px the language switch and the user menu (sign-out) cannot be reached at all (found in the browser at 375 px). The shell adds the canonical button and the `hidden` the canon puts on `#nds-nav-collapse`. On a computer nothing changes. The prototype files in `docs/03-design/ui/` are not changed by this task (follow-up below).
- **No NDS cookie banner.** The main bundle opens a cookie-consent banner on every first visit (and requested `nds-cookies.min.js`, which was not taken). The app only sets essential cookies and the prototypes have no banner, so `<html>` carries NDS's own switch `data-cookies-no-auto-open`.
- **One compiled `nds.css` as a normal stylesheet**, not upstream's preload-and-inline-script head. The NDS loader finds no `nds-main.min.css` link and reveals the page as soon as it starts; no inline script is needed (good for a later Content Security Policy, T-19).
- **NDS needs JavaScript to show the page.** Upstream's head docs say so: without JS, its reveal gate keeps the content hidden. Architecture §2 says forms work as plain HTML posts; that stays true for the server, but the NDS page itself is not shown without JS. Flagged for T-18/T-19, not changed here.
- **Texts come from resource files; the prototype's `data-en` twins and NDS `data-i18n` attributes are not used.** NDS's own component words follow `lang` through its `i18n/ar.json`, served from `/lib/nds/i18n/` (found from the script path).
- **Links to pages that do not exist yet** (`/dashboard`, `/assets`, `/assets/register`, `/categories`, `/users`) answer 404 until their tasks; the brand links to `/`; sign-out links to `/` until T-07 makes it a form post.
- **Role names `Admin` and `Viewer`** (claims), matching the `Admin` policy name in architecture §2. T-07 may rename them in one place (`ShellUser`).
- **"Identical to the prototypes" is tested on structure, not pixels.** TC-03 compares tags, NDS classes and structural attributes with the prototype partials; a one-class change fails it. Pixel positions were compared by hand once (TC-03 step 9). No browser-automation tool was added (D-021 leaves that to T-18).
- **TC-01 assertion relaxed by one character:** it checked the exact `<html lang="ar" dir="rtl">` tag; it now checks that the tag starts that way, because the shell adds `data-cookies-no-auto-open`.

## Deviations from the plan
- T-02 recommended a small Node build of `_js/` as the starting point; D-024 chose upstream's prebuilt bundles instead, for the reasons above.
- `.gitattributes` was not changed: an attempt to mark the bundles `-text` was blocked by the session's permission mode. TC-04 compares hashes with line endings normalized as git stores them, so Windows checkouts (`core.autocrlf=true`) still pass. Optional follow-up for the user.

## Verification (2026-12-18)
- `dotnet test`: 36 of 36 pass (TC-01: 4, TC-02: 2, TC-03: 8, TC-04: 20, TC-05: 2), about 24 s. A deliberate one-class change in the side menu made TC-03 fail, as it should.
- Docker Desktop, `HTTP_PORT=8081` (8080 is taken on this machine): HTTP → 307 → `https://localhost:8443/`; Arabic shell with `lang="ar" dir="rtl"`; `?culture=en` gives `lang="en" dir="ltr"`; NDS files byte-for-byte; `/dev/nds-check` 404; `/health` Healthy; 0 Error log lines.
- Browser (Claude desktop app, Chromium, emulated sizes): TC-03 step 9 and TC-06 steps 1–6 pass in Arabic and English. No console error after the cookie banner switch.
- `dotnet run tools/trace-check.cs -- --strict`: exit 0; 6 TCs, no broken links. Progress still 1 of 196 (every T-02 criterion is partial by nature: the shell is part of every screen).

## Follow-ups for later tasks (not done here)
- **Prototypes (design pack):** add the NDS menu button to `header-guest.html` and the admin/viewer header blocks in the 15 screens, so the prototypes match the app on a phone. Then `node .claude/skills/ui-design-dga/scripts/check-ui.mjs docs/03-design/ui`.
- **T-03:** replace the `?culture=` provider with the cookie and `POST /language`; move the switch to a form; add the rest of the texts and the missing-key check.
- **T-07 (done):** delete `Shared/Development/DevelopmentShellUser.cs`, add real sign-in and the sign-out form; keep `Features/Dev/` Development-only or remove it.
- **T-16:** take `nds-chart.min.js` from the same commit when the dashboard needs charts (D-024).
- **T-18:** real phone (portrait, landscape) and real 200 % browser zoom; TC-06 used emulated sizes.
- **T-19:** NDS needs JavaScript to reveal the page (above); a Content Security Policy can now be strict (no inline scripts).
