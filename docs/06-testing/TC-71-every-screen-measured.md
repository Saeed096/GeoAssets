# TC-71 — Every screen measured: size, contrast, labels, messages, sideways scrolling
Criteria: F-12.AC-01 (partial), F-12.AC-03 (partial), F-12.AC-04 (partial), F-12.AC-05, F-12.AC-08 (partial), F-12.AC-09 (partial), F-12.AC-10 · Task: T-18 · Kind: Manual (own script)
Languages / devices: AR + EN · computer (1280 × 800), 200 % zoom (640 × 400 CSS px), phone portrait (375 × 812) and landscape (812 × 375), emulated

Why partial: a real phone, real browser zoom and a screen reader are TC-75, and the independent scan is TC-74. AC-10 passes with the next run, when the results of those two are recorded as well.

## Steps and expected result
In a separate Docker project with the 10,000 synthetic assets. A script opens every screen of [interfaces.md](../03-design/interfaces.md) §1 with its states (empty, errors, dialogs, menus), reads the values from the page and takes a screenshot.
1. The page does not scroll sideways. Only wide tables do, inside their own box. Dialogs fit the window, and their buttons stay in view. An unknown address shows a page of the system.
2. No text is smaller than 12 px.
3. Texts have a contrast of at least 4.5:1 with what is behind them (3:1 when large). The borders of fields have the NDS colour, 2.51:1, which the user accepted ([D-038](../decisions/D-038-field-borders-keep-the-nds-colour.md)).
4. Every field has a visible label or, for the search field, a name and a visible hint. Every button has a name that contains what it shows.
5. After saving a wrong form, each wrong field has a message that is linked to it and announced.
6. A status always has an icon or a sign besides its colour: list, map, details, forms and dashboard.
7. Every page has one main heading, no repeated `id`, no broken `aria` link, and the right language and direction.

## Result per screen
The first run, before the fixes and before D-038. Both languages, and all four sizes. **P** = pass, **—** = the screen has nothing of this kind. The AX-7 and phone results are from emulated sizes. AX-4 and AX-5 come from TC-72 and TC-73, and BUG-15 to BUG-17 from TC-74. BUG-16 does not show in Edge or Chrome.

| Screen (states) | AX-1 size | AX-2 contrast | AX-3 status | AX-4 keyboard | AX-5 focus | AX-6 labels, messages | AX-7 zoom | Phone width |
|---|---|---|---|---|---|---|---|---|
| Sign-in (normal, empty, wrong password) | P | BUG-12 | — | P | P | P | P | P |
| Forced password change (normal, two errors) | P | BUG-12 | — | P | P | P | P | P |
| Session ended | P | P | — | P | P | — | P | P |
| Access denied | P | P | — | P | P | — | P | P |
| General error page | P | P | — | P | P | — | P | P |
| Unknown address | BUG-11 | — | — | — | — | BUG-11 | BUG-11 | BUG-11 |
| Dashboard (administrator, viewer) | P | P | P | P | P | — | P | P |
| Asset list and map (all, filtered, empty, wrong date, shown on the map, viewer) | P | BUG-12 | P | P | P | BUG-13, BUG-15 | P | P |
| Asset details (administrator, viewer, not found) | P | P | P | P | P | — | P | P |
| Register an asset (normal, errors, assets nearby) | P | BUG-12 | P | P | BUG-10 | P | P | P |
| Edit an asset (normal, errors) | P | BUG-12 | P | P | BUG-10 | P | P | P |
| Nearby warning (dialog) | P | P | P | BUG-16 | P | — | P | P |
| Delete an asset (dialog, from the list and the details) | P | P | — | BUG-16 | P | — | P | P |
| Categories (list, delete dialog) | P | P | — | P | P | — | P | P |
| Category form (add, rename, errors) | P | BUG-12 | — | P | P | P | P | P |
| Users (both list pages) | P | P | P | P | P | BUG-17 | P | P |
| User form (create, errors, edit, own account) | P | BUG-12 | — | P | P | P | P | P |
| Users: new password (dialog) | P | BUG-12 | — | P | P | P | P | P |
| Users: deactivate, reactivate (dialogs) | P | P | — | P | P | — | P | P |
| Session warning (dialog) | P | P | — | BUG-16 | P | — | P | P |
| Header, user menu, language, side menu (every page) | P | P | — | P | BUG-14 | — | P | P |

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 · 42 screens and states in both languages, by Claude, in Edge driven by a script. 41 of them in four sizes give 328 measurements; the forced password change was measured in the same sizes with a script of its own, without the contrast figure, which comes from the same fields on the other forms. Steps 2, 5, 6 and 7 as expected on every screen of the system | Fail | BUG-11 (step 1), BUG-12 (step 3), BUG-13 (step 4) |
| 2026-12-29 | dd7b6f1 (with T-17, T-19 and the fixes) · 41 screens and states, 328 measurements. All steps as expected, except step 3: the field borders | Fail | BUG-12 |
| 2026-12-29 | The same measurements, step 3 as changed by D-038. The code did not change | Pass | BUG-12 (accepted, not fixed) |

## Observed, not a failure
- The smallest text is 12 px, in the map credit and the text of alerts. Everything else is 14 px or more.
- An empty field on the sign-in, category and user forms says "This field is required", next to its label. The asset forms name the field ("Enter the asset name. It is required."). Both can be understood; the second is better.
- On a phone the button of the side menu covers the edge of the page right after opening. Within 1.5 seconds it shrinks to a 13 px strip outside the text. The T-07 note about it needs no fix.
- When the location is missing, the help text under the map turns red together with the message.
- Contrast on the map itself was computed in TC-42 (step 11) and is not repeated here.
