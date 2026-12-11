# Domain questions — 10,000 assets and the performance targets

Questions a feature, design or plan should answer about size and speed. Targets (analysis §8, F-14): main pages open in **3 s**, search and filters in **2 s**, verified with **10,000 assets**, test conditions documented, no growth ceiling ("double is not a ceiling"), 50 accounts (not concurrent), concurrency scenarios proposed in phase 04, on computers **and phones**. Decisions and their reasoning, not code.

## 1. Showing many assets on the map (F-08)
- Has the design decided how the whole Kingdom looks with 10,000 points — every marker, grouped markers, or only what is in view? "No special handling needed" is a claim that needs evidence, especially on phones.
- Does the chosen approach still meet AX-3 (status not by colour alone), AX-4 (keyboard), AX-7 (zoom)? A grouping approach can quietly break all three.
- Is it decided how the map and the list stay showing the same set (BR-11) if they load data differently?
- In a dense spot with several assets close together, how does the user reach each one?

## 2. What the targets mean
- "Opens in 3 s" — until what? First paint, or the map and list usable? "Search in 2 s" — until the list *and* the map update? A plan that doesn't define the end point can't show it met the target.
- On which devices and network? The targets apply to phones as well as computers.
- One measurement, or repeated runs with a stated statistic?
- Are concurrency scenarios proposed with reasons (phase 04)?

## 3. Search, filters, counts (F-09, F-10)
- Does the design say how search and filters stay under 2 s at 10,000 assets — and at 20,000, since the size is not a ceiling?
- Is Arabic-aware name search (see `arabic-rtl.md`) accounted for in that estimate?
- Is it decided whether dashboard counts are computed on demand or kept up to date, and how deleted assets are excluded (BR-10)?
- Photos (up to 5 MB, BR-9): is it decided they load only on the details view, never with the map or list?

## 4. Synthetic test data (F-14) — would it prove anything?
- All points inside the Kingdom, using the same boundary as BR-3?
- Realistic spread: real assets cluster in cities and along streets. Evenly spread random points hide map crowding and the nearby check's worst case, so a pass on them proves little.
- A realistic mix: categories, statuses, Arabic and English names, some with photos, some deleted, some dense same-category clusters.
- Clearly synthetic; no real personal or government data (analysis §2).

## 5. Sizing the reasoning
- Over-built: heavy infrastructure or extra services justified by "scale" that 10,000 assets and 50 accounts don't need.
- Under-built: a hidden hard limit that would fail at 2× without saying so.
- Storage: up to 10,000 × 5 MB photos ≈ 50 GB worst case — is that acknowledged?

## Typical findings
| Finding | Type | Usual severity |
|---|---|---|
| "No special handling needed" with no evidence | Weak reasoning | Major |
| Timing end points, devices or conditions undefined | Assumption | Major |
| Synthetic data spread evenly or partly outside the Kingdom | Edge case | Major |
| Map approach conflicts with AX-3/AX-4/AX-7 | Traceability (AX) | Major |
| Test stops at exactly 10,000 though it isn't a ceiling | Assumption | Minor |
