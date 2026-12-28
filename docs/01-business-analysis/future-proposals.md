# Future Proposals — GeoAssets
Last updated: 2026-12-11 (after round-2 answers)

The client asked us to keep improvement ideas **separate from the approved scope**, and to explain each one's benefit, priority and impact. None of these is a requirement. A proposal becomes a feature (F-xx) only after the client approves it, and then it is recorded with its approval round.

- **Suggested priority** is our view of business value for the client: High, Medium or Low.
- **Size** is a rough business-level effort: S (small addition), M (new screen or rule set), L (new area of the product).

| ID | Proposal | Benefit for the business | Suggested priority | Size | Impact on the current product | Source | Status |
|---|---|---|---|---|---|---|---|
| FP-01 | Field-inspector role: can register assets and update status, but cannot delete or manage categories and users | Lets field staff build the inventory without giving them full administrator rights; spreads the registration workload | Medium | S | Adds a third role; permissions change | Q-04 | Proposed |
| FP-02 | Maintenance requests and work orders: from a "needs maintenance" asset, open a request, assign a team or contractor, track it to completion | Turns the register into a tool that gets faults fixed; shows response times | High | L | New process, roles and dashboard indicators; links to status changes | Q-07, [S-11] | Proposed |
| FP-03 | Condition history and last-inspection date | Shows how long assets stay in poor condition and which assets are never checked; makes condition data trustworthy over time | High | M | Status changes are recorded; adds a date field and a history view | Q-06, [S-9] | Proposed |
| FP-04 | Life-cycle data: installation date, expected life, value | Supports replacement planning and budgeting | Medium | M | New asset fields; new indicators | Q-07, [S-9] | Proposed |
| FP-05 | Business audit trail: who added, changed or deleted each asset, and when, visible to administrators | Accountability; helps correct mistakes; usually expected by government auditors | Medium | M | New history view | Q-10, [S-1] | Proposed |
| FP-06 | View and restore deleted assets | Recovers assets deleted by mistake without technical help | Low | S | New screen for administrators | Q-09 | Proposed |
| FP-07 | Bulk import of assets from a spreadsheet, with duplicate and location checks | A real organization's first inventory often exists in spreadsheets; avoids weeks of manual entry | High | M | New import step; applies the same rules as manual registration | Q-05 | Proposed |
| FP-08 | Linear and area assets (cable runs, rows of trees, green areas) | Covers more of a municipality's assets | Low | L | Changes how locations are drawn, stored and checked for duplicates | Q-12 | Proposed |
| FP-09 | Sub-categories and category-specific fields (e.g. pole height, tree species) | Richer data for each asset type; better filtering | Medium | M | Category management and registration form change | Q-14 | Proposed |
| FP-10 | Administrative areas: filter and count assets by region, city or district | Matches how organizations manage and report work; needed once the whole Kingdom is covered | High | M | New filter and dashboard breakdown; needs boundary data | Q-15 | Proposed |
| FP-11 | Dashboard trends and export (e.g. "needs maintenance" this month compared with last month; export lists to a spreadsheet or PDF) | Lets managers report to leadership without manual work | Medium | M | Needs FP-03 for trends; adds export | Q-20 | Proposed |
| FP-12 | Several organizations in one system, each seeing only its own data | One product serving many Amanahs and municipalities; lower running cost per organization | Medium | L | Data separation, a top-level administrator, per-organization categories | Q-01, Q-28 | Kept for the future plan (client, round 2); the design should not block it |
| FP-13 | Phone helpers: use the phone's current position as the location, and take the photo directly with the camera | Faster and more accurate registration when staff are at the asset | High | S | Registration form only | Q-19, Q-34 | Proposed (client: optional improvement, rounds 1–2) |
| FP-14 | Sign-in with national digital identity (Nafath) or the organization's staff accounts | No separate passwords; expected for government services | Medium | M | Sign-in changes; account creation may change | Q-16, [S-15] | Proposed |
| FP-15 | Offline field registration with later sending | Allows work where there is no coverage (outskirts, tunnels, parks) | Low | L | Significant change to how registration works | Q-23 | Proposed |
| FP-16 | Nearby distance set per category (e.g. 2 m for trees, 15 m for signs) | Fewer false warnings where assets are naturally close together | Low | S | A setting per category | Q-13 | Proposed |
| FP-17 | Publish summary counts as open data (e.g. number of lighting poles by city) | Transparency; matches MOMAH practice of publishing such counts | Low | S | Public, read-only summary; needs data-classification approval | Q-17, [S-10] | Proposed |
| FP-18 | Citizen fault reports linked to assets (a citizen reports a broken light; the asset's status updates after review) | Keeps condition current without inspection rounds; improves service to citizens | Medium | L | New public channel and review step | Unasked (new) | Proposed |
| FP-19 | Photo history (keep previous photos, e.g. before and after repair) | Evidence of condition and of completed work | Low | S | Asset details view | Q-19 | Proposed |
| FP-20 | Type coordinates (latitude and longitude) when registering an asset | Lets staff register assets from survey sheets or other lists with exact positions | Low | S | Registration form; same inside-the-Kingdom check | Q-34 | Proposed |
| FP-21 | Self-service passwords: users change their own password and recover a forgotten one | Less work for administrators; common security practice | Medium | S | Sign-in and account screens | Q-31 | Proposed (client reconfirmed in round 4, 2026-12-13: out of current scope, keep as future proposal) |
| FP-22 | Search for a place by name (district, street, landmark) to move the map before picking an asset's location | Faster location picking, especially on a phone | Medium | S | Registration and edit map; needs a place-search (geocoding) service | Q-34, D-005 | Proposed |
| FP-23 | Wider name search: names with only some of the searched words, typing mistakes, words with the same meaning, other forms of a word («نظام» / «نظم») | Finds assets when the user does not know the exact words | Low | M | Search results become less exact: loosely related assets appear in the list, on the map and in the count | Q-42 (CHG-03) | Proposed |

## Suggested order if the client wants a next phase
1. **Quick wins:** FP-13 (phone helpers) and FP-07 (spreadsheet import). Both make building the first real inventory much faster.
2. **Trustworthy condition data:** FP-03 (condition history), then FP-11 (trends and export).
3. **Running the assets:** FP-02 (maintenance and work orders), with FP-01 (field-inspector role).
4. **Scale across the Kingdom:** FP-10 (administrative areas), then FP-12 (several organizations in one system).

The client asked that these proposals be considered when studying the system's scalability (round 2). In Design, each decision record should note which proposals it keeps possible.
