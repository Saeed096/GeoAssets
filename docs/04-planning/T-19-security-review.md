# T-19 — Security good-practice review
Status: Done (2026-12-29), with 1 open bug (BUG-24, Minor) · Notes: [T-19 implementation](../05-implementation/T-19-security-review.md) · Tests: TC-77 to TC-82
Features: F-13
Decisions: D-012, D-013 → D-017, D-015, D-016, D-018 (ODbL reading)
Size: S · Week 6 · Depends on: T-07..T-16

## What
Review the finished system against every F-13 criterion and record the result:
- server-side permission on every page and endpoint;
- antiforgery on every POST;
- upload checks;
- error pages that reveal nothing;
- security headers;
- no secrets in git or logs;
- the logs' content and minimum personal data;
- TLS.

## Recommended approach and why
- **Approach.** A checklist review built from F-13, plus an automated test that calls every admin page and endpoint as a viewer and as an unsigned user and expects a refusal.
- **Why it suits the business.**
  - The client asked for good practice now, so that formal compliance later (ECC, go-live considerations) is not blocked.
  - The automated refusal test protects against a future page added without a policy.
- **Rejected alternative.** An external penetration test. That is valuable before go-live, but beyond a POC with synthetic data.

## Done when
- [x] Every F-13 criterion is checked, with evidence, in the phase 06 records. All pass; AC-04 after the fix of BUG-21.
- [x] The all-endpoints refusal test passes (TC-77).
- [x] Findings are raised as BUG-xx: BUG-20 to BUG-24; BUG-20 to BUG-23 are fixed.
