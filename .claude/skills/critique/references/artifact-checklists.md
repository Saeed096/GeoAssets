# Checklists by artifact type

Use the section for the target's type, plus "All artifacts". These are prompts for thinking, not a form to fill: report only what you can evidence. The questions are about what was decided and why, not about how it is implemented.

## All artifacts
- Every ID it mentions (BR, AX, Q, A, G, FP, F, D, T, BUG, R) exists, and says what the target claims it says.
- AX-1..AX-7 and BR-21/BR-22 are present wherever the artifact touches screens, text or tests (CLAUDE.md requires them in feature criteria, design and tests).
- Numbers have units and limits (metres, seconds, MB, characters, inclusive or exclusive).
- Terms are used consistently with `docs/01-business-analysis/glossary.md` and the fixed status names (بحالة جيدة / Good, يحتاج إلى صيانة / Needs maintenance, خارج الخدمة / Out of service).
- Words with a project meaning are applied with that meaning: "active" includes "Out of service" (BR-6); "deleted" means soft-deleted and hidden everywhere (BR-5). A rule about "active assets" that never says this is an unstated assumption.
- Any check shown before an action (a warning, a validation) is still valid at the moment of the action: re-checked after the user changes the input, and on the values actually saved.
- No technology is assumed before D-001 is accepted.
- Nothing out of scope (FP-xx, analysis §3) has crept in as a requirement.

## Analysis (phase 01)
- Every gap G-xx leads to a Q-xx and/or an A-xx; no assumption is presented as a fact.
- Business rules do not contradict each other or the client answers they cite.
- Each rule answers "who, when, what happens on failure".
- Volumes and performance targets state their test conditions.
- Lifecycle states and transitions are complete (what can move where, and what cannot).

## Feature (phase 02)
- `Source:` links a business goal; `Rules:` lists every BR the feature must honour (compare with `docs/02-features/coverage.md`).
- Each acceptance criterion is testable: observable result, clear pass/fail, no "fast", "easy", "appropriate" without a number or a definition.
- Error paths are specified, not just the happy path: invalid input, missing permission, concurrent change, not found / already deleted.
- Role restrictions are stated for both roles (what the viewer sees and cannot do).
- Both languages and both directions are covered; AX items are specific to this screen, not copied boilerplate.
- "Out of scope" points to the right FP-xx.

## Design / decision record (phase 03)
- At least two real alternatives, including "keep current / do nothing" when relevant; the rejected ones are not strawmen.
- The rationale ties to F-xx, BR-xx and the performance targets, and to project size (POC, 10,000 assets, 50 accounts) — neither over- nor under-built.
- Consequences list follow-up work and risks; licensing and cost of any map provider or data source (analysis §9).
- Covers every F-xx in scope that it claims to (design exit criterion: design covers every F-xx).
- Does not block growth named in analysis §8–9 (multi-organization later, FP items) without saying so.
- GIS decisions state CRS, distance method, boundary data source, validation location (see the GIS references).
- Accepted records are not edited; a change appears as a new superseding record.

## Plan / task (phase 04)
- Each T-xx links ≥1 existing F-xx; every non-dropped F-xx is covered by tasks (local view only — full check is `process-traceability`).
- "Done when" is verifiable and includes tests, AX checks and both languages where relevant.
- Dependencies and order are stated; no task depends on an undecided D-xxx without saying so.
- Performance test scenarios exist, with reasons and documented conditions (analysis §8: 3 s pages, 2 s search, 10,000 assets; concurrency scenarios proposed here).
- Synthetic data plan matches reality (see `gis-large-datasets.md`).

## Claude's reasoning (any phase, in the conversation)
The target is a recommendation, plan, answer or rationale Claude gave. Quote it, then ask:
- **The question:** does it answer what the user actually asked, or a nearby easier question?
- **Evidence:** is each claim backed by a project file, a client answer (Q-xx), a cited source (S-n) — or by nothing? Which claims are presented as facts but are really assumptions?
- **Logic:** does the conclusion follow? Would the same evidence support a different conclusion just as well?
- **Alternatives:** were real alternatives laid out *before* the recommendation, with fair trade-offs — or is the losing option a strawman? Was "do nothing / keep current" considered?
- **Confidence:** is the certainty in the wording ("clearly", "always", "the best") matched by the evidence? Are risks and unknowns named?
- **Scope and process:** does it add scope the client didn't approve, skip a phase, or assume a technology before D-001? Does it respect the client's request for alternatives, impact and a recommendation?
- **Consistency:** does it contradict something Claude said earlier, a BR-xx, or an accepted D-xxx?
- **Fit:** is it sized for a POC (10,000 assets, 50 accounts), neither over- nor under-built?

## Code — only against its decision and feature (phase 05)
This skill does not review code quality or hunt bugs; that is phase 06. Check only the thinking:
- Does the change do what its T-xx, F-xx criteria and accepted D-xxx say — no more (scope creep), no less (a criterion silently dropped)?
- Does it quietly make a decision that should have been a D-xxx (a new dependency, a data rule, a changed behaviour)?
- Does it contradict a BR-xx or a client answer?

## Test plan (phase 06) — only its coverage of the decisions
- Does the plan test every criterion it claims to, including AX-1..AX-7, both languages and directions, phone and computer?
- Do performance tests state their conditions as analysis §8 requires?
- Bugs themselves (BUG-xx) are not critiqued here.
