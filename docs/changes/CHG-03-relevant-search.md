# CHG-03 — Relevant search: match by words, not by one connected phrase
Status: Approved (documents updated 2026-12-28; tests pending with T-10)
Requested: 2026-12-28 by the business owner (relayed by the user) · Source: [sources/change-request-relevant-search-2026-12-28.md](../01-business-analysis/sources/change-request-relevant-search-2026-12-28.md) · Question: [Q-42](../01-business-analysis/question-log.md)
Decided: 2026-12-28 by the user, for the business owner's request, option 2 · Closed: — (after the tests pass)

## Change
Searching for «النظم الجغرافية» must return an asset named «النظم الإدارية الجغرافية», even when no asset has exactly the searched name.

Today F-09.AC-07 says "Search by name finds assets whose name **contains the search text**". The whole text must appear as one connected phrase, so the example returns nothing. The writing rules of BR-23 (CHG-01) do not change that: they handle letters, not missing words in between.

The request fixes one thing: words in between must not prevent a match. It leaves open:
- the order of the results;
- whether «ال» matters («الجغرافية» against «جغرافية»);
- whether a name with only some of the words, or with a typing mistake, should match.

## Impact
For option 2 (recommended). Option 1 is the same without the order and «ال» parts.

| Item | Today | After the change | Action |
|---|---|---|---|
| Rules ([analysis §7](../01-business-analysis/analysis.md)) | BR-23 covers letters and list order | New BR-24 "Relevant name search". BR-23 rule 9 (newest first) applies when there is no search text | Add BR-24, note in BR-23 |
| [F-09](../02-features/F-09-asset-list-search-filters.md) AC-04, AC-07 | Newest first always; connected phrase | AC-07 matches by words; AC-04 limited to "no search text"; new criteria for «ال» and closest first | Edit + history line |
| [F-08](../02-features/F-08-asset-map-and-details.md) | The map shows the list result (BR-11) | Same rule; the map follows the new result by itself | No edit |
| [coverage.md](../02-features/coverage.md) | — | BR-24 → F-09, F-08 | Add row |
| [future-proposals.md](../01-business-analysis/future-proposals.md) | — | FP-23 holds the part of option 3 that was not chosen | Add row |
| [data-model.md](../03-design/data-model.md) | `name_search` + trigram index, one "contains" test | Same column and index, one "contains" test **per word**; an order rule when there is search text | Edit query section; no schema change |
| [T-10](../04-planning/T-10-asset-list-search-filters.md) (Todo) | One "contains" test | Splits the text into words, orders the results, tests per rule | Edit |
| [T-20](../04-planning/T-20-performance-measurement.md) (Todo) | Name search | Also a search of several words | Edit |
| [T-04](../04-planning/T-04-database-schema-and-boundary.md), decisions, prototypes | — | — | No change |
| Code | Search not written yet (T-01..T-03 done) | — | Nothing to rework |
| Tests | No TC for search yet | One test per part of BR-24 | Write with T-10 |

**Effort:** see the options; all of it inside T-10.
**Schedule effect:** no effect on the order of tasks. T-10 (3–4 days) grows by the chosen option's effort.

## Options for the client
| Option | What the user gets | Impact | |
|---|---|---|---|
| 1. All the words, in any order | «النظم الجغرافية» finds «النظم الإدارية الجغرافية». Results stay newest first. | About ½ day. A close match may sit below newer, looser ones. «الجغرافية» does not find «نظم جغرافية». | |
| 2. Option 1 + closest first + «ال» ignored | Names holding the exact phrase come first, then the rest, newest first in each group. «النظم الجغرافية» also finds «نظم جغرافية». | About 1 day. No new column or index. | **Recommended:** it covers the example and what "relevant" implies (the best match on top), and each result can still be explained: every word searched is in the name. |
| 3. Option 2 + some of the words, and typing mistakes | Also «النظم الإدارية» and «النظم الجغرفية» | About 3 days, plus tuning on real names. Unrelated assets appear in the list, on the map and in the result count (BR-11), which works against the "accurate display" goal. | Not recommended now; can be kept as a future proposal |
| 4. Keep today's search | Exact connected phrase | No effort. The business owner's example fails. | Not recommended |

Not covered by any option: words with the same meaning, and different forms of a word («نظام» / «نظم»).

## Decision
**Option 2: all the words, closest first, «ال» ignored.** Chosen by the user in the working session on 2026-12-28 («كل الكلمات + الأقرب أولاً»). The business owner's own words cover the example only; the order and «ال» rules are the user's choice.

## Applied
- [x] BR-24 added and BR-23 rule 9 noted in [analysis §7](../01-business-analysis/analysis.md)
- [x] [F-09](../02-features/F-09-asset-list-search-filters.md): AC-04 and AC-07 changed, AC-21 and AC-22 added, history line
- [x] [coverage.md](../02-features/coverage.md) row and the features index
- [x] [data-model.md](../03-design/data-model.md) §2–3 and [interfaces.md](../03-design/interfaces.md) (`q`)
- [x] [T-10](../04-planning/T-10-asset-list-search-filters.md), [T-20](../04-planning/T-20-performance-measurement.md) and the [planning README](../04-planning/README.md)
- [x] FP-23 added to [future-proposals.md](../01-business-analysis/future-proposals.md)
- [ ] Tests for BR-24 rules 1–3 pass (with T-10). Then set Status: Done.
