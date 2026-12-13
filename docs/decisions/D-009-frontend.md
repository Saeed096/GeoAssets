# D-009 — Frontend: server-rendered Razor Pages with NDS-vanilla
Status: Accepted (approved by the user, 2026-12-13)
Date: 2026-12-13
Related: D-001 (whole stack); D-003, D-004, D-005, D-006 (design system and prototypes); D-008; D-011; F-01..F-12

## Context
- **Prototypes.** Every screen is already prototyped as static HTML built from NDS-vanilla, an unofficial MIT implementation of the DGA National Design System (D-003, D-004, `docs/03-design/ui/`).
- **What the frontend must do.**
  - Arabic by default with RTL, a language switch that is remembered on the device (F-11, BR-21, BR-22).
  - AX-1..AX-7 on every screen (F-12).
  - Work on computers and phones (A-24).
  - Update the list and the map together from the same filters (F-09, BR-11).
- **Open gap.** The NDS JavaScript is not wired into the prototypes yet. How it is loaded is open point 1 in D-001.

## Options considered
### Option A — Server-rendered pages (Razor Pages) + NDS-vanilla as is + one map module
- Pros:
  - **NDS is built for this.** NDS-vanilla is plain HTML, CSS and JS ("a plain page, a server-rendered app, or a framework", `design-system/_js/js.md`).
  - **Prototypes carry over.** Prototype markup moves into Razor layouts and partials almost unchanged.
  - **Language switch.** Every NDS component text follows `lang` on `<html>` without a reload (`js.md`, "Language Change").
  - **Security.** No access token lives in the browser: cookie session plus antiforgery.
  - **One deployable app.**
- Cons:
  - **Hand-written JavaScript.** The map page needs about one hand-written module to fetch filtered results and update list and map together.
  - **Less app-like.** Navigation reloads full pages.
### Option B — React single-page app
- Pros:
  - The largest ecosystem.
  - Map wrappers are available.
- Cons:
  - **No official DGA React library.** There are only community packages, for example dev-dga and `@maldarabseh/dga-react` ([dev-dga-hub](https://github.com/DevDhaif/dev-dga-hub); [npm](https://www.npmjs.com/package/@maldarabseh/dga-react), checked 2026-12-13). We would depend on them, or rebuild about 30 components and their keyboard behaviour.
  - **Two apps.** A separate API and frontend, plus tokens or CORS.
### Option C — Angular single-page app
- Pros:
  - Structured, and familiar to .NET and Java developers.
  - Built-in i18n.
  - A component library with RTL and accessibility helpers (Angular CDK).
- Cons:
  - **No official DGA library** (same issue as React).
  - **Short support per major version.** For example, v21 LTS ends 2027-05-19 ([Angular releases](https://v21.angular.dev/reference/releases), checked 2026-12-13).
  - **Two apps.**
### Option D — Blazor
- Pros:
  - C# end to end.
- Cons:
  - **Conflict with NDS.** Blazor owns and re-renders the DOM while NDS JS also changes it. Conflicts are expected (assumption, not verified).
  - **Map access.** The map needs JS interop.
  - **Server mode** keeps a live connection per user (assumption).

## Criteria and comparison (weights from D-001)
| Criterion (weight) | A Razor + NDS | B React | C Angular | D Blazor | Why |
|---|---|---|---|---|---|
| C1 Fit (20) | 4 | 5 | 5 | 3 | Single-page apps handle shared list and map state more easily. A needs one module. D needs interop for the map. |
| C2 Skills (15) | 5 | 3 | 3 | 4 | Razor is the user's stack. |
| C3 Arabic / RTL (10) | 5 | 4 | 4 | 4 | NDS already handles `lang` and `dir`. |
| C4 NDS fit (10) | 5 | 2 | 2 | 2 | Only A uses NDS as is. The others need unofficial wrappers or a rebuild. |
| C5 Maturity (10) | 4 | 4 | 3 | 4 | Angular majors have short support windows. |
| C6 Accessibility (8) | 5 | 3 | 4 | 3 | NDS components carry keyboard and focus behaviour. Rebuilds must redo it. |
| C7 Licence, cost (8) | 5 | 5 | 5 | 5 | All free. |
| C8 Security (7) | 5 | 4 | 4 | 4 | A uses a same-site cookie session with no token in the browser. |
| C9 Deployment (6) | 5 | 4 | 4 | 4 | A is one app. |
| C10 POC size (6) | 5 | 3 | 3 | 4 | A adds no build pipeline for the UI. |
| **Weighted score** | **4.70** | **3.79** | **3.77** | **3.60** | |

## Decision
Build the UI as server-rendered ASP.NET Core Razor Pages that reuse the prototype markup, `nds.css` and the NDS-vanilla JS. The map page adds one JavaScript module that loads MapLibre (D-011) and keeps the list and the map in step.

## Rationale (why it beats each alternative)
- **Against React and Angular.** Both would leave the vetted, prototyped NDS-vanilla behind for unofficial wrappers or a rebuild. That costs time and risks the AX-4 and AX-5 behaviour, and the only gain is smoother state handling on one page.
- **Against Blazor.** It keeps C#, but it fights NDS for control of the DOM, and the map still needs JavaScript.

## Consequences
- **Trade-offs.**
  - Full page reloads between screens.
  - Hand-written JavaScript on the map page.
  - Possible future native or mobile apps would need a separate API (none planned; FP-13 is browser-based).
- **Follow-up (phase 04).**
  - Port the layouts and partials from `docs/03-design/ui/`.
  - Language and direction: set `lang` and `dir` on the server from the remembered choice (BR-21).
  - Keep the language choice in a cookie on the device.
  - Open point 1 in D-001: how the NDS JS bundles are produced.
- **Risks.**
  - NDS-vanilla is unofficial and has a single maintainer (D-003). Pin the commit and check it against design.dga.gov.sa.
- **Revisit if:**
  - the client asks for app-like offline or rich interaction (FP-15);
  - an official DGA component library for a framework is published.
