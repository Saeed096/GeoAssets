# 06 — Testing

**Produces:** one file per test case, named `TC-xx-short-name.md`, with its run results, and one file per bug, named `BUG-xx-short-name.md` ([D-020](../decisions/D-020-test-cases-and-numbered-criteria.md)).
**IDs:**
- `TC-01`, `TC-02`, … — every test case links to at least one numbered acceptance criterion `F-xx.AC-nn` and to the `T-xx` that builds what it tests.
- `BUG-01`, `BUG-02`, … — every bug links to the `T-xx` it belongs to and the failing `TC-xx`.

**Feature state comes from test results:** Done when every criterion has a TC whose latest run passed and no Blocker or Major bug is open; In test before that; Reopened when a bug is found after Done.

**TC file template:**
```markdown
# TC-xx — <short title>
Criteria: F-xx.AC-nn, … · Task: T-xx · Kind: Automated (<test name>) | Manual
Languages / devices: AR + EN · computer + phone (when relevant: BR-21, BR-22, AX-x)

## Steps and expected result
1. …

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
```
**Partial coverage ([D-021](../decisions/D-021-test-tooling.md)):** when a TC proves only part of a criterion, write it as `F-xx.AC-nn (partial)`. It does not count as covered until a full TC exists.

**Coverage report:** `dotnet run tools/trace-check.cs` (add `-- --strict` to fail on broken links).

**Exit:** acceptance criteria of in-scope features verified; open bugs triaged.
