# Domain questions — Arabic text and right-to-left (RTL) display

Questions a feature, design or plan should answer for anything users read or type. Rules: **BR-21** (Arabic by default on first use; switch any time; remembered on the device), **BR-22** (Arabic right-to-left, English left-to-right; every element, message and alert in both), Q-22 (names and notes kept exactly as entered), BR-13 (dates Gregorian DD/MM/YYYY), AX-1..AX-7. Decisions, not code.

## 1. Layout direction
- Does the design say the whole layout mirrors in Arabic (navigation, form order, tables, arrows), while the map itself never mirrors?
- Are fixed positions described in one direction only ("the panel on the left")? That silently decides the English layout and leaves Arabic undecided.
- Is it decided which items always read left-to-right inside Arabic: asset numbers, dates, coordinates, usernames?
- Mixed text (an English asset name on an Arabic screen, or the reverse): does the plan say it must display correctly, including next to numbers and punctuation?
- When the user switches language mid-form, is what they typed kept, or does the plan say why not?

## 2. Both languages everywhere (BR-22)
- Does the artifact cover *every* text: labels, buttons, validation and error messages, empty states, confirmations, map legend, dashboard labels, page titles, accessible names? Messages written in only one language are the most common miss.
- Category names shown in the current language (both are mandatory, BR-7); asset names and notes shown as entered.
- Fixed status wording: بحالة جيدة / Good, يحتاج إلى صيانة / Needs maintenance, خارج الخدمة / Out of service.
- Base-map place names: has anyone decided in which language they appear? (Possibly a map-provider constraint → D-xxx.)
- Messages are whole sentences per language, with placeholders for values — never built by joining translated words. Arabic changes word order, number and gender agreement (e.g. "لا توجد نتائج" vs "نتيجة واحدة" vs "٣ نتائج"), so a joined sentence is wrong in Arabic even when every word is translated.
- Lists (categories, filters) are sorted in the current language's order; a list sorted by the English name looks random in Arabic.

## 3. Numbers and dates
- Western digits (0–9) or Arabic-Indic (٠–٩) in the Arabic interface — decided? If users may type either (asset number search, dates), is it decided both are accepted?
- Dates shown as DD/MM/YYYY in both languages (BR-13)? Any other format in the artifact is a contradiction.
- Date ranges: does "to 31/12" include that whole day, in Saudi time? Decided?

## 4. Finding Arabic text
- Has a search-matching policy been decided? Without one, a search for "انارة" misses "إنارة". Typical choices: treat alef forms أ إ آ ا alike, ة/ه, ى/ي, ignore diacritics and tatweel, treat both digit styles alike, ignore English case and extra spaces.
- Is the same policy decided for **uniqueness** (category names unique per language, BR-7; usernames case-insensitive, BR-17)? Otherwise "إنارة" and "انارة" can both exist as categories.
- Is it stated that matching never changes what is stored or shown (Q-22)?
- Does "100 characters" (BR-12) mean what users see? Decided how it is counted?

## 5. Accessibility in Arabic (AX-1..AX-7)
- A font readable in Arabic at the base size (AX-1)?
- Keyboard order follows the visual right-to-left order (AX-4); focus is visible on the mirrored side (AX-5)?
- Screen readers told the language of the page and of mixed fragments?
- Zoom to 200 % in Arabic without overlapping map controls (AX-7)?

## 6. First use and memory (BR-21)
- Does the artifact say the first visit is Arabic *regardless of the browser's language*? Following the browser contradicts BR-21.
- Is the choice remembered per device, including on the sign-in page?

## Typical findings
| Finding | Type | Usual severity |
|---|---|---|
| Some messages specified in one language only | Traceability (BR-22) | Major |
| No search-matching policy for Arabic | Edge case | Major |
| Same policy not applied to uniqueness | Contradiction risk with BR-7 | Major |
| Digit style undecided | Assumption | Minor → Major if search depends on it |
| Date format differs from DD/MM/YYYY | Contradiction with BR-13 | Major |
| Layout described for left-to-right only | Assumption | Major |
| First use follows the browser language | Contradiction with BR-21 | Major |
