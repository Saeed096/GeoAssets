# D-004 — Use the full DGA visual identity in UI designs
Status: Accepted (approved by the user, 2026-12-12; the user confirmed the client is a Saudi government entity)
Date: 2026-12-12
Related: F-01..F-12 (every screen); D-003 (UI prototype tooling); `design-system/README.md`

## Context
NDS-vanilla's default identity is restricted. Upstream says it is for Saudi government entities only. That identity covers:
- the DGA theme colours (`_sass/themes/_dga.scss`),
- the typography and spacing primitives,
- the DGA, Vision 2030 and palm-and-swords logos,
- the digital stamp.

Its README warns that a non-government site keeping these defaults "can look like an official Saudi government service". The phase 01 analysis does not record whether the client is a government entity. Design needs to know which identity to draw.

## Options considered
### Option A — Full DGA identity (theme, logos, digital stamp)
- Pros: the screens look like a compliant Saudi government service from the start, with no rework if the client is a government entity.
- Cons: not allowed if the client is not a government entity. Then every screen needs re-theming and the logos and stamp must be removed.
### Option B — DGA theme without logos or stamp, flagged
- Pros: close to the DGA look and lower risk.
- Cons: still uses the DGA brand tokens, so it has the same restriction in a softer form.
### Option C — Neutral theme (NDS OKLCH template with a neutral seed colour)
- Pros: safe whoever the client is.
- Cons: does not look like a DGA service. It has to be redone if the client is a government entity.

## Decision
Use the full DGA identity (Option A). This was the user's choice on 2026-12-12. When the record was accepted, the same day, the user confirmed that the client is a Saudi government entity.

## Rationale
The user chose A. The project targets assets inside the Kingdom and follows the DGA design system. If the assumption holds, A avoids redesign later. The risk is reduced by confirming the fact with the client before any screen is shown outside the team.

## Consequences
- The DGA logos (`dga-logo-icon.svg`, `2030-vision.svg`, `palm_swords.svg`) and the IBM Plex Sans Arabic fonts were copied into `design-system/assets/` from the same upstream commit.
- **Closed item:** the user confirmed on 2026-12-12 that the client is a Saudi government entity, so the identity restriction is met. If that ever changes, supersede this record with Option B or C, and remove the logos and stamp from every screen.
- The `ui-design-dga` skill draws the DGA identity, and points to this record and its open assumption.
