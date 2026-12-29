// Two things NDS leaves out for keyboard users, on every page of a signed-in user (T-18; F-12.AC-06, AC-07).
"use strict";

// BUG-14: closes the user menu, and on a phone the drawer around it, when the focus leaves it.
// NDS closes them by Escape or a click outside only, so the focus went on behind the dark layer.
document.addEventListener("focusin", ({ target }) => {
  const nav = document.getElementById("nds-main-nav");
  const menu = document.getElementById("nav-user");
  if (!nav || !menu) return; // a page without the full header
  if (!menu.contains(target) && menu.querySelector("[aria-expanded='true']")) NDS.MainNav.closeMenus();
  if (!nav.contains(target) && nav.querySelector(".nds-nav-toggler [aria-expanded='true']")) NDS.MainNav.close();
});

// BUG-16: the text of a dialog that scrolls on a low screen is a Tab stop with the name of the dialog, so the arrow keys scroll it in every browser.
{
  const NAMES = ["aria-labelledby", "aria-label"];
  const markScrolling = () => {
    for (const content of document.querySelectorAll("dialog[open] > .nds-card-content")) {
      const scrolls = content.scrollHeight > content.clientHeight + 1;
      NDS.setScrollStop(content, scrolls);
      if (!scrolls) content.removeAttribute("role");
      else content.setAttribute("role", "group");
      for (const name of NAMES) {
        const value = scrolls && content.parentElement.getAttribute(name);
        if (value) content.setAttribute(name, value);
        else content.removeAttribute(name);
      }
    }
  };
  document.addEventListener("nds:modal:opened", markScrolling);
  window.addEventListener("resize", markScrolling);
}
