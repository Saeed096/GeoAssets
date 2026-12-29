// Language switch helper (T-03; D-014; F-11.AC-02).
// Before the switch posts to /language, save the page's unsaved form values and scroll position in
// session storage; after the reload of the same address, put them back once, then forget them.
// Never saved: passwords, hidden fields (antiforgery tokens, ids) without data-keep-on-switch="on", files, buttons,
// and any field or form marked data-keep-on-switch="off". Session storage stays in this tab and is cleared when the tab closes.
(() => {
  "use strict";
  const KEY = "geoassets:language-switch";
  const SKIPPED_TYPES = new Set(["password", "hidden", "file", "submit", "button", "reset", "image"]);

  const here = () => location.pathname + location.search;

  const fieldsOf = (form) =>
    [...form.elements].filter((el) =>
      el.name &&
      !el.disabled &&
      (!SKIPPED_TYPES.has(el.type) || (el.type === "hidden" && el.dataset.keepOnSwitch === "on")) &&
      el.closest("[data-keep-on-switch='off']") === null &&
      (el instanceof HTMLInputElement || el instanceof HTMLTextAreaElement || el instanceof HTMLSelectElement));

  // A form is found again by its id, or by its position among the page's forms.
  const formKey = (form, index) => (form.id ? "#" + form.id : "@" + index);

  const save = (languageForm) => {
    const forms = {};
    [...document.forms].forEach((form, index) => {
      if (form === languageForm) return;
      const values = fieldsOf(form).map((el) => {
        if (el.type === "checkbox" || el.type === "radio") return { name: el.name, value: el.value, checked: el.checked };
        if (el instanceof HTMLSelectElement && el.multiple) return { name: el.name, selected: [...el.selectedOptions].map((o) => o.value) };
        return { name: el.name, value: el.value };
      });
      if (values.length) forms[formKey(form, index)] = values;
    });
    try {
      sessionStorage.setItem(KEY, JSON.stringify({ address: here(), scrollY: window.scrollY, forms }));
    } catch {
      // Storage full or disabled: switch anyway, without the values.
    }
  };

  const restore = () => {
    let saved;
    try {
      saved = JSON.parse(sessionStorage.getItem(KEY) || "null");
      sessionStorage.removeItem(KEY);
    } catch {
      return;
    }
    if (!saved || saved.address !== here()) return;

    [...document.forms].forEach((form, index) => {
      const values = saved.forms[formKey(form, index)];
      if (!values) return;
      const fields = fieldsOf(form);
      // Fields with the same name (radio groups, repeated names) are matched in order.
      const used = new Set();
      values.forEach((v) => {
        const el = fields.find((f) =>
          !used.has(f) && f.name === v.name &&
          ((f.type === "checkbox" || f.type === "radio") ? f.value === v.value : true));
        if (!el) return;
        used.add(el);
        if ("checked" in v) el.checked = v.checked;
        else if (v.selected) [...el.options].forEach((o) => { o.selected = v.selected.includes(o.value); });
        else el.value = v.value;
        // Let NDS components (custom select, counters, validation) update their own view.
        el.dispatchEvent(new Event("input", { bubbles: true }));
        el.dispatchEvent(new Event("change", { bubbles: true }));
      });
    });
    if (typeof saved.scrollY === "number") window.scrollTo(0, saved.scrollY);
  };

  document.addEventListener("submit", (event) => {
    const form = event.target;
    if (!(form instanceof HTMLFormElement) || form.id !== "language-form") return;
    // Keep the #fragment too: the server only sees the path and the query.
    const returnUrl = form.elements.namedItem("returnUrl");
    if (returnUrl && location.hash) returnUrl.value = here() + location.hash;
    save(form);
  });

  if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", restore);
  else restore();
})();
