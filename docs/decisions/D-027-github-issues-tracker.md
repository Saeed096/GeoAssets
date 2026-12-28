# D-027 — GitHub issues as a tracking view of the plan
Status: Accepted (requested by the manager, relayed by the user; shape approved by the user, 2026-12-28)
Date: 2026-12-28
Related: every F-xx and T-xx; D-019 (its Option C), D-020 (its constraint "no Jira or GitHub Issues copy")

## Context
- **The request.** The manager asked for epics, features and tasks as GitHub issues, always with a tracker issue.
- **What it changes.** D-019, D-020 and the manager review (2026-12-13, part 6) kept the Markdown files as the only record and rejected GitHub issues, because everything would be written twice by one developer. This record replaces that point only. The rest of D-019 and D-020 stays in force.
- **Constraints.** The repository is public, so the issues are public too. The files they link to are already public.

## Options considered
### Option A — Issues as a view: title, status and links, written from the files by a script
- Pros:
  - The manager follows the work on GitHub without reading the repository.
  - Nothing is written twice by hand, so the two cannot drift apart unless the script is not run.
- Cons:
  - One more script, and one more step when a status changes.
  - An edit made in an issue's text is overwritten by the next run.
### Option B — Issues hold the full content and replace the files
- Pros: one place with discussion, status and boards.
- Cons:
  - Breaks the links between questions, rules, criteria, tests and decisions, and the coverage script that checks them.
  - The history of the documents leaves git.
### Option C — Copy the full content into issues by hand
- Pros: everything is readable in the issue.
- Cons: the double work that was rejected before, and two versions that soon disagree.
### Option D — Keep the files only, or create the issues at the end of the project
- Pros: no work now.
- Cons: does not meet the request. Issues created at the end show no progress while the work is running.

## Decision
Option A. The files stay the reference. `tools/github-issues.cs` writes the issues from them.

| Issue | Number | Closed when |
|---|---|---|
| Tracker (pinned) | 1 | The project is delivered (closed by hand) |
| Epic: the four phases of the plan | 4 | All its tasks are done |
| Feature F-xx | 14 | The feature is Done by the D-020 rule: every criterion has a passing test |
| Task T-xx | 21 | The task file says `Status: Done` |

- Epics and features are sub-issues of the tracker. Tasks are sub-issues of their epic.
- A task can serve several features, but GitHub allows one parent only. So tasks and features link to each other in their text.

## Rationale
- It gives the manager a live view, and keeps the one source of truth that D-019 and D-020 protect.
- B loses the traceability, C is the double work, and D does not answer the request.

## Consequences
- **When a feature or task is added or its status changes,** push the files, then run `dotnet run tools/github-issues.cs -- --apply`. Without `--apply` the script only shows what it would change.
- **Comments** on issues are kept. A comment that changes something approved still goes through CHG-xx (D-019).
- **GitHub numbers** (#1, #2, …) are not project IDs. Files, commits and tests keep using F-xx and T-xx.
- **Bugs** stay BUG-xx files. They are not in the request.
