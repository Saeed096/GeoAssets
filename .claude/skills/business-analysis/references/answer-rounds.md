# Processing client answers (Mode B)

Each exchange with the client is a **round**. Round 1 is the initial question log; each reply starts the next round.

## Steps
1. **Save the reply verbatim** as `docs/01-business-analysis/sources/answers-round-<n>-<YYYY-MM-DD>.md`. Note who answered and how (email, meeting).
2. **Match answers to questions.** For each Q-xx answered: set Status `Answered (round n)`, add the answer summary and a link to the source file. If an answer is partial or unclear, keep it Open and add a follow-up note — don't guess.
3. **Update assumptions.** For each A-xx touched: `Confirmed`, `Rejected` (record what's true instead), or still `Open`. If the user says "go with the default", set the Q-xx to `Default accepted` and the A-xx to `Accepted by user (date)`.
4. **Update gaps.** Close G-xx that are fully resolved (`Resolved by Q-xx`). Re-open or add new G-xx if answers create new gaps or contradictions — including contradictions with earlier answers.
5. **Update `analysis.md` and `glossary.md`** with the new facts, tagged `[client, round n]`. Remove or correct anything the answers disprove; don't leave stale statements.
6. **New questions.** Answers often raise new questions. Add them as new Q-xx with `Round n+1`, applying `question-guide.md`. Re-check the domain primer if the answers move into an area not yet researched.
7. **Future proposals.** When the client puts something out of scope but values it ("keep as a future proposal"), or when an answer suggests a valuable extension, add an FP-xx to `future-proposals.md` with benefit, suggested priority, size and impact.
8. **Client-facing copy.** Write the new round's questions to `client-questions-r<N>-en.md` and `-ar.md` (no internal G/A/S references; keep Q-xx numbers), in the client's languages.
9. **Report** in chat: what was answered, which assumptions were confirmed/rejected, new gaps, new questions (P1 in full), and whether any P1 is still open.

## Rules
- Never delete or renumber. Closed items stay with their status and history.
- Client answers override research. If they conflict with a regulation or domain norm, keep the answer and raise a gap of type Risk with a question.
- Don't mark a question answered because the answer seems obvious from other answers — ask for confirmation instead.
