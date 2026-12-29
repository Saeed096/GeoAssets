// The page links of the asset list (BUG-13; F-12.AC-08): when the open page is behind the "…" button, NDS shows its number there
// but names the button "More pages" only. This puts the number into the name and marks the button as the open page.
"use strict";
(() => {
  const nav = document.querySelector(".nds-pagination[data-total-pages]");
  if (!nav) return;
  const mark = () => {
    const button = nav.querySelector(".nds-pagination-ellipsis .nds-dropmenu-trigger");
    const number = button?.querySelector(".nds-label").textContent.trim();
    const name = button?.getAttribute("aria-label");
    if (!number || name.startsWith(number)) return;
    button.setAttribute("aria-label", `${number} - ${name}`);
    button.setAttribute("aria-current", "page");
  };
  // NDS builds the links after the page is shown, and writes the name again when its texts arrive.
  new MutationObserver(mark).observe(nav, { childList: true, subtree: true, attributeFilter: ["aria-label"] });
  mark();
})();
