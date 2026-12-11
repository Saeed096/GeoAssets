# D-002 — Keep critique reports as CR-xx files
Status: Proposed
Date: 2026-12-11
Related: all phases (process change); skill `.claude/skills/critique/`

## Context
A new project skill, `critique`, critiques the thinking in one artifact at a time (analysis, feature, design or decision, plan or task, or Claude's own reasoning) and reports findings ranked by severity, each with evidence and a suggested fix. It never edits the artifact it reviews. We need to decide where its reports live. Keeping them is a process change, because it adds a new item type and folder next to the IDs fixed in `CLAUDE.md`, so it is recorded here.

The client asked to see alternatives, impact and a recommendation at every phase (BA round 3); review findings are often the evidence behind those recommendations and behind later Q-xx, D-xxx or FP-xx items.

## Options considered
### Option A — Chat only (do nothing)
- Pros: strictly read-only; no new ID or folder; no process change.
- Cons: findings vanish when the conversation ends; a finding cannot be cited from a later Q-xx, D-xxx or commit; no record of what was checked before a phase was agreed.

### Option B — Chat, save a file only on request
- Pros: no clutter when a review is informal.
- Cons: inconsistent record — some gates reviewed on file, some not; still needs the CR-xx ID and folder for the saved ones, so the process change is the same.

### Option C — Chat and a saved file `docs/reviews/CR-xx-<target>.md` every time
- Pros: every review is traceable; findings have stable IDs (`CR-xx.n`) that later items can cite; a "Resolution" section records which findings were accepted, rejected or deferred; shows the client that phase outputs were challenged before agreement.
- Cons: one more folder and ID prefix to maintain; one file per review.

## Decision
Option C: every critique is shown in chat and saved as `docs/reviews/CR-xx-<target-short-name>.md`.

## Rationale
The project's process depends on traceability (CLAUDE.md ID rules) and on showing the client reasoned choices. Option A loses exactly the evidence those rules exist to keep. Option B needs the same new ID and folder as C but keeps an incomplete record. The cost of C — one short file per review — is small for a POC with seven phases.

## Consequences
- After acceptance, add to `CLAUDE.md` ID rules: `CR-xx` | Critique report | links to the one artifact it reviews (file or ID); never reused; findings are `CR-xx.n`.
- Create `docs/reviews/README.md` describing the folder.
- CR files are not phase outputs and do not gate a phase on their own; the user decides which findings to act on.
- Until this record is accepted, the `critique` skill should show its report in chat and ask before writing to `docs/reviews/`.
