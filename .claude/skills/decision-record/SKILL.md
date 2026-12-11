---
name: decision-record
description: Use whenever a decision is made or needs to be made in this project (tech stack, architecture, data model, tooling, scope, process change), or when an earlier decision is revisited.
---

# Decision record

Every decision is written to `docs/decisions/D-xxx-short-name.md` **before** acting on it.

## Rules
1. Next ID = highest existing `D-xxx` + 1, padded to 3 digits. `D-001` is reserved for the tech stack choice.
2. List **at least two real alternatives**, including "do nothing / keep current" when relevant.
3. State the **reason why** the chosen option wins, tied to the requirements (F-xx) and project size.
4. Status starts as `Proposed`. The user approves → `Accepted`. Only then act on it.
5. Never edit an accepted record. To change it, write a new record and set the old one to `Superseded by D-yyy`.
6. Do not recommend an option before the alternatives are written down.

## Template
```markdown
# D-xxx — <title>
Status: Proposed | Accepted | Superseded by D-yyy | Rejected
Date: YYYY-MM-DD
Related: F-xx, T-xx

## Context
What needs deciding and why now. Relevant requirements and constraints.

## Options considered
### Option A — <name>
- Pros:
- Cons:
### Option B — <name>
- Pros:
- Cons:

## Decision
The chosen option, in one sentence.

## Rationale
Why this option wins over the others, linked to the context.

## Consequences
What this enables, what it costs, what follow-up work (T-xx) it creates.
```
