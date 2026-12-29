# D-035 — Tool for the automated accessibility check
Status: Accepted (the user chose option A, 2026-12-29)
Date: 2026-12-29
Related: D-003, D-005, D-009, D-021, D-033; F-12 (and the AX criteria of F-01 to F-11); T-18; Q-36

## Context
T-18 runs an automated scan of every screen for AX-1 to AX-7, besides the manual keyboard, focus and zoom runs. D-021 left the choice of the tool to this task.

What the tool must do:
- check the screens as the browser shows them, after sign-in, in Arabic (right to left) and English, with dialogs open and with error messages shown;
- run without the internet, and send nothing about the pages to anyone;
- have a licence that is free for a government client;
- stay out of the product. It is only used for checking.

Node, Microsoft Edge and a small script that drives Edge are already on the developer machine. Versions, licences and dependencies below were read from the npm registry on 2026-12-29.

No automated tool finds everything. Whichever is chosen, the keyboard, focus, zoom and screen reader checks stay manual.

## Options considered
### Option A — axe-core 4.14.1, loaded into the page by our own script
- Pros:
  - One JavaScript file with no other packages. It runs inside the page, so it needs no internet and sends nothing.
  - It checks the page in any state our script can reach: signed in, a dialog open, an error shown, phone size.
  - Each finding names the element, the rule and how to fix it. What it cannot decide is listed apart as "needs review".
  - Lighthouse and Pa11y use the same engine.
- Cons:
  - We keep a short script that opens the screens and collects the results.
  - Mozilla Public License 2.0: free to use, also commercially. If the file itself is changed and passed on, the change must be published. We do neither.
### Option B — Lighthouse 13.9.1
- Pros: Apache 2.0 licence. Gives a ready report with a score, also for speed.
- Cons:
  - For accessibility it runs a part of the axe-core rules, so it finds no more than option A.
  - About 20 direct packages, 20 MB for the main one alone.
  - Made for one page at an address. A dialog or an error state needs extra scripting. A score can be mistaken for proof.
### Option C — Pa11y 10.0.0
- Pros: a command that can fill in forms and click before it checks. Can use a second engine, HTML_CodeSniffer, next to axe-core.
- Cons:
  - LGPL 3.0. Brings Puppeteer, which normally downloads a browser of its own.
  - Its axe-core is an older version (4.13).
### Option D — IBM accessibility-checker 4.0.36
- Pros: Apache 2.0. A different engine with its own rules.
- Cons: brings Puppeteer, ChromeDriver and a package that reports usage to IBM, which would have to be blocked or switched off.
### Option E — No tool: only our own script and the checks built into the browser
- Pros: nothing to download. Covers contrast, labels, sizes and sideways scrolling.
- Cons: we write and defend the rules ourselves. Wrong ARIA, heading order, duplicate names and similar faults are easily missed. The evidence is weaker for the client, who asked to see these practices in the tests (Q-36).

## Decision
Option A.

## Rationale
- It is the smallest download that brings an independent, widely used set of rules.
- Options B and C put more packages around the same engine.
- Option D is a good second opinion, but it has a usage-reporting package and needs a second browser driver.
- Option E alone makes us the judge of our own work.

## Consequences
- **Not in the product:** the file is not in `src/`, not in the Docker image and not referenced by any project file.
- **Not in git:** version 4.14.1 is downloaded once from the npm registry (one package, 3.4 MB unpacked, no install scripts run) to a folder outside the repository. The implementation notes of T-18 record its version and checksum, so the check can be repeated.
- The scan covers the rules for WCAG 2.x levels A and AA, as a help for AX-1 to AX-7. It is not a WCAG audit or certificate, which stays out of scope (F-12).
- "Needs review" results are looked at by hand and recorded.
- **Revisit if:** the check must run automatically on every change, or the client requires a formal audit.
