# TC-95 — Several names and addresses in the certificate
Criteria: F-13.AC-05 (partial) · Task: T-21 · Kind: Manual (Docker, D-023, D-042)
Languages / devices: not device-dependent

Partial: the encryption and the redirect are proved by TC-01 and TC-80.

## Steps and expected result
Each step on a new, empty `secrets` volume, unless it says otherwise.
1. Without `GEOASSETS_HOST`: the certificate names are `DNS:localhost` and `IP:127.0.0.1` (`localhost` may be there twice). The system opens by both.
2. `GEOASSETS_HOST=demo.example;192.0.2.10`: the certificate also has `DNS:demo.example` and `IP:192.0.2.10`. It is still `CA:FALSE` and for server authentication only (BUG-01).
3. A wrong entry (`https://demo.example`, `demo.example:8443`, `a b`, `*`, `0.0.0.0`): `init` ends with an error that names the entry, and the app does not start.
4. The list changes while a certificate exists: the certificate is kept (D-023), and the new list is accepted by the app.
5. Runbook 7.3: after deleting the certificate, a new one is made with the new list. The database password is kept, and the data is still there.
6. Runbook 7.4: a certificate put in the volume by hand is used and not overwritten.
7. On a Windows computer that trusts the certificate (a person does this step), the system opens by the IP address without a warning.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | d97ce73 · Ubuntu 24.04.5 (WSL), Docker 29.10.2 · steps 1 to 6. Step 3: all five wrong entries end with exit code 1 and are named. Step 5: other certificate, same database password, 10,001 assets still there | Pass | — |
| 2026-12-29 | Step 7: not run yet. A person does it, because it changes the trusted certificates of a computer | Not run yet | — |
