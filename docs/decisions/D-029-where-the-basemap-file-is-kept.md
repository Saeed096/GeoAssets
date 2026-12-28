# D-029 — Where the basemap file is kept
Status: Accepted (approved by the user, 2026-12-28)
Date: 2026-12-28
Related: D-011, D-018; F-08; T-05, T-11, T-21

## Context
The app serves its own basemap (D-011). The file is cut from the Protomaps build of 2026-12-27, the snapshot of the boundary (D-018). Sizes measured in T-05:

| Cut | Size |
|---|---|
| **The Kingdom, full detail (zoom 15)** | **444 MB** |
| The Kingdom, to zoom 14 (no separate zoom 15 detail) | 224 MB |
| The Kingdom, to zoom 13 | 114 MB |
| The whole rectangle around the Kingdom, zoom 15 | 936 MB |

GitHub refuses files over 100 MB in a normal repository, so none of these can simply be committed. Protomaps does not keep old builds for ever; how long was not checked.

## Options considered
### Option A — Outside git: one documented command makes it, and the container reads it from a folder
- Pros: the repository stays small. The basemap is replaced without rebuilding the app. No cost.
- Cons: one more step on a new machine. The command stops working when Protomaps removes the build, so a backup copy is needed.
### Option B — Git LFS in the repository
- Pros: comes with the code.
- Cons: counts against GitHub's storage and download limits at every clone, and every new basemap adds 444 MB for good.
### Option C — A file attached to a GitHub release
- Pros: a fixed copy that does not depend on Protomaps, and no repository growth.
- Cons: a public download that has to be made and named for each basemap. It is a redistribution of OpenStreetMap data, so the licence notice must be with it.
### Option D — Inside the app's Docker image
- Pros: one thing to deploy.
- Cons: the image more than doubles (367 MB now), and every build carries the file.

## Decision
Option A, full detail (zoom 15), with one backup copy kept by the user.

## Rationale
It is the simplest option that works for one developer and one demo machine. Full detail matters because an administrator places assets to within metres (BR-4). Option C can be added later for the demo without changing anything else.

## Consequences
- `deploy/basemap/ksa.pmtiles` is git-ignored. The command is in `deploy/basemap/README.md`.
- T-11 adds the read-only folder to `docker-compose.yml`. T-21 adds the file to the runbook.
- **The user keeps a backup copy** of the file outside this computer.
