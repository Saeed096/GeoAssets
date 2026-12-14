# T-09 — Category management
Status: Todo
Features: F-03
Decisions: D-010
Size: S · Week 3 · Depends on: T-07

## What
Build the category list, add, rename and delete, from the `categories.html` and `category-form.html` prototypes. Both names are mandatory and unique per language; English uniqueness ignores letter case (design answer 2). Delete is refused while any asset uses the category (BR-8).

## Recommended approach and why
- **Approach.** Each slice handler (create, rename, delete) checks the rules first and gives a clear bilingual message. The database constraints from T-04 catch anything missed.
- **Why it suits the business.**
  - Categories drive the counts on the dashboard and the filters.
  - A duplicate or a deleted category would split or lose counts. That hits the "accurate indicators" success criterion.
- **Rejected alternative.** Allow delete and move the assets to "uncategorized". It is convenient, but it contradicts BR-8, which the client chose.

## Done when
- [ ] Categories are sorted alphabetically in the interface language on this screen and in every category list (BR-23 rule 10, CHG-01).
- [ ] All F-03 acceptance criteria pass, including the language and AX criteria.
- [ ] Tests:
  - duplicate names per language, including English names that differ only by case;
  - delete refused when used by an active asset, and when used by a deleted asset.
