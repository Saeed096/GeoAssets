# Critique report template

File: `docs/reviews/CR-xx-<target-short-name>.md`. Next number = highest existing `CR-xx` + 1, two digits, never reused. Finding IDs are `CR-xx.n` so they can be cited later (e.g. in a commit, a Q-xx or a D-xxx).

Write the file in English, whatever language the user writes in. Quote Arabic text from the artifact verbatim. The chat reply is separate: short, in the user's language (see SKILL.md step 8). Keep each finding short: the evidence and the fix do the work.

```markdown
# CR-xx — Critique of <target ID or file>
Date: YYYY-MM-DD
Target: <path, or "conversation: <which message>"> (<artifact type>), version: <git commit short hash, "uncommitted", or the date of the message>
Context read: <files read as context>
References used: <references/… files loaded>
Status: Open | Addressed | Closed

<If the target is Claude's reasoning in the conversation, quote the critiqued passage here in a block quote, so the report stands on its own.>

## Summary
<2–4 sentences: overall verdict (ready / ready after fixes / not ready), counts by severity, the one thing to fix first.>

| Severity | Count |
|---|---|
| Blocker | n |
| Major | n |
| Minor | n |
| Note | n |

## Findings

### CR-xx.1 — <short title>
- **Severity:** Blocker | Major | Minor | Note
- **Type:** Edge case | Assumption | Weak reasoning | Alternative | Contradiction | Traceability
- **Evidence:** `<path>` § <section> (line n), or the conversation message: "<short verbatim quote>"
  <second location for contradictions; for a missing item: where it should be and what was searched>
- **Why it matters:** <consequence, linked to BR-xx / AX-x / F-xx / performance target>
- **Suggested fix:** <concrete change> → <where: target file | Q-xx via business-analysis | D-xxx via decision-record | process-traceability | FP-xx>

<For type Alternative, replace "Suggested fix" with:>
- **Options:**
  | Option | Impact | Trade-off |
  |---|---|---|
  | A — current | … | … |
  | B — … | … | … |
- **Recommendation:** <one option, with reasons>

### CR-xx.2 — …

## Checked, nothing found
<finding types or checklist areas reviewed with no findings, one line each>

## Questions
<suspicions that could not be anchored to evidence, or that need the client; suggested Q-xx wording>

## Ideas outside scope
<possible FP-xx: idea, benefit, source finding; none become requirements without client approval>

## Resolution
<filled in later, when the user decides: CR-xx.n → accepted / rejected / deferred, with where it was handled>
```

Rules:
- Order findings by severity, then by how much downstream work depends on them.
- The report is the only file the skill writes. The "Resolution" section may be updated later; findings already written are not rewritten — add a note under Resolution instead.
