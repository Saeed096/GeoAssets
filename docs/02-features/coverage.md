# Coverage check — phase 01 requirements → features
Date: 2026-12-11 · Source: [analysis.md](../01-business-analysis/analysis.md) (approved 2026-12-11)

Result: **every in-scope requirement maps to at least one feature. No gaps found.**
"Primary" is the feature that owns the requirement. "Also" lists features whose acceptance criteria repeat or test it.

## Business rules (analysis §7)
| Rule | Summary | Primary | Also |
|---|---|---|---|
| BR-1 | Only administrators change assets, categories, users; viewers read-only | F-01 | F-02, F-03, F-04, F-05, F-06, F-08, F-13 |
| BR-2 | Asset number system-generated, unique incl. deleted, not editable | F-04 | F-05, F-06 |
| BR-3 | One point picked on the map, inside the Kingdom; outside blocks saving | F-04 | F-05, F-14 |
| BR-4 | Nearby check: same category, active, ≤ 10 m, warns only, on create and on edit of location/category | F-07 | F-04, F-05 |
| BR-5 | Soft delete; deleted hidden everywhere and from the nearby check; no restore | F-06 | F-07, F-08, F-09, F-10 |
| BR-6 | "Out of service" stays active, counted and shown | F-06 | F-05, F-08, F-09, F-10 |
| BR-7 | Category names in Arabic and English mandatory, unique per language | F-03 | — |
| BR-8 | Category used by any asset cannot be deleted | F-03 | F-06 |
| BR-9 | Photo optional, one, JPG/PNG, ≤ 5 MB | F-04 | F-05, F-13 |
| BR-10 | Dashboard counts active assets only | F-10 | — |
| BR-11 | Search and filters apply to list and map together | F-09 | F-08 |
| BR-12 | Mandatory and optional fields, lengths, names may repeat | F-04 | F-05, F-14 |
| BR-13 | Registration date automatic, Saudi time, not editable, DD/MM/YYYY | F-04 | F-05, F-08, F-09, F-11 |
| BR-14 | Accounts never deleted; deactivate / reactivate | F-02 | — |
| BR-15 | At least one active administrator | F-02 | — |
| BR-16 | Admin cannot deactivate self or change own role | F-02 | — |
| BR-17 | Username unique, case-insensitive; password case-sensitive | F-01 | F-02, F-13 |
| BR-18 | Deactivated user cannot sign in; changes apply on next protected request | F-01 | F-02, F-13 |
| BR-19 | Admins reset passwords; no self-service | F-02 | — |
| BR-20 | First administrator provided at setup | F-01 | — |
| BR-21 | Arabic default; switch any time; remembered on the device | F-11 | F-01 to F-10, F-13 |
| BR-22 | RTL Arabic / LTR English; every element in both languages | F-11 | F-01 to F-10, F-13 |
| BR-23 | Search ignores Arabic writing variants, diacritics, tatweel, extra spaces, English case; Arabic-Indic digits for asset number; list newest first; categories sorted per language | F-09 | F-03 (category order), F-08 (shared filter, BR-11) |
| BR-24 | Relevant name search: every word, any order; «ال» ignored; closest match first | F-09 | F-08 (shared filter, BR-11) |

## Accessibility (analysis §8)
| Item | Primary | Also (feature criteria) |
|---|---|---|
| AX-1 Readable text | F-12 | F-01 to F-11 |
| AX-2 Colour contrast | F-12 | F-01 to F-10 |
| AX-3 Status not by colour alone | F-12 | F-02, F-04, F-05, F-07, F-08, F-09, F-10 |
| AX-4 Keyboard only | F-12 | F-01 to F-11 |
| AX-5 Visible focus | F-12 | F-01 to F-11 |
| AX-6 Labels and clear errors | F-12 | F-01 to F-09, F-11, F-13 |
| AX-7 Usable when zoomed | F-12 | F-01 to F-10 |

AX-3 is not repeated in F-01, F-03, F-06, F-11 and F-13 because those screens do not show asset statuses.

## Roles and permissions (analysis §4)
| Item | Features |
|---|---|
| Organization: one per running copy | Whole system; no feature adds multi-organization (FP-12 kept for later) |
| Administrator: assets, categories, users, view all; works from computer or phone | F-01, F-02, F-03, F-04, F-05, F-06, F-07, F-12 |
| Viewer: read-only map, details, list, search, filters, dashboard; sees all active assets | F-01, F-08, F-09, F-10 |
| No public access, no self-registration | F-01 |
| Admin cannot change own status or role | F-02 (BR-16) |

## Data fields (analysis §5)
| Entity / field | Features |
|---|---|
| Asset number | F-04 (assigned), F-05 (read-only), F-06 (never reused), F-08, F-09 (shown, searched) |
| Name | F-04, F-05, F-08, F-09 (search), F-11 (shown as entered) |
| Category | F-03, F-04, F-05, F-07, F-09 (filter), F-10 (count) |
| Status (3 fixed values) | F-04, F-05, F-08 (markers), F-09 (filter), F-10 (count) |
| Location (one point, inside KSA) | F-04, F-05, F-07, F-08 |
| Photo | F-04, F-05, F-08, F-13 |
| Notes | F-04, F-05, F-08 |
| Registration date | F-04, F-05, F-08, F-09 (filter), F-11 (format) |
| Lifecycle Active → Deleted | F-06 |
| Category: Arabic name, English name | F-03 |
| User account: username, password, role, active/deactivated | F-01, F-02, F-13 |

## Volumes and performance (analysis §8)
| Item | Features |
|---|---|
| 10,000 assets | F-14 (synthetic load); F-08, F-09 (usable at this size) |
| 50 user accounts (not concurrent) | F-02, F-14 |
| Main pages open within 3 s | F-14; F-10 |
| Search and filtering within 2 s | F-14; F-09 |
| Test conditions documented | F-14 |
| Concurrency scenarios proposed in phase 04 | F-14 |
| Coverage: the whole Kingdom | F-04, F-08, F-14 |
| Internet connection assumed; no offline | F-12 (out of scope note) |

## Other in-scope items (analysis §3, §9)
| Item | Features |
|---|---|
| Browser on computers and phones | F-12; F-04 |
| Data protection, application security, users and permissions good practice; technical and security logs | F-13 |
| Synthetic data only; no real data, import or production hosting | F-13, F-14 |
| Main processes 1–9 (§6) | 1 → F-04, F-07 · 2 → F-05, F-07 · 3 → F-05 · 4 → F-06 · 5 → F-03 · 6 → F-02 · 7 → F-01 · 8 → F-08, F-09 · 9 → F-10 |

## Out of scope — confirmed not turned into features
FP-01 to FP-21, GIS integration (Q-18), status management screen (Q-27), formal compliance (Q-08) and the formal WCAG audit (Q-36). Each feature's "Out of scope" section points to the relevant FP-xx.

## Note for later phases
Map provider and geographic technology (Q-18), the first-administrator setup method (BR-20) and the way the language choice is remembered (BR-21) are engineering decisions for Design (D-xxx). The features state only the required behaviour.
