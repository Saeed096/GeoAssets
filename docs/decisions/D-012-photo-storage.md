# D-012 — Asset photo storage
Status: Accepted (approved by the user, 2026-12-13)
Date: 2026-12-13
Related: D-001, D-010; F-04, F-05, F-08, F-13; BR-9

## Context
Each asset may have one photo, JPG or PNG, up to 5 MB. A new photo replaces the old one, and no history is kept (BR-9, F-04, F-05). Viewers and administrators see it in the details (F-08). Photos must not be reachable without sign-in, and uploads must be checked so that nothing harmful is stored (F-13). With 10,000 assets, photos may total up to about 50 GB in the worst case. This is an estimate, not a requirement.

## Options considered
### Option A — Files on a mounted Docker volume; the database stores only the file name
- Pros:
  - Keeps the database small, so backups and the 2-second queries are not affected.
  - Photos are served as a stream after a permission check.
  - Simple to back up as a folder.
- Cons:
  - Two things to back up: the database and the folder.
  - A save must keep the row and the file in step. Write the file first, then the row; on failure, delete the file.
### Option B — Photos inside the database (`bytea`)
- Pros: one backup, and the row and the photo always stay in step.
- Cons: the database grows by gigabytes, backups get slow, and every photo read loads the database.
### Option C — Object storage (S3-compatible, e.g. MinIO or a cloud bucket)
- Pros: scales without limit, and is the usual choice for production.
- Cons: a third container or an external service, which is more than the POC needs (D-001, C10). An external bucket also raises the question of where the data is held.

## Decision
Option A. Photos go in a `photos` volume, named by a random identifier and never by the user's file name. The `assets.photo_file` column holds that name. Photos are served only through `/photos/{assetNumber}` after a sign-in check.

## Rationale
- **Smallest setup that meets every rule.** No extra service is needed, and the database stays fast.
- **Fits a later move to object storage.** Storage sits behind one small interface, so Option C can be added later without changing the pages.
- **Option B costs performance.** Its only gain, a single backup, does not justify loading the database with photos.

## Consequences
- **Upload checks (F-13).**
  - The upload is refused unless its content really is JPG or PNG (by file signature, not only by extension) and its size is 5 MB or less.
  - The file is re-encoded or stripped of metadata before it is stored. This removes hidden content and location data; the choice between the two is made in the task.
- **Replacement and removal.**
  - Replacing a photo deletes the old file after the new row is saved.
  - Removing a photo deletes the file and clears the column.
- **Soft delete.** Deleting an asset keeps its photo, because the record is kept (BR-5).
- **Revisit if:** photos must be shared across several app instances, or the hosting provider offers managed object storage inside the Kingdom.
