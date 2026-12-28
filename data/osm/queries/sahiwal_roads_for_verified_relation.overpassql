/*
 * Replace 000000 with a human-verified OSM administrative relation ID.
 * This is a preview/query aid, not the production PBF importer.
 * Verify the relation is the intended Sahiwal municipal-city boundary,
 * not District Sahiwal or Sahiwal in Sargodha, before running.
 */
[out:json][timeout:300];
rel(000000)->.verifiedBoundary;
map_to_area .verifiedBoundary -> .verifiedArea;
(
  way["highway"](area.verifiedArea);
);
out body;
>;
out skel qt;
