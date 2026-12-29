# T-18 implementation notes — Accessibility and devices check
Task: [T-18](../04-planning/T-18-accessibility-and-devices-check.md) · Features: F-12 · Decisions: D-033, D-035
Date: 2026-12-29 · Tests: TC-71 to TC-76 · State: **not finished**, see "Open"

## Result so far
- Every function works with the keyboard only, in both languages, at computer and phone size.
- No screen of the system scrolls sideways at 200 % zoom or phone size (emulated).
- All texts have enough contrast, and no status depends on colour alone.
- The automated scan found nothing on most screens, and three new points on the filter panel, some dialogs and the users page (TC-74).
- Eight bugs, all Minor. The check itself changed no product code. Seven are fixed afterwards on 2026-12-29; BUG-12 is open.

| Bug | Built in | Short |
|---|---|---|
| [BUG-10](../06-testing/BUG-10-photo-field-has-an-invisible-tab-stop.md) | T-12 | The photo field has a Tab stop that cannot be seen |
| [BUG-11](../06-testing/BUG-11-unknown-address-shows-the-browser-error.md) | T-02 | An unknown address shows the browser's error page |
| [BUG-12](../06-testing/BUG-12-field-borders-have-low-contrast.md) | T-02 | Field borders have a contrast of 2.5:1 (NDS colour) |
| [BUG-13](../06-testing/BUG-13-hidden-page-number-is-not-in-the-button-name.md) | T-10 | A screen reader does not hear which page of the list is open |
| [BUG-14](../06-testing/BUG-14-user-menu-stays-open-when-tab-leaves-it.md) | T-02 | The user menu stays open when Tab leaves it |
| [BUG-15](../06-testing/BUG-15-filter-menu-has-the-wrong-role.md) | T-10 | The filter panel is announced as a menu, but it holds a form |
| [BUG-16](../06-testing/BUG-16-scrolling-dialog-text-is-not-focusable.md) | T-13 | Scrolling text of three dialogs has no focus stop of its own |
| [BUG-17](../06-testing/BUG-17-two-regions-with-one-name-on-users.md) | T-08 | Two regions of the users page have the same name |

BUG-11 was the same as BUG-03 of T-17. BUG-12 needs a choice of the user: a darker NDS colour (new D-xxx), or the NDS colour as it is.

**The fixes:** `wwwroot/js/keyboard.js` (user menu, scrolling dialogs), `wwwroot/js/page-links.js` (open page of the list), and the markup of the photo field, the filter panel and the users page. Each BUG file says why.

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
Docker project of its own with the 10,000 synthetic assets, over HTTP on `localhost`, and Edge without a window, driven by Node scripts. The scripts are not part of the product and are not in git.

**The tool (D-035):** `axe-core` 4.14.1 from the npm registry, one package, no install scripts run, kept outside the repository. Package checksum, equal to the one npm publishes: `sha512-FHfa+lmNjQZfJz1q8wKqIDwC6DExcHt/pkjNQb09a3NPjCKg2rhu5qb2S4r76ASyFNNtuFooJpZe37OgudVGtQ==`. SHA-256 of `axe.min.js`: `29348999450cdf2849a8e70b7912fc2da85a849da39c0d0d5394f51d4a9ed95c`.

**Limits:** sizes, touch and zoom were emulated. The computed contrast does not cover text over pictures or the map; the map was computed in T-11.

## Open
1. **User:** the checklist of TC-75. The phone needs `https://<computer address>:8443`; plain HTTP cannot keep a session (T-07).
2. **User:** the choice for BUG-12, then step 3 of TC-71 again.

## Verification (2026-12-29)
Full test suite: 596 of 596 pass. Run before the scan; only documents changed after it. `trace-check --strict` passes. TC-75 has the result "Not run yet", which does not count as passed.
