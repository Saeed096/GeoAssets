# D-019 — Change control for approved requirements (CHG-xx)
Status: Accepted (approved by the user, 2026-12-14)
Date: 2026-12-14
Related: every F-xx, T-xx and D-xxx; process (CLAUDE.md ID rules); manager review [2026-12-13-answers-ar.md](../manager-review/2026-12-13-answers-ar.md) §1.2

## Context
- **The approved baseline.** The business analysis (phase 01) is approved by the client, and the features (phase 02), design (03) and plan (04) are agreed.
- **The manager's question.** The manager asked how a change to a requirement or business rule after approval is handled, and how its effect on features, design, decisions, tasks and tests is managed.
- **What happens today.** Changes are handled, but informally: client round 4 led to D-013 being superseded by D-017, a new D-018, and edits to T-04, T-05, T-07, T-19 and T-21. Nothing names the change, or records its impact analysis and the client's choice in one place.
- **Why not `CR`.** The usual name, "CR" (change request), is already used for critique reports (D-002).

## Options considered
### Option A — A change record `CHG-xx`, one file per change in `docs/changes/`
- Pros:
  - **One file per change.** Each file holds the request, its source, the impact found by following existing links, the client's choice and the list of updated items.
  - **Same style.** It matches the project's ID and one-file-per-item rules.
  - **Cheap to trace.** `CHG-xx` is easy to cite in features, tasks, commits and test results.
- Cons:
  - One more ID prefix and folder to keep up.
### Option B — Keep handling changes inside the question log and the affected files (current practice)
- Pros: no new process.
- Cons:
  - Neither the impact analysis nor the client's decision is recorded.
  - The scattered edits don't say why they happened.
  - This is the gap the manager pointed out.
### Option C — Track changes as GitHub issues
- Pros: built-in discussion and status.
- Cons:
  - It splits traceability between the repository files and GitHub, so everything is recorded twice for one developer.
  - Claude reads and updates repository files directly.
### Option D — Reuse the `CR` prefix for change requests
- Pros: the common industry name.
- Cons:
  - It clashes with critique reports (D-002).
  - An ID prefix must mean one thing.

## Decision
Option A. Changes to anything already approved or agreed are recorded as `CHG-xx` in `docs/changes/`, following the process and template in [docs/changes/README.md](../changes/README.md).

## Rationale
- **Answers the manager's question.** It does so with the least new machinery: the impact analysis reuses the existing links (BR → `coverage.md` → F-xx → acceptance criteria → D-xxx → T-xx → code slice → tests).
- **Fits vertical slicing.** Each task maps to one slice folder, so the code impact is visible quickly.
- **B, C and D rejected.** B leaves the gap open, C duplicates bookkeeping, and D breaks the one-meaning-per-prefix rule.

## Consequences
- **CLAUDE.md** ID rules gain a `CHG-01` row.
- **Where changes come from.** A client answer or reply that changes an approved item opens a CHG-xx. A new question that only clarifies does not.
- **Rules carried by every CHG-xx:**

  | Item affected | What happens |
  |---|---|
  | Feature | Edited, with a "Changed by CHG-xx" history line |
  | Accepted decision | Never edited: superseded by a new D-xxx |
  | Task not yet done | Edited |
  | Task already done | A new T-xx is added |
  | Affected tests | Marked for re-test |
- **Past changes.** The round-4 changes (2026-12-13) happened before this record and are not renumbered. They stay traced through the question log and D-017 / D-018.
- **Open follow-up.** The `process-traceability` skill should learn the CHG-xx links. That is a separate edit to `.claude/skills/`.
