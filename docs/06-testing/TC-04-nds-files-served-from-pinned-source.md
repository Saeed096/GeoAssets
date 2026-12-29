# TC-04 — The NDS files are served unchanged from the pinned design-system source
Criteria: F-12.AC-06 (partial), F-12.AC-07 (partial) · Task: T-02 · Kind: Automated (`NdsAssetsTests`, trait `TC=TC-04`) + one manual Docker check
Languages / devices: not language-dependent

Why these criteria: the keyboard and focus behaviour of the menus, drawer, modal and tabs (AX-4, AX-5) comes from NDS's own scripts and styles. This TC proves the app ships exactly those files and loads them the D-024 way; TC-06 checks the behaviour itself. Partial: every screen and function is checked in T-18.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-04"`):
1. `TC04_Nds_file_is_served_unchanged_from_the_design_system` (one case per file: `css/nds.css` and every file in `fonts/`, `img/`, `i18n/`, `js/`): `GET /lib/nds/<file>` returns 200 and the same bytes as `design-system/assets/<file>`.
2. `TC04_Bundles_are_the_upstream_files_of_the_pinned_commit`: `design-system/assets/js/` holds exactly `nds-main.min.js`, `nds-delegated.min.js`, `nds-extras.min.js`; each file's git blob hash equals upstream's at commit `779e1b2` and is recorded in `design-system/README.md`.
3. `TC04_Main_bundle_injects_only_bundles_that_are_present_or_opted_out`: the bundle manifest in `nds-main.min.js` names `nds-delegated.min.js` and `nds-extras.min.js` (both served).
4. `TC04_Every_page_loads_nds_css_and_the_main_bundle`: the page links `/lib/nds/css/nds.css` and `<script defer src="/lib/nds/js/nds-main.min.js">`, has `data-cookies-no-auto-open`, has no other script apart from `/js/language-switch.js` (added by T-03, D-014) and, when signed in, `/js/session-timeout.js` (T-07) and no inline script, and does not write `data-nds-loaded` or `data-nds-i18n` (the NDS loader sets them).

Manual (Docker, D-023):
5. `HTTP_PORT=8081 docker compose -f deploy/docker-compose.yml up -d --build`, then `curl -k https://localhost:8443/lib/nds/<file>` for `css/nds.css`, `js/nds-main.min.js`, `js/nds-delegated.min.js`, `i18n/ar.json`, one font and the logo. Expected: 200 with the same size as in `design-system/assets/`; `/` is the Arabic shell; `/dev/nds-check` is 404; `/health` is `Healthy`; no Error log line.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-18 | 246c9f3 + T-02 working tree · steps 1–4, `dotnet test` on Windows 11 + Docker Desktop 28.5 | Pass | — |
| 2026-12-18 | 246c9f3 + T-02 working tree · step 5, Docker Desktop (Linux engine), HTTP on 8081 because 8080 is taken on this machine. HTTP → 307 → `https://localhost:8443/`; six files byte-for-byte the same size; `/?culture=en` is `lang="en" dir="ltr"`; `/dev/nds-check` 404; `Healthy`; 0 Error log lines. | Pass | — |
| 2026-12-28 | 00c3840 + T-07 working tree · automated steps after real sign-in (215 of 215 pass) | Pass | — |
