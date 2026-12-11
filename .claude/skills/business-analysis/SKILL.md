---
name: business-analysis
description: Phase 01 Business Analysis for this project. Restates a client's business description in structured form, researches the business domain on the web with cited sources, finds gaps, contradictions and hidden assumptions, and produces prioritized client questions (including ones the client didn't think of). Also processes the client's answers in follow-up rounds. Use this skill whenever the user pastes or attaches a business description, brief, RFP, requirements, meeting notes or client email, or says things like "analyze this business", "find gaps", "what are we missing", "prepare questions for the client", "the client answered", even if they don't mention "business analysis".
---

# Business Analysis (phase 01)

The goal is to understand the client's business **before** any feature or design work, and to make every unknown visible: either answered by the client, or written down as an explicit assumption with a default. Unknowns that stay silent become wrong features later, which is far more expensive than asking now.

## Boundaries
- **Business level only.** Describe what the business does, who is involved, rules, volumes, constraints, outcomes. Do not suggest technologies, stacks, architectures, tools or products — that belongs to Design (D-001). If the client's brief names a technology, record it as a stated constraint and ask *why* (the business reason), nothing more.
- **No features.** Do not write F-xx. You may list "candidate feature areas" at the end of `analysis.md` as input for phase 02.
- **Ideas go to proposals, not scope.** Valuable ideas outside the approved scope (including anything the client excludes "for now") go to `future-proposals.md` as FP-xx with benefit, suggested priority, size and impact. They are never requirements until the client approves them. The client explicitly asked to keep receiving such proposals.
- **Cite or label.** Every domain claim from research cites a source (see `references/research-and-sources.md`). Anything not stated by the client and not verified by a source is an assumption (A-xx). Never present a guess as a fact.

## Outputs — all in `docs/01-business-analysis/`
| File | Content | IDs |
|---|---|---|
| `domain-primer.md` | What this industry/domain is, how it usually works, regulations, key actors — all cited | — |
| `analysis.md` | Structured restatement of the client's business | — |
| `gap-register.md` | Gaps, contradictions, hidden assumptions, risks | `G-01` … |
| `question-log.md` | Prioritized client questions and their answers | `Q-01` … |
| `assumptions.md` | Everything we assume until confirmed | `A-01` … |
| `glossary.md` | Client and domain terms, with source | — |
| `future-proposals.md` | Ideas outside the approved scope, with benefit, priority, size, impact | `FP-01` … |

Templates for every file: `references/templates.md`. IDs are sequential, never reused; items are closed or superseded, never deleted.

## Mode A — initial analysis (new description)
1. **Read the input fully.** Save the original text verbatim as `docs/01-business-analysis/sources/brief-<YYYY-MM-DD>.md` so every later statement can be traced back to it.
2. **Restate** the business into `analysis.md` using the structure in `references/templates.md`. Tag every statement with its origin: `[client]` (quote or paraphrase of the brief), `[research: S-n]`, or `[assumption: A-xx]`. Keep the client's own words for key terms and add them to `glossary.md`.
3. **Research the domain** on the web following `references/research-and-sources.md`. Write `domain-primer.md`. Research is to make us ask better questions, not to decide for the client.
4. **Find gaps** by walking through `references/gap-checklist.md` against the restatement and the primer. Record each finding in `gap-register.md` with its type (Missing / Contradiction / Hidden assumption / Ambiguity / Risk) and the evidence.
5. **Write questions** following `references/question-guide.md`. Every gap leads to at least one question or one assumption. Include questions the client did not think of — the ones the domain research shows matter. Every Q-xx states **why we ask**, **what depends on the answer**, and the **default assumption if unanswered** (which is also an A-xx).
6. **Self-check** with the checklist at the end of `references/question-guide.md` before presenting.
7. **Report to the user** in chat: 3–5 line summary of the business, counts (G/Q/A), the P1 questions in full, and links to the files. Don't paste the whole files.

## Mode B — client answers (follow-up round)
Triggered when the user brings answers, meeting notes or a reply from the client. Follow `references/answer-rounds.md`: save the answers verbatim, update each Q-xx, confirm/reject A-xx, resolve or re-open G-xx, update `analysis.md`, move excluded-but-valuable items to `future-proposals.md`, and raise new questions as a new round. Report what changed.

## Exit of phase 01
The phase is ready to close when no P1 question is open (answered, or the user explicitly accepts its default assumption). Then write `ba-final-summary-<lang>.md` in the client's languages: purpose, success criteria, scope in/out, roles and permissions, asset data, rules, quality expectations, assumptions still needing client confirmation, pointers to future proposals and go-live considerations, and an approval block. The phase closes when the client approves it; the user decides to move to phase 02.
