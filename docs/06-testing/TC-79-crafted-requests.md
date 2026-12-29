# TC-79 — Crafted requests to the asset pages and the forms
Criteria: F-13.AC-06, F-13.AC-07 · Task: T-19 · Kind: Manual (a script against the Docker instance); steps 9 and 11 also automated (`HardeningTests`, trait `TC=TC-79`)
Languages / devices: not device-dependent

Production settings, over HTTPS, on a local instance with synthetic data. The requests go directly to the server, past the checks in the browser.

## Steps and expected result
1. Files that are not photos, sent under a photo name (SVG, HTML, ZIP, a JPG start followed by HTML), and one of 6 MB: refused with the message at the field, and nothing is saved. A request of 31 MB: 400.
2. A good PNG with a script after the picture and a path as its file name: saved. The photo that the server returns no longer has the script, and it is sent as `image/png` with `nosniff`.
3. HTML in the name and in the notes: shown as text in the list and in the details.
4. An edit with extra fields (another number, id, photo name, date, deleted and synthetic marks): only the asset in the address changes, and only its editable fields. Asset 1 is unchanged.
5. An edit with an old version: refused. A delete without the token: 400. A delete by a viewer: access denied. A delete of a number that does not exist: back to the list. After a delete the photo is not found.
6. Broken JSON, wrong types and numbers out of range to `/api/assets/check-location`, and a broken form: 400 without text.
7. A role that does not exist for a new user: refused with the message at the field.
8. A return address of another site at sign-in: ignored.
9. A null character in a text field: refused as any wrong text, without a server error.
10. Every error answer: no exception, no path, no database text.
11. A method that a page has no action for (`PUT`, `DELETE`, a post to a page without a form): 405.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 · Docker, Production · steps 1 to 8 and 10 | Pass | — |
| 2026-12-29 | cf2df09 · Docker, Production · step 9: the general error page (500), nothing saved | Fail | BUG-22 |
| 2026-12-29 | cf2df09 · extra check: a method that a page has no action for skips the check of that page | Fail | BUG-23 |
| 2026-12-29 | 820c44f + fixes · `HardeningTests` · steps 9 and 11 | Pass | BUG-22, BUG-23 (fixed) |
