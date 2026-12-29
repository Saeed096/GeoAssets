# TC-69 — First language, remembered choice, category names and dates
Criteria: F-11.AC-01, F-11.AC-03, F-11.AC-07, F-11.AC-08 · Task: T-17 · Kind: Manual
Languages / devices: AR + EN · computer (1280 × 800)

## Steps and expected result
1. A browser without cookies that asks for English opens `/`, `/sign-in`, `/assets` and `/access-denied`: the sign-in page is in Arabic, right to left.
2. Choose English on the sign-in page and sign in: the dashboard is in English. The same with Arabic. Sign out: the language stays.
3. Choose the other language while signed in, then sign out: the sign-in page keeps the new choice. After a session timeout the language stays too.
4. The cookie of the language is kept for one year, not only until the browser closes.
5. Category names follow the language in the dashboard, list, filter menu, applied filters, asset form, details and nearby warning.
6. Every date in every state of TC-67 is Gregorian DD/MM/YYYY with the digits 0–9, in both languages. The calendar shows Gregorian months.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 · steps 1–6, by Claude, in Edge driven by a script. Step 4: 365 days, not a session cookie; a real restart of the browser was not done. Step 6: 876 dates in the texts of all states, none in another format | Pass | — |
