# D-039 — Tool for the performance measurement
Status: Accepted (the user chose option A, 2026-12-29)
Date: 2026-12-29
Related: D-010, D-011, D-021, D-032, D-035; F-14 (and F-08.AC-05, F-09.AC-15, F-10.AC-07); T-20

## Context
T-20 measures the F-14 targets: 3 s for the main pages, 2 s for search and filters, in Arabic and English, on a computer and a phone. It also runs the concurrency scenarios C-1 to C-3 of the [planning README](../04-planning/README.md#concurrency-test-scenarios-f-14). D-021 left the choice of the tool to this task.

What the tool must do:
- measure what the user sees, in a real browser, over HTTPS (D-032). For the map this means "drawn", which happens after the page has loaded;
- sign in, fill in forms, upload a photo, and run up to 25 users at once;
- show the server and query times, to find the cause of a slow page;
- stay out of the product: no test code in the app;
- send nothing about the system to anyone.

Node, Microsoft Edge and a small script that drives Edge are already on the developer machine (T-11 to T-18).

## Options considered
### Option A — Our own Node scripts that drive Edge, plus the existing tests. Nothing new to install
- Pros:
  - No download and no licence question.
  - The same Edge, the same script and the same meaning of "ready" as TC-43 and TC-61, so the numbers can be compared with the earlier ones.
  - One script does it all: sign-in, forms, photo, map and 25 users. Node sends the requests of the extra users itself.
  - Query times come from PostgreSQL (`EXPLAIN ANALYZE`), without a change in the app.
- Cons:
  - We write the measuring code ourselves, so its definition of "ready" must be written down.
  - No ready-made report.
### Option B — Lighthouse
- Pros: free licence (Apache 2.0). A known report with a score, and advice for each page.
- Cons:
  - About 20 direct packages to download (D-035).
  - It measures one opening of one address. Search, forms and many users need our own script anyway.
  - It reports a score and its own page events. It does not know when our map is drawn. By default it simulates a slow phone, which is not the condition of D-032.
### Option C — A load-testing tool (k6, JMeter or similar)
- Pros: made for many users at once, with percentiles and reports.
- Cons:
  - A download, and JMeter also needs Java.
  - It mainly measures server answers. The user's page time still needs a browser.
  - Made for far heavier loads than 25 users. T-20 already rejects a heavy load-testing campaign.
### Option D — By hand, with the browser's developer tools
- Pros: nothing to install or write.
- Cons: more than 200 openings are needed. Slow, easy to get wrong, hard to repeat, and 25 users cannot be done by hand.

## Decision
Option A.

## Rationale
- It is the only option that covers pages, search, the drawn map and the three scenarios with one method.
- Options B and C each cover one part and would still need our script for the rest.
- Option D cannot be repeated, and cannot run C-1 to C-3.

## Consequences
- **Not in the product and not in git:** the scripts stay outside the repository, as in T-18. The test cases of T-20 describe the steps and what "ready" means, so the measurement can be repeated.
- **The phone** is measured by the user by hand: these scripts cannot drive it, and no test page is added to the product.
- **Limits:** browser, app and database share one computer. The results hold for the POC and are not a capacity figure.
- **Revisit if:** speed must be checked on every change, or the client names a number of users at once.
