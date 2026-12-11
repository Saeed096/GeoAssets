# GeoAssets — POC

## Process (strict, in order)
1. **Business Analysis** → `docs/01-business-analysis/`
2. **Features** (`F-xx`) → `docs/02-features/`
3. **Design** (decisions `D-xxx`) → `docs/03-design/`, `docs/decisions/`
4. **Planning** (`T-xx`, linked to features) → `docs/04-planning/`
5. **Implementation** (references `T-xx`) → `docs/05-implementation/`
6. **Testing** (`BUG-xx`, linked to tasks) → `docs/06-testing/`
7. **Release** (`R-x`, linked to features) → `docs/07-release/`

Do not start a phase before the previous one is agreed with the user. Do not write code before Planning is done.

## ID rules
| Prefix | Format | Must link to |
|---|---|---|
| Feature | `F-01` | business goal (phase 01) |
| Task | `T-01` | ≥1 `F-xx` |
| Bug | `BUG-01` | 1 `T-xx` |
| Release | `R-1` | the `F-xx` it ships |
| Decision | `D-001` | affected `F-xx` / `T-xx` |
| Gap / Question / Assumption (phase 01) | `G-01` / `Q-01` / `A-01` | each other (G → Q and/or A) |
| Future proposal (phase 01+) | `FP-01` | its source Q-xx / G-xx; becomes an `F-xx` only after the client approves it |

- IDs are sequential, never reused, never renumbered. Removed items are marked `Status: Dropped`, not deleted.
- One file per item: `<ID>-short-name.md`.
- Use the `business-analysis` skill for phase 01 (client briefs, gaps, questions, client answers).
- Use the `process-traceability` skill when creating or checking F/T/BUG/R items.

## Tech stack
**TBD** (decided in Design phase, see D-001). Do not assume or suggest a stack before D-001 is accepted.

## Decisions
Every decision (stack, architecture, scope, tooling, process changes) is recorded in `docs/decisions/` with **the alternatives considered and the reason why** the choice was made. Use the `decision-record` skill. Accepted decisions are never edited; supersede them with a new record.

## Working with the client
- Whenever the client must choose, present the alternatives, the impact of each, and one recommendation with clear reasons. The client asked for this to continue in every phase (BA round 3).
- Client-facing documents are bilingual: Arabic first, English available.
- Ideas outside the approved scope go to `docs/01-business-analysis/future-proposals.md` (FP-xx). They become requirements only after client approval.
- Accessibility AX-1 to AX-7 and language rules BR-21/BR-22 (`docs/01-business-analysis/analysis.md`) must appear in feature acceptance criteria, design and tests.
