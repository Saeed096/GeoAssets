# TC-97 — Dress rehearsal of the client demo, F-01 to F-14
Criteria: F-01.AC-02 (partial), F-02.AC-05 (partial), F-03.AC-06 (partial), F-04.AC-09 (partial), F-05.AC-08 (partial), F-06.AC-02 (partial), F-07.AC-05 (partial), F-08.AC-06 (partial), F-09.AC-12 (partial), F-10.AC-01 (partial), F-11.AC-02 (partial), F-12.AC-06 (partial), F-13.AC-08 (partial), F-14.AC-04 (partial) · Task: T-21 · Kind: Manual
Languages / devices: AR + EN · computer, and a phone if it is part of the demo

Partial: each criterion has its own test case. The rehearsal shows that the whole story works in one run, on a system installed with the runbook.

## Steps and expected result
The 22 steps of the demo script, in [Arabic](../05-implementation/T-21-demo/rehearsal-ar.md) and in [English](../05-implementation/T-21-demo/rehearsal-en.md). The script holds the expected result of each step.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | d97ce73 · Ubuntu 24.04.5 (WSL), Docker 29.10.2 · all 22 steps in English and in Arabic, by a script in Edge on the system of TC-96. No request went to another host. Step 18 in an emulated phone (375 × 812), step 21 without a limit on the connection. Step 12 in English was run a second time: the first check of the script was wrong, not the system | Pass | — |
| 2026-12-29 | 2839512 (with the BUG-25 fix of `master`) · same machine · all 22 steps in Arabic and English again, with photos of 4000 × 3000 pixels, which were stored as 1600 × 1200. In English the script first opened a page too early (steps 15 and 18) and used a name that was still blocked (step 19). After correcting the script these steps pass | Pass | — |
| 2026-12-29 | On a real phone, and by a person who presents: not run yet | Not run yet | — |
