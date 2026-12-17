# CHG-02 — Realistic estimate for the implementation plan
Status: Approved (planning documents updated 2026-12-17; dates are set after the two-week measurement)
Requested: 2026-12-13 by the team (manager review [2026-12-13-answers-ar.md](../manager-review/2026-12-13-answers-ar.md) §5) · Source: the manager review itself (no client text: the plan is an internal agreement)
Decided: 2026-12-17 by the manager, relayed by the user («موافق») · Closed: — (after the two-week measurement and re-dating)

## Change
The agreed plan (phase 04, 2026-12-13) says "about 7 weeks, one developer". That figure came from an assumption made at the start of the stack choice (6–8 weeks). It was never calculated from the tasks. The task sizes in the same plan do not fit it:
- **The sizes:** 7 × S (1–2 days), 10 × M (3–4 days) and 4 × L (about 5 days) add up to about 65 working days, about 13 weeks for one developer.
- **Example:** week 1 alone holds four M tasks, about 14 days.

The change replaces the 7-week schedule with:
- an estimate built from the tasks, plus bug fixing and client review;
- three scenarios;
- a commitment made only after measuring the real pace in the first two weeks.

## Impact
| Item | Today | After the change | Action |
|---|---|---|---|
| [04-planning/README.md](../04-planning/README.md) | "Tasks and schedule (about 7 weeks, one developer)", with a week per task | The same tasks, sizes and order. The week column shows **order only**. A new "Estimate" section holds the phase totals, the scenarios and the commitment rule | Edit |
| T-01..T-21 | Size and "Week N" in each file | **Sizes unchanged.** "Week N" stays as an order label until re-dating at the checkpoint | Re-date after the measurement |
| Features, rules, decisions | — | No change | — |
| Tests | None yet | None | — |
| Manager review §5 | Proposal | Approved | Updated 2026-12-17 |

**Effort:** documents only.
**Schedule effect:** the expected length moves from 7 weeks to 10–11 weeks (likely), within a range of 8–13.

## Options
| Option | Impact | |
|---|---|---|
| 1. Re-estimate from the tasks, and commit after measuring two weeks | Honest figure; the client gets a firm date after real data | **Recommended:** the 7-week figure is not supported by the plan's own sizes, and there is no data yet on the pace of working with AI on this project |
| 2. Keep 7 weeks and cut scope to fit | Needs dropping or shrinking features the client approved, through CHG-xx with the client | |
| 3. Keep 7 weeks unchanged | Likely miss, found late | Not recommended |

## Decision
Option 1, approved by the manager on 2026-12-17 (relayed by the user: «موافق»).

## Estimate (as approved)
| Phase | Tasks | Days |
|---|---|---|
| Foundation and risks | T-01..T-07 | 19 |
| Features | T-08..T-16 | 22 |
| Verification | T-17..T-20 | 8.5 |
| Delivery | T-21 | 2 |
| Bug fixing and re-test | about 20 % of the build | 10 |
| Client review and changes | showing and approving screens | 3 |
| **Total** | | **about 65 days ≈ 13 weeks** (rows sum to 64.5) |

| Scenario | Length | Meaning |
|---|---|---|
| Optimistic | 8 weeks | Claude builds the slices much faster, and most of the time goes to review |
| Likely | 10–11 weeks | First guess at the pace with Claude |
| Conservative | 13 weeks | The calculated estimate above |

**Commitment rule:**
1. After T-01 and T-02, compare actual days with estimated days.
2. Scale the whole plan by that ratio.
3. Then commit to a date with the client.

## Applied
- [x] [04-planning/README.md](../04-planning/README.md): schedule heading, "Estimate" section, week column as order (2026-12-17)
- [x] Manager review §5 marked approved (2026-12-17)
- [ ] Two-week measurement after T-01 and T-02, recorded in the planning README
- [ ] T-01..T-21 re-dated from the measured ratio, citing CHG-02. Then set Status: Done.
