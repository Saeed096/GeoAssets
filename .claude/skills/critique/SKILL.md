---
name: critique
description: Read-only critique of the thinking behind ONE project artifact — an analysis, a feature, a design or decision record D-xxx, a plan or task T-xx, or Claude's own recommendation, plan or reasoning in the conversation. Challenges the logic, not the code. Reports evidence-backed findings ranked by severity, each with a suggested fix: unhandled edge cases, unstated assumptions, better alternatives with trade-offs, contradictions, weak reasoning, and traceability breaks. Saves the report as docs/reviews/CR-xx. Use this skill whenever the user asks to critique, challenge, sanity-check, stress-test, "poke holes in", "what's wrong with", "what did we miss", "are you sure", "convince me" or "is this solid" about a plan, feature, decision or something Claude proposed, even without the word "critique". Also offer it (one line, do not run unasked) before presenting any phase output for agreement. Not for testing code or finding bugs (phase 06, BUG-xx), creating F/T/BUG/R items (process-traceability), recording decisions (decision-record) or processing client briefs (business-analysis).
---

# Critique

Challenge the **thinking** in one artifact before it is agreed or built on: is the reasoning sound, is anything assumed without saying so, was a better option ignored, does it fit what the client approved? In this project every phase builds on the one before, so a weak argument in the analysis becomes a wrong feature, then a wrong design, then rework. Critique is cheapest at the gate.

## What this skill is for — and not for
- **For:** analysis, features, designs and decision records, plans and tasks, and **Claude's own reasoning** — a recommendation, a proposed plan, an answer or a rationale given in this conversation.
- **Not for:** testing code, running the system, or hunting implementation bugs. That is phase 06 (Testing, `BUG-xx`). If the user asks for that, say so and point to the testing phase. When code is the target, judge only whether it does what the decision and the feature say (the *what* and *why*), not how well it is written.
- Stay at the level of decisions: ask "did the plan decide X, and is the choice sound?", not "is X implemented correctly?".

## Ground rules
- **Read-only.** Never edit the artifact under review, nor any other project document. The author (the user, or Claude in a later step with the user's OK) decides which findings to act on. The only file this skill writes is its own report. Why: a reviewer that silently "fixes" things erases the record of what was wrong and skips the user's agreement, which CLAUDE.md requires at every phase.
- **One artifact per run.** One file, one ID (`analysis.md`, `F-07`, `D-001`, `T-12`), or one piece of Claude's reasoning (a named message, recommendation or plan). Read related files as context and evidence, but report findings only about the target. For a whole phase, propose one run per artifact, starting with the one the others depend on.
- **Evidence or it isn't a finding.** Every finding names the file and section or line — or, for conversation reasoning, the message and its words — and quotes them (short, verbatim, Arabic kept as is). For something *missing*, the evidence is where it should be and what you searched for. A suspicion you cannot anchor goes under *Questions*.
- **Every finding has a suggested fix**, concrete enough to act on, and says where it would go (see "Routing fixes").
- **No technology assumptions.** The stack is decided in D-001. Until D-001 is accepted, phrase findings as decisions or behaviour that must be stated ("the design must say how the 10 m distance is measured"), never as a product or library choice.
- **Respect the approved scope.** Something the client excluded (FP-xx, analysis §3 "Out of scope") is not a gap. If the artifact *needs* it, that is a finding; if it would only be nice, list it under *Ideas outside scope* as a possible FP-xx.
- **Critique Claude as hard as anyone.** When the target is Claude's own reasoning, do not defend it. Read it as a sceptical reviewer who did not write it.
- **Don't pad.** Three real findings beat twenty weak ones. If a finding type has nothing, say "none found".

## Workflow
1. **Identify the target and its type** (analysis, feature, design/decision, plan/task, Claude's reasoning, code-against-decision). Read it in full. For conversation reasoning, quote the exact message being critiqued at the top of the report.
2. **Gather context.** Read what it must honour and what depends on it:
   - always `CLAUDE.md` and `docs/01-business-analysis/analysis.md` (BR-1..BR-22, AX-1..AX-7, §8 performance)
   - the items the target links to (F, D, T, Q, A, FP), and items that link to the target (search for its ID)
   - for Claude's reasoning: what the user actually asked, and the sources the reasoning claims to rely on
3. **Load the checklist** for the type from `references/artifact-checklists.md`.
4. **Load the domain references that apply** — they list the questions a plan, feature or design in this domain must answer:
   | The target touches… | Read |
   |---|---|
   | locations, map, distance, the inside-the-Kingdom rule, the nearby warning | `references/gis-coordinates.md` |
   | how a location enters, changes or is removed; missing or bad locations | `references/gis-geometry-validity.md` |
   | map display, search, filters, dashboard, performance targets, test data | `references/gis-large-datasets.md` |
   | anything users read or type: names, search, dates, numbers, layout | `references/arabic-rtl.md` |
5. **Hunt by finding type** (below). Go through each type on purpose: the easy findings come first, the valuable ones come from the type you would have skipped.
6. **Verify each candidate.** Re-open the evidence: is it really there, or really missing? Does another section already handle it? Is it inside the approved scope? Drop or downgrade what fails.
7. **Rank and write the report** with `references/report-template.md`, in English (Arabic quotes verbatim), and save it as `docs/reviews/CR-xx-<target-short-name>.md` (next free number, never reused; decided in D-002). The file is the full record, so the chat doesn't need to repeat it.
8. **Reply in chat, short, in the user's language.** The verdict, the counts by severity, each Blocker and Major finding in one or two lines (ID, what, why it matters), and a link to the CR file. Leave Minor and Note findings, options tables and long evidence to the file — a reader who wants them opens it. Why: a long chat reply buries the two things the user must decide on, and the file already keeps everything.
9. **Stop.** Ask which findings the user wants acted on. Do not start fixing.

## Finding types
| Type | What to look for |
|---|---|
| **Edge case** | Situations the plan or rule doesn't decide: limits (empty, maximum, exactly on a threshold, duplicates), unusual sequences (edit after delete, the last administrator), conditions (slow phone, no network, interrupted upload). Ask "what does the plan say happens when…" for each rule. Two that are easy to miss: **words with a project meaning** (when a rule says "active", "deleted", "inside the Kingdom", does the artifact apply the project's definition — e.g. "Out of service" is still active, BR-6?), and **check-then-act** (a check shown to the user before an action — is it still true when the action happens: after the user changes something, or another user saves in between?). |
| **Unstated assumption** | Something relied on but never said: a unit, a reference frame, a time zone, who does it, that data is clean, that users are online, that the client wants it. Check whether it is a recorded A-xx or a client answer; if not, it is unstated. |
| **Weak reasoning** | A conclusion that doesn't follow from its evidence; a claim with no source; certainty beyond the evidence; a recommendation made before alternatives were laid out; reasoning that answers a different question from the one asked; circular "because we chose it". Most common in Claude's own recommendations and in decision rationales. |
| **Better alternative** | A materially better way to meet the same requirement. Give at least two options with trade-offs (scope, effort, risk, accessibility, growth) and one recommendation with reasons — the client asked for this format in every phase. Never a stack choice before D-001. |
| **Contradiction** | Two statements that cannot both hold: inside the target, or between the target and an upstream source (BR-xx, a client answer, an accepted D-xxx, what the user asked). Quote both sides. |
| **Traceability break** | Links into and out of *this* artifact only: referenced IDs that don't exist or don't say what's claimed; a requirement it should carry but doesn't (e.g. AX-1..AX-7 or BR-21/BR-22 missing from a feature, design or plan); downstream gaps (a feature with no task) — **only once the downstream phase has started**. For the project-wide check, point to `process-traceability`. |

## Severity
The project's bug words, so there is one vocabulary.
| Severity | Meaning | Example |
|---|---|---|
| **Blocker** | Cannot be agreed or built on as is: breaks an approved rule, contradicts the client, or the reasoning's conclusion is wrong. | A design measures "10 m" in map units, so the nearby rule (BR-4) is wrong across the Kingdom. |
| **Major** | Likely rework later; a decision the plan needs is missing; a recommendation rests on an unchecked assumption. | A map feature never says how the keyboard user picks a point (AX-4). |
| **Minor** | Real but low impact: clarity, consistency, an unlikely and harmless case. | Two sections name the same status differently. |
| **Note** | Not a defect: a better alternative, a risk to watch. | A simpler way to show 10,000 assets that also helps AX-7. |

Rank by severity, then by how much later work depends on the finding.

## Routing fixes
- an unanswered business question → a new `Q-xx` / `A-xx` via `business-analysis`
- a choice between options → a `D-xxx` via `decision-record`
- missing or broken F/T/BUG/R links → `process-traceability`
- an idea outside the approved scope → a possible `FP-xx` (client approval needed)
- a wording, criterion or reasoning change → the target itself, by its author, after the user agrees

## Phase gates
Before presenting any phase output for agreement (analysis summary, feature set, D-xxx, plan, release), and after giving the user a significant recommendation, offer once: "Want a critique of <artifact> before you agree it?" Run only on a yes.
