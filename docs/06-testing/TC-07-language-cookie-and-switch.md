# TC-07 — Arabic by default; the language switch posts to /language, keeps the place and is remembered on the device
Criteria: F-11.AC-01, F-11.AC-02 (partial), F-11.AC-03, F-11.AC-10 · Task: T-03 · Kind: Automated (`LanguageSwitchTests`, trait `TC=TC-07`)
Languages / devices: AR + EN · not device-dependent (server behaviour)

Why partial: F-11.AC-02 needs the switch on every screen, including sign-in, and the form values are kept by the browser (TC-09); here the server part is proved. F-11.AC-03 is full since T-07: step 3 uses real sign-in and sign-out. The switch on the sign-in page is in TC-19 and TC-25.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-07"`, real PostGIS, D-021).
1. `TC07_First_visit_is_Arabic_whatever_the_browser_or_address_asks`: no cookie, `Accept-Language: en-US` and `?culture=en` → `<html lang="ar" dir="rtl">` (BR-21; D-014; the T-02 query string is gone).
2. `TC07_Switch_sets_a_one_year_cookie_and_returns_to_the_same_page`: the language form carries the current address (`/?page=2&q=أصل`, encoded); posting it with its antiforgery token answers 303 to that address with `Set-Cookie: lang=en; max-age=31536000; path=/; secure; samesite=lax` (persistent, so it survives closing the browser; no `httponly`, D-014). The next page is English (`lang="en" dir="ltr"`, title "Dashboard — GeoAssets"); switching back gives Arabic.
3. `TC07_The_choice_belongs_to_the_device_before_and_after_sign_in`: English chosen on the sign-in page stays after sign-in; Arabic chosen signed in stays after sign-out.
4. `TC07_Switch_without_the_antiforgery_token_is_refused`: 400 and no language cookie.
5. `TC07_Switch_only_returns_to_a_page_of_this_site`: `https://other.example/`, `//other.example/`, `/\other.example/`, `assets` and an empty value return to `/`; `/assets?q=أصل#map` is kept, percent-encoded.
6. `TC07_Unknown_language_is_refused`: `fr` → 400.
7. `TC07_Switch_is_an_NDS_main_nav_button_that_names_the_other_language_in_its_own_script`: the item is the NDS canon `#mainnav-language` (`design-system/ui-shell/main-nav.md`) with a `<button type="submit">` as its first child (a form post needs a button), then the hidden form (`method="post" action="/language"`, antiforgery field); the button says "English" with `lang="en"` on Arabic pages (AX-6); no `tabindex`; the page loads `/js/language-switch.js`.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-18 | 9cbc4bd + T-03 working tree · `dotnet test` on Windows 11 + Docker Desktop 28.5.2 (63 of 63 tests pass) | Pass | — |
| 2026-12-18 | 9cbc4bd + T-03 working tree · Docker, `HTTP_PORT=8081`: `/` Arabic; `POST /language` with the page's token → 303, `Location: /?x=1`, `Set-Cookie: lang=en; max-age=31536000; path=/; secure; samesite=lax`; next `/` English | Pass | — |
| 2026-12-28 | 00c3840 + T-07 working tree · automated steps after real sign-in (215 of 215 pass) | Pass | — |
| 2026-12-29 | f706369 + T-16 working tree · automated steps; `/` is now the dashboard, so its title in step 2 changed | Pass | — |
