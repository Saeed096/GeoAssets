# design-system — DGA design reference (NDS-vanilla)

> **تنبيه:** هذا المجلد مرجع تصميم فقط. هو نسخة من تطبيق مستقل **غير رسمي** لنظام التصميم الوطني (كود المنصات). يجب التحقق من أي شيء فيه مقابل المصدر الرسمي [design.dga.gov.sa](https://design.dga.gov.sa) قبل اعتماده. لم يتم اختيار أي تقنية بعد (انظر D-001).

## Source

| Item | Value |
|---|---|
| Source | https://github.com/mazin-musleh/NDS-vanilla |
| Commit | `779e1b29a3a957906b31979b478fab754a96e3a2` (2026-12-12T02:44:34+03:00) |
| Version | 2.3.0 (`package.json`) |
| Copied on | 2026-12-12 |
| License | MIT © 2025-2026 Mazin Musleh. Includes the free Hugeicons Stroke Rounded set (MIT © 2025 Hugeicons). Full text in [LICENSE](LICENSE). |

## Status: unofficial, verify before use

- NDS-vanilla is an **independent, unofficial** implementation of Platformscode (كود المنصات), the Saudi National Design System. It is built from the DGA's public Figma files. It is **not affiliated with, endorsed by, or maintained by the Digital Government Authority (DGA)**.
- Check every token, component and pattern taken from here against the official source, **https://design.dga.gov.sa**, before it is used in a design or in code.
- **Identity restriction (from the upstream README):** the DGA visual identity is for Saudi government entities only. This covers the theme in `_sass/themes/_dga.scss`, the typography and spacing primitives, logos, and the digital stamp. D-004 (Accepted 2026-12-12) chooses the full DGA identity. The user confirmed that the client is a Saudi government entity.
- This folder is reference material, not a chosen stack. The tech stack stays TBD until D-001 is accepted (see `CLAUDE.md`).

## What was copied

The files keep the upstream relative paths. Nothing was built or installed. No `npm install`, no Jekyll.

| Path | What it is | Why |
|---|---|---|
| `LICENSE`, `NDS-INDEX.md`, `llms.txt`, `TOKEN-MIGRATION.md` | License, index of the system, token migration notes | Licensing and orientation |
| `foundations/` | Tokens, themes and icons docs | Design tokens (4 tiers: palette, primitives, semantic, component) |
| `_sass/` (except `themes/events/`) | All Sass sources: tokens, themes, components, layout, mixins | Tokens and component styles. Copied whole because the files depend on each other. |
| `components/*.md` (30 files) | Component docs with demo markup | Components needed by F-01..F-12 (see below) |
| `ui-shell/` (main-nav, header, sideinfo, session-timeout, accessibility) | Page chrome docs | Navigation and language switch (F-11), session messages (F-13), accessibility (F-12) |
| `layout/` | Section, grid, flex, block, prose, page-layout docs | Page composition and zoom/reflow (AX-7) |
| `templates/` (form, search, kpis) | DGA page templates | Asset form (F-04/F-05), list and search (F-09), dashboard (F-10) |
| `examples/` (sign-in, manage-records, console-form, console-demo, account-settings) | Full example pages | Sign-in (F-01), record management (F-02, F-03, F-09), admin forms |
| `_js/` (component sources, plus `nds-core.js` and `js.md`) | Plain JS behaviour of the copied components | Reference for keyboard and focus behaviour (AX-4, AX-5) |
| `assets/i18n/` | `ar.json`, `en.json` UI strings | Bilingual Arabic-first labels (BR-21, BR-22) |

### Components by feature

| Feature | Components |
|---|---|
| F-01 Sign-in | form, password, alert, button |
| F-02 / F-03 Users, categories | table, modal, switch, tag, pagination |
| F-04 / F-05 Register / edit asset | form, custom-select, radio, checkbox, upload, tooltip |
| F-06 / F-07 Delete, nearby warning | modal, alert, list |
| F-08 Map details | drawer, definition-list, image, card |
| F-09 List, search, filters | filter, multiselect, date-picker, chips, sort, empty, loading, selection |
| F-10 Dashboard | metric, chart, tabs |

### Added later (same commit, 2026-12-12)

These files support D-003 (prototype tooling) and D-004 (DGA identity). Both were accepted on 2026-12-12.

| Path | What it is |
|---|---|
| `assets/img/dga-logo-icon.svg`, `2030-vision.svg`, `palm_swords.svg` | Official DGA, Vision 2030 and palm-and-swords marks. They may be used only under D-004 (the client is a Saudi government entity). |
| `assets/fonts/IBMPlexSans*.woff2` (8 files) | IBM Plex Sans Arabic and Latin, the default DGA typeface named by `--nds-font-brand` |
| `build/` (`nds.scss`, `package.json`, `.gitignore`) | Dev-only Sass build. `nds.scss` is the upstream critical, main and icons entries without their Jekyll front matter. |
| `assets/css/nds.css` | Compiled output (`cd build && npm install && npm run build:css`, sass 1.109.0) |

Compiled-CSS caveats:
- It refers to Cairo, Readex Pro and SaudiWeb fonts that were not copied. Only non-default themes and the "Saudi" face use them.
- The Hugeicons font bundle was left out. The only icons available are the 99 data-URI `nds-hgi-*` classes defined in `nds.css`.
- Fixed 2026-12-13: `build/nds.scss` had left out upstream's "reveal gate" rules (from `assets/css/nds-main.min.scss` at 779e1b2). Without them, the page layout, main nav and hero actions stayed `visibility: hidden`. The two rules were copied verbatim to the end of `nds.scss` and `nds.css` was rebuilt. Nothing else changed.

### Added later (same commit, 2026-12-18, T-02 / D-024)

Upstream's prebuilt JS bundles, downloaded from `https://raw.githubusercontent.com/mazin-musleh/NDS-vanilla/779e1b29a3a957906b31979b478fab754a96e3a2/assets/js/<file>` with the user's approval (D-024). Each git blob hash equals the one in the upstream tree at that commit (GitHub tree API, 2026-12-18). The test TC-04 checks them.

| Path | Bytes | Git blob hash | SHA-256 |
|---|---|---|---|
| `assets/js/nds-main.min.js` | 228,841 | `ffb71725e1fff58b6dfb52807d3561cd659ab5d3` | `765b091426206a5f6d15b14c70996f145f6628ca3d81b6de50d90738c3725cf2` |
| `assets/js/nds-delegated.min.js` | 234,124 | `9369ed383b7b6cb4b234898761900dbc0fab09fa` | `781dfd1c0207796a16eeb0ed48af4256c825fcdd3efd020502e7c86ba3a52c03` |
| `assets/js/nds-extras.min.js` | 110,981 | `52d544c571245e52e800657886c15e5db8830e65` | `fa7d186c5e6f1a860808ae33b2f048d5a29e536906594c61da8f145ec634346e` |

- The leaf bundles (chart, editor, code, accessibility, cookies, audit) were not taken. A task that needs one adds it the same way (chart: T-16). The cookie banner is switched off with `data-cookies-no-auto-open` on `<html>`, so `nds-cookies.min.js` is never requested.
- The `_js/` sources stay as reference for reading and debugging the minified bundles. `_js/` is not complete (for example `nds-sidemenu.js` is missing); the bundles are.

### Not copied

- Other fonts and images (`assets/fonts`, `assets/img`): about 4 MB.
- The other prebuilt JS bundles (see above) and the CSS entry files (`assets/css/*.scss`, which are Jekyll front-matter files).
- Jekyll site files (`_config.yml`, `_plugins`, `_layouts`, `_includes`, `_data`), changelogs, `.claude/`, seasonal event themes, and the other templates and examples.

### Notes for Design (phase 03)

- **No map component.** NDS has no map. The map in F-04 and F-08 comes from a GIS library chosen in Design (D-001).
- **The CSS needs a build.** The Sass compiles through Jekyll upstream, and the repo has no compiled CSS. A compiled build is in the upstream release zip, which was not downloaded.
- **Docs are Jekyll pages.** The `.md` files contain HTML demo markup and some Liquid tags. Read them as reference. They do not render standalone.
- **Accessibility claims.** Upstream says the components are tested by hand against WCAG 2.1 AA, and that an automated axe-core audit is still planned. Our AX-1..AX-7 checks still apply in phase 06.
