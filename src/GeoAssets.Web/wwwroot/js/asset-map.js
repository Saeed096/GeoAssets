// The map of the assets page (T-11; F-08.AC-01 to AC-06). The server chooses the assets, with the filter of the list (BR-11).
import { addPins, openMap, showError, token } from "/js/map.js";

const { points, details } = document.querySelector("[data-points]").dataset;
const shown = document.getElementById("map-shown");
const SHOW_ZOOM = 17;

const loading = fetch(points).then((response) => {
  if (!response.ok) throw new Error("Points: " + response.status);
  return response.json();
});

const map = openMap();
map?.on("style.load", async () => {
  let data;
  try {
    data = await loading;
  } catch (error) {
    showError(error);
    return;
  }

  map.addSource("assets", { type: "geojson", data, cluster: true, clusterRadius: 50, clusterMaxZoom: 14 });
  map.addLayer({
    id: "clusters", type: "circle", source: "assets", filter: ["has", "point_count"],
    paint: {
      "circle-color": token("--colors-primary-600"),
      "circle-radius": ["step", ["get", "point_count"], 18, 100, 24, 1000, 30],
      "circle-stroke-color": token("--colors-base-white"),
      "circle-stroke-width": 3,
    },
  });
  map.addLayer({
    id: "cluster-counts", type: "symbol", source: "assets", filter: ["has", "point_count"],
    layout: { "text-field": ["to-string", ["get", "point_count"]], "text-font": ["Noto Sans Medium"], "text-size": 14, "text-allow-overlap": true },
    paint: { "text-color": token("--colors-base-white") },
  });
  // The ring around the asset of "Show on the map": others can be a few metres away.
  map.addLayer({
    id: "shown", type: "circle", source: "assets", filter: ["==", ["get", "n"], 0],
    paint: { "circle-radius": 34, "circle-translate": [0, -28], "circle-opacity": 0, "circle-stroke-color": token("--colors-neutral-900"), "circle-stroke-width": 3 },
  });
  addPins(map, "assets", ["!", ["has", "point_count"]]);

  const show = (number) => {
    const asset = data.features.find((feature) => feature.properties.n === number);
    if (!asset) return false;
    map.setFilter("shown", ["==", ["get", "n"], number]);
    map.jumpTo({ center: asset.geometry.coordinates, zoom: SHOW_ZOOM });
    shown.textContent = shown.dataset.text.replace("{0}", number);
    document.getElementById("asset-map").scrollIntoView();
    map.getCanvas().focus({ preventScroll: true });
    return true;
  };
  const asked = Number(new URLSearchParams(location.search).get("show"));
  if (asked) show(asked);
  // The links lead to the same view through the address, so they also work before the map is ready.
  for (const link of document.querySelectorAll("[data-show]")) {
    link.addEventListener("click", (event) => {
      if (!event.ctrlKey && !event.metaKey && !event.shiftKey && show(Number(link.dataset.show))) event.preventDefault();
    });
  }
});

map?.on("click", "clusters", async ({ features: [cluster] }) => {
  const zoom = await map.getSource("assets").getClusterExpansionZoom(cluster.properties.cluster_id);
  map.easeTo({ center: cluster.geometry.coordinates, zoom });
});
map?.on("click", "assets", ({ features: [asset] }) => location.assign(details.replace("{number}", asset.properties.n)));
for (const layer of ["clusters", "assets"]) {
  map?.on("mouseenter", layer, () => { map.getCanvas().style.cursor = "pointer"; });
  map?.on("mouseleave", layer, () => { map.getCanvas().style.cursor = ""; });
}
