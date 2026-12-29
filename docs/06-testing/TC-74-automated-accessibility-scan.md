# TC-74 — Automated accessibility scan with an independent tool
Criteria: F-12.AC-04 (partial), F-12.AC-08 (partial), F-12.AC-10 (partial) · Task: T-18 · Kind: Manual (scan started by hand)
Languages / devices: AR + EN · computer, 200 % zoom, phone portrait and landscape (emulated)

Why partial: an automated tool finds only a part of the problems.

## Steps and expected result
1. Run the tool of [D-035](../decisions/D-035-accessibility-check-tool.md) on every screen and state of TC-71.
2. It reports no violation. "Needs review" results are looked at by hand and recorded here.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 · axe-core 4.14.1, rules for WCAG 2.0 to 2.2 A and AA and best practices, by Claude, in Edge driven by a script. 41 screens and states in both languages and four sizes (328 scans), then the forced password change in the same sizes, its errors, the open filter panel, and the side menu on a phone. Eight states were scanned again after 2 seconds | Fail | BUG-11, BUG-15, BUG-16, BUG-17 |
| 2026-12-29 | dd7b6f1 (with T-17, T-19 and the fixes) · the same tool and script, 328 scans, and the open filter panel and the side menu on a phone: no violation. The forced password change was not scanned again; its page did not change. "Needs review": only `color-contrast`, as below | Pass | BUG-11, BUG-15, BUG-16, BUG-17 (fixed) |

## Violations of the first run
| axe severity | Rule | Where | Bug |
|---|---|---|---|
| Critical | `aria-required-children` | Filter panel of the asset list, when open | BUG-15 |
| Serious | `scrollable-region-focusable` | Nearby warning at 200 % zoom and landscape; delete an asset and session warning in landscape | BUG-16 |
| Moderate | `landmark-unique` | Users, when the table scrolls sideways | BUG-17 |
| Moderate | `landmark-one-main`, `region`, `meta-viewport` | The browser's own page for an unknown address | BUG-11 |

No other screen or state had a violation.

**Only while a page was still opening, so no bug:** the same scrolling rule on the empty asset list and on the live nearby list, and `target-size` in the phone menu. After 2 seconds NDS had made the tables reachable, and the menu had finished opening. The second scan found nothing there.

## "Needs review" results, looked at
All of them are `color-contrast`: the tool could not tell the background.

| Where | Why it could not tell | Checked by hand |
|---|---|---|
| Map credit | it lies over the map | 10.2:1 |
| Error alerts, nearby alert | a drawn layer in the alert | 6.4:1 and 5.2:1 |
| Text in dialogs | the dialog lies over the page | 10.2:1 (delete an asset); the others use the same colours |
| Map legend, page links, texts next to an open menu or dialog | covered by another part, or a drawn line | passed in the measurement of TC-71 |

Seen as "needs review" in the second run only: the error of the sign-in page, and the texts of the category, user and session dialogs. They have the same colours as the rows above, and passed the measurement of TC-71.

The tool does not check the borders of fields (BUG-12), the invisible Tab stop (BUG-10), the page number in the button (BUG-13) or the open user menu (BUG-14). Those came from the other checks.
