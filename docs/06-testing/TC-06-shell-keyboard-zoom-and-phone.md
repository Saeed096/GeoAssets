# TC-06 — Layout shell: keyboard only, visible focus, 200 % zoom and phone size
Criteria: F-12.AC-01 (partial), F-12.AC-06 (partial), F-12.AC-07 (partial), F-12.AC-09 (partial), F-11.AC-09 (partial) · Task: T-02 · Kind: Manual
Languages / devices: AR + EN · computer (1280 × 800), 200 % zoom (640 × 400 CSS px), phone portrait (375 × 812) and landscape (812 × 375)

Why partial: these criteria cover every screen and function; T-02 checks the shell (header, menus, skip link) and the NDS modal and tabs on the development check page. T-18 repeats this for every screen, on a real phone.

## Steps and expected result
Run the app in Development as an administrator (`ASPNETCORE_ENVIRONMENT=Development`, `DevelopmentShell__Role=admin`, see the T-02 notes). Use the keyboard only.
1. Skip link: on `/`, the first Tab shows "انتقل إلى المحتوى الرئيسي" with a visible outline; Enter moves to `#main-content`; on `/dev/nds-check` the next Tab lands on the first control in the content.
2. User menu (computer): Tab to the user button, Enter opens the menu (`aria-expanded="true"`), Tab reaches "تسجيل الخروج" with a visible outline, Escape closes it and focus returns to the button.
3. Modal (`/dev/nds-check`): Enter on "فتح النافذة" opens the dialog with focus on its close button; Tab cycles inside the dialog only; Escape closes it and focus returns to "فتح النافذة".
4. Tabs (`/dev/nds-check`): on the first tab, the arrow key towards the next tab (Left in Arabic) moves focus to the next tab.
5. Phone portrait 375 × 812: no horizontal scroll; the menu button "فتح/إغلاق قائمة التنقل" is shown; Enter opens the navigation drawer with the language switch and the user menu; Tab reaches "English" with a visible outline; Escape closes it and returns focus to the button. The side-menu button "أقسام النظام" opens the side menu with all five sections.
6. 200 % zoom (1280 × 800 at 200 % = 640 × 400 CSS px) and phone landscape 812 × 375, Arabic and English: no horizontal scroll; the menu button, the side-menu button, the heading and the skip link are present and usable.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-18 | 246c9f3 + T-02 working tree · Claude desktop app's built-in browser (Chromium) with emulated sizes; keyboard events sent by Claude. Steps 1–6 as expected. Step 3: when keys are sent faster than the dialog's opening animation, the first Tab can leave the dialog; once open, focus stays inside (4 Tabs: close → delete → cancel → close). Step 6: page width equals the viewport in every case (scrollWidth 640 / 640; 797 / 812 with the scroll bar). | Pass | — |
| — | Still to do by a person: a real phone (portrait and landscape) and real browser zoom to 200 % on a computer. Planned in T-18. | — | — |
