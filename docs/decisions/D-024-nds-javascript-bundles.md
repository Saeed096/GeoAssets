# D-024 — NDS JavaScript: where the bundles come from and how the app serves NDS files
Status: Accepted (approved by the user, 2026-12-18)
Date: 2026-12-18
Related: F-11, F-12; T-02 (and every later UI task); D-001 open point 1; D-003, D-004, D-009, D-016

## Context
- **D-001 open point 1.** `design-system/` holds the NDS-vanilla `_js/` sources only. Upstream builds its bundles (`nds-main.min.js` and the bundles it injects later) with a Ruby plugin (`_plugins/js_processor.rb`) that was not copied. Default until decided: load the `_js/` files in order.
- **T-02** needs the NDS behaviour that has JavaScript: main navigation (user menu, phone menu), side menu, drawer, modal, tabs. Its "recommended starting point" was a small Node build over `_js/`.
- **Facts found while preparing T-02 (2026-12-18):**
  1. **The local `_js/` copy is incomplete for the shell.** It has 37 of the 80 upstream files. `nds-sidemenu.js` is missing, and the loader marks the side menu as critical ("init un-hides the mobile toggle"). Below 960 px the side menu is a compact control that only this script opens (`design-system/layout/page-layout.md`). Without it, the menu cannot be opened on a phone (F-12.AC-01, AC-02).
  2. **Upstream publishes the built bundles at the same pinned commit** `779e1b2` (the commit in `design-system/README.md`): `assets/js/nds-main.min.js` (228,841 bytes), `nds-delegated.min.js` (234,124), `nds-extras.min.js` (110,981), and leaf bundles (chart, editor, code, accessibility, cookies, audit). Checked with the GitHub tree API on 2026-12-18.
  3. The NDS loader supports both ways: bundles listed in its build manifest (`window.__NDS_BUNDLES`) and injected after the page is shown, or every file concatenated by the consumer (`nds-loader.js`, `loadBundle`).
- **Serving.** The Docker build context excludes `design-system/` (`.dockerignore`), and the app has no `wwwroot` yet. `nds.css`, the fonts, the images, the NDS language files (`assets/i18n/`) and the JS must reach the browser from the app.

## Options considered
### Option A — Load the needed `_js/` files one by one, in order (the D-001 default)
- Pros: no build step; readable, unminified code in the browser.
- Cons:
  - Still needs `nds-sidemenu.js` from upstream (fact 1).
  - About 15 `<script>` tags in an order we maintain by hand (core, bases such as dialog and backdrop, components, loader last). A wrong order fails quietly at run time.
  - About 800 KB unminified on every page instead of about 230 KB for the main bundle; slower on phones (F-14 3-second page target).
### Option B — Our own small Node build that bundles the needed `_js/` files (T-02's starting point)
- Pros: one command next to the existing `nds.css` build (D-003); small output; we choose the files.
- Cons:
  - Still needs `nds-sidemenu.js` (and any other missing file a later screen needs) from upstream.
  - A new dev tool (a minifier such as esbuild) and a bundle list we must keep in the same order and grouping that upstream's Ruby build guarantees (critical components in main, bases before callers; `js.md` "Bundles"). Upstream's own build guards are not run, so a grouping mistake is found only in the browser.
  - Our bundle is a build nobody else has tested.
### Option C — Use upstream's prebuilt bundles from the same pinned commit (recommended)
- How: download `nds-main.min.js`, `nds-delegated.min.js` and `nds-extras.min.js` from commit `779e1b2` into `design-system/assets/js/` (the upstream path). Record each file's git blob hash and size in `design-system/README.md`; a test checks them. Leaf bundles (chart for the dashboard, T-16) are added the same way only when a screen needs them.
- Pros:
  - **Exactly the build upstream tested** with the same sources as our `_js/` copy and `nds.css` (same commit). Keyboard and focus behaviour (AX-4, AX-5) is the tested one.
  - Includes every component, so the side menu works on a phone (fact 1) and later screens need no extra build work.
  - No new tool, no order to maintain. The main bundle is small and the others load after the page is shown (`js.md`).
- Cons:
  - Minified code: debugging uses the `_js/` sources beside it.
  - About 575 KB of third-party files enter the repository (MIT, same licence as the rest of `design-system/`).
  - Updating NDS means taking a new upstream commit as a whole (CSS, sources and bundles together). That is what we want for traceability anyway.
### Option D — Keep the current state (no NDS JavaScript)
- Pros: nothing to do.
- Cons: menus, modals, drawers and tabs do not work; T-02 "Done when" and AX-4 fail. Rejected.

### Serving the files (applies to every option)
- **Recommended:** `design-system/assets/` stays the single source. The web project links `css/`, `fonts/`, `img/`, `i18n/` and `js/` into `wwwroot/lib/nds/` at build time (MSBuild `Content` items with `Link`), and `.dockerignore` lets `design-system/assets/` into the image build. NDS finds its language files from the script path (`nds-core.js`, `ASSETS_BASE`).
- Rejected: a committed copy of the files under `wwwroot/` (two copies that can drift); a CDN (the app must run with no outside dependency, D-011 self-hosting).

## Decision
Use upstream's prebuilt NDS bundles from the pinned commit `779e1b2`, stored in `design-system/assets/js/` with their hashes recorded, and serve all NDS files from `design-system/assets/` linked into `wwwroot/lib/nds/` at build time.

## Rationale
- It is the only option that does not make us maintain a build that upstream already maintains and tests (against B), or a hand-ordered script list (against A).
- A and B both need upstream files anyway (fact 1). Taking the tested bundles from the same commit keeps CSS, sources and JS in step, which is what D-003/D-004 rely on to match the approved prototypes.
- The POC is judged on working screens, keyboard behaviour and phone use (F-12); none of that benefits from building NDS ourselves.

## Consequences
- Closes D-001 open point 1.
- T-02 downloads three files (about 575 KB) from GitHub and records their hashes; `design-system/README.md` gets an "Added later" row.
- The `nds.css` Node build (D-003) stays for CSS only. No JS build tool is added.
- A test checks that the served bundles match the recorded hashes, so a changed file is caught.
- Revisit (new record) if: the client asks for a smaller or audited JS build; NDS is upgraded to a commit without prebuilt bundles; or a security review (T-19) objects to minified third-party code.
