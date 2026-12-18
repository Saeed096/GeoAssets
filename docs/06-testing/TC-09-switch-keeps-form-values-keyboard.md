# TC-09 — A language switch keeps typed form values and the place; the switch works by keyboard with visible focus
Criteria: F-11.AC-02 (partial), F-11.AC-09, F-11.AC-05 (partial) · Task: T-03 · Kind: Manual
Languages / devices: AR + EN · computer (Chromium)

Why partial: F-11.AC-02 is proved on the Development sample form; each later form (asset form, filtered list, sign-in) is rechecked in its own task and in T-17. F-11.AC-05: the server and NDS validation messages of the sample form only.

## Steps and expected result
Run the app in Development as an administrator (see the T-02 notes; `DevelopmentShell__Role=admin`), open `/dev/language-check`.
1. Type an asset name (Arabic), notes (Arabic and English), choose a category, choose the status "تالف", tick the checkbox, type a password, scroll down. Tab to the language switch and press Enter. Expected: the page is English (`lang="en" dir="ltr"`), at the same address and scroll position; name, notes, category, status and checkbox are as typed; the password is empty (never saved); our session-storage entry is removed after use.
2. Keyboard: on `/`, Tab from the top. Expected: skip link, brand, then the language switch, with a visible outline; Space or Enter switches the language (AX-4, AX-5).
3. Submit the form empty. Expected: the NDS browser check shows its own "هذا الحقل مطلوب" in Arabic and "This field is required" in English (NDS words, D-026). Switch after the error: the typed notes are kept.
4. Post the form directly (no browser check) with an empty name and 501-character notes. Expected: the server's messages name the field in the page language: "الحقل «اسم الأصل» مطلوب." / "Asset name is required.", "يجب ألا يزيد الحقل «ملاحظات» على 500 حرفًا." / "Notes must be at most 500 characters."
5. The page shows today's date as DD/MM/YYYY in both languages (BR-13).

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-18 | 9cbc4bd + T-03 working tree · Claude desktop app's built-in browser (Chromium), `http://localhost:5080`. Step 1: all values kept, password empty, scrollY 268.8 kept, only NDS's own `nds-scroll:` entry left in session storage. Step 2: third Tab is the switch, outline solid 1.6 px, Space switched. Steps 3–5 as expected ("18/12/2026" in both languages). | Pass | — |
