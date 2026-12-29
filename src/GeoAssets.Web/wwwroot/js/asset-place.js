// The place of one asset, on its details page (T-11; F-08.AC-07).
import { addPins, openMap } from "/js/map.js";

const { longitude, latitude, status } = document.querySelector("[data-longitude]").dataset;
const place = [Number(longitude), Number(latitude)];

const map = openMap({ center: place, zoom: 16 });
map?.on("style.load", () => {
  map.addSource("asset", { type: "geojson", data: { type: "Feature", geometry: { type: "Point", coordinates: place }, properties: { s: Number(status) } } });
  addPins(map, "asset");
});
