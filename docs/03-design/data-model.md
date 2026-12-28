# Data model / نموذج البيانات
Status: Accepted (approved by the user, 2026-12-13)
Related: D-010 (PostgreSQL + PostGIS); D-012, D-015, D-017, D-018; [architecture.md](architecture.md); F-02..F-10, F-13, F-14

Database: PostgreSQL 18 with the `postgis` and `pg_trgm` extensions. Every table is created by EF Core migrations.

## 1. Tables
### `users` (F-01, F-02)
| Column | Type | Rule |
|---|---|---|
| `id` | `int` identity, PK | |
| `username` | `varchar(50)` not null | As typed, shown in the UI |
| `username_normalized` | `varchar(50)` not null, **unique** | Lower-case copy, so usernames are unique and matched regardless of case (BR-17) |
| `password_hash` | `text` not null | Salted, slow hash; never the password itself (F-13). The password is case-sensitive (BR-17) |
| `role` | `smallint` not null, check `in (1, 2)` | 1 = Administrator, 2 = Viewer |
| `is_active` | `boolean` not null default `true` | Accounts are never deleted (BR-14) |
| `security_stamp` | `uuid` not null | Changes on role change, deactivation and password reset, so old sessions stop working (BR-18; D-015) |
| `must_change_password` | `boolean` not null default false | Set by first-start setup and by the server `recover` command; forces a new password at the next sign-in (D-017) |
| `created_at` | `timestamptz` not null default `now()` | Technical only, not shown |

Rules enforced in the service, inside one transaction that locks the administrator rows:
- At least one active administrator always exists (BR-15).
- An administrator cannot deactivate their own account or change their own role (BR-16).

Only the minimum user data is stored: no name, email or phone (F-13).

### `categories` (F-03)
| Column | Type | Rule |
|---|---|---|
| `id` | `int` identity, PK | |
| `name_ar` | `varchar(100)` not null | Mandatory (BR-7) |
| `name_en` | `varchar(100)` not null | Mandatory (BR-7) |
| `name_ar_normalized`, `name_en_normalized` | `varchar(100)` not null, each **unique** | Trimmed, and lower-case for English, so a name cannot repeat within its language (BR-7). See design question 2 |

Deleting a category: the foreign key from `assets` is `ON DELETE RESTRICT`, and it counts deleted assets too, so a category used by any asset cannot be deleted (BR-8). The service checks first and shows a clear message. The foreign key is the safety net.

### `assets` (F-04..F-10)
| Column | Type | Rule |
|---|---|---|
| `id` | `bigint` identity, PK | Internal key, not shown |
| `asset_number` | `bigint` not null, **unique**, default `nextval('asset_number_seq')` | Assigned by the database on insert. A sequence never gives a number twice, and deleted assets keep theirs, so numbers are never reused (BR-2). Not editable |
| `name` | `varchar(100)` not null | Arabic or English, may repeat (BR-12) |
| `name_search` | `varchar(100)` not null | Search copy of `name`, normalized by BR-23 rules 1–5, 7, 8 (alef forms, final ة→ه, final ى→ي, no diacritics, no tatweel, single spaces, lower-case). Filled by the app on save from one shared normalization function, never shown (CHG-01) |
| `category_id` | `int` not null, FK → `categories` `ON DELETE RESTRICT` | BR-8 |
| `status` | `smallint` not null, check `in (1, 2, 3)` | 1 = Good, 2 = Needs maintenance, 3 = Out of service. Labels come from the language resources |
| `location` | `geography(Point, 4326)` not null | One point (A-12). Must be inside the Kingdom (BR-3, checked before save) |
| `notes` | `varchar(1000)` null | BR-12 |
| `photo_file` | `varchar(100)` null | File name in the photo store (D-012), never a full path |
| `registered_at` | `timestamptz` not null default `now()` | Set by the database, not editable (BR-13) |
| `is_deleted` | `boolean` not null default `false` | Soft delete (BR-5) |
| `deleted_at` | `timestamptz` null | Technical only |
| `is_synthetic` | `boolean` not null default `false` | Marks test data (F-14) |
| `xmin` | system column | Used by EF as a concurrency token: two administrators editing the same asset (see design question 4) |

### `kingdom_boundary` (BR-3)
| Column | Type | Rule |
|---|---|---|
| `id` | `int` PK | |
| `source` | `text` not null | Name, version and licence of the boundary data (D-001, open point 2) |
| `area` | `geography(MultiPolygon, 4326)` not null | The Kingdom's land area |
Loaded once at setup from the source in D-018: the OpenStreetMap country boundary of Saudi Arabia, including the territorial sea, from the same snapshot as the basemap. The inside-Kingdom test is `ST_Covers(area, point)`.
Loaded once at setup from the approved source. The inside-Kingdom test is `ST_Covers(area, point)`.

## 2. Indexes (for 10,000 assets within 2 s, F-14)
| Index | Why |
|---|---|
| GiST on `assets.location` | `ST_DWithin` for the 10 m check (F-07) |
| GiST on `kingdom_boundary.area` | `ST_Covers` (BR-3) |
| B-tree on `assets (category_id, status, registered_at)` **where `is_deleted = false`** | Filters (F-09) and dashboard counts (F-10) on active assets only |
| GIN trigram (`pg_trgm`) on `assets.name_search` **where `is_deleted = false`** | "Name contains the text", in Arabic or English, after the same normalization is applied to the search text (F-09, BR-23). Tested once per search word (BR-24) |
| Unique on `assets.asset_number` | Search by number (F-09) and BR-2 |

At 10,000 rows PostgreSQL could scan the table quickly anyway. The indexes keep the targets safe when the data grows (Q-25: no ceiling).

## 3. Key queries
| Need | SQL idea |
|---|---|
| Inside the Kingdom (BR-3) | `SELECT EXISTS (SELECT 1 FROM kingdom_boundary WHERE ST_Covers(area, @point))` |
| Nearby, 10 m inclusive (BR-4, F-07) | `SELECT asset_number, name, status, ST_Distance(location, @point) AS distance_m FROM assets WHERE NOT is_deleted AND category_id = @cat AND id <> @self AND ST_DWithin(location, @point, 10) ORDER BY distance_m` |
| Name search (BR-24, F-09, CHG-03) | Normalize the text (BR-23), split it on spaces, drop a leading «ال» when at least three letters remain, then one test per word: `name_search LIKE '%' \|\| @word1 \|\| '%' AND name_search LIKE '%' \|\| @word2 \|\| '%'`. `%` and `_` typed by the user are escaped. Order: `(name_search LIKE '%' \|\| @wholeText \|\| '%') DESC, registered_at DESC, asset_number DESC`. No new column or index; names need no «ال» handling, because "contains" already finds «نظم» inside «النظم» |
| Dashboard (F-10) | Three `GROUP BY` counts on active assets, with categories that have zero assets added by a left join |
| Map points (F-08) | The filtered active assets, returning only number, status and coordinates |

The distance shown in the warning comes from `ST_Distance` in SQL, never from .NET (CLAUDE.md).

## 4. Questions for the user (with recommendation)
| # | Question | Options | Recommendation |
|---|---|---|---|
| Design question 1 | Name search in Arabic: should «احمد» find «أحمد», and «مكتبه» find «مكتبة»? F-09 only says "contains". | (a) exact letters only; (b) normalize hamza forms, ta marbuta / ha, and alef maqsura / ya on both sides | **(b)**. Arabic users type these letters inconsistently, so (a) would miss real matches and hurt "ease of use". It is cheap: a normalized column plus the same trigram index. If you agree, it is an interpretation of F-09 to show the client, not new scope. |
| Design question 2 | Are English category names unique regardless of letter case ("Trees" and "trees")? | (a) case-sensitive; (b) case-insensitive | **(b)**. Two categories that differ only by case would confuse users and split the counts. |
| Design question 3 | Idle session timeout (F-13 gives no value) | 15 / 30 / 60 minutes | **30 minutes, with a warning 5 minutes before**. It balances security with an admin who fills a form on site. The NDS session-timeout component supports this. |
| Design question 4 | Two administrators edit the same asset at the same time | (a) last save wins silently; (b) the second save is refused with "This asset was changed by someone else; reload" | **(b)**. It protects "data quality", a success criterion, at almost no cost (the `xmin` token). |

## 5. Answers (user, 2026-12-13)
All four recommendations accepted:
1. Arabic name search normalizes hamza forms, ta marbuta / ha and alef maqsura / ya on both sides. **Confirmed and extended by the client on 2026-12-14 (Q-40, BR-23, CHG-01):** also diacritics, tatweel, extra spaces, English case, Arabic-Indic digits for asset number, list order and category order.
2. English category names are unique regardless of letter case.
3. Idle timeout is 30 minutes, with a warning 5 minutes before.
4. A second concurrent save of the same asset is refused with a clear "changed by someone else, reload" message.

**Changed by [CHG-03](../changes/CHG-03-relevant-search.md) (2026-12-28):** name search matches word by word and puts the closest match first (BR-24, §3). The tables and indexes are unchanged.
