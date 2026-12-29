# TC-26 — The users list and the create and edit forms
Criteria: F-02.AC-01, F-02.AC-02, F-02.AC-03, F-02.AC-04, F-02.AC-10, F-02.AC-12, F-02.AC-15 · Task: T-08 · Kind: Automated (`UserPagesTests`, trait `TC=TC-26`)
Languages / devices: AR + EN · not device-dependent

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-26"`; Docker must be running).
1. The list shows the username, the role and the state as text. No password hash is in the page.
2. The table rows and the new-user form have the same structure as `users.html` and `user-form.html`. The edit form has no password field.
3. With 52 accounts there are three pages of at most 25, and every account appears once. A page number that does not exist shows the nearest page.
4. A new account of either role is active and can sign in at once. The success message shows once.
5. A username that exists in any letter case is refused next to the field, on create and on edit. Changing only the letter case of the same account's name is allowed.
6. Six simultaneous requests for one name give one account and a clear message, not an error page.
7. Each wrong or missing value is explained next to its field, and nothing is saved.
8. The name, the role and the state can be edited. A new name reaches the user's open session at the next request.
9. An account that does not exist gives 404.
10. After the switch, the three pages and the validation messages have no Arabic text and no missing key.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | 9123d10 + T-08 working tree · all steps; full suite, 270 of 270 pass | Pass | — |
