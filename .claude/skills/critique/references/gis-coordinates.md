# Domain questions — locations, distance, the Kingdom boundary

Questions a feature, design or plan in this area should answer. A question left unanswered, answered vaguely, or answered in a way that contradicts a rule is a finding. These are about **what was decided and why**, not about how code implements it. No technology is assumed before D-001.

Rules served: BR-3 (one point, picked on the map, inside the Kingdom), BR-4 (nearby warning ≤ 10 m, same category, active only), analysis §8 (whole Kingdom).

## 1. Which coordinate system — and is it said?
- Does the design say which coordinate reference system the stored location uses, and why?
- If the map shows one system and data is stored in another, does it say where the conversion is decided?
- National context: GEOSA maintains the national reference frame KSA-GRF17 (`domain-primer.md` [S-5], [S-7]). Did the design consider it, and say why it chose it or the common global one? The difference is far below 10 m, so either is defensible — but the choice should be stated, so later integration with government GIS (out of scope now, Q-18) isn't built on a guess.

Unstated → *Unstated assumption*, usually Major in a design.

## 2. How is "10 metres" measured?
BR-4 means 10 m on the ground. The design must say how distance is measured. Why it matters to the reasoning, not just the code:
- A common web map projection stretches distances by roughly 4% in the south of the Kingdom and 18% in the north. A design that measures "10 m" in map units decides, without saying so, that the rule means different things in Jazan and in Tabuk.
- Measuring in degrees has the same problem, worse in one direction than the other.
- Measuring true ground distance in metres matches the rule. The design should say this is the intent.
Also check the design decides: "≤ 10 m" (inclusive, as BR-4 says) or "< 10"; whether two assets at the very same spot warn (they should); that deleted assets, other categories and the asset itself are excluded (BR-4, BR-5).

## 3. How precise must a location be?
- Has anyone decided how precise a stored location is? If coordinates are rounded too much (e.g. 4 decimals ≈ 11 m), the 10 m warning becomes meaningless — this is a planning decision, not a coding detail.
- A map click at low zoom can be hundreds of metres off. Does the feature or design decide whether the user must zoom in before saving? Location accuracy is a stated success criterion (analysis §2).

## 4. The inside-the-Kingdom rule (BR-3)
- **Which boundary?** Source, licence, level of detail. A simplified outline accepts or rejects wrongly near borders and coasts. Licensing and cost are explicit concerns in analysis §9.
- **Islands and coast:** are islands inside? Is a pier or corniche lamp a few metres offshore inside? The analysis says "inside the Kingdom", not "on land" — the artifact should say which it means. If unclear, that is a client question (Q-xx).
- **Exactly on the line:** accepted or rejected?
- **Where the rule is guaranteed:** does the design decide that the rule holds for every saved asset, not just for those entered through the form? (A decision about trust, not a code review.)
- **The message:** clear, in both languages (BR-22, AX-6), and the user can move the point and retry.

## 5. Showing and keeping the location
- Does the plan say that editing other fields never changes the stored location, and that the nearby check re-runs only when location or category changes (BR-4)?
- If coordinates are ever shown to users, in what format — and does it work in right-to-left Arabic (see `arabic-rtl.md`)?

## Typical findings
| Finding | Type | Usual severity |
|---|---|---|
| Design doesn't say how the 10 m distance is measured | Assumption | Major |
| Design measures distance in map units or degrees | Contradiction with BR-4 | Blocker |
| "≤ 10 m" in BR-4 but "< 10" in the design | Contradiction | Major |
| Boundary source, licence or detail not decided | Assumption | Major |
| Rule only guaranteed for form entries | Edge case | Major |
| Islands/coast/on-the-line not decided | Edge case → Q-xx | Minor/Major |
