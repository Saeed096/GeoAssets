// The registration form (T-12; F-04): picks the location, checks it live and holds the photo. The server checks everything again on save.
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
let checks = 0;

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
      body: JSON.stringify({ lat: y, lng: x }),
      signal: AbortSignal.timeout(10_000),
    });
    return response.ok ? (await response.json()).insideKingdom : null;
  } catch {
    return null;
  }
};

const check = async () => {
  const at = place();
  const mine = ++checks;
  inside = null;
  const answer = at && (await ask(at));
  if (mine !== checks) return; // the location moved while the server answered
  inside = answer;
  const text = !at ? none : state.dataset[answer === null ? "unchecked" : answer ? "inside" : "outside"];
  state.textContent = text.replace("{0}", at?.[0].toFixed(5)).replace("{1}", at?.[1].toFixed(5));
  outside.hidden = answer !== false;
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
for (const name of ["select", "invalid", "removed"]) {
  photo.addEventListener("nds:upload:" + name, () => {
    photoFlag.value = chosen().length ? "1" : "";
    photoAgain.textContent = "";
    byId("asset-photo-error")?.closest(".nds-feedback").remove();
  });
}

// A refused file must be removed first: saving without it would lose it silently.
NDS.validation.addRule("#photo-files", (list) => {
  const refused = chosen().some((file) => file.status === "error");
  return { valid: !refused, message: "", focus: list.querySelector("button") };
});

// NDS empties the file field after each choice, so the photo goes back into it for the save.
form.addEventListener("nds:form:valid", () => {
  const files = new DataTransfer();
  for (const { file } of chosen()) files.items.add(file);
  if (files.files.length) photoInput.files = files.files;
});

// ----- After a language switch (js/language-switch.js) the hidden values come back; what shows them follows. -----
const restored = () => {
  if (category.value) NDS.CustomSelect?.setValue(category.closest(".nds-form-control"), category.value);
  if (photoFlag.value && !chosen().length) photoAgain.textContent = photoAgain.dataset.text;
};
category.addEventListener("change", restored, { once: true }); // setValue sends "change" again
photoFlag.addEventListener("change", restored);
lng.addEventListener("change", () => {
  if (map && place()) map.jumpTo({ center: place().toReversed(), zoom: 15 });
  drawPin();
  check();
});
restored();
// After a refused save its reason is already at the field.
if (place() && !byId("asset-location-error")) check();
