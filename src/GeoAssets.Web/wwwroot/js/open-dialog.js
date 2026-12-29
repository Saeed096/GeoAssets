// Opens the dialog that the server marked: a form with its own address (T-09), or one that was refused, with the reason inside (T-08).
// With data-closed-address, closing it also by Escape or outside it leads to that page, so the address never stays on a closed form.
"use strict";
(() => {
  const dialog = document.querySelector("dialog[data-open-on-load]");
  const address = dialog.dataset.closedAddress;
  if (address) dialog.addEventListener("nds:modal:closed", () => location.replace(address));
  NDS.Modal.open(dialog);
})();
