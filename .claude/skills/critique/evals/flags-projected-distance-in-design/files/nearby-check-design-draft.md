# Draft — Nearby-asset check design (for F-07)
Status: Draft (not yet a D-xxx)
Related: F-04, F-05, F-07, BR-3, BR-4

## 1. Storing locations
Each asset stores `x` and `y` as two decimal numbers, rounded to 4 decimal places to keep the data tidy.

## 2. Picking the location
The map shows a standard web base map. When the administrator clicks, we take the clicked map coordinates in the map's own projected units and send them as `x`, `y` to be saved.

## 3. Inside-the-Kingdom check
The browser checks the clicked point against a simplified outline of the Kingdom and disables the Save button if the point is outside. The server trusts the values it receives.

## 4. Nearby check
On save, the server loads all active assets of the same category and computes the straight-line distance `sqrt((x1-x2)^2 + (y1-y2)^2)` in the stored map units. If any distance is `< 10`, it returns a warning.

## 5. Messages
The warning message is: "Another asset of this category is within 10 m. Save anyway?"

## 6. Performance
10,000 assets is small, so no special handling is needed.
