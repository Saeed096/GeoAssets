# TC-01 — HTTPS only, and the app starts on a migrated PostGIS database
Criteria: F-13.AC-05 · Task: T-01 · Kind: Automated (`HttpsAndDatabaseStartupTests`, trait `TC=TC-01`) + one manual Docker check
Languages / devices: not language-dependent (transport); the empty page is Arabic first (`lang="ar" dir="rtl"`), checked in step 2

## Steps and expected result
Automated (`dotnet test`, real PostGIS through Testcontainers, D-021):
1. `TC01_Http_request_is_redirected_to_https`: a request to `http://localhost/` gets **307** with `Location: https://localhost/`.
2. `TC01_Https_request_serves_the_arabic_first_sign_in_page`: `https://localhost/sign-in` (the home page needs sign-in since T-07) returns **200** and an `<html lang="ar" dir="rtl"` start tag (T-02 added one more attribute after these two).
3. `TC01_App_starts_on_a_migrated_postgis_database`: `/health`, opened by a signed-in user since T-07, returns `Healthy`; the `InitialPostGis` migration is applied; the `postgis` extension (3.x) is installed.
4. `TC01_Test_database_image_matches_the_compose_file`: the test PostGIS image equals the `db` image in `deploy/docker-compose.yml`.

Manual (Docker, D-023):
5. On a machine with Docker only: `docker compose -f deploy/docker-compose.yml up -d --build`. Expected: `init` exits 0, `db` healthy, `app` running.
6. `curl -I http://localhost:8080/` → 307 to `https://localhost:8443/`; `curl -k https://localhost:8443/sign-in` → 200; `/health` → `Healthy` in a signed-in browser (T-07).
7. Certificate is for this server only ([BUG-01](BUG-01-self-signed-certificate-is-a-ca.md)): `docker cp geoassets-app-1:/run/geoassets-secrets/tls.crt .` then `openssl x509 -in tls.crt -noout -ext basicConstraints,extendedKeyUsage`. Expected: `CA:FALSE` (critical) and `TLS Web Server Authentication` only.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-18 | 7adc820 + T-01 working tree · steps 1–4, `dotnet test` on Windows 11 + Docker Desktop 28.5 | Pass | — |
| 2026-12-18 | 7adc820 + T-01 working tree · steps 5–6, Docker Desktop (Linux engine); HTTP on 8081 because 8080 was taken on this machine (`HTTP_PORT=8081`) | Pass | — |
| 2026-12-18 | 7adc820 + T-01 working tree · steps 5–6 on a clean Linux Docker host (`docker:dind`, Alpine, no images or cache; only the files git would commit), default ports 8080/8443; build from nothing 5 min 20 s | Pass | — |
| 2026-12-18 | 246c9f3 + T-02 working tree · steps 1–4 after the T-02 layout shell (`dotnet test`, 36 of 36) | Pass | — |
| 2026-12-18 | 9cbc4bd, certificate made before the fix · step 7 | Fail: `CA:TRUE`, no key-usage limits | [BUG-01](BUG-01-self-signed-certificate-is-a-ca.md) |
| 2026-12-18 | 9cbc4bd + BUG-01 fix · steps 5–7, Docker Desktop, HTTP on 8081; `init` regenerated the certificate (password kept) | Pass: End Entity (critical), Server Authentication only; 307 → 8443, 200, `Healthy` | [BUG-01](BUG-01-self-signed-certificate-is-a-ca.md) |
| 2026-12-28 | 00c3840 + T-07 working tree · automated steps after real sign-in (215 of 215 pass) | Pass | — |
