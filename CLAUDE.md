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
| Bug | `BUG-01` | 1 `T-xx` and the failing `TC-xx` |
| Test case | `TC-01` | ≥1 numbered criterion `F-xx.AC-nn` and 1 `T-xx`; see D-020 |
| Acceptance criterion | `F-09.AC-07` | its feature; numbered in order, never renumbered (D-020) |
| Release | `R-1` | the `F-xx` it ships |
| Decision | `D-001` | affected `F-xx` / `T-xx` |
| Gap / Question / Assumption (phase 01) | `G-01` / `Q-01` / `A-01` | each other (G → Q and/or A) |
| Future proposal (phase 01+) | `FP-01` | its source Q-xx / G-xx; becomes an `F-xx` only after the client approves it |
| Critique report (any phase) | `CR-01` (findings `CR-01.1`, …) | the one artifact it reviews (file, ID or Claude message); see D-002 |
| Change (any phase after approval) | `CHG-01` | the approved items it changes (BR / F / D / T) and the client's source text; see D-019, process in `docs/changes/README.md` |

- IDs are sequential, never reused, never renumbered. Removed items are marked `Status: Dropped`, not deleted.
- One file per item: `<ID>-short-name.md`.
- Use the `business-analysis` skill for phase 01 (client briefs, gaps, questions, client answers).
- Use the `process-traceability` skill when creating or checking F/T/BUG/R items.
- Use the `critique` skill to challenge an analysis, feature, design, plan or Claude's reasoning; reports go to `docs/reviews/` (D-002).

## Tech stack
Accepted in [D-001](docs/decisions/D-001-tech-stack.md) (2026-12-13). Summary: [docs/03-design/tech-stack.md](docs/03-design/tech-stack.md).
- Backend: ASP.NET Core 10 + EF Core + Npgsql NetTopologySuite ([D-008](docs/decisions/D-008-backend.md))
- Frontend: server-rendered Razor Pages with NDS-vanilla CSS/JS as is, plus one map module ([D-009](docs/decisions/D-009-frontend.md))
- Database: PostgreSQL 18 + PostGIS, locations as `geography(Point, 4326)` ([D-010](docs/decisions/D-010-database.md))
- Maps: MapLibre GL JS 6 + self-hosted Protomaps basemap ([D-011](docs/decisions/D-011-maps.md))
- Compute spatial distances in the database, never in .NET (NetTopologySuite works in degrees).
- Open points 1–6 in D-001 are still undecided; do not treat their defaults as decisions.

## Decisions
Every decision (stack, architecture, scope, tooling, process changes) is recorded in `docs/decisions/` with **the alternatives considered and the reason why** the choice was made. Use the `decision-record` skill. Accepted decisions are never edited; supersede them with a new record.

## Working with the client
- Whenever the client must choose, present the alternatives, the impact of each, and one recommendation with clear reasons. The client asked for this to continue in every phase (BA round 3).
- Client-facing documents are bilingual: Arabic first, English available.
- Ideas outside the approved scope go to `docs/01-business-analysis/future-proposals.md` (FP-xx). They become requirements only after client approval.
- Accessibility AX-1 to AX-7 and language rules BR-21/BR-22 (`docs/01-business-analysis/analysis.md`) must appear in feature acceptance criteria, design and tests.
