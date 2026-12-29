# 04 — Planning

**Produces:** one file per task, named `T-xx-short-name.md`.
**IDs:** `T-01`, `T-02`, … — every task links to at least one `F-xx`.
**Exit:** every in-scope feature is covered by at least one task.

## Status
- Plan drafted and **agreed by the user on 2026-12-13** (phase 04 exit). Phase 05 may start.
- **2026-12-17:** the schedule was re-estimated by [CHG-02](../changes/CHG-02-realistic-plan-estimate.md). Tests follow [D-020](../decisions/D-020-test-cases-and-numbered-criteria.md): numbered criteria (F-xx.AC-nn) and test cases (TC-xx).
- **2026-12-28:** [CHG-03](../changes/CHG-03-relevant-search.md) (relevant search) adds about 1 day to T-10. Task order is unchanged, and no task is added.
- Inputs: the accepted design pack ([architecture](../03-design/architecture.md), [data model](../03-design/data-model.md), [interfaces](../03-design/interfaces.md)), D-001 and D-008..D-016.

## How the plan is built
Both choices below were approved by the user on 2026-12-13 ("approve the recommendations").

| Choice | Chosen | Why |
|---|---|---|
| **Slicing** | Mixed: a few foundation tasks, then **one vertical slice per feature** (architecture §1a). | The foundation is built once (skeleton, layout, language, database, sign-in). After that, each feature is delivered working, tested and demoable against its own acceptance criteria. The client judges the POC on exactly those criteria. |
| **Order** | **Risk first.** The map test with 10,000 points (T-05) and the open points of D-001 come in weeks 1–2. | If the riskiest assumption fails, there is still time for a fallback. This answers the manager-challenge question on performance. |

**Every task file states:**
- the features and decisions it serves;
- the size (S ≈ 1–2 days, M ≈ 3–4 days, L ≈ 5 days);
- the week and the tasks it depends on;
- what is built;
- **the recommended approach, why it suits the business, and the rejected alternative**;
- "Done when", including the language (BR-21, BR-22) and accessibility (AX) checks.

## Tasks and order
> **Changed by [CHG-02](../changes/CHG-02-realistic-plan-estimate.md) (approved 2026-12-17).** The original heading said "about 7 weeks, one developer". The task sizes add up to about 65 working days, so the **Week** column below now shows **order only**, not dates. See [Estimate](#estimate).

| Week (order) | Task | Features | Size |
|---|---|---|---|
| 1 | [T-01](T-01-project-skeleton-and-deployment.md) Project skeleton, Docker, test tooling | F-13, F-14 | M |
| 1 | [T-02](T-02-nds-layout-shell.md) NDS layout shell and NDS JS loading | F-11, F-12 | M |
| 1 | [T-03](T-03-bilingual-infrastructure.md) Bilingual infrastructure | F-11 | M |
| 1–2 | [T-04](T-04-database-schema-and-boundary.md) Database schema and Kingdom boundary | F-02, F-03, F-04, F-07, F-09, F-10 | M |
| 2 | [T-06](T-06-synthetic-data.md) Synthetic data loader | F-14 | S |
| 2 | [T-05](T-05-map-risk-spike.md) **Map risk test** (basemap, Arabic, 10,000 points, keyboard) | F-08, F-12, F-14 | L |
| 2 | [T-07](T-07-sign-in-and-access-control.md) Sign-in, roles, session, first administrator | F-01, F-13 | L |
| 3 | [T-08](T-08-user-account-management.md) User-account management | F-02 | M |
| 3 | [T-09](T-09-category-management.md) Category management | F-03 | S |
| 3 | [T-10](T-10-asset-list-search-filters.md) Asset list, search, filters | F-09 | M |
| 4 | [T-11](T-11-asset-map-and-details.md) Asset map, details, photos | F-08 | L |
| 4 | [T-12](T-12-register-asset.md) Register an asset | F-04 | L |
| 5 | [T-13](T-13-nearby-asset-warning.md) Nearby-asset warning (10 m) | F-07 | M |
| 5 | [T-14](T-14-edit-asset.md) Edit an asset and its status | F-05 | M |
| 5 | [T-15](T-15-delete-asset.md) Delete an asset (soft delete) | F-06 | S |
| 5 | [T-16](T-16-dashboard.md) Dashboard | F-10 | S |
| 6 | [T-17](T-17-bilingual-completeness-check.md) Bilingual completeness check | F-11 | S |
| 6 | [T-18](T-18-accessibility-and-devices-check.md) Accessibility and devices check | F-12 | M |
| 6 | [T-19](T-19-security-review.md) Security good-practice review | F-13 | S |
| 6 | [T-20](T-20-performance-measurement.md) Performance measurement | F-14 | M |
| 7 | [T-21](T-21-demo-environment-and-runbook.md) Demo environment, runbook, rehearsal | F-13, F-14 | S |

The estimates are planning sizes, not commitments. Dates are set after the two-week measurement (below).

## Estimate
Source: [CHG-02](../changes/CHG-02-realistic-plan-estimate.md), approved by the manager 2026-12-17. Each task is estimated as build (with Claude) + review (the user) + test, plus a reserve for bugs and client review.

| Phase | Tasks | Days |
|---|---|---|
| Foundation and risks | T-01..T-07 | 19 |
| Features | T-08..T-16 | 22 |
| Verification | T-17..T-20 | 8.5 |
| Delivery | T-21 | 2 |
| Bug fixing and re-test | about 20 % of the build | 10 |
| Client review and changes | showing and approving screens | 3 |
| Added by CHG-03 | T-10, relevant search | 1 |
| **Total** | | **about 66 days ≈ 13 weeks** (conservative) |

| Scenario | Length |
|---|---|
| Optimistic | 8 weeks |
| Likely | 10–11 weeks |
| Conservative | 13 weeks |

**Commitment rule:**
1. After T-01 and T-02, record actual days against estimated days here.
2. Scale the plan by that ratio, and re-date T-01..T-21 (CHG-02).
3. Then commit to a date with the client.

| Checkpoint | Estimated days | Actual days | Ratio | Committed length |
|---|---|---|---|---|
| T-01 (done 2026-12-18) | 3.5 (size M = 3–4) | 0.5 build with Claude (one session, 2026-12-18, including about 1 h waiting for D-021..D-023 approval). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-02 (done 2026-12-18) | 3.5 (size M = 3–4) | 0.5 build with Claude (one session, 2026-12-18, including about 1.5 h waiting for the D-024/D-025 approval). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-03 (done 2026-12-18) | 3.5 (size M = 3–4) | 0.5 build with Claude (one session, 2026-12-18, including about 0.3 h waiting for the D-026 approval). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-04 (done 2026-12-28) | 3.5 (size M = 3–4) | 0.5 build with Claude (one session, 2026-12-28). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-06 (done 2026-12-28) | 1.5 (size S = 1–2) | 0.5 build with Claude (one session, 2026-12-28). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-05 (done 2026-12-28) | 5 (size L) | 1 build with Claude (one session, 2026-12-28, including the waiting for D-028..D-031 and three phone measurements). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-07 (done 2026-12-28) | 5 (size L) | 1 build with Claude (one session, 2026-12-28). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-08 (done 2026-12-29) | 3.5 (size M = 3–4) | 0.5 build with Claude (one session, 2026-12-29). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-09 (done 2026-12-29) | 1.5 (size S = 1–2) | 0.5 build with Claude (one session, 2026-12-29). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-10 (done 2026-12-29) | 4.5 (size M = 3–4, plus about 1 by CHG-03) | 0.5 build with Claude (one session, 2026-12-29). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-11 (done 2026-12-29) | 5 (size L) | 0.5 build with Claude (one session, 2026-12-29). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-12 (done 2026-12-29) | 5 (size L) | 0.5 build with Claude (one session, 2026-12-29). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-13 (done 2026-12-29) | 3.5 (size M = 3–4) | 0.5 build with Claude (one session, 2026-12-29, in parallel with the other two of T-13, T-15 and T-16). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-14 (done 2026-12-29) | 3.5 (size M = 3–4) | 0.5 build with Claude (one session, 2026-12-29). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-15 (done 2026-12-29) | 1.5 (size S = 1–2) | 0.5 build with Claude (one session, 2026-12-29, in parallel with the other two of T-13, T-15 and T-16). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-16 (done 2026-12-29) | 1.5 (size S = 1–2) | 0.5 build with Claude (one session, 2026-12-29, in parallel with the other two of T-13, T-15 and T-16). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-17 (done 2026-12-29) | 1.5 (size S = 1–2) | 0.5 check and fixes with Claude (one session, 2026-12-29, in parallel with the other two of T-17, T-18 and T-19). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-18 (done 2026-12-29) | 3.5 (size M = 3–4) | 0.5 check and fixes with Claude (one session, 2026-12-29, in parallel with the other two of T-17, T-18 and T-19). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| T-19 (done 2026-12-29) | 1.5 (size S = 1–2) | 0.5 check and fixes with Claude (one session, 2026-12-29, in parallel with the other two of T-17, T-18 and T-19). **The user's review time is not yet included; add it before computing the ratio.** | — | — |
| After T-01, T-02 | — | — | — | — |

## Feature coverage (exit check)
| Feature | Tasks |
|---|---|
| F-01 Sign-in and access | T-07 |
| F-02 User accounts | T-04, T-08 |
| F-03 Categories | T-04, T-09 |
| F-04 Register asset | T-04, T-12 |
| F-05 Edit asset | T-14 |
| F-06 Delete asset | T-15 |
| F-07 Nearby warning | T-04, T-13 |
| F-08 Map and details | T-05, T-11 |
| F-09 List, search, filters | T-04, T-10 |
| F-10 Dashboard | T-04, T-16 |
| F-11 Bilingual | T-02, T-03, T-17 |
| F-12 Accessibility, devices | T-02, T-05, T-18 |
| F-13 Security, logs | T-01, T-07, T-19, T-21 |
| F-14 Performance | T-01, T-05, T-06, T-20, T-21 |

Every feature F-01..F-14 is covered by at least one task. Every task links to existing features.

## Concurrency test scenarios (F-14)
F-14 asks that concurrency scenarios be proposed **with reasons** during planning. The client set no concurrency figure (Q-32). With 50 accounts, the scenarios use realistic peaks rather than stress levels.

| # | Scenario | Why this one |
|---|---|---|
| C-1 | 10 viewers open the map and filter at the same time, while 2 administrators register assets | About 20 % of the 50 accounts active at once. This is a busy office hour, and it mixes reads with spatial writes. |
| C-2 | 25 users (half the accounts) open the dashboard and the list within one minute | Start of a working day or a management meeting: the heaviest realistic burst. |
| C-3 | 2 administrators save the same asset at the same moment | Proves design answer 4 (the second save is refused, not lost) and BR-15 for users. |

Pass rule: the F-14 targets (3 s pages, 2 s search) hold for the users in each scenario. The results are recorded in T-20. These IDs label scenarios inside this table only; they are not project IDs.

## Open items carried by the plan
| Item | Where | Owner |
|---|---|---|
| Kingdom boundary source and map borders (D-001 open points 2, 3) | Client answered Q-37..Q-39 on 2026-12-13: our engineering choice. D-018 accepted: OSM boundary + check against GEOSA map; T-04, T-05 | Closed (D-018 accepted) |
| NDS JS loading (open point 1) | T-02: D-024 accepted 2026-12-18, upstream prebuilt bundles from the pinned commit | Closed (D-024 accepted) |
| Connection for the 3 s target (F-14.AC-04) | D-032 accepted 2026-12-28: at least 10 Mbit/s, speed written down | Closed (D-032 accepted) |
| Basemap Arabic labels, keyboard on the map (open points 3, 4) | T-05: the keyboard works, the labels are correct, D-028 and D-030 accepted | Closed (T-05) |
| Arabic name-search normalization as an interpretation of F-09 (design answer 1) | Show to the client with the plan | User → client |
| Self password change (FP-21) | Client reconfirmed on 2026-12-13: out of scope, stays a future proposal | Closed |
| First-administrator setup and access recovery | Client asked for a secure technical mechanism (round 4). D-017 accepted; T-07, T-19, T-21 | Closed (D-017 accepted) |
| Test tools and accessibility tool | T-01, T-18, each as a new D-xxx | Team |
