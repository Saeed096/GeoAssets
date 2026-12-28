// Development only (T-05): the map risk test. See docs/05-implementation/T-05-map-risk-spike.md.
import * as maplibregl from "/lib/map/maplibre-gl.mjs";
import { basemapLayers } from "/js/basemap-style.js";

const lang = document.documentElement.lang === "en" ? "en" : "ar";
const $ = (id) => document.getElementById(id);
const KINGDOM = [[34.4, 16.2], [55.7, 32.2]];
const RUNS_KEY = "geoassets:map-check-runs";
const RUNS = 6; // the opening before the button was pressed, then five reloads
let firstRun;
const marks = {};
const mark = (name) => { marks[name] ??= Math.round(performance.now()); };
mark("libraryReady");

const token = (name) => getComputedStyle(document.documentElement).getPropertyValue(name).trim();

// Self-hosted worker: no blob: address, so a strict Content Security Policy stays possible (T-19).
maplibregl.setWorkerUrl(new URL("/lib/map/maplibre-gl-worker.mjs", location.href).href);
maplibregl.addProtocol("pmtiles", new pmtiles.Protocol().tile);

const map = new maplibregl.Map({
  container: "map",
  bounds: KINGDOM,
  fitBoundsOptions: { padding: 10 },
  maxZoom: 19,
  dragRotate: false,
  pitchWithRotate: false,
  attributionControl: false,
  locale: { "Map.Title": $("map").dataset.label, "AttributionControl.ToggleAttribution": $("map").dataset.toggleCredit },
  style: {
    version: 8,
    glyphs: location.origin + "/lib/map/fonts/{fontstack}/{range}.pbf",
    sprite: location.origin + "/lib/map/sprites/light",
    sources: {
      basemap: {
        type: "vector",
        url: "pmtiles://" + location.origin + "/dev/map-check/basemap.pmtiles",
        attribution: '<a href="https://www.openstreetmap.org/copyright">© OpenStreetMap</a>',
      },
    },
    layers: basemapLayers("basemap", lang),
  },
});
map.addControl(new maplibregl.AttributionControl({ compact: false }));
map.touchZoomRotate.disableRotation();
map.keyboard.disableRotation();
map.getCanvas().setAttribute("aria-describedby", "map-help");
map.on("error", (e) => {
  console.error(e.error ?? e);
  $("map-error").hidden = false;
});

// Pins of the approved prototypes (D-007): the shape in the pin tells the status without colour (AX-3).
const PINS = {
  1: { fill: "--colors-green-600", ink: "--colors-base-white", sign: "M-6 0 L-1.5 4.5 L6.5 -4" },
  2: { fill: "--colors-yellow-500", ink: "--colors-neutral-900", sign: "M0 -6.5 V1.5 M0 6 V6.1" },
  3: { fill: "--colors-red-600", ink: "--colors-base-white", sign: "M-5 -5 L5 5 M5 -5 L-5 5" },
};
const pinImage = ({ fill, ink, sign }) => {
  const ratio = 2;
  const canvas = new OffscreenCanvas(36 * ratio, 50 * ratio);
  const g = canvas.getContext("2d");
  g.scale(ratio, ratio);
  g.translate(18, 48);
  const pin = new Path2D("M0 0 C -4 -10, -16 -18, -16 -30 A16 16 0 1 1 16 -30 C 16 -18, 4 -10, 0 0 Z");
  g.fillStyle = token(fill);
  g.fill(pin);
  g.strokeStyle = token("--colors-neutral-900");
  g.lineWidth = 1.6;
  g.stroke(pin);
  g.translate(0, -30);
  g.strokeStyle = token(ink);
  g.lineWidth = 3;
  g.lineCap = g.lineJoin = "round";
  g.stroke(new Path2D(sign));
  return g.getImageData(0, 0, canvas.width, canvas.height);
};

const points = fetch("/dev/map-check/points").then((r) => r.json()).then((data) => { mark("pointsReceived"); return data; });

map.on("style.load", async () => {
  mark("styleLoaded");
  for (const [status, pin] of Object.entries(PINS)) map.addImage("pin-" + status, pinImage(pin), { pixelRatio: 2 });
  const data = await points;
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
  map.addLayer({
    id: "assets", type: "symbol", source: "assets", filter: ["!", ["has", "point_count"]],
    layout: { "icon-image": ["concat", "pin-", ["to-string", ["get", "s"]]], "icon-anchor": "bottom", "icon-allow-overlap": true },
  });
  // Ready = the basemap, its labels and the asset groups are all drawn and nothing is still loading.
  map.once("idle", () => {
    mark("mapReady");
    ready(data.features.length);
  });
});

map.on("click", "clusters", async (e) => {
  const cluster = e.features[0];
  const zoom = await map.getSource("assets").getClusterExpansionZoom(cluster.properties.cluster_id);
  map.easeTo({ center: cluster.geometry.coordinates, zoom });
});
$("map-zoom-in").addEventListener("click", () => map.zoomIn());
$("map-zoom-out").addEventListener("click", () => map.zoomOut());
$("map-home").addEventListener("click", () => map.fitBounds(KINGDOM, { padding: 10 }));

let placed;
$("map-place").addEventListener("click", () => {
  const { lng, lat } = map.getCenter();
  placed ??= new maplibregl.Marker({ color: token("--colors-neutral-900") });
  placed.setLngLat([lng, lat]).addTo(map);
  $("map-placed").textContent = $("map-placed").dataset.text + " " + lat.toFixed(6) + ", " + lng.toFixed(6);
});

$("map-boundary").addEventListener("click", async (e) => {
  const button = e.currentTarget;
  const show = button.getAttribute("aria-pressed") !== "true";
  button.setAttribute("aria-pressed", show);
  if (!map.getSource("boundary")) {
    map.addSource("boundary", { type: "geojson", data: "/dev/map-check/boundary", tolerance: 0 });
    map.addLayer({ id: "boundary", type: "line", source: "boundary", paint: { "line-color": token("--colors-red-600"), "line-width": 2, "line-opacity": 0.6 } });
  }
  map.setLayoutProperty("boundary", "visibility", show ? "visible" : "none");
});

// --- Measurement ---------------------------------------------------------------------------------------------
const readRuns = () => JSON.parse(sessionStorage.getItem(RUNS_KEY) ?? "null");
const kb = (bytes) => Math.round(bytes / 1024);

const thisRun = (count) => {
  const files = performance.getEntriesByType("resource");
  const pointsFile = files.find((f) => f.name.endsWith("/dev/map-check/points"));
  return {
    ...marks,
    htmlReceived: Math.round(performance.getEntriesByType("navigation")[0].responseEnd),
    points: count,
    pointsKbSent: kb(pointsFile.encodedBodySize),
    pointsKbUnpacked: kb(pointsFile.decodedBodySize),
    // What came over the network; files from the browser cache count as nothing.
    kbTransferred: kb(files.reduce((sum, f) => sum + f.transferSize, 0)),
  };
};

const device = () => ({
  browser: navigator.userAgent,
  screen: `${innerWidth}x${innerHeight} @${devicePixelRatio}`,
  cores: navigator.hardwareConcurrency,
  memoryGb: navigator.deviceMemory ?? "not given",
  connection: navigator.connection ? `${navigator.connection.type ?? "?"}, ${navigator.connection.effectiveType}` : "not given",
  gpu: (() => {
    const gl = document.createElement("canvas").getContext("webgl2");
    const info = gl?.getExtension("WEBGL_debug_renderer_info");
    return info ? gl.getParameter(info.UNMASKED_RENDERER_WEBGL) : "not given";
  })(),
  language: lang,
});

const show = (result) => { $("map-results").textContent = JSON.stringify(result, null, 1); };

function ready(count) {
  const runs = readRuns();
  const run = thisRun(count);
  if (!runs) {
    firstRun = run;
    $("map-measure").disabled = false;
    show({ device: device(), run });
    return;
  }
  runs.push(run);
  sessionStorage.setItem(RUNS_KEY, JSON.stringify(runs));
  $("map-progress").textContent = `${$("map-progress").dataset.running} ${runs.length}/${RUNS}`;
  if (runs.length < RUNS) {
    setTimeout(() => location.reload(), 500);
    return;
  }
  sessionStorage.removeItem(RUNS_KEY);
  finish(runs);
}

/** Frame times while the map zooms from the whole Kingdom to a street in Riyadh and back, then pans. */
async function frames() {
  const moves = [
    () => map.easeTo({ center: [46.6753, 24.7136], zoom: 15, duration: 6000, essential: true }),
    () => map.easeTo({ center: [45, 24.2], zoom: map.cameraForBounds(KINGDOM, { padding: 10 }).zoom, duration: 6000, essential: true }),
    () => map.easeTo({ center: [39.19, 21.49], zoom: 11, duration: 4000, essential: true }),
    () => map.panBy([600, 0], { duration: 2000, essential: true }),
  ];
  const result = {};
  for (const [index, name] of ["zoomIn", "zoomOut", "zoomToJeddah", "pan"].entries()) {
    const times = [];
    let last;
    let moving = true;
    const tick = (now) => {
      if (last !== undefined) times.push(now - last);
      last = now;
      if (moving) requestAnimationFrame(tick);
    };
    const ended = new Promise((done) => map.once("moveend", done));
    moves[index]();
    requestAnimationFrame(tick);
    await ended;
    moving = false;
    const sorted = times.toSorted((a, b) => a - b);
    const total = times.reduce((a, b) => a + b, 0);
    result[name] = {
      averageFps: Math.round((times.length / total) * 1000),
      frameMs95: Math.round(sorted[Math.floor(sorted.length * 0.95)]),
      longestMs: Math.round(sorted.at(-1)),
      framesOver50Ms: times.filter((t) => t > 50).length,
      frames: times.length,
    };
    await Promise.race([map.once("idle"), new Promise((done) => setTimeout(done, 5000))]);
  }
  return result;
}

async function finish(runs) {
  const result = { date: new Date().toISOString(), device: device(), runs, frames: await frames() };
  show(result);
  $("map-progress").textContent = $("map-progress").dataset.done;
  $("map-results").focus();
}

$("map-measure").addEventListener("click", () => {
  sessionStorage.setItem(RUNS_KEY, JSON.stringify([firstRun]));
  location.reload();
});

// For the checks from the browser console.
window.mapCheck = { map, frames, marks };
