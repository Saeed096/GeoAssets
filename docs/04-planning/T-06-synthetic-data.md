# T-06 — Synthetic data loader (10,000 assets, 50 users)
Status: Done (2026-12-28) · Notes: [T-06 implementation](../05-implementation/T-06-synthetic-data.md) · Tests: TC-14
Features: F-14
Decisions: D-010, D-016
Size: S · Week 2 · Depends on: T-04

## What
- Add a repeatable command that loads:
  - 10,000 active assets;
  - 50 users (both roles);
  - a set of categories.
- Rules for the assets:
  - inside the Kingdom and spread over several regions;
  - all categories and all three statuses;
  - some with photos and notes;
  - names in Arabic and in English.
- Mark every row `is_synthetic`.
- Include a few prepared pairs at 9.9 m, 10 m and 10.1 m for the F-07 tests.

## Recommended approach and why
- **Approach.** Generate the data with a fixed random seed. Place points near real towns using the approved boundary, so every point passes BR-3.
- **Why it suits the business.**
  - The client said no real data is used (Q-05, Q-08), but asked for realistic performance proof.
  - A fixed seed gives the same data every run, so measurements and demo screenshots can be repeated and compared.
  - Prepared 10 m pairs make the nearby rule provable in front of the client.
- **Rejected alternative.** Random points in a rectangle around the Kingdom. Faster to write, but many points would fall outside the borders or at sea, which breaks BR-3 and looks wrong on the map.

## Done when
- [x] One command loads the data into an empty database. Running it again gives the same data.
- [x] Every synthetic asset passes the inside-Kingdom check and the field rules (BR-12).
- [x] The data is clearly marked as not real (F-14).
