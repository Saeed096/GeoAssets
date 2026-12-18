# Domain questions — missing, bad or changing locations

Questions a feature, design or plan should answer about how a location enters, changes and leaves the system. Every asset is one point (BR-3); lines and areas are out of scope (FP-08). Unanswered or contradictory → a finding. Decisions, not code.

## 1. Every way in
- Has the artifact listed every way a location can enter or change: create (F-04), edit (F-05), the synthetic test data (F-14) — and, for later, import (FP-07)?
- Does it decide that BR-3 and BR-4 apply the same way on every path? A rule that holds only on one path is an unstated assumption that the others never happen.

## 2. What counts as a valid location — is it decided?
| Situation | The question the artifact should answer |
|---|---|
| No point picked | Blocked, and the message names the field? (BR-12, AX-6) |
| A "location" with no usable coordinates | Treated as missing, never saved as an empty value? |
| Coordinates that cannot be real (outside the globe's ranges, swapped latitude/longitude) | Is "invalid" distinguished from "outside the Kingdom", so the user gets the right message? |
| (0, 0) — the classic "unset" default | Recognised as an error, not silently accepted or confusingly rejected? |
| A line or area instead of a point | Refused (BR-3)? |
| Two assets at exactly the same spot | Allowed (names may repeat) but the nearby warning fires (BR-4)? Both still selectable on the map? |

## 3. Lifecycle decisions
- **Edit:** moving a point re-checks BR-3 and BR-4 (excluding itself); editing other fields doesn't touch the point.
- **Soft delete:** the plan states that deleted assets are left out of map, list, search, dashboard and the nearby check (BR-5) — in one place, so no view is forgotten.
- **Two administrators at once:** one edits while the other deletes or moves the same asset. Is the outcome decided (last change wins, or a message)? For a POC "last change wins" may be fine — but it should be a stated choice.
- **Category change:** re-runs the nearby warning for the new category (BR-4).
- **Check-then-save:** the nearby warning (BR-4) and the inside-the-Kingdom check (BR-3) are shown before saving. Is it decided that they apply to the values actually saved — re-run if the user goes back and moves the point, and still right if another administrator saved a nearby asset in between?
- **"Active" includes Out of service (BR-6):** a nearby asset that is Out of service must still trigger the warning. Does the artifact say so, or could "active" be read as "in good condition"?

## 4. Consistency of views
- Does the plan ensure the dashboard counts (F-10), the list and the map agree for the same filters (BR-10, BR-11)? Disagreement between views is a sign two parts of the plan decided "active" differently.

## 5. Is it going to be checked?
For a plan or test plan: are these decisions covered by named acceptance checks — missing point, (0,0), swapped coordinates, just inside / just outside the border, exactly 10 m and just over, same-spot duplicate, deleted neighbour ignored, edit without moving the point?

## Typical findings
| Finding | Type | Usual severity |
|---|---|---|
| BR-3/BR-4 decided for the form only, not for other paths | Assumption | Major |
| No decision for missing or impossible locations | Edge case | Major |
| "Invalid" and "outside the Kingdom" share one message | Edge case (AX-6) | Minor |
| One view not said to exclude deleted assets | Contradiction with BR-5 | Major |
| Concurrent-edit outcome not decided | Edge case | Minor (POC) |
