# GeoAssets — Demo script and dress rehearsal
العربية: [rehearsal-ar.md](rehearsal-ar.md) · Task T-21 · Version of 2026-12-29

This script covers F-01 to F-14 as one story. Do all of it once in Arabic and once in English before the demo. The results are recorded in TC-97.

## Before the demo
| ✓ | Step |
|---|---|
| ☐ | The system runs, and the synthetic data is freshly loaded (runbook, section 11.1) |
| ☐ | Two accounts are ready: an administrator, and a viewer named `demo-viewer`, created by the administrator |
| ☐ | Two windows: a normal one for the administrator and a private one for the viewer. Both in the same language |
| ☐ | The certificate is trusted on the demo computer, or the warning was accepted beforehand |
| ☐ | The laptop is plugged in, and sleep is switched off during the demo |
| ☐ | The network of the room was measured: at least 10 Mbit/s |
| ☐ | Two JPG photos on the computer, smaller than 1 MB, without people or real data |
| ☐ | A terminal is open in the `deploy` folder, for the log step |
| ☐ | If a phone is used: on the same network, with the warning accepted beforehand |

## Steps
| # | Feature | What you do | What must appear |
|---|---|---|---|
| 1 | F-01 | Open the address `/assets` without signing in. Then enter a wrong password | The sign-in page. A general message that does not say which field is wrong |
| 2 | F-11 | On the sign-in page switch the language, then switch back | Language and direction change, and the typed username stays |
| 3 | F-01 | Sign in as the administrator in the first window and as `demo-viewer` in the second | The dashboard opens. The viewer has no "Register asset", "Categories" or "Users" |
| 4 | F-01 | In the viewer's window open the address `/users` | "You do not have permission to open this page" |
| 5 | F-10 | Show the dashboard | The total is 10,000, with a count for each status and each category |
| 6 | F-09 | In "Assets" search for `riyadh nakheel`, then `المدرسه الابتدائيه`, then the number `100` | Names with both words, in any order. Then «المدرسة الابتدائية», although the last letter is typed differently. Then asset 100 first |
| 7 | F-09 | Filter by the status "Out of service" and the category "Fountains", then "Clear all filters" | The count falls in the list and on the map together, then returns to all |
| 8 | F-08 | On the map select a group, then the marker of an asset. Then "Show on the map" | The map zooms in. Each status has its own shape and colour. The details open, then the asset is shown inside a ring |
| 9 | F-03 | Add the category «مظلات» / "Shelters", rename it, then delete it. Then try to delete "Fountains" | A message after each step. "Fountains" is refused, because assets use it |
| 10 | F-04 | "Register asset": save the empty form | The missing fields are named |
| 11 | F-04 | Name "Public bench - demo", category "Public benches", status "Needs maintenance", and a photo. Click a place outside the Kingdom first, then one inside, and save | A message that the location is outside the Kingdom. Then the asset is saved, with a number and a date from the system |
| 12 | F-05 | Edit the asset: status "Good", and replace the photo | The new values are shown. The number and the date do not change |
| 13 | F-07 | Search for `اختبار المسافة`. Edit «مقعد اختبار المسافة 9.9 م - أ»: category "Trees", and save. Then set it back to "Public benches" and save | First no warning, because the category is different. Then a warning that lists the near asset at 9.9 m. Choose "Save anyway" |
| 14 | F-06 | Delete "Public bench - demo", then open its old address | A dialog with the number and the name. Then "This asset was not found", and the total is 10,000 again |
| 15 | F-02 | In "Users" deactivate `demo-viewer`, then click any link in that window. Then reactivate the account | The viewer is signed out at once, and cannot sign in until reactivated |
| 16 | F-02 | Look at the row of your own account | You cannot deactivate yourself |
| 17 | F-12 | In "Assets" open an asset with Tab and Enter only. Then zoom the page to 200% | The focus is always clear, and no content is lost |
| 18 | F-12 | On a phone: open the assets and move the map with two fingers | The page does not move sideways |
| 19 | F-13 | In a new private window enter the name `demo-limit` with a wrong password 6 times. Use a new name in each rehearsal, because the block lasts up to 5 minutes | "Too many failed attempts" |
| 20 | F-13 | Run `docker compose logs app --since 1h \| grep GeoAssets.Security \| tail` | Sign-ins, refusals and account changes, in Saudi time and without passwords |
| 21 | F-14 | Reload the dashboard and the assets, and run a search | Pages within 3 seconds and search within 2 seconds, with 10,000 assets. The measured results are in T-20 |
| 22 | F-11 | Switch to the other language and open the dashboard, the assets and one asset | The direction changes. Category names follow the language, and asset names stay as typed |

When you explain the map, name the source of the boundary, the difference at sea and the place names: [demo notes](demo-notes-en.md), section 3.

## If something goes wrong in the demo
- **The map is slow or incomplete:** go on from the list, which shows the same result.
- **The network fails:** show the system on the machine itself, at `https://127.0.0.1:8443`.
- **The machine got a new address:** runbook, section 7.3.

## After the demo
Load the data again (section 11.1). Remove the certificate from the devices that trusted it. Write the client's wishes as new proposals.
