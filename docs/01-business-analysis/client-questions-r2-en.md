# Clarification Questions — GeoAssets (Geographic Asset Management System)
Round 2 · Date: 2026-12-11

## Priority 1 — questions that define the scope

### Q-28 — One organization per system, or several organizations in one system?
- **Question:** You said the system targets organizations that manage public assets in general, not one entity. Should one running system serve one organization, with each further organization getting its own separate copy? Or should one system serve several organizations at once, each seeing only its own assets, users and categories?
- **Why we ask:** Your answer to Q-01 and the mention of "product development" (Q-07) suggest a product for many organizations. Serving several organizations in one system changes how data is kept apart, who administers what, whether categories are shared, and what the dashboard counts.
- **What depends on the answer:** Roles (whether there is an administrator above the organizations), categories, the dashboard, and a major design decision.
- **Assumption if no answer:** One system serves one organization. Another organization gets a separate copy. Serving several organizations in one system stays a future proposal.
- **Answer:**

---

## Priority 2 — questions that affect the shape of features

### Q-29 — How is the registration date set?
- **Question:** Is the registration date set automatically to the day the asset is entered in the system, or does the administrator enter it (for example, the date the asset was surveyed)? Can it be changed later?
- **Why we ask:** It is an asset field and now also a filter (Q-21). If people type it, the filter results depend on what they enter.
- **What depends on the answer:** The registration form and the date-range filter.
- **Assumption if no answer:** Set automatically to the entry date (Saudi time). It cannot be edited.
- **Answer:**

### Q-30 — Which asset fields are mandatory, and can names repeat?
- **Question:** The asset number is automatic and the photo is optional. Which of the other fields must be filled before an asset can be saved: name, category, status, location, notes? Can two assets have the same name (for example, many assets named "Light pole")? Is there a maximum length for the name and the notes?
- **Why we ask:** The description lists the fields but not which ones are required.
- **What depends on the answer:** The registration form, data quality, and search by name.
- **Assumption if no answer:**
  - Mandatory: name, category, status and location. Notes are optional.
  - Names may repeat; the asset number is the unique identifier.
  - Name up to 150 characters; notes up to 1,000 characters.
- **Answer:**

### Q-31 — What are the rules for managing user accounts?
- **Question:** Can an administrator create other administrators and change a user's role? When someone leaves, is the account deactivated (kept) or deleted? Must at least one active administrator always remain? Who resets a forgotten password?
- **Why we ask:** Administrators create and manage accounts (Q-16), and you asked for good practice in managing users and permissions (Q-08), but the rules are not stated.
- **What depends on the answer:** The user-management screens and permission rules.
- **Assumption if no answer:**
  - Any administrator can create users of either role and change roles.
  - Accounts are deactivated, not deleted.
  - The last active administrator cannot be deactivated or demoted.
  - Administrators reset passwords; users can change their own.
- **Answer:**

### Q-32 — How quickly should the main screens respond with 10,000 assets?
- **Question:** You mentioned checking performance with synthetic data (Q-05). Is there a target for how quickly the map, the asset list, search results and the dashboard should appear with 10,000 assets? For how many people working at the same time?
- **Why we ask:** Success is judged partly on ease of use (Q-02). A measurable target lets us test it and agree on it with you.
- **What depends on the answer:** Acceptance criteria and design choices.
- **Assumption if no answer:** About 3 seconds on a normal office or 4G connection, with up to 10 users working at the same time.
- **Answer:**

---

## Priority 3 — details

### Q-33 — Is an "archived" asset the same as a deleted one?
- **Question:** Your answers mention "deleted" assets (Q-09) and "archived" assets (Q-11, Q-14). Do both mean the same thing, or is "archived" a separate state?
- **Why we ask:** A separate archive state would need its own rules and screens.
- **What depends on the answer:** The asset lifecycle.
- **Assumption if no answer:** They are the same: an archived asset is a deleted (soft-deleted) asset.
- **Answer:**

### Q-34 — How is an asset's location entered?
- **Question:** When registering or editing an asset, should administrators only pick the location on the map, or also be able to type coordinates (latitude and longitude)? What should happen if a location outside the Kingdom is chosen?
- **Why we ask:** Administrators don't have to be at the asset (Q-04), and locations must be inside the Kingdom (Q-15), but the way of entering a location is not stated.
- **What depends on the answer:** The registration form and location checks.
- **Assumption if no answer:** Pick the location on the map, or type its coordinates. A location outside the Kingdom is refused with a clear message.
- **Answer:**
