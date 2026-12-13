# D-006 — Allow NDS layout settings written as `style` custom properties in UI prototypes
Status: Accepted (the user chose option B, 2026-12-13)
Date: 2026-12-13
Related: D-003, D-004, F-12 (AX-7), every screen in `docs/03-design/ui/`

## Context
D-003 and the `ui-design-dga` skill ban every `style` attribute in UI prototypes, and the check script (`no-inline-style`) fails any page that has one. The aim is sound: hard-coded colours, sizes and fonts break NDS theming, dark mode and accessibility modes.

But NDS itself sets some layout options through CSS custom properties written in a `style` attribute. Its documented markup does this, for example:
- `design-system/layout/grid.md`: `<div class="nds-grid" style="--max-col: 3; --mid-col: 2; --min-col: 1;">`, and also `--min-width`, `--max-track`, `--row-gap` and `--col-gap`;
- `design-system/layout/block.md`: the same on `nds-block`;
- card and image options such as `--card-width`, `--card-width-max` and `--image-ratio` (the maps of D-007 are cut to 4:3 without it).

These properties set a number of columns or a design token. They do not hold colours. With the current rule, the phase 03 screens can use only the class defaults:
- `nds-flex nds-col` / `nds-col-sm` / `nds-wrap`;
- no `nds-grid` (its default is one auto-fit row that never wraps at narrow widths, so it fails AX-7 without `--min-col`);
- the sign-in card is full width, because a maximum width can only be set with `--card-width-max`.

The screens pass the check and reflow at 200 % zoom and at 375 px, but some layouts are plainer than NDS intends: a full-width sign-in card, and statistic cards in one flexible row instead of a 4 / 2 / 1 grid.

## Options considered
### Option A — Keep the ban (do nothing)
- Pros: the simplest rule, and the check stays strict. No risk of hard-coded values getting in.
- Cons: blocks markup that NDS documents as canonical, so prototypes cannot use `nds-grid` column counts or card width limits. Some screens look less like a DGA service (sign-in card stretched across the page). The implementation team may copy the plainer layout.

### Option B — Allow `style` only for documented NDS custom properties, with numbers or tokens as values
- Each declaration must be `--name: value`, where:
  - `--name` is on an allow-list taken from the NDS docs (`--max-col`, `--mid-col`, `--min-col`, `--min-width`, `--max-track`, `--mid-track`, `--gap`, `--row-gap`, `--col-gap`, `--card-width`, `--card-width-max`, `--image-ratio`);
  - `value` is made of plain numbers, `/`, `fr` tracks, `auto` or `var(--…)` NDS tokens. No colours. Lengths (`px`, `rem`, `%`) only for the sizing properties whose NDS docs show them: `--min-width`, `--max-track`, `--mid-track`, `--card-width`, `--card-width-max`.
- Pros: matches NDS canon. Still no colours or ad-hoc sizes. The check stays objective.
- Cons: the skill and the check script must change (this session cannot edit `.claude/`). The allow-list must be kept in step with `design-system/` when it is updated.

### Option C — Allow any `style` attribute that contains no colour literal
- Pros: very small change to the check.
- Cons: lets in hard-coded sizes, margins and fonts (`style="margin: 13px"`), which is what D-003 set out to stop. Reviewers would have to judge each one.

## Decision
Option B: a `style` attribute may only set the NDS custom properties on the allow-list, with numbers, `fr` tracks or NDS tokens as values. Chosen by the user on 2026-12-13.

## Rationale
Option B keeps what D-003 protects (no colours, no ad-hoc sizes, objective checks) and removes the conflict with NDS's own canonical markup. Option A keeps prototypes plainer than the DGA system intends, and Option C weakens the rule far more than needed.

## Consequences
If accepted:
- Edit the skill (the user, since `.claude/` is outside this session's scope):
  - `.claude/skills/ui-design-dga/SKILL.md`, rule "Tokens only…": replace "No `style=""` attributes and no `<style>` blocks." with "No `<style>` blocks. A `style` attribute may only set NDS layout custom properties from the allow-list in D-006, with a number, an `fr` track list or an NDS token as the value."
  - `.claude/skills/ui-design-dga/scripts/check-ui.mjs`, rule `no-inline-style` (line ~111): instead of failing on any `style` attribute, split it on `;` and fail any declaration that is not `--<allowed name>: <value>`, or whose value matches the colour pattern or contains a unit other than `fr` (allow `px` only for `--min-width` and `--max-track`).
  - Add an eval case to the skill: one page with an allowed `--max-col: 3`, which must pass, and one with `style="--max-col: 3; color: red"`, which must fail.
- Then update the screens: sign-in card width, dashboard statistic cards in an `nds-grid` (4 / 2 / 1 columns), and the details page's data and photo side by side.
- D-003 stays Accepted and is not edited. This record narrows one of its checks.

If rejected (Option A): the screens stay as they are, and the README of `docs/03-design/ui/` notes that layouts use class defaults only.
