# D-003 — UI prototype tooling: ui-design-dga skill, compiled NDS CSS, snippet partials, one bilingual file per screen
Status: Accepted (approved by the user, 2026-12-12)
Date: 2026-12-12
Related: F-01..F-12 (every screen); D-001 (tech stack, still open); D-004 (visual identity); skill `.claude/skills/ui-design-dga/`; reference `design-system/`

## Context
Design (phase 03) will produce screen designs and HTML prototypes. The user wants them built from the DGA design system kept in `design-system/`, never from memory, through a project skill `ui-design-dga`. That skill needs four working choices made now. None of them is the application stack: D-001 still decides that, and nothing here may suggest a stack.

1. **Where the styling comes from.** `design-system/` holds the NDS-vanilla Sass sources (commit `779e1b2`, MIT) but no compiled CSS. Upstream compiles them through Jekyll (Ruby), which is not installed here. Node is installed.
2. **How shared parts are reused.** Buttons, lists, tables, cards, modals and navigation repeat on many screens. Plain HTML has no includes.
3. **How Arabic and English are shown.** BR-21 and BR-22 make Arabic the default with RTL, and English with LTR. F-11 asks for a language switch that keeps the user's place.
4. **Whether the skill itself is a process change.** It adds a fixed way of working to phase 03, so it is recorded here, as D-002 did for the critique skill.

## Options considered
### 1. Styling source
#### Option 1A — Compile the Sass once with the `sass` npm package (dev-only)
- Pros: built from the exact files we reviewed. Repeatable with one command. No Ruby or Jekyll needed. Output is one CSS file the prototypes link to.
- Cons: adds a small dev-only tool (`design-system/build/`, with `node_modules` git-ignored). We have to keep our own entry file in step with upstream's.
#### Option 1B — Prebuilt CSS from the upstream release zip
- Pros: no build step.
- Cons: adds files we did not review, and they can drift from the copied Sass. Brings in more fonts and images than we need.
#### Option 1C — Class names only, no CSS
- Pros: zero tooling.
- Cons: prototypes render unstyled, so the client and the team cannot review the visuals, contrast (AX-2) or zoom (AX-7).

### 2. Reusable partials
#### Option 2A — Snippet files plus marked copies
Each partial lives once in `docs/03-design/ui/partials/`. Screens paste it inside `<!-- partial:name -->` … `<!-- /partial:name -->` markers, and a check script reports copies that no longer match.
- Pros: screens open with a double-click (file://). One source per partial. Drift is caught automatically.
- Cons: the markup is duplicated in each screen, so the partial has to be re-pasted after it changes.
#### Option 2B — JavaScript include loader (fetch at runtime)
- Pros: one true source, with no copies.
- Cons: file:// blocks fetch, so every reviewer needs a local server. Content is missing when JavaScript fails.
#### Option 2C — Build script that assembles screens
- Pros: clean sources.
- Cons: one more tool and build step before anyone can look at a screen.

### 3. Languages
#### Option 3A — One file per screen, Arabic first, with a working language toggle
- Pros: matches F-11 (switching without losing your place) and keeps both languages side by side, so nothing is left untranslated (BR-22).
- Cons: each file holds both sets of texts.
#### Option 3B — Two files per screen (`.ar.html`, `.en.html`)
- Pros: simpler markup.
- Cons: twice the files, which drift apart. F-11's switch cannot be shown.
#### Option 3C — Arabic only for now
- Pros: fastest.
- Cons: F-11 and BR-22 cannot be reviewed in Design.

### 4. The skill
#### Option 4A — Project skill `ui-design-dga` with automated checks
- Pros: every UI request follows the same rules: tokens only, existing components, RTL first, accessibility, F-xx traceability. The checks are objective (no hex colours outside tokens, no `style` attributes, `dir="rtl"`, only known classes, F-xx listed).
- Cons: one more skill to maintain.
#### Option 4B — No skill (do nothing)
- Pros: nothing to maintain.
- Cons: Claude may design from memory and drift from DGA. The rules live only in chat.

## Decision
Adopt 1A, 2A, 3A and 4A. The user chose them in the interview of 2026-12-12 and accepted this record the same day.

## Rationale
- **1A** gives reviewable visuals from the files we vetted, with the least tooling, and needs nothing the machine lacks.
- **2A** keeps prototypes openable by anyone with a double-click, which matters for client review, while a check still guards against drift.
- **3A** is the only option that lets Design show F-11 and BR-21/BR-22 working.
- **4A** turns the user's rules into something repeatable and checkable.

## Consequences
- **Done already, before this record was accepted** (the decision-record rule asks for the record first; this is noted openly):
  - `design-system/build/` (`nds.scss`, `package.json` pinning `sass` 1.109.0, `.gitignore`).
  - The compiled file `design-system/assets/css/nds.css`.
  - Rebuild with `npm install` then `npm run build:css` inside `design-system/build/`.
  - If this record is rejected, delete those files.
- The compiled CSS references 6 font files that were not copied: Cairo, Readex Pro and SaudiWeb. They are used only by non-default themes and the "Saudi" face. The default DGA font, IBM Plex Sans Arabic, is present.
- Phase 03 outputs go to `docs/03-design/ui/`:
  - `components.html` shows every component used and its states.
  - `partials/` holds the shared snippets.
  - Each screen gets its own file.
- Missing components are proposed as new D-xxx records, never invented silently.
- This is not D-001. The prototypes are design artifacts, and the app stack stays open.
