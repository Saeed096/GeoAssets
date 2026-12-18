# TC-10 — One date format: Gregorian DD/MM/YYYY in Saudi time, in both languages
Criteria: F-11.AC-08 (partial) · Task: T-03 · Kind: Automated (`SaudiDateTests`, trait `TC=TC-10`)
Languages / devices: AR + EN · not device-dependent

Why partial: this proves the one shared formatter (`Shared/Time/SaudiDate.cs`). Each screen that shows a date (asset details, list, F-04 registration date) must use it; their tasks and T-17 check that.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-10"`, no database).
1. `TC10_Dates_are_Gregorian_DD_MM_YYYY_with_Western_digits_in_every_language`: under `ar`, `ar-SA` (Umm al-Qura calendar by default), `en` and `en-US` (month first by default), 5 March 2026 is `05/03/2026`.
2. `TC10_The_day_is_the_Saudi_calendar_day`: 20:59:59 UTC is still the same day, 21:00 UTC is already the next Saudi day; 31/12 22:30 UTC is `01/01/2027`; other offsets are converted first.
3. `TC10_Html_gives_a_machine_readable_left_to_right_time_element`: `<time datetime="2026-12-19" dir="ltr">19/12/2026</time>`.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-18 | 9cbc4bd + T-03 working tree · `dotnet test` (63 of 63 pass) | Pass | — |
