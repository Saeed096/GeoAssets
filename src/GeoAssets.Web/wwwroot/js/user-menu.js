// Closes the user menu, and on a phone the drawer around it, when the keyboard leaves it (BUG-14; F-12.AC-07).
// NDS closes them by Escape or a click outside only, so the focus went on behind the dark layer.
"use strict";
document.addEventListener("focusin", ({ target }) => {
  const nav = document.getElementById("nds-main-nav");
  const menu = document.getElementById("nav-user");
  if (!nav || !menu) return; // a page without the full header
  if (!menu.contains(target) && menu.querySelector("[aria-expanded='true']")) NDS.MainNav.closeMenus();
  if (!nav.contains(target) && nav.querySelector(".nds-nav-toggler [aria-expanded='true']")) NDS.MainNav.close();
});
