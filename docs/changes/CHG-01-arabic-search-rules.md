# CHG-01 — Arabic search and list-order rules for F-09
Status: Approved (documents updated 2026-12-14; tests pending with T-09 and T-10)
Requested: 2026-12-14 by the team (manager review [2026-12-13-answers-ar.md](../manager-review/2026-12-13-answers-ar.md) §1.3; proposal approved by the user 2026-12-14) · Client question: [Q-40](../01-business-analysis/question-log.md) ([AR](../01-business-analysis/client-questions-r5-ar.html) · [EN](../01-business-analysis/client-questions-r5-en.html))
Decided: 2026-12-14 by the client, option 1 ([source](../01-business-analysis/sources/answers-round-5-2026-12-14.md)) · Closed: — (after the tests pass)

## Change
F-09 (Agreed 2026-12-11) has only two search criteria:
- "Search by asset number finds the asset with that number."
- "Search by name finds assets whose name contains the search text, in Arabic or English."

It does not define:
- how Arabic writing variants match;
- Arabic-Indic digits;
- extra spaces or English letter case;
- the order of the list and of category lists.

Design answer 1 (letter normalization) was our interpretation and was never confirmed by the client. Ten rules are proposed to the client in Q-40.

## Impact
| Item | Today | After the change (if option 1) | Action |
|---|---|---|---|
| Rules (analysis §7) | No search-matching rule | BR-23 "Search matching and list order" holding rules 1–10 | Add BR-23 with source Q-40 |
| [F-09](../02-features/F-09-asset-list-search-filters.md) | 2 search criteria; no order | New criteria for rules 1–8; list order newest first (9); category filter sorted per language (10); "no results" message as a whole sentence in each language | Edit + `## History` line |
| [F-03](../02-features/F-03-category-management.md) (F-04, F-05 use its list) | Category lists not ordered | Categories sorted per interface language (rule 10) | Edit F-03 + history line |
| [coverage.md](../02-features/coverage.md) | — | BR-23 → F-09 (primary), F-03/F-04/F-05 (rule 10), F-08 (BR-11 shares the filter) | Add row |
| [data-model.md](../03-design/data-model.md) | Trigram index on `assets.name`; design answer 1 covers rules 1–3 | A normalized search column (`name_search`) holding rules 1–5, 7, 8, with the trigram index on it; the same normalization applied to the search text in `AssetFilter` | Edit design. Mark design answer 1 "confirmed by Q-40" |
| [T-10](../04-planning/T-10-asset-list-search-filters.md) | Not started | Implements the normalization function, digits mapping, order; tests per rule | Edit (task not done yet) |
| Tests | No TC yet | One test per rule 1–10, plus the 2 s check with normalization on 10,000 assets (F-14) | Write with T-10 |
| Code | Not written | `Shared/AssetFilter` + the normalization function in `Shared/` (used by List, MapPoints, Counts) | — |

**Effort:** about 1 day, inside T-10, because nothing is built yet.
**Schedule effect:** none beyond T-10's estimate.

## Options for the client
| Option | Impact | |
|---|---|---|
| 1. All ten rules | Search finds assets despite common writing differences. No change to stored names. About 1 day in T-10. | **Recommended:** these are the most common Arabic writing differences, and they add no steps for users. |
| 2. With exceptions | Same as 1, minus the rules the client excludes | |
| 3. Exact text only | No extra work. Users may get "no results" for existing assets. | Not recommended |

## Decision
The client chose **option 1: all ten rules** (2026-12-14, relayed by the user: «موافق ع الاختيار الاول»).

## Applied
- [x] BR-23 added to [analysis §7](../01-business-analysis/analysis.md)
- [x] [F-09](../02-features/F-09-asset-list-search-filters.md) criteria and history line
- [x] [F-03](../02-features/F-03-category-management.md) criterion and history line (rule 10). F-04 and F-05 take their category list from F-03, so they need no edit.
- [x] [coverage.md](../02-features/coverage.md) row and the features index
- [x] [data-model.md](../03-design/data-model.md): `name_search` column, trigram index moved to it, design answer 1 confirmed
- [x] [T-10](../04-planning/T-10-asset-list-search-filters.md) and [T-09](../04-planning/T-09-category-management.md) updated
- [ ] Tests for rules 1–10 pass (with T-09 and T-10). Then set Status: Done.
