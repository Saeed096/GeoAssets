# D-026 — NDS component texts and the app's resource files
Status: Accepted (approved by the user, 2026-12-18)
Date: 2026-12-18
Related: F-11 (AC-05, AC-08); T-03, T-17; D-009, D-014, D-024, D-025; BR-21, BR-22

## Context
- T-03 asks for resource files `ar` and `en` for all interface texts, "starting from `design-system/assets/i18n/` for the NDS texts", and an automated check that fails when a key exists in one language only (BR-22).
- There are two kinds of text on a GeoAssets page:
  1. **Our texts**, written by the server from `SharedResource.ar/en.resx` (46 shell keys since T-02, D-025).
  2. **NDS component words**, written in the browser by the NDS JavaScript (D-024), for example "Close", "Show more", page numbers, file-upload and session-timeout messages, the accessibility panel. NDS reads them from `/lib/nds/i18n/ar.json` or `en.json`, chosen by `<html lang>`. It already does this today (T-02).
- The NDS files are upstream files from the pinned commit. Their header says "do not edit: an update replaces this file"; local changes go through `window.NDS_I18N`.
- Size: `ar.json` has 450 words, `en.json` 430. The 20 "missing" English words are only Arabic plural forms (`two`, `few`, `many`, `zero`), which English does not have. So the pair is complete today.
- GeoAssets uses a small part of NDS (about 15 components), and its screens are written on the server (D-009).

## Options considered
### Option A — Two sources, one check (recommended)
- How:
  - NDS keeps its own `ar.json`/`en.json`, served unchanged. NDS JavaScript translates its own words by `lang`, as now.
  - Our `resx` files hold only our texts. When server-written NDS markup needs a standard NDS word (for example the label of a close button in a modal), its key starts with `Nds.` and its text is copied from the NDS file.
  - The missing-key check covers both pairs:
    - `resx`: every key in both languages, no empty value;
    - NDS JSON: every key in both languages, apart from plural forms the language does not use;
    - every `Nds.` key in `resx` has the same text as its NDS word, so our words never drift from NDS's.
- Pros:
  - Nothing upstream is copied or edited; an NDS update stays a file replacement (D-024).
  - The check still guarantees no one-language key anywhere on the page (BR-22), including after an NDS update.
  - Small: the `resx` files grow only with texts the screens really use.
- Cons:
  - Two places hold words. A reviewer must know that NDS component words are in the NDS files.
### Option B — Copy all NDS words into the resx files
- How: import the 450 NDS words as `resx` keys, and give them to NDS through `window.NDS_I18N` written by the server on every page.
- Pros: one place for every word on the page.
- Cons:
  - About 450 keys, most never used by GeoAssets, to review and keep in both languages.
  - An NDS update has to be re-imported by hand; a missed word silently keeps the old text.
  - A large inline script or extra file on every page; an inline script also works against a strict Content Security Policy (T-19).
### Option C — Resource files only; leave the NDS files outside the check
- How: as A, but the check covers only the `resx` pair.
- Pros: the smallest check.
- Cons: an NDS update that loses an English word would show Arabic in the English interface without any test failing (BR-22, F-11.AC-05).

## Decision
Option A: NDS keeps its own word files; our `resx` files hold our texts and the NDS words our server markup needs (`Nds.` keys copied from NDS); the missing-key check covers both pairs and the `Nds.` copies.

## Rationale
- **Against B.** B copies about 450 words to gain one place for words, but makes every NDS update a manual, error-prone import, and adds an inline script per page. GeoAssets uses a small part of NDS.
- **Against C.** C saves a few lines of check but leaves NDS's words, which are on every page, unchecked. BR-22 and F-11.AC-05 cover every word on the screen.
- **For A.** It keeps upstream untouched (D-024) and still makes "no word in one language only" a test that runs on every `dotnet test`.

## Consequences
- T-03 writes the check as a test (TC-08), as T-03 asks; it fails on a deliberately removed key.
- Later tasks add `resx` keys for their texts. When they write an NDS component on the server that needs an NDS word, they add an `Nds.` key copied from the NDS file.
- T-17 (bilingual completeness) looks at every screen; NDS words are covered by the NDS files and this check.
- **Revisit if:** the client asks to change NDS's own wording. Then we override words through `window.NDS_I18N` and record it.
