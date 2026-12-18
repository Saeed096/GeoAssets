# Draft — Search and filter behaviour (for F-09)
Status: Draft
Related: F-09, F-11, BR-11, BR-13, BR-21, BR-22

## 1. Search by name
The search box finds assets whose name contains the typed text. Matching ignores upper and lower case.

## 2. Search by asset number
The asset-number box accepts the digits 0–9 only; any other character is rejected as you type.

## 3. Date filter
Dates are shown and entered as DD/MM/YYYY in both languages. Results include assets registered from the "from" date up to, but not including, the "to" date.

## 4. Category filter
The category list is sorted alphabetically by the English category name, so the order is the same in both languages.

## 5. Messages
All messages exist in Arabic and English in the translation file. The empty-result message is built from translated words: the word for "No", then the number of filters applied, then the word for "results".

## 6. Layout
The search panel sits at the start side of the map: on the right in Arabic, on the left in English. The "clear filters" button shows a left-pointing arrow icon.
