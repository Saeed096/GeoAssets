# GeoAssets — Demo notes
العربية: [demo-notes-ar.md](demo-notes-ar.md) · Task T-21 · Version of 2026-12-29

What the client and the presenter should know before the demo. The steps are in the [demo script](rehearsal-en.md), and running the system is in the [runbook](../../../deploy/runbook-en.md).

## 1. What is shown
- A proof of concept with the fourteen approved features (F-01 to F-14).
- All data is synthetic: 10,000 made-up assets, each with a name that ends with «(تجريبي)» or "(Test)". The picture on the street lights is one picture, repeated.

## 2. Conditions
| Condition | Reason |
|---|---|
| A current browser with JavaScript allowed | Without it, sign-in and the map do not work (D-033) |
| A connection of at least 10 Mbit/s | The target of 3 seconds is measured on such a connection (D-032). A weaker one works, but slower. Measure the network of the demo room beforehand |
| Opening the system by the address that was set for it | The system refuses any other address |
| Accepting the certificate warning, or trusting the certificate beforehand | The system makes the certificate itself, because there is no official site name yet (D-023). The connection is encrypted in both cases |

## 3. The map and the boundary of the Kingdom
- **Source.** The boundary and the base map come from OpenStreetMap, from one copy dated 27 December 2026. So the line on the map is the same line that the system checks a location with (D-018).
- **Not an official boundary.** It is community data. We compared it by eye with the official map of the General Authority for Survey and Geospatial Information (1:2,000,000). No difference was seen on the land borders, but this comparison cannot show a difference under about 5 km.
- **The difference at sea.** Our line is the edge of the territorial sea. The official map also draws maritime boundaries further out, in places by tens of kilometres. The system refuses a point in the open sea between the two lines. If you have marine assets that far out, tell us, and we review the source.
- **The zone divided with Kuwait.** The dividing line is shown. The limits of the zone itself, which the official map shows, are not.
- **Zoomed out,** the borders are a simplified line.
- **The boundary does not update itself.** If the organization gets an official file, it replaces this one without a change in the system.
- **Place names are shown inside the Kingdom only.** Neighbouring countries appear without names, and the name "Arabian Gulf" is used in both languages (D-030). To show names outside the Kingdom, we need an approved list from you.

## 4. Known and accepted in this version
- **The borders of input fields are light.** Their contrast is 2.51:1, where WCAG asks for 3:1. The colour is taken as it is from the government design system (D-038). Texts and messages have enough contrast. Name this in any formal audit.
- **No formal accessibility audit was done,** as agreed. The screens were checked with the keyboard, with zoom, on a real phone and with a screen reader.
- **Signing out covers all devices of the user** (D-037).
- **A deletion cannot be undone on the screens.** The record stays in the database, and no screen restores it (BR-5).
- **The speed on a computer** with 10,000 assets at 10 Mbit/s: the slowest main page opened in 2.7 seconds (target 3), and the slowest search took 1.4 seconds (target 2). Details are in [T-20](../T-20-performance-measurement.md). The phone is not measured yet.
- **One exception:** the details page of an asset with a large photo (3.4 MB, like photos from a phone) needed up to 5 seconds at its first opening on this connection. It is corrected: a new photo is now reduced to at most 1600 pixels at the upload (BUG-25, [D-040](../../decisions/D-040-photo-size-reduced-at-upload.md)). The page is not measured again yet, so use photos smaller than 1 MB in the demo.

## 5. Outside the present scope
Fault reports and maintenance orders, status history, import and export, sign-in through Nafath, work without a connection, and more. All are kept in the [future proposals](../../01-business-analysis/future-proposals.md). A wish raised in the demo is written there. Nothing is promised in the demo.
