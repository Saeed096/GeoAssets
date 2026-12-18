# TC-08 — Missing-key check: every text exists in Arabic and English
Criteria: F-11.AC-05 (partial) · Task: T-03 · Kind: Automated (`LanguageFilesTests`, trait `TC=TC-08`)
Languages / devices: AR + EN · not device-dependent

Why partial: the check proves that every text the app has exists in both languages (BR-22, D-026). It cannot see a text written into a page without a resource key; T-17 checks every screen in both languages for that.

## Steps and expected result
Automated (`dotnet test -- --filter-trait "TC=TC-08"`). The check is `tests/GeoAssets.Tests/Infrastructure/LanguageFiles.cs`.
1. `TC08_Resource_files_have_every_key_in_Arabic_and_English`: `SharedResource.ar.resx` and `.en.resx` have the same keys and no empty text.
2. `TC08_NDS_word_files_have_every_word_in_Arabic_and_English`: `design-system/assets/i18n/ar.json` and `en.json` have the same words, except the Arabic plural forms English does not have (`zero`, `two`, `few`, `many` of a word that has `other`; 20 today).
3. `TC08_Nds_keys_in_the_resource_files_are_the_NDS_words`: each `Nds.x.y` key has exactly the text of NDS word `x.y` in the same language (D-026).
4. `TC08_The_check_fails_on_a_deliberately_missing_or_empty_key`: a key removed from English, a key added in Arabic only, an empty English text, an NDS word removed from English and an `Nds.` copy that differs from NDS each give exactly one problem naming the key.
5. `TC08_Framework_validation_messages_follow_the_language`: ASP.NET Core's model-binding messages come from the resource files: Arabic under `ar`, English under `en`.

Manual (once):
6. Delete one key (`Menu.Users`) from `SharedResource.en.resx` and run TC-08. Expected: steps 1 and 4 fail with "'Menu.Users' is in Arabic only". Put the key back: all pass.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-18 | 9cbc4bd + T-03 working tree · steps 1–5, `dotnet test` (63 of 63 pass); 77 keys in each resource file, 450 / 430 NDS words | Pass | — |
| 2026-12-18 | 9cbc4bd + T-03 working tree · step 6: with `Menu.Users` removed, 2 tests failed with "'Menu.Users' is in Arabic only"; restored, 5 of 5 pass | Pass | — |
