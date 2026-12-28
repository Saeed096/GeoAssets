# Business Analysis — GeoAssets (نظام إدارة الأصول الجغرافية)
Last updated: 2026-12-11 (after round-3 answers) · **Status: approved by the client (2026-12-11)**
Sources: [brief](sources/brief-2026-12-11.md) · [round-1 answers](sources/answers-round-1-2026-12-11.md) · [round-2 answers](sources/answers-round-2-2026-12-11.md) · [round-3 answers](sources/answers-round-3-2026-12-11.md)

Origin tags: `[client]` = brief · `[client, r1 Q-xx]` / `[client, r2 Q-xx]` = answer in that round · `[research: S-n]` = [domain-primer.md](domain-primer.md) · `[assumption: A-xx]` = [assumptions.md](assumptions.md), not yet confirmed by the client

## 1. Business in one paragraph
GeoAssets is a simple web system for organizations in Saudi Arabia that manage public assets and utilities, such as Amanahs and municipalities. Each running copy serves one organization [client, r1 Q-01; r2 Q-28]. Authorized staff register field assets (light poles, trees, guidance signs and similar) with their data, a point location picked on the map, an optional photo and their current condition [client; r1 Q-12, Q-19; r2 Q-34]. All users can view assets on an interactive map, search and filter them, and see three counts on a dashboard [client; r1 Q-17, Q-20, Q-21]. The goal is one unified, reliable register that shows how many assets exist, where they are and what state they are in, and that reduces duplicate registration [client, r1 Q-02]. The current assignment is a POC. It is judged on meeting the approved requirements, data quality, ease of use, and accuracy of locations and indicators, and no real field inventory is required [client, r1 Q-02].

## 2. Problem and goals
- **Goal:** a unified, reliable asset register (data, location, current condition). Officials can know asset counts, distribution and condition, reach asset data easily, and avoid duplicate registration [client, r1 Q-02].
- **Success (current assignment):** [client, r1 Q-02; r2 Q-32]
  - approved requirements met
  - data quality
  - ease of use
  - accurate display of locations and indicators
  - performance targets met (§8)
- **Not required:** [client, r1 Q-02, Q-08]
  - a real field inventory
  - real government data
  - a production hosting environment
  - formal government accreditation

## 3. Scope
**In scope** [client; r1; r2]
- Asset register: add, edit, soft delete (Q-09, Q-33).
- Category management (Q-14).
- Interactive map:
  - pick the location on the map; it must be inside the Kingdom (Q-15, Q-34)
  - show all active assets, distinguished by status
  - show asset details on selection
- Search by number and name. Filter by category, status and registration-date range. Results apply to both the list and the map (Q-21).
- Nearby-asset warning: 10 m, same category, active assets, on create and on edit of location or category (Q-13).
- Dashboard with three counts (Q-20).
- Two roles (Q-04, Q-17).
- User-account management by administrators (Q-16, Q-31).
- Arabic and English interface, with language switching and right-to-left / left-to-right display (Q-22, Q-35).
- Browser use on computers and phones [client].
- Good practice for data protection, application security, and users and permissions (Q-08).
- Basic accessibility practice, verified in testing (Q-36).

**Out of scope (current assignment)** [client, r1, r2]. Valued items are kept in [future-proposals.md](future-proposals.md) (FP-xx).
- Maintenance, work orders, contractors, costs, asset value, installation date, expected life (Q-07 → FP-02, FP-04).
- Field-inspector role (Q-04 → FP-01).
- Status history, last-inspection date, inspection rounds, last-updated display (Q-06 → FP-03).
- Business audit trail and "created/edited by" display (Q-10 → FP-05). Technical and security logs are still appropriate.
- Restoring deleted assets, or a screen to manage them (Q-09, Q-33 → FP-06).
- Data import or migration (Q-05 → FP-07).
- Linear and area assets (Q-12 → FP-08).
- Sub-categories and category-specific fields (Q-14 → FP-09).
- Breakdown by district, municipality or sector (Q-15 → FP-10).
- Historical or area indicators, export, extra reports (Q-20 → FP-11).
- Several organizations in one system (Q-28 → FP-12).
- GPS current position and camera capture: optional improvements, not required (Q-19, Q-34 → FP-13).
- Nafath, Active Directory or other external identity (Q-16 → FP-14).
- Offline work (Q-23 → FP-15).
- Configurable nearby distance (Q-13 → FP-16).
- Restricting viewers by area or category; publishing data (Q-17 → FP-17).
- Photo history (Q-19 → FP-19).
- Typing coordinates (Q-34 → FP-20).
- Self-service password recovery, and users changing their own password (Q-31 → FP-21).
- Integration with existing GIS layers or other bodies (Q-18).
- Status management screen (Q-27).
- Formal regulatory compliance or certification (Q-08) → see [go-live-considerations.md](go-live-considerations.md).
- Formal WCAG conformance audit, certificate or report (Q-36) → go-live considerations, item 8.

## 4. Stakeholders and roles
| Role | Who | Can do | Origin |
|---|---|---|---|
| Organization | One organization per running copy that manages public assets in KSA (e.g. Amanah, municipality) | Owns the system and its data | [client, r1 Q-01; r2 Q-28] |
| Administrator (مدير النظام) | Authorized staff; several allowed; the first one is provided at system setup | Register, edit and delete assets. Manage categories and user accounts. See everything. Can work from a computer or a phone and does not need to be at the asset. | [client]; [client, r1 Q-04, Q-16; r2 Q-31] |
| Viewer (مستخدم الاستعراض) | Authorized staff | Read only: assets, map, search, filters, dashboard. Sees all active assets. | [client]; [client, r1 Q-17] |

- No public access and no self-registration [client, r1 Q-16].
- No fixed split between the two roles [client, r1 Q-04].

**Permissions**
| Action | Administrator | Viewer |
|---|---|---|
| View assets, map, asset details, dashboard | Yes | Yes |
| Search and filter | Yes | Yes |
| Add, edit, delete assets | Yes | No |
| Manage categories | Yes | No |
| Manage user accounts | Yes (not their own status or role) | No |

## 5. Core entities and lifecycle
**Asset**
| Field | Rule | Origin |
|---|---|---|
| Asset number | System-generated. Unique, including deleted assets. Never editable. No mandatory format. | [client, r1 Q-11; r2 Q-30] |
| Name | Mandatory. One field, Arabic or English. Max 100 characters. May repeat. | [client, r1 Q-22; r2 Q-30] |
| Category | Mandatory. One from the category list. | [client; r2 Q-30] |
| Status | Mandatory. One of three fixed statuses. | [client, r1 Q-27; r2 Q-30] |
| Location | Mandatory. One point, picked on the map, inside the Kingdom. | [client, r1 Q-12, Q-15; r2 Q-30, Q-34] |
| Photo | Optional. One photo, JPG or PNG, up to 5 MB. Replaceable, no history kept. | [client, r1 Q-19; r2 Q-30] |
| Notes | Optional. One field, Arabic or English. Max 1,000 characters. | [client, r1 Q-22; r2 Q-30] |
| Registration date | System-generated when the asset is registered. Saudi Arabia time. Not editable. Displayed as Gregorian DD/MM/YYYY. | [client, r2 Q-29] |

**Lifecycle:** *Active* → (soft delete) → *Deleted* [client, r1 Q-09; r2 Q-33]
- "Deleted" and "archived" mean the same thing. There is no separate archive state.
- A deleted asset is kept on record but does not appear in lists, the map, search or the dashboard. There is no restore screen.
- "Out of service" is a status of an active asset, not a deletion.
- An administrator changes the status when needed. Only the current status is kept [client, r1 Q-06].

**Status (fixed)** [client, r1 Q-27]
| Status | Meaning |
|---|---|
| بحالة جيدة — Good | Suitable for use; no maintenance needed |
| يحتاج إلى صيانة — Needs maintenance | Needs maintenance or repair |
| خارج الخدمة — Out of service | Not available for use or operation |

**Category** [client, r1 Q-14]
- One flat list.
- An Arabic name and an English name, both mandatory. A name may not repeat within the same language.
- A category linked to any asset (active or deleted) cannot be deleted.

**User account** [client, r1 Q-16; r2 Q-31, Q-32]
- Fields: username (unique, case-insensitive), password (case-sensitive), role, active/deactivated.
- Accounts are never permanently deleted.
- Initial size: 50 accounts. This is not 50 concurrent users.

## 6. Main processes
1. **Register an asset** (Administrator, from a computer or a phone, without needing to be on site) [client; r1 Q-04; r2 Q-30, Q-34]:
   1. Enter the name, category and status, and optionally notes and a photo.
   2. Pick the location on the map. If it is outside the Kingdom, saving is blocked with a clear message.
   3. If an active asset of the same category is within 10 m, the system shows a warning. The administrator may still save, and no reason is recorded [r1 Q-13].
   4. The system assigns the asset number and the registration date.
2. **Edit an asset** (Administrator):
   - Any field except the number and the registration date can change.
   - If the location or category changes, the nearby check runs again, excluding the asset itself [r1 Q-11, Q-13; r2 Q-29].
3. **Update status** (Administrator): edit the status when needed [r1 Q-06].
4. **Delete an asset** (Administrator): soft delete; the asset is hidden everywhere [r1 Q-09; r2 Q-33].
5. **Manage categories** (Administrator): add, rename and delete. Deletion is refused while any asset uses the category [r1 Q-14].
6. **Manage users** (Administrator) [r2 Q-31]:
   - Create a user of either role.
   - Edit user data and change roles.
   - Deactivate or reactivate an account.
   - Reset a user's password.
7. **Sign in** (all users): username and password. Deactivated users cannot sign in [r2 Q-31].
8. **Find assets** (all users):
   - Search by number or name.
   - Filter by category, status and registration-date range.
   - Results update both the list and the map.
   - Select an asset to see its details [client; r1 Q-21].
9. **Monitor** (all users): dashboard with total active assets, count by category and count by status [r1 Q-17, Q-20].

## 7. Business rules
| ID | Rule | Source |
|---|---|---|
| BR-1 | Only administrators create, edit or delete assets and categories, and manage users. Viewers are read-only. | [client]; r1 Q-17 |
| BR-2 | The asset number is system-generated, unique across all assets including deleted ones, and never editable. | r1 Q-11 |
| BR-3 | An asset's location is one point, picked on the map, inside the Kingdom of Saudi Arabia. A location outside the Kingdom blocks saving, with a clear message. | r1 Q-12, Q-15; r2 Q-34 |
| BR-4 | Nearby check: same category, active assets only, distance ≤ 10 m. It warns but never blocks. It runs on create and on edit of location or category, excluding the asset itself. The distance is fixed. | r1 Q-13 |
| BR-5 | Deletion is logical. Deleted (archived) assets are excluded from lists, the map, search, the dashboard and the nearby check. They cannot be restored through the interface. | r1 Q-09; r2 Q-33 |
| BR-6 | "Out of service" assets remain active, and are counted and shown. | r1 Q-09; r2 Q-33 |
| BR-7 | Category names in Arabic and English are both mandatory and unique within their language. | r1 Q-14 |
| BR-8 | A category used by any asset (active or deleted) cannot be deleted. | r1 Q-14 |
| BR-9 | Photo: optional, at most one, JPG or PNG, at most 5 MB. | r1 Q-19 |
| BR-10 | Dashboard counts include active assets only. | r1 Q-20 |
| BR-11 | Search and filters apply together to the list and the map. | r1 Q-21 |
| BR-12 | Mandatory asset fields: name, category, status, location. Optional: photo, notes. Name ≤ 100 characters; notes ≤ 1,000. Asset names may repeat. | r2 Q-30 |
| BR-13 | The registration date is set automatically at registration (Saudi Arabia time), cannot be edited, and is displayed as Gregorian DD/MM/YYYY. | r2 Q-29 |
| BR-14 | User accounts are never permanently deleted; they are deactivated and can be reactivated. | r2 Q-31 |
| BR-15 | At least one active administrator must exist at all times. | r2 Q-31 |
| BR-16 | An administrator cannot deactivate their own account or change their own role. | r2 Q-31 |
| BR-17 | Usernames are unique and case-insensitive; passwords are case-sensitive. | r2 Q-31 |
| BR-18 | A deactivated user cannot sign in. Deactivation or a role change takes effect from the user's next protected request. | r2 Q-31 |
| BR-19 | Administrators reset users' passwords. There is no self-service recovery. | r2 Q-31 |
| BR-20 | The first administrator account is provided when the system is set up. The method is an engineering decision. | r2 Q-31 |
| BR-21 | Arabic is the default language the first time the system is used. Users can switch between Arabic and English at any time. The chosen language is remembered on the device for the next visit. | r3 Q-35 |
| BR-22 | Arabic is displayed right-to-left and English left-to-right. Both languages cover every interface element, message and alert. | r3 Q-35 |
| BR-23 | Search matching and list order. Search ignores these writing differences: (1) alef forms أ إ آ ا; (2) final ta marbuta / ha; (3) final alef maqsura / ya; (4) diacritics; (5) tatweel; (7) extra spaces; (8) English letter case. (6) Arabic-Indic digits ٠–٩ count as 0–9 in asset-number search. Names are stored and shown exactly as typed. (9) The asset list shows the most recently registered first; with search text, BR-24 sets the order. (10) Category lists are sorted alphabetically in the interface language. | r5 Q-40 (CHG-01); Q-42 (CHG-03) |
| BR-24 | Relevant name search. (1) An asset matches when its name contains every word of the search text, in any order, with or without other words between them. A word may match part of a longer word. (2) «ال» at the start of a search word is ignored when at least three letters remain. (3) Names that contain the whole search text as one phrase come first, then the other matches; inside each group, the most recently registered first. BR-23 applies to both sides before matching. | Q-42 (CHG-03) |

## 8. Volumes, performance, coverage
- **Initial size:** 50 user accounts (not concurrent) and 10,000 assets [r1 Q-16, Q-25; r2 Q-32].
  - There is no growth target, and double the initial numbers is not a ceiling.
  - Design should allow growth, including the future proposals, without adding scope or unnecessary complexity [r1 Q-25; r2 Q-28, general notes].
- **Performance targets** [r2 Q-32]:
  - main pages open within **3 seconds**
  - search and filtering complete within **2 seconds**
  - verified with up to **10,000 assets**
  - test conditions, environment and connection documented
- **Concurrency:** no mandatory figure. We propose performance test scenarios, with reasons, during engineering planning (phase 04) [r2 Q-32].
- **Coverage:** the whole Kingdom [r1 Q-15].
- **Connection:** an internet connection is assumed; no offline work [r1 Q-23].
- **Accessibility** [r3 Q-36]. Basic practice is required and must be visible in design, implementation and tests, not only in the specification:
  - AX-1: clear, readable text
  - AX-2: adequate colour contrast
  - AX-3: colour is never the only way to tell asset statuses apart (also a shape, symbol or label)
  - AX-4: everything can be done with the keyboard
  - AX-5: the focused element is clearly visible
  - AX-6: clear field labels, and understandable validation and error messages
  - AX-7: screens stay usable when the display is zoomed
  - No formal WCAG audit, certificate or conformance report in this assignment.

## 9. Constraints
- Web application, used in a browser on computers and phones [client]. Reason accepted without asking [assumption: A-24, accepted by user].
- Arabic and English interface with language switching [r1 Q-22; r3 Q-35] (BR-21, BR-22).
- Simple, easy user experience [client]. Basic accessibility practice AX-1 to AX-7 [r3 Q-36].
- Good practice in data protection, application security, and users and permissions. No formal compliance is required now [r1 Q-08].
- The map provider and geographic technology are engineering decisions. They must consider coverage of the Kingdom, licensing, cost and fit [r1 Q-18] → Design (D-xxx).
- One organization per running copy. The engineering solution should not block multi-organization support later [r2 Q-28].

## 10. Regulation and compliance
Formal compliance is not required for this assignment [r1 Q-08]. What to consider before real operation in a government entity is in [go-live-considerations.md](go-live-considerations.md) [research: S-1, S-3, S-8, S-16, S-17].

## 11. Status of phase 01
- **All 33 questions sent to the client have been answered** (24 in round 1, 7 in round 2, 2 in round 3). The 3 questions the user withdrew were never sent. **No question and no assumption is open.**
- The client has confirmed the answers. They noted that approving answers is **not** approval of the phase. The final outputs are submitted for review: [ba-final-summary.html](ba-final-summary.html) (from [EN](ba-final-summary-en.md) / [AR](ba-final-summary-ar.md)).
- **Phase 01 is closed: the client approved the final summary v1.1 on 2026-12-11** (reported by the user in the working session). Phase 02 (Features) may start.
- **Carried into later phases** [r3 general notes]:
  - When presenting choices, keep explaining the alternatives, the impact of each, and a recommendation with clear reasons, in Product Design and in Engineering Planning & Solution Design.
  - Accessibility (AX-1 to AX-7) must appear in feature acceptance criteria, design and tests.

## 12. Candidate feature areas (input for phase 02, not features)
- Asset register: create, edit, soft delete, with validation rules
- Category management
- Map: location picking with the inside-the-Kingdom check, status display, asset details
- Nearby-asset warning
- Search and filters (list and map)
- Dashboard
- Sign-in and user-account management
- Bilingual interface
- Security good practice: authentication, permissions, technical logging
- Performance verification with synthetic data (10,000 assets)
- Accessibility AX-1 to AX-7 as acceptance criteria across all screens
