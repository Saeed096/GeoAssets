# Changes — طلبات التغيير (CHG-xx)
Decision: [D-019](../decisions/D-019-change-control.md) (Accepted 2026-12-14)

**What goes here:** any change to something already approved or agreed:
- a business rule (BR-xx) or accessibility item (AX-x);
- a feature (F-xx) or its acceptance criteria;
- an accepted decision (D-xxx);
- an agreed plan or task;
- the approved prototype.

**What does not:** a new question that only clarifies, a bug (BUG-xx), or an idea outside the scope (FP-xx in `future-proposals.md`).

**IDs:** `CHG-01`, `CHG-02`, … sequential, never reused. One file per change: `CHG-xx-short-name.md`.

## Process
1. **Record the request.** Create `CHG-xx-short-name.md` from the template below. Save the client's words verbatim in `docs/01-business-analysis/sources/`, and link them.
2. **Analyse the impact by following the existing links.**

   | Start from | Look in | Find |
   |---|---|---|
   | The rule (BR-xx / AX-x) | `docs/01-business-analysis/analysis.md` §7–8 | Current wording and source |
   | Features | `docs/02-features/coverage.md` | Owning feature and features that repeat the rule |
   | Acceptance criteria | Each `F-xx` file | Criteria that change |
   | Decisions | `docs/decisions/`, `docs/03-design/` | Decisions and design parts that change |
   | Tasks | `docs/04-planning/` (field `Features:`) | Tasks that change, done or not |
   | Code | `src/GeoAssets.Web/Features/<Area>/<UseCase>/` | Slices that change |
   | Tests | `docs/06-testing/` | Tests to change or re-run |
3. **Ask the client to decide.** Give the alternatives (do it now / keep as FP-xx / reject), the impact and effort of each, and one recommendation with reasons. The change waits until the client chooses.
4. **Apply** (only if approved):

   | Item affected | What happens |
   |---|---|
   | Feature | Edited, with a line under `## History`: `YYYY-MM-DD — Changed by CHG-xx: <what>` |
   | Accepted decision | Never edited: a new D-xxx supersedes it |
   | Task not yet done | Edited, citing CHG-xx |
   | Task already done | A new T-xx is added, linking the feature and CHG-xx |
   | Affected tests | Marked "needs re-test"; the feature goes back to "In progress" or "In test" until they pass |
   | Commits | Mention CHG-xx |
5. **Close.** When every listed item is updated and the re-tests pass, set `Status: Done` and fill in the closing date.

## Statuses
`Open` (recorded, impact being analysed) → `Waiting for client` → `Approved` / `Deferred (FP-xx)` / `Rejected` → `Done` (applied and re-tested).

## Template
```markdown
# CHG-xx — <short title>
Status: Open | Waiting for client | Approved | Deferred (FP-xx) | Rejected | Done
Requested: YYYY-MM-DD by <client / role> · Source: [sources/<file>](../01-business-analysis/sources/<file>)
Decided: YYYY-MM-DD by <client> · Closed: YYYY-MM-DD

## Change
What changes, in one or two sentences. Quote the client's words.

## Impact
| Item | Today | After the change | Action |
|---|---|---|---|
| BR-xx | | | Edit analysis |
| F-xx (criteria …) | | | Edit + history line |
| D-xxx | | | Supersede by D-yyy |
| T-xx | | | Edit / new T-yy |
| Code slice | | | |
| Tests | | | Re-test |

Effort: about N days, including re-test. Schedule effect: …

## Options for the client
| Option | Impact | |
|---|---|---|
| 1. Apply now | | **Recommended because …** |
| 2. Keep as FP-xx | | |
| 3. Reject | | |

## Decision
The client's choice, quoted, with its date.

## Applied
- [ ] Each item from the impact table, with a link once done
- [ ] Re-tests passed
```

## Index
| ID | Title | Status | Requested | Closed |
|---|---|---|---|---|
| [CHG-01](CHG-01-arabic-search-rules.md) | Arabic search and list-order rules for F-09 (Q-40) | Approved (tests pending with T-09, T-10) | 2026-12-14 | — |
| [CHG-02](CHG-02-realistic-plan-estimate.md) | Realistic estimate for the implementation plan (manager review §5) | Approved (re-dating after the two-week measurement) | 2026-12-13 | — |
| [CHG-03](CHG-03-relevant-search.md) | Relevant search: match by words, not by one connected phrase (Q-42) | Approved (tests pending with T-10) | 2026-12-28 | — |
