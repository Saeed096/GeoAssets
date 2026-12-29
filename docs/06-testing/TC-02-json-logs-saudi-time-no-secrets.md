# TC-02 — Logs are JSON lines in Saudi time and contain no password
Criteria: F-13.AC-08 (partial), F-13.AC-01 (partial) · Task: T-01 · Kind: Automated (`StructuredLoggingTests`, trait `TC=TC-02`) + one manual Docker check
Languages / devices: Arabic log text stays readable (checked in step 1)

**Partial:** T-01 proves the log format, the Saudi time and that the database password never reaches the logs. The security events of F-13.AC-08 (sign-in success and failure, refused actions) and user passwords (F-13.AC-01) are in TC-24 (T-07).

## Steps and expected result
Automated (`dotnet test`, D-021, D-022):
1. `TC02_Log_line_is_json_with_saudi_time`: a log written at 09:00 UTC is one JSON line with `"time":"2026-12-18T12:00:00.000+03:00"`, level, category, event and the structured fields; Arabic text is kept as is.
2. `TC02_App_logs_are_json_in_saudi_time_and_never_contain_the_database_password`: the real app starts on an empty database, serves a page, a missing page and `/health`. Every log line is valid JSON with a `+03:00` time; the migration event is logged; **no line is at Error level**; **no line contains the database password**.

Manual (Docker):
3. After `docker compose up`, read the password from the secrets volume and search for it in `docker compose logs` and in `docker inspect` of `app` and `db`. Expected: not found. Every `app` log line starts with `{` and has a `+03:00` time.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-18 | 7adc820 + T-01 working tree · steps 1–2, `dotnet test` | Pass | — |
| 2026-12-18 | 7adc820 + T-01 working tree · step 3, Docker Desktop: password (40 chars) found 0 times in logs and in inspect; 0 non-JSON app lines | Pass | — |
| 2026-12-18 | 7adc820 + T-01 working tree · step 3 on the clean Linux Docker host: password 0 times in logs and inspect; 0 non-JSON and 0 Error app lines | Pass | — |
| 2026-12-28 | 00c3840 + T-07 working tree · automated steps after real sign-in (215 of 215 pass) | Pass | — |
