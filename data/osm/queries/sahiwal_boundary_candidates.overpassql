/*
 * Candidate discovery only. This broad Sahiwal-area bbox is NOT the
 * municipal-city boundary and must never be imported as a city polygon.
 * Source for bbox: Paintmaps Sahiwal sample page, accessed 2026-12-28.
 * Review each returned relation's name, admin_level, wikidata/ref tags,
 * geometry and official planning boundary before selecting one.
 */
[out:json][timeout:180];
(
  relation["boundary"="administrative"]["admin_level"~"5|6|7"]
    (30.165903,72.393281,30.933878,73.377608);
);
out tags center geom;
