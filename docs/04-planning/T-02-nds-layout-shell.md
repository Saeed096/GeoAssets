# T-02 — NDS layout shell and NDS JavaScript loading
Status: Todo
Features: F-11, F-12
Decisions: D-003, D-004, D-006, D-009; D-001 open point 1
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
- [ ] The empty layout renders identically to the prototypes in Arabic (RTL) and English (LTR).
- [ ] NDS components that need JS (main navigation, modal, drawer, tabs) work, using the loading method from the new D-xxx.
- [ ] AX-4, AX-5: the header, menus and skip links work with the keyboard only, with visible focus.
- [ ] AX-7: the layout stays usable at 200 % zoom, on a computer and a phone.
