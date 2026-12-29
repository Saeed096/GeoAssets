# T-18 implementation notes — Accessibility and devices check
Task: [T-18](../04-planning/T-18-accessibility-and-devices-check.md) · Features: F-12 · Decisions: D-033; D-035 (proposed)
Date: 2026-12-29 · Tests: TC-71 to TC-76 · State: **not finished**, see "Open"

## Result so far
- Every function works with the keyboard only, in both languages, at computer and phone size.
- No screen of the system scrolls sideways at 200 % zoom or phone size (emulated).
- All texts have enough contrast, and no status depends on colour alone.
- Five bugs, all Minor. No product code was changed.

| Bug | Built in | Short |
|---|---|---|
| [BUG-10](../06-testing/BUG-10-photo-field-has-an-invisible-tab-stop.md) | T-12 | The photo field has a Tab stop that cannot be seen |
| [BUG-11](../06-testing/BUG-11-unknown-address-shows-the-browser-error.md) | T-02 | An unknown address shows the browser's error page |
| [BUG-12](../06-testing/BUG-12-field-borders-have-low-contrast.md) | T-02 | Field borders have a contrast of 2.5:1 (NDS colour) |
| [BUG-13](../06-testing/BUG-13-hidden-page-number-is-not-in-the-button-name.md) | T-10 | A screen reader does not hear which page of the list is open |
| [BUG-14](../06-testing/BUG-14-user-menu-stays-open-when-tab-leaves-it.md) | T-02 | The user menu stays open when Tab leaves it |

BUG-11 and BUG-12 need a choice of the user before the fix (a new screen; a change of an NDS colour).

## Lines that earlier tasks left open for T-18
| From | Question | Answer |
|---|---|---|
| T-13 | Do the other dialogs show the focus? | Yes, no fix needed (TC-73) |
| T-10, TC-37 | Name of the "more pages" button | BUG-13 |
| T-07 | The side-menu button covers text on a phone | Only right after opening (TC-71) |
| T-02, T-05 | Keyboard and focus on the real screens, the map included | TC-72, TC-73 |
| T-02, T-07 | The page without JavaScript | Not tested, JavaScript is required (D-033) |
| T-08 to T-16, and TC-06 to TC-66 | Contrast | TC-71 |
| T-07 to T-16, and TC-06 to TC-66 | Real phone, real zoom, screen reader | Open: TC-75, by the user |
| Manager review | Compare with the prototypes | TC-76 |

## How it was run
Docker project of its own with the 10,000 synthetic assets, over HTTP on `localhost`, and Edge without a window, driven by Node scripts. Nothing was installed. The scripts are not part of the product and are not in git.

**Limits:** sizes, touch and zoom were emulated. The computed contrast does not cover text over pictures or the map; the map was computed in T-11.

## Open
1. **User:** choose the tool in D-035. Then the scan of TC-74 runs on the same screens.
2. **User:** the checklist of TC-75, best after the bugs are fixed. The phone needs `https://<computer address>:8443`; plain HTTP cannot keep a session (T-07).
3. After the fixes: repeat TC-71 and TC-73.

## Verification (2026-12-29)
Full test suite: 596 of 596 pass. `trace-check --strict` reports TC-74 and TC-75 as test cases without a result, and exits with 1 until they are run.
