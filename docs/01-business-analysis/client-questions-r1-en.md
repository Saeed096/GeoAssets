# Clarification Questions — GeoAssets (Geographic Asset Management System)
Round 1 · Date: 2026-12-11

Thank you for sharing the system description. Before we define features and start the design, we would like to make sure we understand your needs correctly.

Each question explains **why we ask**, **what depends on the answer**, and **the assumption we will work with if no answer is available**. For many questions it is enough to reply "we agree with the assumption".

Questions are ordered by priority:
- **Priority 1:** we need these answered before the scope can be defined.
- **Priority 2:** these affect the shape of some features.
- **Priority 3:** details that can be confirmed later.

Please quote the question number in your reply (e.g. Q-04). The numbers are not consecutive because each question keeps a fixed number in our records.

---

## Priority 1 — questions that define the scope

### Q-01 — Which organization will own the system?
- **Question:** What type of organization will own and use the system (for example, an Amanah or municipality, another government body, a government-owned company, or a private operator)? Which department will run it?
- **Why we ask:** The description doesn't name the organization. Government bodies must follow mandatory rules, such as the National Cybersecurity Authority's Essential Cybersecurity Controls, data classification, and keeping government data inside the Kingdom. These may not apply in the same way to other organizations.
- **What depends on the answer:** Which rules apply (Q-08), who the stakeholders are, and how users sign in (Q-16).
- **Assumption if no answer:** A Saudi Amanah or municipality, subject to government regulations.
- **Answer:**

### Q-02 — What problem should the system solve, and how will you measure success?
- **Question:** What goes wrong today without this system (for example, the actual number of assets is unknown, faults are handled slowly, or records are duplicated)? Which decisions will be made using it? A few months after go-live, how would you know it has achieved its goal?
- **Why we ask:** The description defines the system, but not the problem it solves or the expected outcome.
- **What depends on the answer:** Feature priorities, dashboard content, and how the proof of concept is evaluated.
- **Assumption if no answer:** The goal is one reliable register of field assets with their locations and current condition. Success means all assets in the pilot area are registered and those needing maintenance are visible on the map.
- **Answer:**

### Q-04 — Who will register assets in the field?
- **Question:** The description allows only the "system manager" to add assets. However, registration means picking the location at the asset, and the system runs on phones. Who will go on site to register assets: the system managers themselves, field inspectors, or contractors? Of the ~50 users, roughly how many are system managers and how many are viewers?
- **Why we ask:** It may not be realistic for a few managers to visit 10,000 assets to register them. If field staff do the registration, a third role between "manager" and "viewer" may be needed.
- **What depends on the answer:** User roles and permissions, the registration process, and how long it takes to complete the inventory.
- **Assumption if no answer:** System managers do the field registration themselves on their phones. No new role is added.
- **Answer:**

### Q-05 — Where will the first ~10,000 assets come from?
- **Question:** Do you already have lists, spreadsheets or maps of these assets that should be loaded into the system? Or will the inventory be built from scratch by a field survey? If data exists, what format is it in, how complete is it, and does it include locations?
- **Why we ask:** Loading existing data and running a new survey differ greatly in effort and in data-quality risk.
- **What depends on the answer:** Whether data migration is in scope, how long it takes to get a usable register, and how high the risk of duplicates is.
- **Assumption if no answer:** There is no data to migrate. Assets are entered manually, one by one.
- **Answer:**

### Q-06 — How is an asset's condition kept up to date?
- **Question:** After an asset is registered, how and how often is its condition checked (periodic inspection rounds, reports from citizens, visits when needed)? Who changes the status in the system? Do you need to see an asset's condition history (for example, when it became "needs maintenance"), or is the current status enough?
- **Why we ask:** "Following their condition" suggests tracking over time, but the asset data only includes the current status and the registration date. Asset-management practice (such as ISO 55000) relies on condition information that is updated regularly.
- **What depends on the answer:** Whether a condition history and a last-inspection date are kept, and whether the dashboard can show trends.
- **Assumption if no answer:** Only the current status is kept. System managers update it when they learn of a change, and each asset shows its last-updated date.
- **Answer:**

### Q-07 — Is maintenance management in or out of scope?
- **Question:** When an asset "needs maintenance", should the system manage what happens next? For example: creating maintenance requests or work orders, assigning them to teams or contractors, tracking completion and costs. Or is that handled elsewhere? Should asset value, installation date or expected lifetime be recorded?
- **Why we ask:** Systems that track asset condition usually grow to cover maintenance and the asset life cycle. Since the requested system is "simple", we want the boundary to be clear.
- **What depends on the answer:** The overall size of the system, and the number of roles and processes.
- **Assumption if no answer:** Maintenance management is out of scope. The system records assets and their condition only: no work orders, contractors, costs or asset value.
- **Answer:**

### Q-08 — Which data-protection and cybersecurity requirements must the system meet?
- **Question:** Which requirements does your organization set for this system? For example:
  - the National Cybersecurity Authority's Essential Cybersecurity Controls (ECC)
  - the classification level of asset location and condition data under the National Data Management Office policies
  - Personal Data Protection Law requirements for user data
  - keeping all data inside the Kingdom

  Is there a cybersecurity or data-management department in your organization that we should coordinate with?
- **Why we ask:** The description mentions "considering data protection" only in general terms. For government bodies these requirements are mandatory, and they affect where data is kept and who may see it.
- **What depends on the answer:** Where data is kept, access rules, activity records (Q-10), and the approvals needed before go-live. This is a key input to the design phase.
- **Assumption if no answer:** The asset data is treated as restricted government data:
  - it is kept inside the Kingdom only
  - the Essential Cybersecurity Controls apply
  - only the minimum personal data about users is collected

  Your cybersecurity department confirms this before any real data is used.
- **Answer:**

---

## Priority 2 — questions that affect the shape of features

### Q-09 — What does "deleting an asset" mean?
- **Question:** When an asset is removed or replaced in reality (for example, a light pole is taken down), should it be deleted from the system, or kept as a historical record with an end status? Is deletion only for correcting data-entry mistakes?
- **Why we ask:** Deleting loses history, and the "out of service" status may already be enough for removed assets.
- **What depends on the answer:** The asset life cycle, the list of statuses, and the dashboard counts.
- **Assumption if no answer:** Deletion stays available, as requested, for correcting mistakes, with a confirmation step and a record of the action. Assets removed in reality are given the status "out of service".
- **Answer:**

### Q-10 — Do you need a record of who changed what, and when?
- **Question:** Do you need to know who added, edited or deleted each asset and when, for accountability or audit? Is a "last changed by / on" note enough, or is a full change history required?
- **Why we ask:** The description doesn't mention it, and government cybersecurity controls usually require actions to be traceable.
- **What depends on the answer:** What the system records, and whether a history screen is needed.
- **Assumption if no answer:** Each asset shows who added it and who last edited it, with dates. Deletions are recorded.
- **Answer:**

### Q-11 — How is the asset number assigned?
- **Question:** Do assets already have numbers (for example, printed or tagged on the poles)? Should the system generate numbers automatically, or will staff type an existing number? Is there a required format (such as a prefix per category or area)?
- **Why we ask:** The asset number is how an asset is identified in the field. Clashing numbers or inconsistent formats lead to duplicates.
- **What depends on the answer:** The registration form, duplicate checks, and data migration.
- **Assumption if no answer:** The system generates a unique sequential number. There are no existing numbers.
- **Answer:**

### Q-12 — Can every asset be shown as a single point on the map?
- **Question:** Can every asset be represented by one point (for example, a pole or a tree)? Or do you also manage assets that run along a line or cover an area (cable runs, rows of trees, green areas)?
- **Why we ask:** The description speaks of an asset's "location". Representing an asset as a line or an area changes how it is drawn, registered and checked for duplicates.
- **What depends on the answer:** How locations are recorded and displayed.
- **Assumption if no answer:** Every asset is represented by a single point.
- **Answer:**

### Q-13 — When are two assets "close to each other", and what should happen then?
- **Question:**
  - For duplicate detection, what distance means "probably the same asset" (for example, 3 m or 10 m)?
  - Does the distance depend on the category? Trees standing close together, for example, are normal.
  - When a nearby asset is found, should the system only warn the user, or block the registration?
- **Why we ask:** The description asks the system to detect nearby assets but gives no rule. A rule that is too strict blocks real assets; one that is too loose lets duplicates through.
- **What depends on the answer:** The registration process and data quality.
- **Assumption if no answer:** Warn only, for assets of the same category within 5 m. The user decides.
- **Answer:**

### Q-14 — Do categories need their own information?
- **Question:**
  - Do different categories need their own details (for example, pole height or lamp type for lighting, species for trees, sign type for signs)?
  - Are categories one list, or grouped into sub-categories (for example, Lighting → Poles, Lamps)?
  - What should happen to assets when their category is deleted?
- **Why we ask:** The description defines one set of data for all assets.
- **What depends on the answer:** The registration form, category management, and filter options.
- **Assumption if no answer:** One list of categories, each with an Arabic and an English name. All assets share the same data. A category cannot be deleted while assets are linked to it.
- **Answer:**

### Q-15 — Which geographic area will the system cover?
- **Question:** Which city or cities and areas will the system cover? Do you organize work by districts, sub-municipalities or sectors? If so, should users be able to filter and count assets by them?
- **Why we ask:** "Within the Kingdom of Saudi Arabia" is broad, and assets are often managed and reported by administrative area.
- **What depends on the answer:** The default map area, filter options, dashboard detail (Q-20), and access by area (Q-17).
- **Assumption if no answer:** One city or service area, with no district breakdown.
- **Answer:**

### Q-16 — Who are the viewers, and how do users get access?
- **Question:** Who are the "viewer" users: your own staff, other departments, contractors, or the public? Who creates and deactivates user accounts? Does your organization require a particular sign-in method (for example, existing staff accounts or the national digital identity, Nafath)?
- **Why we ask:** The description defines the roles, but not who holds them or how access is managed. Government services may be expected to use the national digital identity.
- **What depends on the answer:** User management, security requirements (Q-08), and the sign-in experience.
- **Assumption if no answer:** All ~50 users are your organization's staff. System managers create and deactivate accounts. There is no self-registration and there are no external users.
- **Answer:**

### Q-17 — Should every user see every asset?
- **Question:** Should all viewers see all assets and areas, or should some see only their own area or certain categories? Is any of this information expected to be published, for example as open data?
- **Why we ask:** Infrastructure locations and conditions can be sensitive, and government data is classified by the harm its disclosure could cause. On the other hand, some municipal data, such as the number of lighting poles, is published as open data on the Balady platform.
- **What depends on the answer:** Permissions, data classification (Q-08), and whether public access is in scope.
- **Assumption if no answer:** All users see all assets. Nothing is published.
- **Answer:**

### Q-18 — Do you have existing maps or layers we should use or match?
- **Question:** Does your organization use existing maps or geographic layers that should appear in the system (for example, district boundaries, street names or aerial images)? Will asset locations be shared with other government bodies that use the national geographic references published by the General Authority for Survey and Geospatial Information (GEOSA)?
- **Why we ask:** Matching the maps you already rely on avoids confusion. GEOSA sets the national references and standards for exchanging geographic data.
- **What depends on the answer:** What appears on the map, and whether location data needs to be exchanged.
- **Assumption if no answer:** A standard public street map is enough. There is no data exchange with other bodies in the proof of concept.
- **Answer:**

---

## Priority 3 — details

### Q-19 — How many photos per asset?
- **Question:** Is one photo per asset enough, or do you need several (from different angles, or before and after maintenance)? When a photo is replaced, should the old one be kept?
- **Why we ask:** The description says "asset photo", in the singular.
- **What depends on the answer:** The registration form and the asset details view.
- **Assumption if no answer:** One photo per asset. A new photo replaces the old one.
- **Answer:**

### Q-20 — Do you need more than the three indicators?
- **Question:** Besides the total number of assets and the counts by category and by status, do you need counts by area? Changes over time (for example, assets needing maintenance this month compared with last month)? Exporting lists or printing reports for management?
- **Why we ask:** The description lists three indicators only, and reporting needs often appear after go-live.
- **What depends on the answer:** The dashboard content, and whether exports or reports are needed.
- **Assumption if no answer:** The three indicators only, with no export.
- **Answer:**

### Q-21 — What do users need to search and filter by?
- **Question:** What do users usually look for? For example: asset number, name, category, status, area, registration date, or text in the notes.
- **Why we ask:** The description mentions "search and filter" without listing the criteria.
- **What depends on the answer:** The search and filter options on the map and in lists.
- **Assumption if no answer:** Search by asset number and name; filter by category and status.
- **Answer:**

### Q-22 — Does "Arabic and English" include the asset data itself?
- **Question:** Do only the screens need to be in both languages, or must asset names, notes and category names also be entered in both Arabic and English?
- **Why we ask:** Entering data in two languages doubles the data-entry effort, while bilingual screens add no effort for users.
- **What depends on the answer:** The registration form and the effort needed to complete the inventory.
- **Assumption if no answer:**
  - Screens are in both languages.
  - Category names are in both languages.
  - Asset names and notes are in one language, as typed.
- **Answer:**

### Q-23 — Is field work ever done without mobile coverage?
- **Question:** Will any assets be registered or checked in places with weak or no coverage? For example, city outskirts, tunnels, or large parks.
- **Why we ask:** Registering on a phone in the field depends on a connection, and the description doesn't describe field conditions.
- **What depends on the answer:** Whether registration must work without a connection. That would be a significant requirement in the design phase.
- **Assumption if no answer:** Field users always have coverage.
- **Answer:**

### Q-25 — How much growth do you expect?
- **Question:** The description mentions "initially 50 users and 10,000 assets". What numbers do you expect after one to three years? Will other cities or asset types be added?
- **Why we ask:** The word "initially" suggests growth is expected.
- **What depends on the answer:** Constraints carried into the design phase.
- **Assumption if no answer:** Growth up to about double the initial numbers (100 users and 20,000 assets) within the proof-of-concept horizon.
- **Answer:**

### Q-27 — What exactly does each status mean, and can the list of statuses change?
- **Question:** How do you define "good condition", "needs maintenance" and "out of service" for each type of asset? For example, a leaning tree, or a sign that is faded but still readable. Should system managers be able to add or rename statuses later?
- **Why we ask:** Without shared definitions, staff will classify the same condition differently, and the dashboard figures will lose their reliability.
- **What depends on the answer:** Data quality and status management.
- **Assumption if no answer:** The three statuses are fixed:
  - **Good condition:** working, no action needed.
  - **Needs maintenance:** working with defects, or action needed.
  - **Out of service:** not working, or removed.
- **Answer:**

---

Thank you for your time. You can reply in writing on this document, or we can hold a short meeting to go through the Priority 1 questions first.
