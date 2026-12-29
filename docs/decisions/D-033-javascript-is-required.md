# D-033 — JavaScript is required to use the screens
Status: Accepted (approved by the user, 2026-12-29)
Date: 2026-12-29
Related: D-009, D-011, D-024; F-08, F-09, F-12; T-02, T-10, T-18

## Context
- Architecture §2 says "Forms work without JavaScript". On the server this is true: forms are plain HTML posts and GET requests, and the server checks every rule.
- On the screen it is not true. `nds.css` hides form fields until the NDS script has loaded, and the filter menu opens only with that script. T-02 noted this from the NDS documentation. T-10 saw it in the browser with scripts blocked: the results are shown, but the search field is not.
- It concerns every form, sign-in included. No approved requirement (BR, F or AX) asks for use without JavaScript. AX-4 asks for use with the keyboard, which works.

## Options considered
### Option A — State that JavaScript is required
- Pros: no code change. NDS stays as it is (D-009, D-024). The map needs JavaScript in any case (D-011).
- Cons: someone whose browser blocks JavaScript cannot sign in or search, and gets no explanation.
### Option B — Make every form work on the screen without JavaScript
- Pros: the sentence in the architecture becomes true. A script that fails to load does not stop the forms.
- Cons: the shared layout must bypass the NDS loading guard, the filter menu needs a second form, and every finished screen must be checked again. The map, and so placing an asset, still would not work.
### Option C — Option A, plus a message on the page when JavaScript is off
- Pros: the user knows what to do.
- Cons: a new text and screen state in the shared layout, to be approved and tested, for a rare case.
### Option D — Keep the current state
- Pros: nothing to do.
- Cons: the architecture promises something that is not true, and T-18 would report it as a fault.

## Decision
Option A.

## Rationale
The main task of the system, assets on a map, needs JavaScript. Option B would cost work on every screen and still leave that task out. No requirement asks for it. Option C can be added later without changing this decision.

## Consequences
- Architecture §2 and §3 are corrected: JavaScript is required on the screen. Forms stay plain HTML requests, and every rule is still checked on the server.
- The server tests that send forms without a script stay: they prove that the rules do not depend on the browser.
- T-18 does not test the screens with JavaScript off. T-21 names it as a condition for the demo.
- No code changes.
