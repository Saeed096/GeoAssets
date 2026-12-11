# Considerations before real operation in a government entity
Last updated: 2026-12-11 · Requested by the client in the answer to Q-08

**What this is.** The current assignment does not require formal compliance, real government data or a production environment (Q-08). The client asked us to explain what an organization should consider **before moving GeoAssets into real operation in a government entity**. This note answers that request at business level.

**What this is not.** It is not legal advice, and it does not choose any technology. The research used search-tool summaries; the primary legal texts were not read in full ([domain-primer.md](domain-primer.md)). Each point should be confirmed with the operating entity's cybersecurity office, data-management office and legal team.

| # | Topic | What to consider | Why | Source | Who usually decides | Effect on the current POC |
|---|---|---|---|---|---|---|
| 1 | Cybersecurity controls | Government entities must comply with the NCA Essential Cybersecurity Controls (ECC-2:2024). Plan for an assessment against the controls before go-live. | The controls are mandatory for government entities and their subsidiaries. | [S-1], [S-2] | Entity's cybersecurity department | Apply good security practice now (Q-08), so later compliance is not blocked. |
| 2 | Data classification | Classify the asset data (locations and condition of public infrastructure) under NDMO policy. Its level decides who may see it and how it is handled. | Government data is classified by the harm its disclosure could cause. Infrastructure weak points (e.g. "out of service" assets) may not be public. | [S-8] (low-confidence) | Entity's data-management office | None now (no official classification, Q-08). Keep access limited to authorized users (already in scope). |
| 3 | Where data is kept | Government data must stay inside the Kingdom, except where Saudi law expressly allows otherwise. | CST Cloud Computing Regulations and data-localization rules. | [S-16], [S-17] | Entity, with its IT and legal teams | None now (no production hosting). The hosting choice in Design should not rule this out. |
| 4 | Licensed service providers | If an external provider hosts the system or data, it must be licensed or registered with CST. | Government entities may only use licensed or registered providers. | [S-16], [S-17] | Entity's procurement and IT | None now. |
| 5 | Personal data | User accounts hold personal data (names, contact details). Photos taken in public places may capture people or vehicle plates. Apply PDPL duties: purpose, minimum data, retention, rights. Public entities register as controllers with SDAIA. | PDPL and its Implementing Regulations are enforceable. Draft amendments were under consultation in late 2026, so details may change. | [S-3], [S-4] | Entity's data-protection officer | Collect only the minimum user data now. |
| 6 | Map and location data | If locations will be exchanged with other government bodies, align with the national geodetic reference (KSA-GRF17) and GEOSA's geospatial standards. Check the licence terms of any map provider for government use. | GEOSA sets the national spatial reference and standards. Map licensing is a stated constraint (Q-18). | [S-5], [S-6], [S-7] | Entity's GIS unit | Map-provider choice in Design considers licensing and Kingdom coverage (Q-18). |
| 7 | Sign-in | Government services are expected to use the national digital identity (Nafath), or the entity's own staff accounts. | DGA framework; Nafath is the national single sign-on. | [S-14], [S-15] | Entity's IT and digital-government teams | Not required now (Q-16); kept as FP-14. |
| 8 | Accessibility | Check whether the entity applies DGA accessibility guidance to internal systems. | Government digital services are reported to follow DGA accessibility guidance (WCAG version unclear across sources). | [S-13] (low-confidence), [S-14] | Entity's digital-government team | Basic practice AX-1 to AX-7 is required and tested in the POC (Q-36). A formal WCAG conformance audit or report is left to this step. |
| 9 | Accountability records | Auditors usually expect a record of who changed what. | Traceability is part of cybersecurity controls and audit practice. | [S-1] | Entity's internal audit and cybersecurity | Business audit trail not required now (Q-10); kept as FP-05. Technical and security logs are kept. |
| 10 | Real data and first inventory | Plan how the first real inventory is built: import existing lists or survey in the field, and who checks data quality. | The POC uses synthetic data only (Q-05). | — | Entity's asset-management department | None now; see FP-07 and FP-13. |

## Suggested steps before go-live
1. Name the operating entity and its owners: business owner, cybersecurity office, data-management office.
2. Classify the asset data (item 2). Confirm the hosting and data-location requirements (items 3 and 4).
3. Run a gap assessment against ECC (item 1). Fix the gaps found.
4. Complete PDPL duties for user data and photos (item 5).
5. Decide the sign-in method (item 7) and the audit-trail need (item 9). Approve FP-14 and FP-05 if needed.
6. Plan the first real inventory (item 10).
