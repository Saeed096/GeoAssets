# T-10 — Asset list, search and filters
Status: Todo
Features: F-09
Decisions: D-009, D-010
Size: M · Week 3 · Depends on: T-04, T-06, T-07, T-09

## What
- Build `/assets` with the filter form from the `assets.html` and `assets-empty.html` prototypes:
  - search by number (digits 0–9 or ٠–٩) or by name, with the BR-23 normalization applied to both `name_search` and the search text (CHG-01); list ordered newest first; category filter sorted per interface language;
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
- **Rejected alternative.** A JavaScript-only filter panel calling a JSON API. It feels smoother, but it duplicates the filter logic and is harder to make accessible.

## Done when
- [ ] One automated test per BR-23 rule (1–10) passes, using the Q-40 examples (CHG-01).
- [ ] All F-09 acceptance criteria pass, including the language and AX criteria.
- [ ] Tests:
  - each filter, and the combination of all filters;
  - date-range edges at midnight Saudi time;
  - «احمد» finds «أحمد».
- [ ] Search and filtering take 2 s or less with 10,000 assets on the test machine (first measurement; final measurement in T-20).
