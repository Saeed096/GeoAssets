# TC-03 — The NDS layout shell matches the approved prototypes, in Arabic and English, with the menu by role
Criteria: F-11.AC-02 (partial), F-11.AC-04 (partial), F-11.AC-05 (partial), F-11.AC-10 (partial), F-01.AC-10 (partial) · Task: T-02 · Kind: Automated (`LayoutShellTests`, trait `TC=TC-03`) + one manual browser check
Languages / devices: AR + EN · computer (the phone is TC-06)

Why partial: the shell is one part of every screen. F-11.AC-02/AC-05 need every screen (T-17); F-11.AC-04 also needs forms, tables, dialogs and map controls; F-11.AC-10 is proved for the form-post switch by TC-07 (T-03); F-01.AC-10 is visual only here and is enforced on the server in T-07.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-03"`, real PostGIS, D-021). "Same structure" means the same tags, NDS classes, ids, roles, types, `aria-expanded`, `aria-controls`, `data-hidden` and image sizes, in the same order; texts, links and the prototype's `data-en` twins are ignored (`MarkupSkeleton`). Since T-07 sign-out is a button in a form post; the test compares it with the prototype's link. The NDS menu button (`ul.nds-nav-minimal`) that T-02 adds is left out of the comparison (see the T-02 notes), and since T-03 so is the language item (`li#nav-language`): the prototypes use a link, the app a form post (D-014); TC-07 checks that item against the NDS canon.
1. `TC03_Guest_header_matches_the_prototype_partial`: the header of `/session-ended` (since T-07 the page with the guest header) has the same structure as `docs/03-design/ui/partials/header-guest.html`; no side menu.
2. `TC03_Administrator_header_and_side_menu_match_the_prototype`: signed in as an administrator, header and side menu have the same structure as the `site-header-admin` and `side-menu-admin` blocks of `dashboard.html`; the role text is "مدير النظام".
3. `TC03_Viewer_header_and_side_menu_match_the_prototype`: the same for a viewer against `asset-details-viewer.html`; the role text is "مشاهد".
4. `TC03_Viewer_menu_has_no_register_categories_or_users_items`: the viewer's side menu has Dashboard and Assets only; the administrator's also has Register asset, Categories and Users (BR-1, visual).
5. `TC03_Arabic_is_the_default_and_right_to_left`: without a language choice the page is `lang="ar" dir="rtl"`, the title is Arabic, and the only Latin word in the shell is the switch's "English".
6. `TC03_English_is_left_to_right_with_every_shell_text_in_English`: with the language cookie `lang=en` (T-03; `?culture=en` until T-02) the page is `lang="en" dir="ltr"`; every shell text is English; the only Arabic left is the switch's "العربية" and the user's name as entered.
7. `TC03_Language_switch_names_the_other_language_in_its_own_script`: the switch button (a form post since T-03) shows "English" with `lang="en"` on Arabic pages and "العربية" with `lang="ar"` on English pages.
8. `TC03_Every_page_has_one_skip_link_to_the_main_content`: the first element in `<body>` is the skip link to `#main-content`; there is one `#main-content` and one `<h1>`.

Manual (browser, computer size):
9. Open the prototype `dashboard.html` and the app's `/` (signed in as an administrator) at 1280 × 800, in Arabic and in English. Measure the header, brand, language switch, user button, side menu and content area. Expected: the same positions and sizes, apart from the page scroll bar.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-18 | 246c9f3 + T-02 working tree · steps 1–8, `dotnet test` on Windows 11 + Docker Desktop 28.5 (36 of 36 tests pass). A deliberate change of one side-menu class made steps 2 and 3 fail, then pass again once undone. | Pass | — |
| 2026-12-18 | 246c9f3 + T-02 working tree · step 9 in the Claude desktop app's built-in browser (Chromium), 1280 × 800. Arabic: brand x 1081 / 1066, switch x 90 / 90, user x 32 / 32, side menu 260 wide at x 1020 / 1005, content 1020 / 1005 wide (app / prototype; the 15 px difference is the prototype's scroll bar). English: mirrored, brand x 32 / 32, side menu x 0 / 0, same widths. | Pass | — |
| 2026-12-18 | 9cbc4bd + T-03 working tree · steps 1–8 after T-03 moved the language to the cookie and the switch to a form post (63 of 63 tests pass) | Pass | — |
| 2026-12-28 | 00c3840 + T-07 working tree · automated steps after real sign-in (215 of 215 pass) | Pass | — |
| 2026-12-29 | f706369 + T-16 working tree · automated steps; `/` is now the dashboard, so its title and its address in the side menu changed | Pass | — |
