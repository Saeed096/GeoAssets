---
name: process-traceability
description: Use when creating, updating or checking Features (F-xx), Tasks (T-xx), Bugs (BUG-xx) or Releases (R-x) in this project, or when asked whether the work is traceable / complete.
---

# Process traceability

Every work item lives in its phase folder as one Markdown file: `<ID>-short-name.md` (releases: `R-x.md`).

## Picking the next ID
1. List the files in the target folder (include `Status: Dropped` items).
2. Take the highest existing number + 1. Keep the padding (`F-07`, `T-12`, `BUG-03`; releases unpadded `R-2`).
3. Never reuse or renumber an ID.

## Required links
| Item | Folder | Must link to |
|---|---|---|
| `F-xx` | `docs/02-features/` | the business goal in `docs/01-business-analysis/` |
| `T-xx` | `docs/04-planning/` | ≥1 existing `F-xx` |
| `BUG-xx` | `docs/06-testing/` | exactly 1 existing `T-xx` |
| `R-x` | `docs/07-release/` | every `F-xx` it ships |

If the parent does not exist yet, create the parent first (or ask the user) — never create an orphan.

## Templates

**Feature**
```markdown
# F-xx — <name>
Status: Proposed | Agreed | Done | Dropped
Source: <business goal>
Priority: Must | Should | Could
## Description
## Acceptance criteria
- [ ] ...
```

**Task**
```markdown
# T-xx — <name>
Status: Todo | In progress | Done | Dropped
Features: F-xx[, F-yy]
Decisions: D-xxx (if any)
## What
## Done when
```

**Bug**
```markdown
# BUG-xx — <name>
Status: Open | Fixed | Won't fix
Task: T-xx
Severity: Blocker | Major | Minor
## Steps to reproduce
## Expected / Actual
```

**Release**
```markdown
# R-x — <name>
Date: YYYY-MM-DD
Features: F-xx, F-yy
Known open bugs: BUG-xx (or none)
## Notes
```

## Traceability check
Run when asked "is it traceable/complete" and before any Release:
- Every `T-xx` links to an existing `F-xx`.
- Every `BUG-xx` links to an existing `T-xx`.
- Every `R-x` lists only existing `F-xx`.
- Every non-dropped `F-xx` is covered by ≥1 `T-xx`.
- Every `F-xx` shipped in a release has all its tasks `Done`.

Report findings as a short table: item, problem, suggested fix. Do not fix silently.
