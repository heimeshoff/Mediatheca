---
id: integration-z7qyc
title: IGDB similar games — resolve year-less, ROM-named games and stop caching unresolved ids
status: backlog
type: bug
context: integration
created: 2026-12-15
completed:
depends_on: []
blocks: []
tags: [captured]
related_adrs: []
related_research: []
prior_art: []
---

## Why
"More like this" shows nothing for RomM-only games that RomM never matched to IGDB and that
have no release year, e.g. `legend-of-zelda-the-a-link-to-the-past-2000` and
`2-in-1-super-mario-bros-duck-hunt-2000`. All three IGDB-id resolution routes come up
empty for them, and the empty result is then cached as a successful fetch for 30 days.

## What
1. **Don't cache an unresolved IGDB id.** In `SimilarGames.igdbFetch`, an unresolved IGDB id
   (`Ok None`) is currently returned as `Ok []` and stamped in `similar_game_fetch` as a
   successful empty fetch for 30 days. Don't stamp it when the id is unresolved, so a later
   RomM match or a retry is picked up.
2. **Search without a year, with normalised names.** In `Igdb.resolveBySearch`, when year is
   `None`, search without the year window. Normalise ROM-style names
   ("Legend of Zelda, The - A Link to the Past" → "The Legend of Zelda: A Link to the Past")
   before searching and in `pickUniqueHit`. Keep the unique-exact-hit rule (never guess).

## Acceptance criteria
- [ ] To be defined during refinement.

## Notes
Captured via `quick-capture` on 2026-12-15 — raw, unrefined. Needs a `modeling` refine pass
before it can be promoted.

Evidence (local copy of harbour DB, 2026-12-15):
- `game_detail` for `legend-of-zelda-the-a-link-to-the-past-2000`: name
  "Legend of Zelda, The - A Link to the Past", `year = 0`, no `steam_app_id`, no `igdb_id`,
  `romm_rom_id = 11`.
- RomM `/api/roms/11`: `igdb_id: null`, only `hasheous_id: 6225`, no `first_release_date`.
- `similar_game_fetch` holds an `Igdb` stamp for it with zero `similar_game_cache` rows.
- The other 11 RomM-only games all have a year and a RomM `igdb_id`, and resolve fine.
