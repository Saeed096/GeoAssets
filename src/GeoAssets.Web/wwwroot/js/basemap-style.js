// The basemap layers of the map (T-05; D-011, D-030). Needs /lib/map/basemaps.js.
import { kingdomOutline } from "/js/kingdom-outline.js";

const SEA_NAMES = "water_label_ocean";

/** Protomaps still writes some filters in the old form, which cannot be combined with "within". */
export const asExpression = (filter) => {
  const [operator, key, ...values] = filter;
  if (typeof key !== "string") return filter;
  if (operator === "in") return ["in", ["get", key], ["literal", values]];
  if (operator === "==") return ["==", ["get", key], values[0]];
  throw new Error("Unknown map filter: " + JSON.stringify(filter));
};

/**
 * D-030: names inside the Kingdom only. Seas keep their names, and the Gulf is the Arabian Gulf in English too.
 * The borders of Protomaps are thin and light grey, so they get a darker colour and a wider line (AX-2).
 */
export const basemapLayers = (source, lang, borderColour) =>
  basemaps.layers(source, basemaps.namedFlavor("light"), { lang }).map((layer) => {
    if (layer.id === "boundaries_country") return { ...layer, paint: { ...layer.paint, "line-color": borderColour, "line-width": 1.5 } };
    if (layer.id === "boundaries") return { ...layer, paint: { ...layer.paint, "line-color": borderColour, "line-width": 0.8 } };
    if (layer.type !== "symbol") return layer;
    if (layer.id !== SEA_NAMES) {
      return { ...layer, filter: ["all", asExpression(layer.filter), ["within", kingdomOutline]] };
    }
    // Protomaps can show a Latin name on the Arabic map ("Gulf of Aqaba"), so the language's own name comes first.
    const own = ["coalesce", ["get", "name:" + lang], ["get", "name"]];
    const name = lang === "en" ? ["case", ["==", ["get", "name:en"], "Persian Gulf"], "Arabian Gulf", own] : own;
    // The italic font of the sea names has no Arabic letters.
    const font = lang === "ar" ? { "text-font": ["Noto Sans Medium"] } : {};
    return { ...layer, layout: { ...layer.layout, ...font, "text-field": name } };
  });
