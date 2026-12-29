# Architecture / المعمارية
Status: Accepted (approved by the user, 2026-12-13). Revised the same day at the user's request: vertical slicing (§1a) and the growth path (§6) were added.
Related: D-001, D-008..D-011 (stack); D-012..D-016 (design decisions, Accepted); [data-model.md](data-model.md); [interfaces.md](interfaces.md); F-01..F-14

## 1. Shape of the system
One ASP.NET Core 10 web application and one PostGIS database, deployed as two Docker containers (D-001). Inside the app, the code is organized in **vertical slices** (§1a), not in horizontal layers.

```
Browser (computer or phone)
  Razor page HTML + nds.css + NDS JS + map module (MapLibre, on map pages only)
        │ HTTPS, cookie session, antiforgery token on every POST
        ▼
ASP.NET Core 10 app (one container, stateless: §6)
  Features/ (one vertical slice per use case)
  ├─ Assets/       Register · Edit · Delete · List · Details · MapPoints · CheckLocation
  ├─ Categories/   List · Create · Rename · Delete
  ├─ Users/        List · Create · Edit · Activate · Deactivate · ResetPassword
  ├─ Dashboard/    Counts
  └─ Account/      SignIn · SignOut · ForcedPasswordChange · Language
  Shared/ (only what every slice needs)
  └─ DbContext and entities, auth policies (D-015), language (D-014), Saudi time,
     photo storage interface (D-012), logging, rate limiting, the AssetFilter (BR-11)
        │ TCP (private Docker network only)
        ▼
PostgreSQL 18 + PostGIS (one container, data on a volume)
```

## 1a. Vertical slicing
**Rule.** Each use case is one slice that holds everything it needs, from the request down to the SQL:
- the page or endpoint;
- the request and view models;
- the validation;
- the business rule;
- the query.

Example: `Features/Assets/Register/` holds `Register.cshtml`, its page model, the `RegisterAsset` command, its validator, the handler (BR-3, BR-4 and BR-12 checks), and the tests for that slice.

| Slice rule | Why it suits this project |
|---|---|
| **One task, one slice, one folder.** Each T-xx in phase 04 adds or changes one slice. | Traceability T-xx → F-xx → code is direct. A change to "Register" cannot break "Categories" by accident. |
| **Slices do not call each other.** What two slices truly share goes in `Shared/` (for example the `AssetFilter` used by List, MapPoints and Counts for BR-11). | Each feature can be built, tested and demoed on its own. This matches the plan: foundation first, then one feature per task. |
| **The rules live in the slice handler, never in the page or the JavaScript** (§2). | The same rule runs whether the request comes from the form or the JSON endpoint. |
| **Each slice has its own tests**, next to it or in a matching test folder. | The client judges the POC on each requirement. Each slice proves its own acceptance criteria. |
| **Shared code stays small.** Add to `Shared/` only after a second slice really needs it. | It avoids a hidden "service layer" that every slice depends on, which is what makes changes risky. |

This refines D-016 (feature folders in one web project). It is not a new choice of structure. D-016's rejected option, several "clean architecture" projects, stays rejected.

## 2. Rules that hold everywhere
| Concern | How | Serves |
|---|---|---|
| **Business rules on the server** | Every rule is checked on the server, in the slice handler (§1a). Pages and JavaScript only help the user; they never decide. Example: inside-the-Kingdom and the nearby check run again on save, even after the live check. | BR-1, BR-3, BR-4, F-13 |
| **Permissions** | Every page and endpoint has an explicit policy: `Admin` or `SignedIn`. No anonymous access except sign-in, language switch and static assets. | BR-1, F-01, F-13 |
| **Fresh role and active state** | The user's active state and role are re-read on every protected request (D-015). | BR-18 |
| **Spatial work in the database** | Distances and inside-Kingdom tests use PostGIS `geography` (metres). .NET never computes a distance (CLAUDE.md, D-008). | BR-3, BR-4, F-07 |
| **Soft delete** | One global EF query filter hides deleted assets everywhere. Only the asset-number sequence and the category-delete check see deleted rows. | BR-5, BR-8 |
| **One filter model** | The list page, the map points endpoint and the dashboard parse the same filter object (search text, categories, statuses, date range), so their results always match. | BR-11, F-09, F-10 |
| **Time** | Store `timestamptz` (UTC). Convert to Asia/Riyadh for display (DD/MM/YYYY) and for date-range filters (whole Saudi days, inclusive). | BR-13, F-09 |
| **Language** | `lang` and `dir` are set on `<html>` from the language cookie (D-014). All texts come from resource files (`ar`, `en`). Category names come from their `name_ar` / `name_en` column. | BR-21, BR-22, F-11 |
| **Errors** | Users see a general message in their language. Details go to the log only. | F-13 |
| **Logs** | Structured JSON logs to the container output. Security events: sign-in success and failure, refused actions, errors, with Saudi time and username where known. Logs never contain passwords or form contents. | F-13 |
| **Rate limiting** | Built-in ASP.NET Core rate limiter on the sign-in endpoint, per username and per IP. | F-13 |
| **Forms are plain HTML requests; the screens need JavaScript** | The server handles normal HTML form requests and checks every rule itself. On the screen JavaScript is required: NDS shows the form fields only after its script has loaded, and the map needs it too ([D-033](../decisions/D-033-javascript-is-required.md)). | AX-4, F-12 |

## 3. Main flows
### Register or edit an asset (F-04, F-05, F-07)
1. The admin fills the form and places the point (click, tap, or centre crosshair + button; D-005).
2. On placing the point, the map module calls `POST /api/assets/check-location`. It shows the outside-Kingdom alert or the nearby list at once.
3. On submit, the server validates everything again:
   - outside the Kingdom → the form is shown again with the error, and nothing is saved;
   - nearby assets found and the admin has not confirmed → the form is shown again with the warning (F-07) and two buttons, "Save anyway" and "Go back";
   - otherwise the asset is saved, and the database assigns the asset number and the registration time.
4. Step 3 does not depend on step 2: the server checks everything even if the live check did not run. The screen itself needs JavaScript (D-033).

### Find assets (F-08, F-09)
1. The filter form is a GET form. Its values are in the address, so a filtered view can be bookmarked or shared.
2. The server renders the list page (paged, 25 per page) with the result count.
3. The map module reads the same address parameters and calls `GET /api/assets/points?…`. It draws clusters and status markers.
4. Selecting a marker or a list row opens the asset details.

### Sign-in and every protected request (F-01, F-13)
- Sign-in checks the username (case-insensitive) and the password hash. One general error message for both kinds of failure.
- Every protected request reloads the user's active state, role and security stamp (D-015). A deactivated user, or a user whose role changed, is signed out or refused from that request on.
- An idle session ends after the agreed timeout. The NDS session-timeout component warns before it ends.

## 4. Deployment
| Item | Choice |
|---|---|
| Containers | `app` (ASP.NET Core 10) and `db` (PostgreSQL 18 + PostGIS), one `docker compose` file |
| Volumes | `db-data` (database), `photos` (asset photos, D-012), basemap file inside the app image or a read-only volume |
| TLS | HTTPS in the app (Kestrel) with a certificate from configuration; HTTP redirects to HTTPS (F-13) |
| Secrets | Database password and the first-admin setup password come from Docker secret files outside git (D-017); access recovery is a server-only command (D-017) |
| First start | EF migrations run, the boundary data is loaded, and the first administrator is created if none exists (D-017) |
| Synthetic data | A separate command loads 10,000 assets and 50 users, all marked as synthetic (F-14) |

## 5. What is not in this architecture (on purpose)
- No separate API service, message queue, cache server or reverse proxy. Nothing in F-01..F-14 needs them, and D-001 asks for the right size for a POC.
- No multi-organization support. Each copy serves one organization (A-28). Nothing here blocks adding an organization column later (FP-12).
- No business audit trail (FP-05). Security logs only.

## 6. Built to grow (scalability)
The client set no growth ceiling, and the design must allow growth "without adding scope or unnecessary complexity" (Q-25, Q-28). So the POC does **not** build for scale now. It follows rules that keep each growth step a small change later.

**Rules applied now (no extra cost):**

| Rule | What it keeps possible |
|---|---|
| The app keeps no state in memory between requests. The session is in the cookie, the language in the cookie, and the data in PostGIS. | Running several app containers behind a load balancer. |
| Photos are reached only through the photo-storage interface (D-012). | Moving photos to object storage without changing any slice. |
| Spatial work runs in PostGIS on indexed `geography` columns. | Millions of assets with the same queries. |
| The map reads points from one endpoint (D-011). | Replacing GeoJSON with vector tiles (`ST_AsMVT`) without changing the pages. |
| Vertical slices (§1a). | Adding future proposals (FP-xx) as new slices, without touching existing ones. |
| No organization is hard-coded. One copy serves one organization (A-28). | Adding an organization column later (FP-12). |

**Growth path, done only when a trigger appears:**

| Trigger | Change | Touches |
|---|---|---|
| More users than one container serves | Several app containers. Share the ASP.NET Data Protection keys (store them in the database or a shared volume). Move the rate limiter to a shared store (D-008 risk). | `Shared/` only |
| Photos outgrow one disk, or several app containers | Object storage behind the same interface (D-012 Option C) | `Shared/` only |
| Assets grow past what the GeoJSON points endpoint can send within 3 s | Vector tiles from PostGIS, or clustering on the server (D-011, T-05 fallbacks) | `Assets/MapPoints` slice and the map module |
| Heavy reporting (FP-11) | A read replica of PostgreSQL for reports | New report slices |
| Several organizations (FP-12) | An organization column and a global query filter, like soft delete | `Shared/` + migration |

Each change goes through a new D-xxx when it happens. None of them is in the current scope.

