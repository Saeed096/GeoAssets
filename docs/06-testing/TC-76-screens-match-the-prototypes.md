# TC-76 — The main screens match the approved prototypes
Criteria: F-12.AC-01 (partial) · Task: T-18 · Kind: Manual (screenshots side by side)
Languages / devices: AR + EN · computer (1280 × 800) and phone portrait (375 × 812, emulated)

Promised to the manager in [2026-12-13-answers-ar.md](../manager-review/2026-12-13-answers-ar.md) ("المقارنة مع النموذج الأولي"). Partial: it compares the first window of six screens, not the part below it.

## Steps and expected result
1. Take the same screenshot of the prototype in `docs/03-design/ui/` and of the running system: dashboard, assets, asset details, register, categories, users.
2. The layout, order, colours and components are the same. Data and decided texts may differ.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 · 24 pairs, by Claude, in Edge driven by a script, compared by eye | Pass | — |

## Observed, not a failure
- At phone width the prototype file shows the language and user buttons in the header, and the system shows the menu button that opens them. The system is the behaviour checked and recorded in TC-06.
- Counts and the text next to them differ ("Matching assets: 10,000"), and the map help is longer. These came with T-10 and T-11.
- On the English page at phone width, an Arabic asset name that needs two lines is aligned to the right, and the number under it to the left.
