# TC-49 — A full registration in the browser
Criteria: F-04.AC-08, F-04.AC-14 (partial), F-04.AC-17 (partial), F-04.AC-18, F-04.AC-19, F-04.AC-20, F-04.AC-21, F-04.AC-23 (partial) · Task: T-12 · Kind: Manual
Languages / devices: AR + EN · computer (1280 × 800), 200 % zoom (640 × 400 CSS px), phone (375 × 812, emulated)

Why partial: the dashboard counts come with T-16. A real phone, real browser zoom and a screen reader are checked by a person in T-18.

## Steps and expected result
In a separate Docker project with the 10,000 synthetic assets.
1. Keyboard only, in Arabic and in English: from the button of the asset list, fill the name, category and status, move and zoom the map, place the location, move it and place it again, choose a photo, write notes and save. The focus is always visible. The page of the asset shows the number, the date, the photo and the notes.
2. The location has a clear marker. It is neutral until a status is chosen, then it has the colour and sign of the status.
3. Saving an empty form is stopped. Each of the four mandatory fields has a message that names it and says what to do. The focus goes to the first one. A name of spaces only counts as empty.
4. A place outside the Kingdom shows the alert at once and stops the save. A new place inside removes the alert and the message.
5. A PDF and a JPG over 5 MB are refused with the allowed types and size, and stop the save until they are removed.
6. A file with a photo's name but other content is refused by the server. Everything else that was entered is still there.
7. When the live check cannot answer, the page says that the save will check, and the save works.
8. A language switch in the middle keeps the name, category, status and location, and asks for the photo again.
9. On the phone size: tap to place, the centre button, a photo and the save work. Nothing scrolls sideways at 375 × 812 and 640 × 400.
10. A viewer sees no button and gets "access denied" at `/assets/new`.
11. The browser asks no other site for anything. The console has no error, and the container log has no password and no unexpected warning.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | a02c3b2 + T-12 working tree, first version · step 11: choosing a category filled the console with errors (an endless loop in the script). Step 3: the messages did not name the field. Step 4: "pick the location" stayed after a place was picked. All fixed before the task was finished, so no BUG file | Fail | — |
| 2026-12-29 | a02c3b2 + T-12 working tree · steps 1–11, by Claude, in Edge driven by a script (key presses, touch and sizes emulated; the file window of the system was answered by the script). Step 1 in both languages, steps 2–6 in Arabic, step 7 in English | Pass | — |
| — | Still to do by a person: a real phone with its camera or photos, real 200 % zoom and a screen reader. Planned in T-18 | — | — |
