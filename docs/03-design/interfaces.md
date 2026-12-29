# Interfaces: pages and endpoints / الواجهات: الصفحات ونقاط الاتصال
Status: Accepted (approved by the user, 2026-12-13)
Related: [architecture.md](architecture.md); [data-model.md](data-model.md); prototypes in [ui/](ui/); D-009, D-011, D-014, D-015; F-01..F-14

Policies: **Anon** = no sign-in needed; **SignedIn** = any active user; **Admin** = active administrator. Every POST needs the antiforgery token. A refused request returns the access-denied page (or 403 for JSON) and is logged (F-13).

## 1. Pages (server-rendered Razor Pages)
| Address | Method | Policy | Prototype | Features |
|---|---|---|---|---|
| `/sign-in` | GET, POST | Anon | `sign-in.html` | F-01, F-11, F-13 |
| `/sign-out` | POST | SignedIn | (header menu) | F-01 |
| `/language` | POST | Anon | (header switch) | F-11 (D-014) |
| `/session-ended` | GET | Anon | `session-ended.html` | F-13 |
| `/change-password` (forced, after a one-time password) | GET, POST | Signed in with a one-time password | `change-password.html` | F-01, F-13 (D-017, T-07) |
| `/Error` | any | Anon | — | F-13 (T-02) |
| `/access-denied` | GET | SignedIn | `access-denied.html` | F-01, F-13 |
| `/` (dashboard) | GET | SignedIn | `dashboard.html` | F-10 |
| `/assets` (list + map, filters in the address) | GET | SignedIn | `assets.html`, `assets-empty.html` | F-08, F-09 |
| `/assets/{number}` | GET | SignedIn | `asset-details.html`, `asset-details-viewer.html` | F-08 |
| `/assets/new` | GET, POST | Admin | `asset-register.html`, `nearby-warning.html` | F-04, F-07 |
| `/assets/{number}/edit` | GET, POST | Admin | `asset-edit.html`, `nearby-warning.html` | F-05, F-07 |
| `/assets/{number}/delete` | POST (after the confirmation dialog) | Admin | `asset-delete.html` | F-06 |
| `/categories` | GET | Admin | `categories.html` | F-03 |
| `/categories/new`, `/categories/{id}/edit` | GET, POST | Admin | `category-form.html` | F-03 |
| `/categories/{id}/delete` | POST | Admin | `categories.html` (dialog) | F-03 |
| `/users` (`?page=` for the next pages, 25 per page) | GET | Admin | `users.html` | F-02 |
| `/users/new`, `/users/{id}/edit` | GET, POST | Admin | `user-form.html` | F-02 |
| `/users/{id}/activate`, `/users/{id}/deactivate`, `/users/{id}/reset-password` | POST | Admin | `users.html` (dialogs) | F-02 |

Filter parameters on `/assets` (same names on the points endpoint, BR-11):
- `q`: asset number, or words of the name in any order (BR-24);
- `category` (repeatable);
- `status` (repeatable: `1`, `2`, `3`);
- `from`, `to`: `DD/MM/YYYY`, inclusive, Saudi days;
- `page`;
- `show`: an asset number. The map opens on it. Not a filter, and not on the points endpoint (T-11).

## 2. JSON and file endpoints
| Address | Method | Policy | Returns | Features |
|---|---|---|---|---|
| `/session/keep-alive` | POST | SignedIn | 204. Renews the 30 minutes for "Stay signed in" (T-07) | F-13 |
| `/health` | GET | SignedIn | `Healthy` or `Unhealthy`, no details (T-01, T-07) | F-13 |
| `/api/assets/points?{filters}` | GET | SignedIn | GeoJSON `FeatureCollection`. Each feature holds the point plus `n` (asset number) and `s` (status) only, to keep it small. Gzip. | F-08, F-09, F-14 |
| `/api/assets/check-location` | POST | Admin | Body: `{ lat, lng, categoryId, assetNumber? }`. Answer: `{ insideKingdom, nearby: [{ number, name, status, distanceM }] }` | F-04, F-05, F-07 |
| `/photos/{assetNumber}` | GET | SignedIn | The asset's photo, after a permission check. It is not a public file (D-012). | F-08 |
| `/basemap/ksa.pmtiles` | GET (HTTP range requests) | SignedIn | Basemap tiles for MapLibre (D-011) | F-08 |

Without a `categoryId`, `nearby` is `null`: an empty list would say that nothing is near. `status` is 1, 2 or 3, `distanceM` is rounded to one decimal, and the nearest asset comes first (T-13).
The check-location endpoint is a help for the user only. The same checks run again on save (architecture §2).

## 3. Feature coverage
| Feature | Pages / endpoints | Tables |
|---|---|---|
| F-01 Sign-in and access | `/sign-in`, `/sign-out`, `/access-denied`, policies on everything | `users` |
| F-02 User accounts | `/users…` | `users` |
| F-03 Categories | `/categories…` | `categories`, `assets` (delete check) |
| F-04 Register asset | `/assets/new`, check-location | `assets`, `kingdom_boundary`, photo store |
| F-05 Edit asset | `/assets/{n}/edit`, check-location | same as F-04 |
| F-06 Delete asset | `/assets/{n}/delete` | `assets` |
| F-07 Nearby warning | check-location; form re-display with "Save anyway" | `assets` (GiST) |
| F-08 Map and details | `/assets`, `/assets/{n}`, points, photos, basemap | `assets` |
| F-09 List, search, filters | `/assets` (filters), points | `assets` (indexes) |
| F-10 Dashboard | `/` | `assets`, `categories` |
| F-11 Bilingual | `/language`, all pages (resources, `lang` and `dir`) | `categories` (both names) |
| F-12 Accessibility, devices | all pages (NDS components, keyboard path through the list) | — |
| F-13 Security, logs | policies, rate limiter, antiforgery, `/session-ended`, logs | `users` |
| F-14 Performance | synthetic data command; points endpoint size; indexes | `assets.is_synthetic` |

Every feature F-01..F-14 maps to at least one page or endpoint.
