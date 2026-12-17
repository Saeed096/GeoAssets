# D-020 — Test cases (TC-xx) and numbered acceptance criteria (F-xx.AC-nn)
Status: Accepted (proposed in the manager review §6; approved by the manager 2026-12-17, relayed by the user)
Date: 2026-12-17
Related: every F-xx (F-01..F-14), T-01, T-17, T-18, T-20; phase 06 (`docs/06-testing/`); D-019 (CHG-xx); manager review [2026-12-13-answers-ar.md](../manager-review/2026-12-13-answers-ar.md) §1.1 and §6

## Context
- **The broken link.** The chain runs Q-xx → BR-xx → F-xx → D-xxx → T-xx → code → BUG-xx → R-x. Two links are missing:
  - **Acceptance criteria have no IDs.** Each feature lists its criteria as unnumbered checkboxes (196 across F-01..F-14 on 2026-12-15). A test cannot point to the exact criterion it proves.
  - **There is no test-case ID.** `docs/06-testing/` defines only BUG-xx. Nothing records which test covers which criterion, or the result of its last run.
- **Why it matters now.** Phase 05 has not started; no code or test exists. Adding IDs now costs only documents. After implementation, every test would have to be traced back by hand.
- **What the manager asked** (manager review §6):
  - When is a feature done?
  - What if all tasks are done but a key test fails?
  - How is real progress measured?
  The answers given there depend on these two links:
  - a feature is done when **every** criterion has a passing test;
  - progress = criteria with a passing test ÷ all criteria.
- **Constraints.** One developer. Markdown in the repository is the single source of truth (no Jira or GitHub Issues copy). Accessibility AX-1..AX-7 and language rules BR-21/BR-22 must show in tests (CLAUDE.md).

## Options considered
### Option A — Number the criteria and add TC-xx files, checked by a script
- **Criteria:** each criterion gets a stable ID inside its feature: `F-09.AC-07`.
- **Test cases:** one file per test case in `docs/06-testing/`, `TC-xx-short-name.md`. Each file names:
  - the criteria it proves (one or more `F-xx.AC-nn`);
  - the task;
  - automated or manual;
  - the steps or the automated test's name;
  - a results table (date, pass/fail, BUG-xx).
- **Automated tests:** carry their TC-xx in the test name or a trait, so a run can be matched to the file.
- **A small script reports:**
  - criteria without a test case;
  - test cases without a result;
  - BUG-xx without a TC-xx.
- Pros:
  - **Closes both links.** BUG-xx can name the failing TC-xx, and R-x can list the status of every test.
  - **Real progress.** The criterion-based progress measure becomes countable.
  - **Fits the project.** It matches the one-file-per-item and ID rules, and CHG-xx can mark exactly which tests need a re-test.
  - **Manual checks count too.** Keyboard runs, 200 % zoom and the bilingual review (T-17, T-18) are recorded the same way as automated ones.
- Cons:
  - **Writing effort.** About 196 criteria need IDs, and the test-case files add documents. It is mostly done along with each task's tests, not up front.
  - **One more ID prefix and script to maintain.**

### Option B — Keep things as they are; trace by test names only
- Pros:
  - No extra documents. Test names describe the behaviour.
- Cons:
  - **No reliable link.** Without criterion IDs, matching depends on wording, and it breaks when a criterion is reworded by a CHG-xx.
  - **Progress cannot be counted.** "Done" falls back to "tasks closed", which the manager review showed is misleading.
  - **Manual checks leave no record**, though the client requires AX checks to be visible in tests (Q-36).

### Option C — A test-management tool (TestRail, Xray, Azure Test Plans)
- Pros:
  - Ready-made reports and run history.
- Cons:
  - **A second copy.** It duplicates the repository records, the same reason GitHub Issues and Jira were rejected (manager review §6).
  - **Cost and set-up** for a one-developer POC.
  - **Out of reach.** Claude cannot read or update it with the other records.

### Option D — Number the criteria only; tag automated tests with the criterion ID, no TC files
- Pros:
  - Lighter: no test-case documents for automated tests.
- Cons:
  - **Manual checks have no home.** The AX and bilingual runs are a large part of the evidence.
  - **No place for results.** Run history and the BUG link have nowhere to live, so the "In test" and "Reopened" states cannot be tracked.

## Decision
Option A: number every acceptance criterion as `F-xx.AC-nn` and record each test as `TC-xx` in `docs/06-testing/`, with its results, checked by a small script.

## Rationale
- **It answers the manager's questions with evidence, not task counts.** "Done", "In test" and "Reopened" are computed from test results (manager review §6).
- **It covers manual checks.** The client requires the seven accessibility practices to be visible in tests (Q-36), and many are manual.
- **It costs least now.** No test exists yet. Option D saves documents but leaves manual checks and run history out.
- **It keeps one source of truth** (rejects C) and survives rewording (rejects B), which matters now that changes go through CHG-xx (D-019).

## Rules
- **Criterion IDs:**
  - Numbered in the order they appear in the feature file, `AC-01`, `AC-02`, …
  - **Never renumbered or reused.** A removed criterion is struck through with "Dropped by CHG-xx". A new criterion takes the next free number, even if it sits in the middle of the list.
  - **Adding the IDs is not a change.** It does not change what any criterion means, so it needs no CHG-xx. Each feature gets a history line.
- **TC-xx:**
  - Sequential and never reused (CLAUDE.md ID rules).
  - Each TC links to at least one `F-xx.AC-nn` and to the T-xx that builds what it tests.
  - A BUG-xx names its T-xx and the failing TC-xx.
- **Feature state from tests:**
  - **Done:** every criterion has a TC whose latest run passed, and no Blocker or Major BUG is open.
  - **In test:** all of its tasks are done, but that is not yet true.
  - **Reopened:** a bug was found after Done.
- **Re-test after a change:** a CHG-xx that changes a criterion marks its TCs "needs re-test".

## Consequences
- **Before phase 05:** add the AC-nn IDs to F-01..F-14, with a history line in each feature. This is a documents-only task, about half a day.
- **`docs/06-testing/README.md`:** add the TC-xx prefix, the file template and the results table.
- **CLAUDE.md ID rules:** add a row for `TC-01` (must link to ≥1 `F-xx.AC-nn` and 1 `T-xx`). The BUG row also names its TC-xx.
- **process-traceability skill:** extend its checks to AC and TC links.
- **T-01:** the test tooling shows the TC-xx in test names or traits. The coverage script is written there.
- **T-17, T-18, T-20:** manual and measured checks are recorded as TC-xx results.
- **Progress report:** the weekly table (criteria, passing, open bugs, actual vs estimated days) comes from the script.

## Revisit if
- The criteria count grows so much that per-file TCs become a burden. Then group several criteria per TC, but never drop the link.
- The client or the company requires a specific test-management tool.
