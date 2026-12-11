# Writing client questions

The question log goes to a real client, so questions must be understandable without our internal notes, polite, and fast to answer.

## Priority
| Priority | Meaning | Rule of thumb |
|---|---|---|
| **P1** | Blocks scope or feature definition | Without the answer we can't say what we're building, or we'd likely build the wrong thing. |
| **P2** | Changes the shape of a feature | We know *what* but the answer changes rules, flows, roles or volumes. |
| **P3** | Detail or clarification | The default assumption is probably fine; confirming saves rework later. |

Order the log P1 → P2 → P3, and group by area inside each priority. Aim for a short P1 list (usually ≤ 10); if everything is P1, nothing is.

## Every question has
- **Question** — one question, in business language, answerable by the client. No jargon, no technology.
- **Why we ask** — the gap or domain fact behind it (link G-xx, `[S-n]`).
- **What depends on it** — what changes in scope, rules or later phases depending on the answer.
- **Default if unanswered** — the assumption we'll work with, linked to its A-xx.
- **Type** — `Clarify` (from the brief) or `Unasked` (something the client didn't think of, usually from research or the gap checklist).
- **Status** — Open / Answered / Default accepted / Withdrawn, plus round number.

## Good questions
- Offer options when the space is known: "Do approvals happen (a) per asset, (b) per batch, or (c) something else?" — faster to answer and reveals what we assumed.
- Ask for examples and numbers: "Roughly how many … per month?" rather than "Is volume high?".
- Ask about exceptions: "What happens when … is rejected / late / wrong?"
- Ask about the business reason behind a stated solution: "You mentioned X — what problem does it solve for you?"
- One topic per question. Split compound questions.

## Avoid
- Leading questions that assume the answer.
- Questions answered in the brief (re-read before asking).
- Questions about technology, tools or implementation.
- Questions we could answer with research (research first, then confirm).

## Self-check before presenting
- [ ] Every G-xx links to at least one Q-xx or A-xx.
- [ ] Every Q-xx has why / depends-on / default, and its default exists in `assumptions.md`.
- [ ] At least a few `Unasked` questions exist, grounded in the domain primer.
- [ ] Every domain claim in the primer and analysis has `[S-n]` or is an A-xx.
- [ ] No technology, stack or product suggestions anywhere.
- [ ] No F-xx written.
- [ ] P1 list is short and each P1 truly blocks scope.
- [ ] IDs are sequential and none reused.
