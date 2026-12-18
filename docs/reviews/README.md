# Reviews (critique reports)

**Produces:** one file per critique, named `CR-xx-short-name.md`, written by the `critique` skill (`.claude/skills/critique/`).
**IDs:** `CR-01`, `CR-02`, … Findings inside a report are `CR-01.1`, `CR-01.2`, … so later items (Q-xx, D-xxx, FP-xx, commits) can cite them.
**Links to:** the one artifact it reviews (a file, an ID, or a quoted Claude message).
**Rules:** a critique never edits the artifact it reviews. The "Resolution" section of a report records which findings were accepted, rejected or deferred. Not a phase output and not a phase gate on its own. Decision: [D-002](../decisions/D-002-critique-reports.md).
