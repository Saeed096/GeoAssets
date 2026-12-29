# TC-25 — Sign-in, forced change and session warning in the browser, and the setup in Docker
Criteria: F-01.AC-13, F-01.AC-15, F-01.AC-16, F-01.AC-17, F-01.AC-18 (partial), F-13.AC-04, F-13.AC-12 · Task: T-07 · Kind: Manual
Languages / devices: AR + EN · computer (1280 × 800), 200 % zoom (640 × 400 CSS px), phone (375 × 812, emulated)

Why partial: a real phone, real browser zoom, contrast and a screen reader are checked by a person in T-18.

## Steps and expected result
In a separate Docker project, with `Session__IdleTimeout=00:02:00` and `Session__WarnBefore=00:01:00` for steps 5 and 6. Steps 1–7 use the keyboard only.
1. The first visit to `/sign-in` is Arabic. Tab goes through skip link, language, username, password, show password, sign in. The focus is always visible.
2. The show-password button shows and hides the password. Its name changes with it.
3. A wrong password shows the general message above the fields. Switching to English keeps the username and clears the password.
4. With a one-time password, the new-password page opens, also when another address is typed. The two rules turn red when they are broken. Saving opens the home page.
5. The warning opens with a countdown, in the page language. Tab and Enter on "Stay signed in" close it and renew the session.
6. Without an answer, the session-ended page opens. `/` then asks for sign-in.
7. On the phone size a viewer opens the menu, then the user menu, and signs out. The sign-in page opens in the same language.
8. At 640 × 400 and 375 × 812 no page scrolls sideways.
9. Docker, empty volumes, setup file in `deploy/secrets/`: one administrator is created, and the password must be changed.
10. After `up --force-recreate` without the setup file, the app starts and the open session still works.
11. `recover` through `docker compose exec` works. The password appears on the terminal only, and the recovery line is in the container log. `docker compose run app recover` is refused.
12. No password used in the check is in the container log.
13. With the database stopped, pages show the general error page without details.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-28 | 00c3840 + T-07 working tree · steps 1–8, Claude desktop app's built-in browser (Chromium), key presses sent by Claude, emulated sizes. Steps 1, 5, 6 in both languages; steps 3 and 4 partly in each; step 7 in Arabic | Pass | — |
| 2026-12-28 | 00c3840 + T-07 working tree · steps 9–13, Docker Desktop, separate project, removed afterwards. Step 13 is right but slow, see the [T-07 notes](../05-implementation/T-07-sign-in-and-access-control.md) | Pass | — |
| — | Still to do by a person: a real phone, real 200 % zoom, and a screen reader. Planned in T-18 | — | — |
