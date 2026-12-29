# TC-19 — Sign-in and sign-out
Criteria: F-01.AC-02, F-01.AC-03, F-01.AC-04, F-01.AC-05, F-01.AC-14, F-13.AC-01 (partial), F-13.AC-03 · Task: T-07 · Kind: Automated (`SignInTests`, trait `TC=TC-19`)
Languages / devices: AR + EN · not device-dependent

Why partial: F-13.AC-01 also covers the passwords an administrator sets (T-08).

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-19"`; Docker must be running).
1. The username matches in any letter case. The password is case-sensitive.
2. A wrong username, a wrong password, and a deactivated account with a wrong password all give the same message.
3. A deactivated user with the right password sees the "account is deactivated" message.
4. Empty fields get a message each. The form, its texts and its errors exist in both languages.
5. After sign-in the user reaches the page they asked for. An address of another site is ignored.
6. A signed-in user who opens the sign-in page goes to the home page. A form left open in another tab reloads instead of failing.
7. Sign-out is a form post. It ends the session and keeps the language.
8. After 5 failures in 5 minutes the username is limited, also for the right password. Other usernames are not. 30 failures limit an address. The limit ends by itself, and simultaneous guesses do not pass it.
9. An older, weaker password hash is replaced at sign-in.
10. In Development the form also opens over plain HTTP on localhost. Everywhere else its cookies are HTTPS only.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 00c3840 + T-07 working tree · all steps; full suite, 215 of 215 pass | Pass | — |
