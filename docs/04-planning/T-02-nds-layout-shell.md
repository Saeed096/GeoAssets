# T-02 — NDS layout shell and NDS JavaScript loading
Status: Done (2026-12-18). Notes: [05-implementation/T-02](../05-implementation/T-02-nds-layout-shell.md). Tests: TC-03, TC-04, TC-05, TC-06
Features: F-11, F-12
Decisions: D-003, D-004, D-006, D-009; D-001 open point 1 (closed by [D-024](../decisions/D-024-nds-javascript-bundles.md)); [D-025](../decisions/D-025-shell-language-before-t03.md)
Size: M · Week 1 · Depends on: T-01

## What
- Decide how the NDS JS bundles are produced (D-001, open point 1) and record it as a new D-xxx. The options are:
  - load the `_js/` files in order;
  - build a bundle with the existing Node `design-system/build/`;
  - use prebuilt files from upstream.
- Port the prototype partials into Razor:
  - layout;
  - guest header;
  - admin and viewer headers;
  - admin and viewer side menus.
- Serve `nds.css`, the fonts and the icons.
- Show the main menu by role: admin or viewer (BR-1, visual only; T-07 enforces it on the server).

## Recommended approach and why
- **Copy the prototype markup into Razor partials almost unchanged.** Check each one against the prototype with the `ui-design-dga` check script, so the real pages match what the client already saw.
- **Why it suits the business.**
  - The client reviews screens it has already approved, so there are no surprises and no re-review.
  - It keeps the DGA identity exact (D-004).
- **NDS JS:** the recommended starting point is a small Node build that bundles the needed `_js/` files, because Node is already used for `nds.css` (D-003). One tool, one command.
- **Rejected alternative.** Rewriting the NDS behaviour ourselves. It would take longer and lose the tested keyboard and focus behaviour (AX-4, AX-5).

## Done when
- [x] The empty layout renders identically to the prototypes in Arabic (RTL) and English (LTR). (TC-03: same structure as the prototype partials, same positions at 1280 × 800. One deliberate addition: the NDS menu button that the prototypes lacked, shown below 960 px only; see the notes.)
- [x] NDS components that need JS (main navigation, modal, drawer, tabs) work, using the loading method from the new D-xxx. (D-024; TC-04, TC-06)
- [x] AX-4, AX-5: the header, menus and skip links work with the keyboard only, with visible focus. (TC-06)
- [x] AX-7: the layout stays usable at 200 % zoom, on a computer and a phone. (TC-06, with emulated sizes in a browser; a real phone and real browser zoom are rechecked in T-18)
