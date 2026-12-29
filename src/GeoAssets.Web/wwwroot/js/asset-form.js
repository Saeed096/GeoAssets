// The form of an asset, to register (T-12, T-13; F-04, F-07) or edit it (T-14; F-05): picks the location, checks it live, warns about assets nearby and holds the photo.
// The server checks everything again on save.
import { addPins, openMap } from "/js/map.js";

const byId = (id) => document.getElementById(id);
const form = byId("asset-form");
const [lat, lng, category] = ["lat", "lng", "category"].map((name) => form.elements[name]);

// ----- Name: NDS says only "This field is required". -----
const name = byId("asset-name");
const nameField = name.closest(".nds-form-container");
const checkName = () => name.setCustomValidity(name.value.trim() ? "" : nameField.dataset.errorMessage);
name.required = false; // the browser's own "required" would win over our text; aria-required stays
name.addEventListener("input", checkName);
checkName();
NDS.validation.addRule("[data-name-field]", () => {
  checkName();
  return { valid: name.validity.valid, message: name.validationMessage, focus: name };
}, { owns: (field) => field === nameField });

// ----- Location -----
const state = byId("location-state");
const outside = byId("location-outside");
const none = state.textContent;
let inside = null; // true, false, or null when it is not known
let nearby = []; // active assets of the chosen category within 10 m
let checks = 0;

// Editing: only a new location or category is a reason to look for assets nearby (F-07.AC-02). A new asset has no saved values.
const saved = form.dataset;
const isNew = () => !saved.number || category.value !== saved.category
  || Number(lat.value) !== Number(saved.lat) || Number(lng.value) !== Number(saved.lng); // numbers: 21.42027 and 21.420270 are one place

const place = () => (lat.value && lng.value ? [Number(lat.value), Number(lng.value)] : null);
const hasPlace = place();
const map = openMap(hasPlace ? { center: hasPlace.toReversed(), zoom: 15 } : undefined);

const drawPin = () => {
  const at = place();
  // The pin has the colour and sign of the chosen status; before a status is chosen it is neutral (0).
  map?.getSource("asset")?.setData({
    type: "FeatureCollection",
    features: at ? [{ type: "Feature", geometry: { type: "Point", coordinates: at.toReversed() }, properties: { s: Number(form.elements.status.value || 0) } }] : [],
  });
};

const ask = async ([y, x]) => {
  try {
    const response = await fetch("/api/assets/check-location", {
      method: "POST",
      headers: { "Content-Type": "application/json", RequestVerificationToken: form.elements.__RequestVerificationToken.value },
      body: JSON.stringify({ lat: y, lng: x, categoryId: (isNew() && Number(category.value)) || null, assetNumber: Number(saved.number) || null }),
      signal: AbortSignal.timeout(10_000),
    });
    return response.ok ? await response.json() : null;
  } catch {
    return null;
  }
};

// The rows of the nearby warning, in the dialog and under the map. The server drew a row for each status, with its colour, icon and text.
const fillNearby = (part) => {
  part.querySelector("[data-nearby-table] tbody").replaceChildren(...nearby.map((asset) => {
    const row = byId("nearby-rows").content.querySelector(`tr[data-status="${asset.status}"]`).cloneNode(true);
    const [number, title, , distance] = row.cells;
    number.textContent = asset.number;
    title.firstElementChild.textContent = asset.name;
    distance.textContent = distance.textContent.replace("0", asset.distanceM);
    return row;
  }));
};

const check = async () => {
  const at = place();
  const mine = ++checks;
  [inside, nearby] = [null, []];
  const answer = at && (await ask(at));
  if (mine !== checks) return; // the location or the category changed while the server answered
  inside = answer?.insideKingdom ?? null;
  nearby = (inside && answer.nearby) || [];
  const text = !at ? none : state.dataset[inside === null ? "unchecked" : inside ? "inside" : "outside"];
  state.textContent = text.replace("{0}", at?.[0].toFixed(5)).replace("{1}", at?.[1].toFixed(5));
  outside.hidden = inside !== false;
  fillNearby(byId("nearby-live"));
  byId("nearby-live").hidden = !nearby.length;
  byId("asset-location-error")?.closest(".nds-feedback").remove(); // what the save said about the earlier location
  NDS.Form.clearStatus(byId("asset-location"));
};

const pick = ({ lat: y, lng: x }) => {
  lat.value = y.toFixed(6); // about 0.1 m
  lng.value = x.toFixed(6);
  drawPin();
  check();
};

map?.getCanvas().setAttribute("aria-describedby", "location-hint");
map?.on("style.load", () => {
  map.addSource("asset", { type: "geojson", data: { type: "FeatureCollection", features: [] } });
  addPins(map, "asset");
  drawPin();
});
map?.on("click", (event) => pick(event.lngLat.wrap()));
byId("map-place").addEventListener("click", () => map && pick(map.getCenter().wrap()));
form.addEventListener("change", (event) => event.target.name === "status" && drawPin());

NDS.validation.addRule("#asset-location", () => {
  const message = !place() ? state.dataset.missing : inside === false ? state.dataset.move : "";
  return { valid: !message, message, empty: !place(), focus: byId("map-place") };
});

// ----- Photo -----
const photo = document.querySelector(".nds-upload");
const photoInput = byId("asset-photo");
const photoFlag = byId("photo-was-chosen");
const photoAgain = byId("photo-again");
const chosen = () => window.NDS.Upload?.getInstance(photo)?.getAllFiles() ?? [];

photo.addEventListener("nds:upload:invalid", ({ detail }) => {
  for (const { fileData } of detail.errors) NDS.Upload.getInstance(photo).setFileStatus(fileData.id, "error", { error: photo.dataset.refused });
});
// Editing: the photo of the asset has its own row, until another one is chosen or it is removed.
const current = byId("photo-current");
const { removePhoto } = form.elements;
const showCurrent = () => {
  if (!current) return;
  const replaced = chosen().some((file) => file.status !== "error");
  current.hidden = replaced || removePhoto.value === "true";
  byId("photo-removed").hidden = replaced || removePhoto.value !== "true";
};
const setRemoved = (removed) => {
  removePhoto.value = removed ? "true" : "";
  showCurrent();
  byId(removed ? "photo-keep" : "photo-remove").focus(); // the pressed button is hidden now
};
byId("photo-remove")?.addEventListener("click", () => setRemoved(true));
byId("photo-keep")?.addEventListener("click", () => setRemoved(false));
removePhoto?.addEventListener("change", showCurrent); // after a language switch
showCurrent();

for (const name of ["select", "invalid", "removed"]) {
  photo.addEventListener("nds:upload:" + name, () => {
    photoFlag.value = chosen().length ? "1" : "";
    photoAgain.textContent = "";
    byId("asset-photo-error")?.closest(".nds-feedback").remove();
    showCurrent();
  });
}

// A refused file must be removed first: saving without it would lose it silently.
NDS.validation.addRule("#photo-files", (list) => {
  const refused = chosen().some((file) => file.status === "error");
  return { valid: !refused, message: "", focus: list.querySelector("[data-file-id] button") };
});

// ----- Save: ask about assets nearby before the form is sent, so the page and its photo stay while the warning is open (F-07). -----
// When the check cannot answer, the form is sent, and the server warns in the same dialog.
const modal = byId("nearby-modal");
let sure = false; // the check is done, or the administrator chose "Save anyway"
let asking;

// NDS moves the focus to "Go back" but draws no ring there, because by then "Save" has lost its own (F-07.AC-09).
const openWarning = () => {
  NDS.Modal.open(modal);
  document.activeElement.blur();
  modal.querySelector("[data-modal-close]").focus({ focusVisible: true });
};

const warn = () => {
  const names = category.closest(".nds-form-control").querySelectorAll(".nds-select-option");
  const chosenName = [...names].find((option) => option.dataset.value === category.value)?.textContent.trim();
  for (const [id, value] of [["nearby-modal-title", nearby.length], ["nearby-modal-desc", chosenName]]) {
    byId(id).textContent = byId(id).dataset.text.replace("{0}", () => value);
  }
  byId("nearby-photo")?.remove(); // from the server; the photo in the form now is still there
  fillNearby(modal);
  openWarning();
};

modal.querySelector("[name=saveAnyway]").addEventListener("click", () => { sure = true; });
form.addEventListener("nds:form:invalid", () => { sure = false; });
window.addEventListener("pageshow", () => { sure = false; }); // back from the page of the saved asset

form.addEventListener("nds:form:valid", ({ detail }) => {
  if (!sure) detail.waitUntil(asking = check());
  // NDS empties the file field after each choice, so the photo goes back into it for the save.
  const files = new DataTransfer();
  for (const { file } of chosen()) files.items.add(file);
  if (files.files.length) photoInput.files = files.files;
});

// On the document: NDS stops a form with mistakes before it gets here.
document.addEventListener("submit", async (event) => {
  if (event.target !== form || event.defaultPrevented || sure) return;
  event.preventDefault();
  await asking;
  setTimeout(() => { // NDS first ends the waiting state of the form
    if (nearby.length) return warn();
    sure = true;
    form.requestSubmit();
  });
});

// ----- After a language switch (js/language-switch.js) the hidden values come back; what shows them follows. -----
const restored = () => {
  if (category.value) NDS.CustomSelect?.setValue(category.closest(".nds-form-control"), category.value);
  if (photoFlag.value && !chosen().length) photoAgain.textContent = photoAgain.dataset.text;
};
category.addEventListener("change", restored, { once: true }); // setValue sends "change" again
category.addEventListener("change", () => place() && check());
photoFlag.addEventListener("change", restored);
lng.addEventListener("change", () => {
  if (map && place()) map.jumpTo({ center: place().toReversed(), zoom: 15 });
  drawPin();
  check();
});
restored();
// After a refused save its reason is already at the field.
if (place() && !byId("asset-location-error")) check();
if ("openOnLoad" in modal.dataset) openWarning();
