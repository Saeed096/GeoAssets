# T-06 implementation notes — Synthetic data loader (10,000 assets, 50 accounts)
Task: [T-06](../04-planning/T-06-synthetic-data.md) · Features: F-14 · Decisions: D-010, D-012, D-016, D-018 (no new decision)
Date: 2026-12-28 · Tests: [TC-14](../06-testing/TC-14-synthetic-data.md)

## What was built
| Item | Where | Serves |
|---|---|---|
| Server command `load-synthetic-data`: loads the data and stops, without starting the website | `Program.cs`, `Features/SyntheticData/SyntheticDataLoader.cs` | F-14.AC-01 |
| The made-up assets, from a fixed seed: 27 towns, 8 categories, about 80 % good, 15 % needs maintenance, 5 % out of service | `Features/SyntheticData/SyntheticAssets.cs` | F-14.AC-02, AC-03 |
| Three prepared pairs at 9.9 m, 10 m and 10.1 m, in Riyadh. On an empty database they are assets 1 to 6 | `SyntheticAssets.cs` | BR-4, T-13 |
| `photos` volume and the `Photos:Folder` setting | `deploy/docker-compose.yml`, `deploy/Dockerfile`, `appsettings.json` | D-012 |

## How to use it
Run from the repository root, with the containers started. It takes about 7 seconds.

| What | Command |
|---|---|
| Load the data, or put it back as it was | `docker compose -f deploy/docker-compose.yml exec app dotnet GeoAssets.Web.dll load-synthetic-data` |
| Also let the synthetic accounts sign in | Put one password in a file, copy it with `docker compose -f deploy/docker-compose.yml cp <file> app:/tmp/synthetic-password`, then run the command above with `-e SyntheticData__PasswordFile=/tmp/synthetic-password` after `exec` |
| Tests of this task | `dotnet test -- --filter-trait "TC=TC-14"` |

The accounts are `synthetic-admin-01` to `-10` and `synthetic-viewer-01` to `-40`.

## Choices made inside the decisions (no new D-xxx needed)
- **The mark is visible.** Each name ends with «(تجريبي)» or "(Test)", besides the `is_synthetic` column that users never see. F-14.AC-03 asks for a clear mark. The accounts are marked by their name, because `users` has no such column. The category names are ordinary words and are not marked.
- **No password in the repository.** It is public, and ten of the accounts are administrators. Without a password file the accounts are created deactivated. This also keeps an administrator nobody can use from counting as "the last active administrator" (BR-15).
- **Running again restores the data.** Synthetic assets that were edited or deleted come back with the same numbers. The nth asset always keeps the nth number, so no number moves to another asset (BR-2). Real assets, real accounts and existing categories are not changed.
- **Fixed dates.** Registration dates run from 01/01/2025 to 26/12/2026, so results do not depend on the day of the load.
- **Coast towns use a point inland.** The boundary includes the territorial sea (D-018), so the boundary check alone would accept an asset in the water.
- **Photos only on street lights.** The one sample picture, from the approved prototypes, shows a street light. About 470 assets have one.

## Deviations from the plan
Two points in the task text are done in another way:
- "Mark every row `is_synthetic`" applies to assets only; accounts are marked by name and categories are not marked (above).
- The 10,000 assets include the 6 assets of the prepared pairs.

## Verification (2026-12-28)
- Full test suite: 127 of 127 pass (TC-14: 8).
- Docker, separate project and empty volumes: the command ran twice, exit code 0 each time, about 7 s, with the same fingerprint of all assets. With a password file all 50 accounts are active. The test copy was removed.
- Land check: all 10,000 points are on land and at least about 1 km from the Natural Earth 1:10m land outline. That outline can be some hundred metres off, so T-05 looks at the coast towns on the real map.

## Follow-ups for later tasks (not done here)
- **T-05:** look at Jeddah, Yanbu, Jubail, Dammam and Jazan on the basemap.
- **T-07 (done):** if this command ran with a password before the first administrator was set up, the first start finds active synthetic administrators. The "no administrator yet" check should ignore accounts that start with `synthetic-`.
- **T-08:** the last-administrator rule (BR-15) counts active synthetic administrators too.
- **T-11, T-12:** read and write photos in `Photos:Folder`.
- **T-13:** at exactly 10 m, floating-point rounding (less than a nanometre) can put the distance just over 10. The prepared pair is placed where this does not happen. The query should allow a tiny margin, for example 1 mm.
- **T-20, T-21:** a password file is needed for tests with several users. Photos are small (3 KB), so page times with real photos need larger ones.
