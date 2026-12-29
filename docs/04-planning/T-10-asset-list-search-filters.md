# T-10 — Asset list, search and filters
Status: Done (2026-12-29) · Notes: [T-10 implementation](../05-implementation/T-10-asset-list-search-filters.md) · Tests: TC-34 to TC-37
Features: F-09
Decisions: D-009, D-010
Size: M (about 1 day added by CHG-03) · Week 3 · Depends on: T-04, T-06, T-07, T-09

## What
- Build `/assets` with the filter form from the `assets.html` and `assets-empty.html` prototypes:
  - search by number (digits 0–9 or ٠–٩) or by name, with the BR-23 normalization applied to both `name_search` and the search text (CHG-01); list ordered newest first when there is no search text; category filter sorted per interface language;
  - name search by words (BR-24, CHG-03): every word must be in the name, in any order; a leading «ال» in a search word is ignored when at least three letters remain; names holding the whole text as one phrase come first, then newest first;
  - category and status filters, multi-select;
  - registration-date range, inclusive whole Saudi days;
  - clear all.
- Show a paged list with the result count, and a "no assets found" message.
- Build one shared filter object, reused by the map points endpoint (T-11) and the dashboard (T-16), for BR-11.

## Recommended approach and why
- **Approach.** The filters are a normal GET form whose values live in the address. One `AssetFilter` class turns the address into one SQL query.
- **Why it suits the business.**
  - BR-11 says the list and the map always show the same result. One filter object makes that true by construction, not by keeping two pieces of code in step.
  - Filters in the address let users bookmark or share a view, for example "needs maintenance in category X".
  - The form works with the keyboard and without JavaScript (AX-4).
- **Word search (CHG-03).** One "contains" test per word on the existing `name_search` column, inside `AssetFilter`, so the list and the map change together. It needs no new column, index or tool.
- **Rejected for the word search.** Similarity scoring (some words, typing mistakes): it returns unrelated assets in the list, on the map and in the count (Q-42; kept as FP-23).
- **Rejected alternative.** A JavaScript-only filter panel calling a JSON API. It feels smoother, but it duplicates the filter logic and is harder to make accessible.

## Done when
- [x] One automated test per BR-23 rule (1–10) passes, using the Q-40 examples (CHG-01).
- [x] One automated test per BR-24 rule (1–3) passes, using the examples in F-09.AC-07, AC-21 and AC-22 (CHG-03). They include a word that is missing from the name (no match), and `%` and `_` typed as ordinary characters.
- [x] The map points endpoint returns the same assets as the list for a search of several words (BR-11). Tested here on the shared filter (TC-34), and in T-11 on the endpoint (TC-38).
- [ ] All F-09 acceptance criteria pass, including the language and AX criteria. **Open:** AC-20 needs a person with a real phone and real zoom (T-18), and AC-15 has its final measurement in T-20: met on the computer (TC-84), the phone is open (TC-86). The other 20 criteria pass; AC-05, AC-12 and the "opening an asset" part of AC-17 were finished in T-11.
- [x] Tests:
  - each filter, and the combination of all filters;
  - date-range edges at midnight Saudi time;
  - «احمد» finds «أحمد».
- [x] Search and filtering take 2 s or less with 10,000 assets on the test machine (first measurement; final measurement in T-20).
