---
name: ui-design-dga
description: Builds GeoAssets UI designs, screens, HTML prototypes and reusable components from the DGA / Platformscode (NDS) design system kept in design-system/, using its tokens, compiled CSS and documented component markup, never from memory. Output goes to docs/03-design/ui/ (a components page, shared partials, one file per screen), Arabic first and RTL, accessible (AX-1..AX-7), bilingual (BR-21/BR-22), with the F-xx each screen serves, and checked by a script. Use this skill whenever the user asks to design the screens, do UI design, make or update an HTML prototype or mockup, create or change a UI component, draw a screen for a feature (sign-in, asset form, map page, list, dashboard...), or mentions DGA, NDS, Platformscode or كود المنصات, even if they don't say "skill". Use it instead of frontend-design for anything in this project.
---

# UI design from the DGA design system

GeoAssets screens must look and behave like a DGA (Saudi Digital Government Authority) service. The source of truth is `design-system/`: a vetted copy of NDS-vanilla, an unofficial open-source implementation of Platformscode. Whatever you remember about NDS, Bootstrap or other design systems is wrong for this project until it is confirmed in those files. Reading first and composing from what exists is what makes the result reviewable and compliant.

Do not use the `frontend-design` skill here, even for "make it look nicer". That skill exists to make creative visual choices. In this project the visual choices are already made by the DGA system, and compliance wins over originality. If a screen looks plain, the fix is a better choice among NDS components and variants, not new styling.

## Before you design anything

1. **Read `design-system/README.md`.** Confirm it names the source URL, the commit hash or version, the date and the license.
   - If any of these is missing, or the README itself is missing, stop. Tell the user what is missing. Without a known source and version, nobody can verify the design against design.dga.gov.sa later.
2. **Check the decisions:** `docs/decisions/D-003-ui-prototype-tooling.md` (tooling) and `D-004-dga-visual-identity.md` (identity).
   - If either is not `Accepted`, say so in one line and carry on. The user chose these options, so drafts can proceed, but they must know the work rests on a proposal.
   - D-004 is Accepted: the client is a Saudi government entity. Mention D-004 in a short note on the components page. (see Output).
3. **Check that `design-system/assets/css/nds.css` exists.** If it does not, build it: `cd design-system/build && npm install && npm run build:css`.
4. **Read the feature files** for the screens you are asked to make (`docs/02-features/F-xx-*.md`). The acceptance criteria tell you which fields, states, messages and AX rules each screen needs. Also read rules AX-1..AX-7 and BR-21/BR-22 in `docs/01-business-analysis/analysis.md` §7 and §8.
5. **Read [references/components.md](references/components.md).** It maps each GeoAssets need to an NDS component, its doc file and its canonical markup blocks.

## The rules, and why

**Tokens only. No hard-coded colours, sizes or fonts, and no inline styles beyond the NDS layout properties D-006 allows.**
NDS styling runs on CSS custom properties in four tiers (palette, primitives, semantic, component). A hex value or a `16px` copied into a screen breaks dark mode, theming, accessibility modes and future re-branding without anyone noticing.
- Look and spacing come from NDS classes and variants.
-  No `<style>` blocks. A `style` attribute may only set NDS layout custom properties from the allow-list in D-006 (`--max-col`, `--mid-col`, `--min-col`, `--min-width`, `--max-track`, `--mid-track`, `--gap`, `--row-gap`, `--col-gap`, `--card-width`, `--card-width-max`, `--image-ratio`). Values are numbers, `fr` tracks or NDS tokens. Lengths are allowed only for the sizing properties.
- No colour literals anywhere: no hex, `rgb()`, `hsl()` or `oklch()`.
- If a screen truly needs a layout rule that no NDS class gives, stop and treat it like a missing component (below). Do not add a stylesheet.

**Compose only from existing components.**
Each component in `design-system/components/*.md` has canonical markup inside `<script type="text/html" id="…" data-canon>` blocks. Copy that markup, then change only the text, ids, `href`s, and the variant classes the doc's Variants table lists. Every class you use must exist in `design-system/assets/css/nds.css`.

If no component fits (the map is the known case: NDS has none), do not invent one quietly. A silent invention looks official but has no DGA backing, and nobody would know to verify it. Instead:
1. Name what is missing and the closest NDS components you tried.
2. Explain why each one was not enough.
3. Write a decision record with the `decision-record` skill: the next free `D-xxx`, Status `Proposed`, with the alternatives, including "reuse component X as is".
4. On the screen, put a clearly labelled placeholder built from existing pieces, such as an `nds-empty` or a bordered block. Add an HTML comment `<!-- MISSING COMPONENT: see D-xxx -->` so the gap stays visible.

**RTL first, Arabic primary.**
- Every page starts as `<html lang="ar" dir="rtl">`, with Arabic text written in the markup (BR-21).
- English sits beside each Arabic text in `data-en` attributes. Text attributes such as `placeholder`, `aria-label`, `title`, `alt` and `value` use `data-en-<attr>`.
- Load `assets/lang-toggle.js`. It flips `lang` and `dir` and keeps the choice (F-11, BR-22).
- NDS styles use logical properties (`inline-start`, `inline-end`), so mirrored layouts come for free. Never write left or right yourself.
- Write real Arabic UI copy, not lorem ipsum, because Arabic length and wording drive the layout. Use the domain terms from the feature files (أصل، تصنيف، حالة، رقم الأصل…). Dates are Gregorian DD/MM/YYYY in both languages (BR-13).

**Accessible markup (AX-1..AX-7).**
- Native elements first: `<button>`, `<a href>`, `<label for>`, `<fieldset>`/`<legend>`, `<table>` with `<th scope>`.
- One `<h1>` per screen, then headings in order.
- The NDS skip link and landmarks (`header`, `nav`, `main`, `aside`).
- Every field gets a visible label. Hints and errors are linked with `aria-describedby` (AX-6).
- Icon-only buttons get an `aria-label`. Status always has a text label or icon besides its colour (AX-3).
- Dialogs use the NDS modal markup, which names its title.
- Do not remove focus outlines or add `tabindex` greater than 0 (AX-4, AX-5).
- Use NDS layout classes that reflow, never fixed widths (AX-7).

**Reusable partials for repeated parts.**
Anything that appears on more than one screen lives once in `docs/03-design/ui/partials/<name>.html`. Examples: the header and nav, the side menu, the language switch, the asset status tag set, the delete-confirmation modal, the empty state, and the standard table toolbar. Screens paste the partial's exact content between markers:

```html
<!-- partial:site-header -->
…exact contents of partials/site-header.html…
<!-- /partial:site-header -->
```

Plain HTML has no includes, so copies are the price of opening screens with a double-click. The check script catches copies that have drifted from their partial. When a partial changes, re-paste it into every screen that uses it. If a part needs different content per screen, it is not one partial: make a second partial, or keep the part screen-local.

**Every screen says which features it serves.**
The head carries `<meta name="geoassets:features" content="F-04, F-07, F-11, F-12">` and the comment header below. This keeps phase 03 traceable to phase 02 (CLAUDE.md), so a reviewer can check each acceptance criterion against the screen.

**Prototypes are static for now.** The NDS JavaScript bundles are not wired in (D-003). Show states the way the docs do, through markup attributes such as `data-state`, `aria-expanded`, `aria-invalid` or `hidden`. Show more than one state of the same thing on the components page, not in the screen. The only script a page loads is `lang-toggle.js`.

Because NDS's loader never runs, the `<html>` element has to carry the two stamps the loader would add: `data-nds-loaded` and `data-nds-i18n`.
- Without `data-nds-loaded`, the compiled CSS keeps form controls, side menus, drawers, empty states and later sections hidden, so the page looks blank. That is NDS's flash guard.
- Without `data-nds-i18n`, every element with an NDS `data-i18n` attribute paints as a grey skeleton bar in Arabic.
- Also drop the doc demos' `data-i18n` / `data-i18n-*` attributes from copied markup. Our `data-en` pairs replace them.
- Do not "fix" a blank page with CSS of your own. Adding the stamps is the whole fix.

## Output

```
docs/03-design/ui/
├── components.html     every component GeoAssets uses, with its states
├── partials/           shared snippets (no <html>, just the fragment)
├── assets/lang-toggle.js   copy from this skill's assets/ if missing
└── <screen>.html       one file per screen, e.g. sign-in.html, asset-form.html
```

Paths from a page in `docs/03-design/ui/` are `../../../design-system/assets/css/nds.css`, `../../../design-system/assets/img/…` and `assets/lang-toggle.js`.

### Screen file skeleton

```html
<!DOCTYPE html>
<!--
  Screen: Register an asset / تسجيل أصل جديد
  Features: F-04 (register), F-07 (nearby warning), F-11 (bilingual), F-12 (accessibility)
  Roles: Administrator
  States shown: empty form, validation errors
  Source: design-system/ (NDS-vanilla 779e1b2), see design-system/README.md
-->
<html lang="ar" dir="rtl" data-nds-loaded data-nds-i18n>
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <meta name="geoassets:features" content="F-04, F-07, F-11, F-12">
  <title data-en="Register asset — GeoAssets">تسجيل أصل — GeoAssets</title>
  <link rel="stylesheet" href="../../../design-system/assets/css/nds.css">
  <script src="assets/lang-toggle.js" defer></script>
</head>
<body>
  <a class="nds-skip-link" href="#main-content" data-en="Skip to main content">انتقل إلى المحتوى الرئيسي</a>
  <!-- partial:site-header --> … <!-- /partial:site-header -->
  <main id="main-content"> … NDS layout and components … </main>
</body>
</html>
```

Take the page structure from `design-system/layout/page-layout.md`: `layout-console` for the signed-in admin screens with a side menu, `layout-minimal` for sign-in.

### components.html

This is one page with a section per component that GeoAssets uses. Each section shows:
- the component's name in Arabic and English,
- the F-xx that need it,
- every state those features need: default, hover/focus note, disabled, error, empty, loading, selected, open (for modals and drawers),
- the asset statuses with their text labels (AX-3).

Keep a short note near the top that the identity follows D-004, Update the page when a screen starts using a new component or state, so the page stays the full inventory.

## Check before you hand over

From the repo root, run:

```bash
node .claude/skills/ui-design-dga/scripts/check-ui.mjs docs/03-design/ui
```

The script checks:
- no colour literals, and no inline styles except the NDS layout properties D-006 allows,
- `lang="ar" dir="rtl"`,
- every class exists in `nds.css`,
- each screen lists real F-xx ids,
- only NDS CSS and the toggle script are loaded,
- basic accessibility: labels, alt text, named buttons, one h1,
- every Arabic text has an English twin,
- partial copies match their files.

Fix every failure before you report. Then tell the user, briefly:
- which screens and partials you made,
- which F-xx each serves,
- any missing component and the D-xxx it got,
- anything left for a human to judge, such as visual quality, Arabic wording, or the D-003/D-004 status.

The script cannot judge real contrast (AX-2), zoom at 200 % (AX-7) or keyboard order (AX-4). Say that these need a look in a browser.
