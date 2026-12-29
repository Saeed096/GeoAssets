// The map of every page (T-11; F-08; D-005, D-011). It draws and reacts to clicks; the rules are on the server.
// The page holds Features/Assets/_MapCanvas.cshtml and _MapControls.cshtml. Needs /lib/map/pmtiles.js and basemaps.js.
import * as maplibregl from "/lib/map/maplibre-gl.mjs";
import { basemapLayers } from "/js/basemap-style.js";

const KINGDOM = [[34.4, 16.2], [55.7, 32.2]];
const FIT = { padding: 10 };
const MISSING_TILE = "Tile not found."; // the text of pmtiles.js
const archive = new pmtiles.Protocol({ errorOnMissingTile: true });

const byId = (id) => document.getElementById(id);
export const token = (name) => getComputedStyle(document.documentElement).getPropertyValue(name).trim();

// A tile the file does not have answers 404, so that the "sparse" source below draws the coarser tile above it.
const readTile = async (request, abort) => {
  try {
    return await archive.tile(request, abort);
  } catch (error) {
    throw error.message === MISSING_TILE ? new maplibregl.AJAXError(404, error.message, request.url, new Blob()) : error;
  }
};

const showError = (error) => {
  console.error(error);
  byId("map-error").hidden = false;
};

/** Opens the map on the whole Kingdom, or on the given { center, zoom }. Returns null when the browser cannot draw it. */
export function openMap(view = { bounds: KINGDOM, fitBoundsOptions: FIT }) {
  const element = byId("map");
  const { label, credit, wheel, touch } = element.dataset;
  // Self-hosted worker: no blob: address, so a strict Content Security Policy stays possible (T-19).
  maplibregl.setWorkerUrl(new URL("/lib/map/maplibre-gl-worker.mjs", location.href).href);
  maplibregl.addProtocol("pmtiles", readTile);

  let map;
  try {
    map = new maplibregl.Map({
      container: element,
      ...view,
      maxZoom: 19,
      dragRotate: false,
      pitchWithRotate: false,
      attributionControl: false,
      // One finger and the mouse wheel move the page; two fingers, or Ctrl with the wheel, move the map.
      cooperativeGestures: true,
      locale: {
        "Map.Title": label,
        "AttributionControl.ToggleAttribution": credit,
        "CooperativeGesturesHandler.WindowsHelpText": wheel,
        "CooperativeGesturesHandler.MacHelpText": wheel.replace("Ctrl", "⌘"),
        "CooperativeGesturesHandler.MobileHelpText": touch,
      },
      style: {
        version: 8,
        glyphs: location.origin + "/lib/map/fonts/{fontstack}/{range}.pbf",
        sprite: location.origin + "/lib/map/sprites/light",
        sources: {
          basemap: {
            type: "vector",
            url: "pmtiles://" + location.origin + "/basemap/ksa.pmtiles",
            // The file has details for the Kingdom only. Elsewhere the map shows a coarser picture, not a grey area.
            bounds: [-180, -85.051129, 180, 85.051129],
            sparse: true,
            attribution: '<a href="https://www.openstreetmap.org/copyright" dir="ltr">© OpenStreetMap</a>',
          },
        },
        layers: basemapLayers("basemap", document.documentElement.lang, token("--colors-neutral-600")),
      },
    });
  } catch (error) {
    showError(error);
    return null;
  }

  map.addControl(new maplibregl.AttributionControl({ compact: false }));
  map.touchZoomRotate.disableRotation();
  map.keyboard.disableRotation();
  map.getCanvas().setAttribute("aria-describedby", "map-help");
  map.on("error", ({ error }) => showError(error));
  byId("map-zoom-in").addEventListener("click", () => map.zoomIn());
  byId("map-zoom-out").addEventListener("click", () => map.zoomOut());
  byId("map-home")?.addEventListener("click", () => map.fitBounds(KINGDOM, FIT));
  return map;
}

// Pins of the approved prototypes (D-007): the sign in the pin tells the status without colour (AX-3).
// 0 is the place of an asset whose status is not chosen yet (T-12): no status colour, and a dot.
const PINS = {
  0: { fill: "--colors-neutral-600", ink: "--colors-base-white", sign: "M-1 0 A1 1 0 1 1 1 0 A1 1 0 1 1 -1 0 Z" },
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

/** Adds the layer "assets": a pin for each point of the source, by its status "s". */
export function addPins(map, source, filter) {
  for (const [status, pin] of Object.entries(PINS)) map.addImage("pin-" + status, pinImage(pin), { pixelRatio: 2 });
  map.addLayer({
    id: "assets", type: "symbol", source, ...(filter && { filter }),
    layout: { "icon-image": ["concat", "pin-", ["to-string", ["get", "s"]]], "icon-anchor": "bottom", "icon-allow-overlap": true },
  });
}

export { showError };
