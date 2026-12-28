# Question Log — GeoAssets
Last updated: 2026-12-11 · Round 1 sent and answered 2026-12-11 · Round 2 (Q-28 to Q-34) answered 2026-12-11 · Round 3 (Q-35, Q-36) answered 2026-12-11 · Round 4 (Q-37 to Q-39, Kingdom boundary) answered 2026-12-13 · Round 5 (Q-40, Arabic search rules) answered 2026-12-14 · Round 6 (Q-41, location accuracy) raised 2026-12-16, not yet sent · Round 7 (Q-42, relevant search) answered 2026-12-28 · Open: Q-41

> **Master copy.** This log is the internal working record. Client-facing versions per round: `client-questions-r<N>-en/ar` (.md and .html), e.g. [round 1 EN](client-questions-r1-en.md), [round 2 EN](client-questions-r2-en.md). They use the same Q-xx numbers, leave out withdrawn questions and internal references (G-xx, A-xx, S-n). When a question changes here, update both before sending.

Each question gives the reason we ask it, what depends on the answer, and the assumption we will work with if it stays unanswered. Type `Unasked` means a topic the brief didn't raise that we believe matters.

## P1 — blocks scope

### Q-01 — Which organization is this for?
- **Question:** What type of organization will own and use the system (for example a municipality/Amanah, another government body, a government-owned company, or a private operator), and which department will run it?
- **Why we ask:** The brief names no organization. Government bodies have mandatory obligations (cybersecurity controls, data classification, keeping data inside the Kingdom) that private ones may not (G-01, [S-1], [S-17]).
- **What depends on it:** Which regulations apply (Q-08), who the stakeholders are, and how users sign in (Q-16).
- **Default if unanswered:** A Saudi municipality/Amanah, which is subject to government regulations (A-01).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** No specific organization. The system targets organizations that manage public assets and utilities in Saudi Arabia; Amanahs and municipalities are among the targets. It must not be tailored to one entity. → new question Q-28 (one organization or several per installation). (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-02 — What problem should the system solve, and how will you measure success?
- **Question:** What goes wrong today without this system (e.g. unknown asset counts, slow response to faults, duplicate records)? Which decisions will people make using it? How would you know, a few months after go-live, that it is working?
- **Why we ask:** The brief describes the system but not the problem or the expected outcome (G-02).
- **What depends on it:** Which features matter most, what the dashboard shows, and how the POC is judged.
- **Default if unanswered:** The goal is one reliable register of field assets with location and current condition. Success means all assets in the pilot area are registered and those needing maintenance can be seen on the map (A-02).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** Goal: one unified, reliable register of assets (data, location, current condition) that helps officials know asset counts, distribution and condition, reach asset data easily, and reduce duplicate registration. Success for the current assignment is judged on: meeting the approved requirements, data quality, ease of use, and accuracy of locations and indicators. No real field inventory is required. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-03 — [WITHDRAWN] What must the proof of concept demonstrate, to whom, and by when?
- **Question:** For this POC, which capabilities must be shown working? Who will evaluate it? Is there a target date or event? Should it use real assets from a pilot area, or sample data?
- **Why we ask:** A POC is judged on a few specific points. Without them, effort spreads across everything (G-03).
- **What depends on it:** The scope and order of the work in planning, and the release (R-1) content.
- **Default if unanswered:** The POC shows registering assets on the map, viewing and filtering them, and the dashboard, using sample data for one area. It is evaluated by the client's system managers. No fixed date; we propose one in planning (A-03).
- **Type:** Unasked · **Status:** Withdrawn (2026-12-11, by user — not sent to client) · **Answer:** —

### Q-04 — Who registers assets in the field?
- **Question:** The brief lets only the system manager add assets, but registration means picking the location at the asset and the system must work on phones. Who will go on site to register assets: the system managers themselves, field inspectors, or contractors? Roughly how many people are system managers, and how many viewers, out of the ~50 users?
- **Why we ask:** A few managers registering 10,000 assets by visiting each one may not be realistic. If field staff register assets, they may need a role between "manager" and "viewer" (G-04, [S-12]).
- **What depends on it:** The user roles and permissions, the registration process, and the time needed to build the inventory.
- **Default if unanswered:** System managers do the field registration themselves on phones. No extra role is added (A-04).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** Two roles only: Administrator and Viewer. Administrators register and manage assets, from a computer or a phone. Users do not have to be at the asset when registering it. No fixed split of accounts between roles; there can be several administrators. A separate field-inspector role is kept as a future proposal (FP-01). (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-05 — Where will the first 10,000 assets come from?
- **Question:** Do you already have lists, spreadsheets or maps of these assets that should be loaded into the system? Or will the inventory be built from scratch by field survey? If data exists, what format is it in, how complete is it, and does it include locations?
- **Why we ask:** Loading existing data and doing a fresh survey are very different efforts, with different data-quality risks (G-05).
- **What depends on it:** Whether data import is in scope, how long it takes to have a usable register, and how serious the duplicate risk is.
- **Default if unanswered:** There is no data to import. Assets are entered one by one in the system (A-05).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** No real data to migrate. Assets are registered through the system; no import from Excel or other systems is required. Synthetic test data may be used to verify performance and the required data volume. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-06 — How is an asset's condition kept up to date?
- **Question:** After an asset is registered, how and how often is its condition checked (periodic inspections, citizen reports, ad-hoc visits)? Who changes the status? Do you need to see the history of an asset's condition (e.g. when it became "needs maintenance") or only its current status?
- **Why we ask:** "Follow their condition" suggests tracking over time, but the asset data has only the current status and the registration date. Asset-management practice relies on regular condition information ([S-9], [S-11]) (G-06).
- **What depends on it:** Whether we store a condition history and a last-inspection date, and whether the dashboard can show trends.
- **Default if unanswered:** Only the current status is kept. System managers update it when they learn of a change, and each asset shows the date it was last updated (A-06).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** Administrators update the status when needed. Only the current status is kept: no status history, no last-inspection date, no inspection rounds. Showing a last-updated date to users is not required. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-07 — Is maintenance management in or out of scope?
- **Question:** When an asset "needs maintenance", should the system handle what happens next (creating maintenance requests or work orders, assigning teams or contractors, tracking completion, costs)? Or is that handled elsewhere and out of scope? Should it record anything about asset value, installation date or expected life?
- **Why we ask:** Systems that track condition usually expand into maintenance and life-cycle management ([S-9], [S-11]). The brief asks for a "simple" system, so we want the boundary explicit (G-07).
- **What depends on it:** The overall size of the system and the number of roles and processes.
- **Default if unanswered:** Out of scope. The system records assets and their condition only; maintenance work, contractors, costs and asset value are excluded (A-07).
- **Type:** Unasked · **Status:** Answered (round 1)
- **Answer:** Confirmed out of scope: maintenance management, work orders, contractors, costs, asset value, installation date and expected life. Kept as future proposals. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-08 — Which data-protection and security rules does the system have to meet?
- **Question:** Which rules does your organization require for this system? For example: the NCA Essential Cybersecurity Controls, your data classification for asset locations and condition, PDPL obligations for user data, and keeping all data inside the Kingdom. Is there a cybersecurity or data-management office we should coordinate with? What classification level would the asset data have?
- **Why we ask:** The brief says only "consider data protection". For government entities these rules are mandatory and affect where data is held and who may see it ([S-1], [S-3], [S-8], [S-17]) (G-08).
- **What depends on it:** Where data may be held, access rules, records of activity (Q-10), and approval before go-live. This is a key input to the Design phase.
- **Default if unanswered:** The asset data is treated as restricted government data: it is held only inside the Kingdom, the NCA ECC apply, and only the minimum personal data about users is collected. The client's cybersecurity office confirms before any real data is used (A-08).
- **Type:** Unasked · **Status:** Answered (round 1)
- **Answer:** Apply appropriate good practice for data protection, application security, and user and permission management. Not required now: formal government accreditation, proof of full compliance with any entity's regulations, an official data classification, real government data, or a production hosting environment. The client asks us to study the relevant regulatory and security requirements and explain what to consider when moving to real operation in a government entity → [go-live-considerations.md](go-live-considerations.md). (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

## P2 — changes a feature's shape

### Q-09 — What does "delete an asset" mean for you?
- **Question:** When an asset is removed or replaced in reality (e.g. a pole taken down), should it be deleted from the system or kept as a historical record with an end status? Is deletion only for correcting data-entry mistakes?
- **Why we ask:** Deleting loses history, and "out of service" may already cover removed assets (G-09).
- **What depends on it:** The asset lifecycle, the status list (Q-27), and the dashboard counts.
- **Default if unanswered:** Delete is kept as requested, for correcting mistakes. It asks for confirmation and is recorded (A-10). Assets removed in reality are set to "out of service" (A-09).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** Delete is a logical (soft) delete: the record is kept. Deleted assets do not appear in lists, the map, search results or the dashboard. No screen to manage or restore deleted assets. "Out of service" is independent of deletion; an out-of-service asset stays among the active assets unless deleted. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-10 — Do you need a record of who changed what?
- **Question:** Do you need to know who created, changed or deleted each asset and when (for accountability or audits)? Is a "last changed by / on" note enough, or is a full change history required?
- **Why we ask:** The brief doesn't mention it. Government cybersecurity controls usually expect activity to be traceable ([S-1]) (G-10).
- **What depends on it:** What the system records, and whether a history view is needed.
- **Default if unanswered:** Each asset shows who created it and who last changed it, with dates. Deletions are logged (A-10).
- **Type:** Unasked · **Status:** Answered (round 1)
- **Answer:** No business audit trail, no change-history screen, and no display of who added or edited an asset. This does not exclude appropriate technical and security logs. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-11 — How are asset numbers assigned?
- **Question:** Do assets already have numbers (for example, painted or tagged on poles)? Should the system generate numbers, or will staff type an existing number? Is there a required format (e.g. a prefix per category or district)?
- **Why we ask:** The asset number is how people in the field identify an asset. Clashes or inconsistent formats cause duplicates (G-11, [S-12]).
- **What depends on it:** The registration form, duplicate checks, and data import.
- **Default if unanswered:** The system generates a unique sequential number. There are no existing numbers (A-11).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** Generated automatically by the system; unique and not editable, including across archived (deleted) assets. No mandatory format; the generation method is a technical decision. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-12 — Are all assets single points on the map?
- **Question:** Can every asset be represented by one point (for example, one pole or one tree)? Or do you also manage assets that run along a line or cover an area (cable runs, rows of trees, green areas)?
- **Why we ask:** The brief speaks of "the location" of an asset. Lines and areas change how assets are drawn, registered and checked for duplicates (G-12).
- **What depends on it:** How locations are recorded and displayed.
- **Default if unanswered:** Every asset is a single point (A-12).
- **Type:** Unasked · **Status:** Answered (round 1)
- **Answer:** Confirmed: each asset is a single point. Linear and area assets are kept as a future proposal. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-13 — When are two assets "too close", and what should happen?
- **Question:** For duplicate detection, what distance means "probably the same asset" (e.g. 3 m, 10 m)? Does it differ by category (trees close together are normal)? When a nearby asset is found, should the system only warn the user, or prevent the registration?
- **Why we ask:** The brief asks to detect nearby assets but gives no rule. Too strict a rule blocks real assets; too loose a rule lets duplicates through (G-13).
- **What depends on it:** The registration process and data quality.
- **Default if unanswered:** Warn only, and only for assets of the same category within 5 m; the user decides whether to proceed (A-13).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** Nearby = 10 m or less (not 5 m). The check applies only to active assets of the same category. A warning is shown and the user can still complete the registration; it is never blocked. The check also runs when an asset's location or category is edited, excluding the asset being edited. No setting to change the distance and no need to record a reason for overriding the warning. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-14 — Do categories need their own information?
- **Question:** Do different categories need their own details (e.g. pole height or lamp type for lighting, species for trees, sign type for signs)? Are categories one flat list, or grouped (e.g. Lighting → Poles, Lamps)? What should happen to assets when a category is removed?
- **Why we ask:** The brief gives one set of fields for all assets (G-14).
- **What depends on it:** The registration form, category management, and filtering.
- **Default if unanswered:** One flat list of categories with an Arabic and English name. All assets share the same fields. A category that still has assets cannot be removed (A-14).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** One flat list of categories; no sub-categories and no category-specific fields. Each category has an Arabic and an English name, both mandatory. A category name may not repeat within the same language. A category linked to any asset, active or archived, cannot be deleted. Sub-categories and per-category fields are future proposals. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-15 — Which geographic area does the system cover?
- **Question:** Which city or cities and areas will the system cover? Do you organize work by districts, municipalities or zones? If so, should users be able to filter and count assets by them?
- **Why we ask:** "Within Saudi Arabia" is wide. Administrative areas are often how assets are managed and reported (G-15).
- **What depends on it:** The default map area, filters, dashboard breakdowns (Q-20), and access by area (Q-17).
- **Default if unanswered:** One city or service area, with no district breakdown (A-15).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** The system covers all of Saudi Arabia, not one city. An asset's location must be inside the Kingdom's borders. No breakdown, filters or indicators by district, municipality or sector. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-16 — Who are the viewers, and how do people get access?
- **Question:** Who are the "viewer" users: your own staff, other departments, contractors, or the public? Who creates and removes user accounts? Does your organization require a specific way of signing in (for example, its existing staff accounts or the national digital identity)?
- **Why we ask:** The brief defines the roles but not who holds them or how access is managed. Government services may be expected to use national digital identity ([S-15]) (G-16).
- **What depends on it:** User management, security rules (Q-08), and the sign-in experience.
- **Default if unanswered:** All ~50 users are the organization's own staff. System managers create and deactivate accounts. Nobody registers themselves, and there are no external users (A-16).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** Authorized users only; no public access and no self-registration. Administrators create and manage user accounts. No integration with Nafath, Active Directory or any external identity system. Support 50 user accounts as the initial size; this is not 50 concurrent users. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-17 — Should every user see every asset?
- **Question:** Should all viewers see all assets and areas, or should some see only their area or certain categories? Should any of this information ever be published publicly (e.g. as open data)?
- **Why we ask:** Infrastructure location and condition can be sensitive, and government data is classified by the harm its disclosure could cause ([S-8]). Municipal data such as lighting-pole counts is sometimes published as open data ([S-10]) (G-17).
- **What depends on it:** Permissions, the data-classification answer (Q-08), and whether public access is ever in scope.
- **Default if unanswered:** All users see all assets. Nothing is public (A-17).
- **Type:** Unasked · **Status:** Answered (round 1)
- **Answer:** Administrators and viewers can see all active assets. No restriction by area or category; no public publication. Viewers are read-only: assets, map, search, filters and dashboard. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-18 — Do you have existing maps or layers we should use or match?
- **Question:** Does your organization already use maps or geographic layers (e.g. district boundaries, street names, aerial images) that should appear in the system? Will asset locations need to be shared with other government bodies that expect national geographic references?
- **Why we ask:** Matching existing maps avoids confusion. GEOSA maintains national geographic references and standards for exchanging data ([S-5], [S-6]) (G-18).
- **What depends on it:** What the map shows, and any requirement to exchange location data.
- **Default if unanswered:** A standard public street map is enough. There is no exchange with other bodies in the POC (A-18).
- **Type:** Unasked · **Status:** Answered (round 1)
- **Answer:** No existing layers or GIS services to integrate with. The choice of map provider and geographic technology is an engineering decision, considering coverage of the Kingdom, licensing, cost and fit. No data exchange with other bodies. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

## P3 — detail

### Q-19 — How many photos per asset?
- **Question:** Is one photo per asset enough, or do you need several (e.g. different angles, before and after maintenance)? When a photo is replaced, should the old one be kept?
- **Why we ask:** The brief says "asset photo" (singular) (G-19).
- **What depends on it:** The registration form and the asset details view.
- **Default if unanswered:** One photo per asset; a new photo replaces the old one (A-19).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** One optional photo per asset. Formats: JPG and PNG; maximum size 5 MB. The photo can be replaced; no history of previous photos. Capturing directly from the phone camera is an optional improvement, not a requirement. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-20 — Is anything needed beyond the three dashboard counts?
- **Question:** Besides the total and the counts by category and by status, would you like counts by area, changes over time (e.g. assets needing maintenance this month compared with last month), or the ability to export lists or print reports for management?
- **Why we ask:** The brief lists three counts only. Reporting needs often appear after go-live (G-20).
- **What depends on it:** The dashboard's content, and whether export or reports are needed.
- **Default if unanswered:** Only the three counts. No export (A-20).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** Only the three indicators: total active assets, count by category, count by status. No historical or area indicators, no Excel or PDF export, no extra reports. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-21 — What do users need to search and filter by?
- **Question:** What do users typically look for? For example: asset number, name, category, status, area, registration date, notes text.
- **Why we ask:** "Search and filter" has no criteria (G-21).
- **What depends on it:** The search and filter options on the map and lists.
- **Default if unanswered:** Search by asset number and name; filter by category and status (A-21).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** Search by asset number and name. Filter by category, status and registration-date range. Search and filter results apply to both the asset list and the map. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-22 — Does "Arabic and English" include the asset data?
- **Question:** Should only the screens be available in both languages, or should asset names, notes and category names also be entered in both Arabic and English?
- **Why we ask:** Bilingual data doubles the data-entry effort; bilingual screens don't (G-22).
- **What depends on it:** The registration form and the effort to build the inventory.
- **Default if unanswered:** Screens are in both languages. Category names are entered in both languages. Asset names and notes are entered in one language, as typed (A-22).
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** Interface in Arabic and English. Category names entered in both languages. Asset name and notes are single fields that accept Arabic or English. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-23 — Will field work ever happen without mobile coverage?
- **Question:** Will assets ever be registered or checked in places with weak or no mobile signal (e.g. outskirts, tunnels, parks)?
- **Why we ask:** Field registration on a phone depends on a connection. The brief doesn't describe field conditions (G-23).
- **What depends on it:** Whether field registration must work without connection. That would be a significant requirement for Design.
- **Default if unanswered:** Field users always have mobile coverage (A-23).
- **Type:** Unasked · **Status:** Answered (round 1)
- **Answer:** Offline work is out of scope. An internet connection can be assumed; no local storage or synchronization. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-24 — [WITHDRAWN] What is the reason behind "Web Application"?
- **Question:** The brief asks for a web application used through a browser. Is the main reason to avoid installing apps on staff devices, an organizational policy, or something else?
- **Why we ask:** Knowing the business reason helps us respect the real constraint (G-24).
- **What depends on it:** Constraints carried into Design.
- **Default if unanswered:** Users must reach the system through a browser on computers and phones without installing anything (A-24).
- **Type:** Clarify · **Status:** Withdrawn (2026-12-11, by user — not sent to client) · **Answer:** —

### Q-25 — How much growth do you expect?
- **Question:** "Initially 50 users and 10,000 assets": what numbers do you expect after one to three years? Will other cities or asset types be added?
- **Why we ask:** The word "initially" suggests growth (G-25).
- **What depends on it:** Constraints carried into Design.
- **Default if unanswered:** Up to about double the initial numbers (100 users, 20,000 assets) within the POC's horizon (A-25).
- **Type:** Unasked · **Status:** Answered (round 1)
- **Answer:** 50 user accounts and 10,000 assets are the initial size. No approved growth target; double the initial numbers is not a ceiling. Scalability and future development should be considered in the engineering solution, without adding functions outside the business scope or unnecessary complexity now. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

### Q-26 — [WITHDRAWN] Are there accessibility requirements?
- **Question:** Does your organization require the system to meet government accessibility guidelines for users with disabilities, even though it is used internally?
- **Why we ask:** Government digital services are reported to follow Digital Government Authority accessibility guidance ([S-13], [S-14]) (G-26).
- **What depends on it:** User-experience requirements and acceptance criteria.
- **Default if unanswered:** Reasonable accessibility (readable text, contrast, keyboard use). No formal conformance check in the POC (A-26).
- **Type:** Unasked · **Status:** Withdrawn (2026-12-11, by user — not sent to client) · **Answer:** —

### Q-27 — What exactly does each status mean, and can the list change?
- **Question:** How do you define "good", "needs maintenance" and "out of service" for each kind of asset (e.g. a leaning tree, a sign that is faded but readable)? Should system managers be able to add or rename statuses later?
- **Why we ask:** Without shared definitions, different staff will classify the same condition differently, and the dashboard counts become unreliable (G-27).
- **What depends on it:** Data quality and status management.
- **Default if unanswered:** The three statuses are fixed (A-27):
  - **Good:** working, no action needed.
  - **Needs maintenance:** working with defects, or needs action.
  - **Out of service:** not working, or removed.
- **Type:** Clarify · **Status:** Answered (round 1)
- **Answer:** The three statuses are fixed. Good: suitable for use, no maintenance needed. Needs maintenance: needs maintenance or repair. Out of service: not available for use or operation. No screen to manage or add statuses. (source: [sources/answers-round-1-2026-12-11.md](sources/answers-round-1-2026-12-11.md))

---

# Round 2 — from the round-1 answers (2026-12-11)

## P1 — blocks scope

### Q-28 — One organization per system, or several organizations in one system?
- **Question:** You said the system targets asset-managing organizations in general, not one entity. Should one running system serve one organization, with each further organization getting its own separate copy? Or should one system serve several organizations at once, each seeing only its own assets, users and categories?
- **Why we ask:** The Q-01 answer and the mention of "product development" (Q-07) suggest a product for many organizations (G-28). Serving several organizations in one system changes data separation, who administers what, whether categories are shared, and what the dashboard counts.
- **What depends on it:** Roles (is there an administrator above organizations?), categories, dashboard, and a major Design decision.
- **Default if unanswered:** One system serves one organization; another organization gets a separate copy (A-28).
- **Type:** Clarify · **Status:** Answered (round 2)
- **Answer:** Default confirmed. One running system serves one organization; another organization gets a separate copy. Multi-tenancy is not required now and is kept in the future plan (FP-12). The engineering solution should allow this later without adding unnecessary complexity now. (source: [sources/answers-round-2-2026-12-11.md](sources/answers-round-2-2026-12-11.md))

## P2 — changes a feature's shape

### Q-29 — How is the registration date set?
- **Question:** Is the registration date set automatically to the day the asset is entered in the system, or does the administrator enter it (for example, the date the asset was surveyed)? Can it be changed later?
- **Why we ask:** It is an asset field and now also a filter (Q-21). If people type it, filter results depend on what they enter (G-29).
- **What depends on it:** The registration form and the date-range filter.
- **Default if unanswered:** Set automatically to the entry date (Saudi time) and not editable (A-29).
- **Type:** Clarify · **Status:** Answered (round 2)
- **Answer:** Default confirmed. Set automatically when the asset is registered; cannot be edited; Saudi Arabia time; displayed as a Gregorian date in DD/MM/YYYY format. (source: [sources/answers-round-2-2026-12-11.md](sources/answers-round-2-2026-12-11.md))

### Q-30 — Which asset fields are mandatory, and can names repeat?
- **Question:** The number is automatic and the photo is optional. Which of the other fields must be filled before an asset can be saved: name, category, status, location, notes? Can two assets have the same name (for example, many assets named "Light pole")? Is there a maximum length for the name and the notes?
- **Why we ask:** The brief lists the fields but not which are required (G-30).
- **What depends on it:** The registration form, data quality, and search by name.
- **Default if unanswered:** Name, category, status and location are mandatory; notes are optional. Names may repeat. Name up to 150 characters, notes up to 1,000 (A-30).
- **Type:** Clarify · **Status:** Answered (round 2)
- **Answer:** Mandatory: name, category, status, location. Optional: photo, notes. Number and registration date are system-generated. Names may repeat; the asset number is the unique identifier. Name max 100 characters (not 150); notes max 1,000. (source: [sources/answers-round-2-2026-12-11.md](sources/answers-round-2-2026-12-11.md))

### Q-31 — What are the rules for managing user accounts?
- **Question:** Can an administrator create other administrators and change a user's role? When someone leaves, is the account deactivated (kept) or deleted? Must at least one active administrator always remain? Who resets a forgotten password?
- **Why we ask:** Administrators create and manage accounts (Q-16), and you asked for good practice in user and permission management (Q-08), but the rules are not stated (G-31).
- **What depends on it:** User management screens and permission rules.
- **Default if unanswered:** Any administrator can create users of either role and change roles. Accounts are deactivated, not deleted. The last active administrator cannot be deactivated or demoted. Administrators reset passwords; users can change their own (A-31).
- **Type:** Unasked · **Status:** Answered (round 2)
- **Answer:** Administrators: create users of either role; edit user data and change roles; deactivate and reactivate accounts; reset passwords. Accounts are never permanently deleted. At least one active administrator must always exist. An administrator cannot deactivate their own account or change their own role. No self-service password recovery; users changing their own password is not required. Usernames are unique and case-insensitive; passwords are case-sensitive. Deactivated users cannot sign in. Deactivation or a permission change takes effect on the next protected request. The first administrator account is provided at system setup (method is an engineering decision). (source: [sources/answers-round-2-2026-12-11.md](sources/answers-round-2-2026-12-11.md))

### Q-32 — How quickly should the main screens respond with 10,000 assets?
- **Question:** You mentioned verifying performance with synthetic data (Q-05). Is there a target for how quickly the map, asset list, search results and dashboard should appear with 10,000 assets, and for how many people working at the same time?
- **Why we ask:** Success is judged partly on ease of use (Q-02). A measurable target lets us test it and agree on it (G-32).
- **What depends on it:** Acceptance criteria and Design choices.
- **Default if unanswered:** About 3 seconds on a normal office or 4G connection, with up to 10 users at the same time (A-32).
- **Type:** Unasked · **Status:** Answered (round 2)
- **Answer:** Targets: main pages open within 3 seconds; search and filtering within 2 seconds; verified with up to 10,000 assets; test conditions, environment and connection must be documented. 50 user accounts, not 50 concurrent users; no mandatory concurrency figure. We may propose performance test scenarios during engineering planning, with reasons. (source: [sources/answers-round-2-2026-12-11.md](sources/answers-round-2-2026-12-11.md))

## P3 — detail

### Q-33 — Is an "archived" asset the same as a deleted one?
- **Question:** Your answers mention "deleted" assets (Q-09) and "archived" assets (Q-11, Q-14). Do both mean the same thing, or is "archived" a separate state?
- **Why we ask:** A separate archive state would need its own rules and screens (G-33).
- **What depends on it:** The asset lifecycle.
- **Default if unanswered:** They are the same: an archived asset is a deleted (soft-deleted) asset (A-33).
- **Type:** Clarify · **Status:** Answered (round 2)
- **Answer:** Default confirmed. Archived and deleted mean the same: a soft-deleted asset. No separate archive state or workflow. Soft-deleted assets do not appear in lists, map, search or indicators; no restore screen. "Out of service" differs from soft delete. (source: [sources/answers-round-2-2026-12-11.md](sources/answers-round-2-2026-12-11.md))

### Q-34 — How is an asset's location entered?
- **Question:** When registering or editing an asset, should administrators only pick the location on the map, or also be able to type coordinates (latitude and longitude)? What should happen if a location outside the Kingdom is chosen?
- **Why we ask:** Administrators don't have to be at the asset (Q-04), and locations must be inside the Kingdom (Q-15), but the entry method is not stated (G-34).
- **What depends on it:** The registration form and location checks.
- **Default if unanswered:** Pick on the map or type coordinates; a location outside the Kingdom is refused with a clear message (A-34).
- **Type:** Clarify · **Status:** Answered (round 2)
- **Answer:** Location is set on the map. Typing coordinates is not required. Using GPS for the current position is an optional improvement, not a requirement. The user need not be at the asset. The location must be inside the Kingdom; if outside, saving is blocked with a clear message. (source: [sources/answers-round-2-2026-12-11.md](sources/answers-round-2-2026-12-11.md))

---

# Round 3 — points needed to approve the final summary (2026-12-11)

## P2 — changes a feature's shape

### Q-35 — Switching the interface language
- **Question:** Can every user switch the interface between Arabic and English at any time, with Arabic shown first?
- **Why we ask:** The client confirmed a bilingual interface (Q-22), but not which language appears first or how users switch (G-35).
- **What depends on it:** The first screen users see and the language switch.
- **Default if unanswered:** Users can switch at any time; Arabic is shown first (A-35).
- **Type:** Clarify · **Status:** Answered (round 3)
- **Answer:** Default confirmed, with details: Arabic is the default the first time the system is used; users can switch between Arabic and English at any time; the chosen language is remembered on the device for the next visit; right-to-left display for Arabic and left-to-right for English; both languages cover all interface elements, messages and alerts. (source: [sources/answers-round-3-2026-12-11.md](sources/answers-round-3-2026-12-11.md))

### Q-36 — Level of accessibility
- **Question:** Do you approve that the interface follows reasonable accessibility practice (clear text, good contrast, keyboard use) without a formal conformance check in this assignment? Or do you require formal conformance with a specific level (e.g. WCAG 2.1 AA)?
- **Why we ask:** Accessibility was not in the brief. The user withdrew Q-26, then decided to ask the client to confirm it before the final summary is approved. Government digital services are reported to follow DGA accessibility guidance ([S-13] low-confidence, [S-14]) (G-26).
- **What depends on it:** Acceptance criteria and testing effort; a formal conformance requirement adds audit and documentation work in planning.
- **Default if unanswered:** Reasonable accessibility practice, no formal conformance check in this assignment (A-26).
- **Type:** Unasked · **Status:** Answered (round 3)
- **Answer:** Option 1 (our recommendation) approved: apply basic accessibility practice and verify it during testing; no formal WCAG conformance report, certificate or audit in this assignment. Practices required: clear, readable text; adequate colour contrast; colour never the only way to tell asset statuses apart; keyboard navigation; clearly visible focus; clear field labels and understandable validation and error messages; usable when the display is zoomed. These must be reflected in design, implementation and tests, not only listed in the specification. Formal conformance is kept among the go-live considerations. (source: [sources/answers-round-3-2026-12-11.md](sources/answers-round-3-2026-12-11.md))

## Round 4 — Kingdom boundary (answered 2026-12-13)
Raised in phase 03/04 by D-001 open point 2 and T-04. Client files: [AR](client-questions-r4-ar.html) · [EN](client-questions-r4-en.html).

| ID | Question | Options (our proposal first) | Default if no answer | Affects | Status |
|---|---|---|---|---|---|
| Q-37 | Which source of the Kingdom's boundary do we use? | 1. An approved file from the client (format, limits of use) · 2. GEOSA open data · 3. International open source (not recommended) | 2. GEOSA open data, source recorded for later replacement | BR-3, F-04, F-05, T-04, D-001 open point 2 | Answered (round 4): no client file; choosing the source is an engineering decision, with recommendation, reasons and limits in the technical specification → D-018 |
| Q-38 | What does "inside the Kingdom" include? | 1. Land and islands only · 2. Plus territorial waters | 1. Land and islands only | BR-3, boundary shape, T-04 | Answered (round 4): requirement unchanged (inside the Kingdom); no extra rule for marine assets or for excluding territorial waters; follows the chosen source → D-018 |
| Q-39 | How do borders appear on the map? | 1. Hide basemap borders, draw the approved line · 2. No border lines · 3. Keep basemap borders (not recommended) | 1. Draw the approved line | F-08, D-011, T-05, D-001 open point 3 | Answered (round 4): no requirement either way; engineering recommendation allowed, without new requirements or needless complexity → D-018 |

Round 4 also carried a note on D-013 (not a Q-xx): the client keeps "no self password change" in scope (FP-21 stays a future proposal), agrees the first-administrator case is a real operational need, and asks for a secure technical mechanism to set up the first administrator, manage its credentials and recover access, without new business functions → D-017. Source: [answers-round-4-2026-12-13.md](sources/answers-round-4-2026-12-13.md).

## Round 5 — Arabic search rules (answered 2026-12-14)
Raised in the manager review (2026-12-13, §1.3): F-09 does not define Arabic matching, digits or sort order, and design answer 1 (letter normalization) is our interpretation, not a client decision. Client files: [AR](client-questions-r5-ar.html) · [EN](client-questions-r5-en.html). Change record: [CHG-01](../changes/CHG-01-arabic-search-rules.md).

| ID | Question | Options (our proposal first) | Default if no answer | Affects | Status |
|---|---|---|---|---|---|
| Q-40 | Do you agree with the proposed search rules? (1 alef forms · 2 ta marbuta/ha · 3 alef maqsura/ya · 4 ignore diacritics · 5 ignore tatweel · 6 Arabic-Indic digits for asset number · 7 ignore extra spaces · 8 English case-insensitive · 9 list newest first · 10 categories alphabetical per language) | 1. All ten rules · 2. With exceptions · 3. Exact text only (not recommended) | 1. All ten rules | F-09, F-08 (BR-11), F-03 lists, data-model design answer 1, T-10 | Answered (round 5): option 1, all ten rules ([source](sources/answers-round-5-2026-12-14.md)) → BR-23, applied by CHG-01 |

## Round 6 — location accuracy (raised 2026-12-16, not yet sent)
Raised while reviewing the tech-stack defense (question 3): comparing with the official GEOSA map checks the Kingdom border only (D-018), while administrators place assets by eye against the streets of the map (G-36). Client files: not yet prepared.

### Q-41 — How accurate must an asset's location be?
- **Question:** Administrators place each asset by picking a point on a street map, guided by streets and landmarks. How close must the saved location be to the real asset? Options, our proposal first:
  1. **Accuracy of reading a street map is enough** for this assignment, with no figure in metres. Before the demo we check the map by eye in sample areas (your area first) and report any visible differences.
  2. **A stated tolerance in metres** (please give the figure). Locations are then tested against it, and meeting it may need a more precise way to place assets, such as the phone's position (FP-13) or typed coordinates (FP-20), which are outside the current scope.
  3. **Survey-grade accuracy** (not recommended for this assignment): it needs survey methods and equipment outside a proof of concept.
- **Why we ask:** No accuracy is stated (G-36). The nearby warning works at 10 m (BR-4, Q-13). If saved locations can be off by about that much, the warning becomes unreliable in both directions: missed duplicates and false warnings. A standard public street map was accepted (A-18), but its accuracy was never stated as a requirement.
- **What depends on it:** How locations are tested; whether the nearby warning's 10 m is meaningful; whether a more precise way to place assets must move from future proposals into scope.
- **Default if unanswered:** Option 1 (A-36).
- **Type:** Unasked · **Priority:** P2 — changes a feature's shape
- **Status:** Open (round 6, not yet sent)
- **Answer:** —

## Round 7 — relevant search (answered 2026-12-28)
Raised by the business owner's request, relayed by the user ([source](sources/change-request-relevant-search-2026-12-28.md)). Change record with the impact and effort of each option: [CHG-03](../changes/CHG-03-relevant-search.md).

| ID | Question | Options | Recommendation | Affects | Status |
|---|---|---|---|---|---|
| Q-42 | «النظم الجغرافية» must find «النظم الإدارية الجغرافية». How far should relevant search go? | 1. All the words, in any order, newest first · 2. Option 1 + closest match first + «ال» ignored · 3. Option 2 + some of the words and typing mistakes · 4. Keep the connected phrase | 2 | BR-23 rule 9, F-09, F-08 (BR-11), T-10, T-20 | Answered 2026-12-28 by the user in the working session: option 2 → BR-24, applied by CHG-03 |
