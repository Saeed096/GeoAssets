# GeoAssets → NDS component map

Every doc path is relative to `design-system/`. In each doc, the canonical markup is in `<script type="text/html" id="<canon id>" data-canon>`. The Variants table in the same doc lists the classes and attributes you may change. Doc demos are in English, and some carry `data-i18n` keys from NDS's own i18n. Keep those attributes harmless or drop them, and add our `data-en` pairs for the text you write.

## Contents
- [Page shell and layout](#page-shell-and-layout)
- [By feature](#by-feature)
- [Component index](#component-index)
- [Known gaps](#known-gaps)

## Page shell and layout

| Need | Doc | Canon ids |
|---|---|---|
| Page structure (admin screens with side menu) | `layout/page-layout.md` | `layout-console`, `layout-sidemenu` |
| Page structure (sign-in) | `layout/page-layout.md` | `layout-minimal` |
| Sections, titles, actions | `layout/section.md` | `section-standard`, `section-action` |
| Grids (cards, dashboard tiles, map + list side by side) | `layout/grid.md` | `grid-equal`, `grid-main-side`, `grid-fixed-side` |
| Header and main navigation | `ui-shell/header.md`, `ui-shell/main-nav.md` | `header-canon`, `mainnav-canon`, `mainnav-user` |
| Language switch (F-11) | `ui-shell/main-nav.md` | `mainnav-language`. Add `data-lang-toggle` to its link. |
| Side info panel (asset details beside the map) | `ui-shell/sideinfo.md` | `sideinfo-canon` |
| Session ended message (F-13) | `ui-shell/session-timeout.md` | `session-timeout-demo` |
| Status / result pages (access refused, error) | `layout/status-section.md` | `status-icon` |

## By feature

| Feature | Screen(s) | Components (doc → canon ids) |
|---|---|---|
| F-01 Sign-in | sign-in | form → `field-text`, `field-password`, `forms-submit`; password → `password-new` (only for set-password); alert → `alert-inline` (general error, deactivated user); button → `btn-standard`. See also `examples/sign-in.md`. |
| F-02 Users | users list, user form | table → `tbl-records`; tag → `tag-status` (active / deactivated, with text); switch → `switch-single`; modal → `modal-dialog`; form → `field-text`, `field-select`; password → `password-new`; pagination → `pg-table`. See `examples/manage-records.md`. |
| F-03 Categories | categories list, category form | table → `tbl-standard`; modal → `modal-dialog`; form → `field-text` (Arabic name, English name); alert → `alert-inline` (in use / duplicate). |
| F-04 / F-05 Register / edit asset | asset form | form → `field-text`, `field-textarea`, `field-info` (asset number and date, read-only), `field-hint`; custom-select → `custom-select-field` (category); radio → `radio-group` (status); upload → `upload-field` (one JPG/PNG ≤ 5 MB); alert → `alert-inline` (outside the Kingdom); map → **gap**, see below. See `templates/form-template.md`, `examples/console-form.md`. |
| F-06 Delete | confirm dialog | modal → `modal-dialog`, `modal-status` (name the asset number and name); button → `btn-standard` (destructive variant from the Variants table). |
| F-07 Nearby warning | warning dialog | modal → `modal-dialog`; table → `tbl-standard` (number, name, status, distance in m); tag → `tag-status`. |
| F-08 Map and details | map page, details | sideinfo → `sideinfo-canon` or drawer → `drawer-rich`; definition-list → `dl-details`; image → `image-photo`; tag → `tag-status`; card → `card-standard`; map → **gap**. |
| F-09 List, search, filters | asset list | filter → `filter-bar`, `filter-part-search`, `filter-part-applied`, `filter-part-count`; multiselect → `multiselect-grouped` (categories, statuses); date-picker → `date-picker-field` (from / to, Gregorian); chips → `chip-remove` (applied filters); sort → `sort-direct`; table → `tbl-records`; pagination → `pg-table`; empty → `empty-table` ("no assets found"); loading → `loading-skeleton`. See `templates/search-template.md`. |
| F-10 Dashboard | dashboard | metric → `metric-positive` (total); card → `card-statistic`; chart → `chart-html` (with a text value for every bar, AX-3); table → `tbl-total` (counts by category and status as text). See `templates/kpis-template.md`. |
| F-11 Bilingual | every screen | `mainnav-language` + `assets/lang-toggle.js` |
| F-12 Accessibility | every screen | skip link (`layout-console`), `ui-shell/accessibility.md` → `a11y-trigger` (optional), focus styles come from NDS. Never override them. |
| F-13 Security messages | sign-in, any | alert → `alert-inline`; session-timeout → `session-timeout-demo`; status-section → `status-icon` (access refused). |

## Component index

| Component | Doc | Canon ids |
|---|---|---|
| Alert | `components/alert.md` | alert-standard, alert-inline, alert-actions, alert-toast |
| Button | `components/button.md` | btn-standard, btn-group, btn-icon, btn-more |
| Card | `components/card.md` | card-standard, card-statistic, card-corner-status, card-tags |
| Chart | `components/chart.md` | chart-demo, chart-html |
| Checkbox | `components/checkbox.md` | check-single, check-group |
| Chips | `components/chips.md` | chip-single, chip-group, chip-remove |
| Custom Select | `components/custom-select.md` | custom-select-field, custom-select-rich |
| Date Picker | `components/date-picker.md` | date-picker-field, date-picker-value |
| Definition List | `components/definition-list.md` | dl-details, dl-copy |
| Drawer | `components/drawer.md` | drawer-rich, drawer-links |
| Empty | `components/empty.md` | empty-container, empty-table, empty-action |
| Filter | `components/filter.md` | filter-bar, filter-part-search, filter-part-applied, filter-part-count, filter-form |
| Form (text fields) | `components/form.md` | field-text, field-email, field-password, field-search, field-textarea, field-select, field-info, field-help, field-hint, forms-submit |
| Image | `components/image.md` | image-photo, image-figure |
| List | `components/list.md` | list-base, list-flex |
| Loading | `components/loading.md` | loading-spinner, loading-skeleton |
| Metric | `components/metric.md` | metric-positive, metric-negative |
| Modal | `components/modal.md` | modal-dialog, modal-header-title, modal-status |
| Multiselect | `components/multiselect.md` | multiselect-grouped, multiselect-footer-both |
| Pagination | `components/pagination.md` | pg-table, pg-buttons |
| Password | `components/password.md` | password-new, password-confirm |
| Radio | `components/radio.md` | radio-group |
| Selection | `components/selection.md` | selection-table |
| Sort | `components/sort.md` | sort-direct, sort-cycle |
| Switch | `components/switch.md` | switch-single |
| Table | `components/table.md` | tbl-standard, tbl-records, tbl-total |
| Tabs | `components/tabs.md` | tabs-standard |
| Tag | `components/tag.md` | tag-single, tag-status, tag-icon |
| Tooltip | `components/tooltip.md` | tooltip-help, tooltip-term |
| Upload | `components/upload.md` | upload-field, upload-rows |

Icons: only the `nds-hgi-*` classes defined in `assets/css/nds.css` (99 data-URI icons) render. The Hugeicons font bundle was not copied. Check that a class exists before using it, for example with `grep -o "nds-hgi-<name>" design-system/assets/css/nds.css`.

## Known gaps

- **Interactive map (F-04, F-05, F-07, F-08).** NDS has no map component, and the map library is part of D-001. Draw the map area as a labelled placeholder region (`role="region"`, with an Arabic and English `aria-label`). Place the NDS pieces around it: legend as `tag-status` items with text, zoom and locate controls as `btn-icon` buttons with labels, and the linked list as a table. Record the gap as a Proposed D-xxx with the `decision-record` skill, unless one already exists. Check `docs/decisions/` first.
- **Status colours.** NDS tags carry status variants. Map GeoAssets' three statuses (`docs/01-business-analysis/analysis.md` §5) to tag variants, each with an icon and its text:
  - بحالة جيدة / Good
  - يحتاج إلى صيانة / Needs maintenance
  - خارج الخدمة / Out of service Never use colour alone (AX-3). Show the mapping once on `components.html`.
