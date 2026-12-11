# Clarification Questions — GeoAssets (Geographic Asset Management System)
Round 3 · Date: 2026-12-11

## Priority 2 — questions that affect the shape of features

### Q-35 — Switching the interface language
- **Question:** Can every user switch the interface between Arabic and English at any time, with Arabic shown first when the system opens?
- **Why we ask:** You confirmed that the interface is in Arabic and English (Q-22), but not which language appears first or how users move between them.
- **What depends on the answer:** The first screen users see, and where the language switch appears.
- **Assumption if no answer:** Users can switch at any time. Arabic is shown first.
- **Answer:**

### Q-36 — What level of accessibility is required?
- **Question:** Do you approve that the interface follows reasonable accessibility practice (clear text, good contrast and keyboard use), without a formal conformance check in this assignment? Or do you require formal conformance with a specific standard level?
- **Why we ask:** The original description doesn't mention accessibility. Government digital services are reported to follow the Digital Government Authority's accessibility guidance, so we want an agreed level before the final summary is approved.
- **What depends on the answer:** Acceptance criteria and testing effort. A formal conformance requirement adds audit and documentation work to the plan.
- **Assumption if no answer:** Reasonable accessibility practice, with no formal conformance check in this assignment.
- **Options:**
  - **Option 1, our proposal:** apply the basic practices described above while building, and check them during testing. No formal conformance report.
  - **Option 2:** require formal conformance with a specific level (for example WCAG 2.1 AA). It becomes a requirement, and time for auditing and documenting it is added during planning.
  - **Option 3:** accessibility is not a concern for now. We don't recommend this, for the reasons explained above.
- **Answer:**

#### What does accessibility mean?
Accessibility means that every member of staff can use the system, including people with difficulties in seeing or moving. For example: an employee with weak eyesight who enlarges the text, an employee who is colour-blind, or an employee who doesn't use a mouse and relies on the keyboard.

#### What the three practices mean in GeoAssets
| Practice | What it means in practice |
|---|---|
| Clear text | Text is a comfortable size to read. When a user zooms in the browser, text does not overlap or disappear. Messages use simple language, for example "The location is outside the Kingdom's borders". |
| Good contrast | Text is clearly visible against its background. Colour is never the only signal: on the map, green, yellow and red alone are not enough to tell "Good", "Needs maintenance" and "Out of service" apart, so each status also has a shape, symbol or label, because some users cannot tell colours apart. |
| Keyboard use | Users can move between fields and buttons with the Tab key, and the selected element is clearly highlighted. Registering an asset, saving, searching and filtering can all be done without a mouse. |

This also includes giving every form field a clear label, and showing error messages next to the field they relate to.

#### What does "no formal conformance check" mean?
There are international accessibility standards; the best known is WCAG. Sources indicate that the Digital Government Authority expects government services to follow it, although they differ on which version.

A formal check means reviewing the system point by point against every requirement of the standard, using checking tools and manual testing, sometimes by an independent party. It ends with a conformance report. This is substantial work that suits real operation in a government entity more than a proof of concept.

So our proposal is:
- We apply the basic practices above while building, and check them during testing.
- We don't promise a certificate or a formal WCAG conformance report in this assignment.

#### Why we propose this level
- The system is internal, for a limited number of staff (50 accounts), and the current assignment is a proof of concept.
- You asked us not to add unnecessary complexity at this stage.
- On the other hand, ignoring accessibility completely would make compliance harder and more expensive later. Applying the basics from the start costs little and makes a formal check easier if it is required later.

#### Where else this appears
The "Considerations before real operation in a government entity" document includes accessibility (item 8) as a point for the government entity to check before go-live.
