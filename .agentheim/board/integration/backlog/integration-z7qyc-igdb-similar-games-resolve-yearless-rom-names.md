---
id: integration-z7qyc
title: IGDB similar games — resolve year-less, ROM-named games and stop caching unresolved ids
status: backlog
type: bug
context: integration
created: 2026-12-15
completed:
depends_on: []
blocks: [integration-h4wq8]
tags: [igdb, similar-games, romm]
related_adrs: []
related_research: []
prior_art: [integration-sk80c]
---

## Why
"More like this" shows nothing for RomM-only games that RomM never matched to IGDB and that
have no release year, e.g. `legend-of-zelda-the-a-link-to-the-past-2000`. All three
IGDB-id resolution routes (stored id, RomM's `igdb_id`, strict name + year search) come up
empty for them, and `SimilarGames.igdbFetch` turns the unresolved id (`Ok None`) into
`Ok []`. That empty result is stamped in `similar_game_fetch` as a successful `Igdb` fetch,
so the game is not retried for 30 days.

There are two root causes:
- `Igdb.resolveBySearch` makes no call at all when `year = None`.
- `normalizeName` already removes punctuation and whitespace, but the ROM-style trailing
  article stays where it is: `"Legend of Zelda, The - A Link to the Past"` →
  `legendofzeldatheallinktothepast`, while IGDB's name gives
  `thelegendofzeldaalinktothepast`. The only mismatch is the article position.

## What
1. **An unresolved IGDB id gets a short retry stamp, not a 30-day success stamp.**
   - When resolution fails (no stored id, no RomM `igdb_id`, no unique search hit), stamp
     `similar_game_fetch` with the distinct source **`IgdbUnresolved`** and write zero cache
     rows. No `Set_igdb_id` command and no event are issued.
   - On read, for a game whose plan is `Igdb`: an `IgdbUnresolved` stamp younger than **24h**
     → return `[]` with no RomM and no IGDB call. An older one → run resolution again in the
     foreground, the same path as "no stamp".
   - A later successful resolution writes the normal `Igdb` stamp and list over it.
   - Transport errors (an IGDB/RomM `Error`) still never stamp (unchanged).
   - **Healing existing bad stamps (read-side, no migration):** an `Igdb` stamp with zero
     cached rows on a game whose `game_detail.igdb_id` is NULL can only come from the old
     behaviour, so treat it like an `IgdbUnresolved` stamp. A game whose id *was* resolved
     has `igdb_id` stored, so a genuinely empty IGDB list is never mistaken for an
     unresolved one.
2. **Year-less search.** In `Igdb.resolveBySearch`, `year = None` now runs a search without
   the `first_release_date` window. `game_type = 0` (main games) and `limit 10` stay. A game
   that has a year keeps the strict year-window search, with no fallback to year-less.
3. **ROM-style trailing articles.** Add a pure `Igdb` function that moves a trailing
   `, The` / `, A` / `, An` (case-insensitive) back to the front of its segment. A segment
   ends at ` - `, at `: ` or at the end of the name:
   `"Legend of Zelda, The - A Link to the Past"` → `"The Legend of Zelda - A Link to the Past"`.
   Use the rewritten name as the IGDB search text, and apply the function to both the
   library name and the hit names in `pickUniqueHit` before `normalizeName`.
   **The unique-exact-hit rule is unchanged** (zero or several exact hits → `None`, never
   guess).

Out of scope:
- No-Intro tags (`(USA)`, `[!]`, `(Rev 1)`) and compilation names such as
  `2-in-1 Super Mario Bros / Duck Hunt`. That game stays unresolved, now with a 24h retry
  instead of 30 days.
- Applying the article rule to RomM sync's own name matching (`RomMSync`).
- Hasheous as a resolution route, captured separately as integration-h4wq8.

## Acceptance criteria
- [ ] The article function maps `"Legend of Zelda, The - A Link to the Past"` →
      `"The Legend of Zelda - A Link to the Past"`, `"Legend of Zelda, The"` →
      `"The Legend of Zelda"`, `"Simpsons, the: Hit & Run"` → `"the Simpsons: Hit & Run"`.
      It leaves `"The Legend of Zelda"` and `"Theme Park"` unchanged (unit tests).
- [ ] `pickUniqueHit "Legend of Zelda, The - A Link to the Past"` with hits
      `[The Legend of Zelda: A Link to the Past]` returns that hit's id. With two hits of
      that name it returns `None` (unit tests).
- [ ] `resolveBySearch` with `year = None` makes exactly one IGDB `games` request. Its body
      contains `game_type = 0` and no `first_release_date` condition. With `Some year` the
      body still carries the year window (tests on the request body via the fake handler).
- [ ] A year-less, RomM-linked game with RomM `igdb_id: null` and one exact (article-fronted)
      IGDB hit resolves: it gets a list, `Set_igdb_id` stores the id, and the stamp source is
      `Igdb` (Expecto, `IgdbSimilarGamesTests` harness).
- [ ] An unresolved game returns `[]`, stamps `similar_game_fetch` with source
      `IgdbUnresolved`, writes zero `similar_game_cache` rows and issues no `Set_igdb_id`.
- [ ] A second request within 24h of an `IgdbUnresolved` stamp makes no RomM and no IGDB
      call. A request after 24h runs resolution again, and if it now resolves, the
      `IgdbUnresolved` stamp is replaced by an `Igdb` stamp with the list.
- [ ] An existing `Igdb` stamp with zero cached rows on a game with NULL `igdb_id`, older
      than 24h, is retried. An `Igdb` stamp with zero rows on a game *with* a stored
      `igdb_id` is still served from cache for 30 days (no call).
- [ ] An IGDB transport/decode error still never stamps (the existing
      "unreadable IGDB answer never stamps fetched_at" test keeps passing).
- [ ] `npm test` passes. The integration README's **IgdbId** and **IGDB similar-games adapter**
      entries name the year-less search, the trailing-article rule and the 24h
      `IgdbUnresolved` retry stamp.
- [ ] After deploy, `legend-of-zelda-the-a-link-to-the-past-2000` on harbour shows a
      "More like this" rail. [human-eye]

## Notes
Captured via `quick-capture` on 2026-12-15, refined the same day. Decisions from the
refinement: the 24h retry stamp was chosen over never stamping (the detail page should not
fire RomM + IGDB calls on every visit), the article rule is the only normalisation (no
No-Intro tag heuristics), and Hasheous is a separate task.

Code sites: `src/Server/Igdb.fs` (`normalizeName` ~192, `searchBody` ~218,
`pickUniqueHit` ~269, `resolveBySearch` ~277), `src/Server/SimilarGames.fs`
(`readGameRow` already maps `year = 0` → `None`; `refresh` ~126, `resolveIgdbId` ~152,
`igdbFetch` ~193, the stamp/staleness branch in `getSimilarGamesFull` ~240-258),
`src/Server/MetadataCache.fs` (`readSimilarGames`, `replaceSimilarGames` ~915). `refresh`
currently stamps only on `Ok items`, so `igdbFetch` needs a way to report "unresolved"
separately from "resolved, empty list" (e.g. a small result DU), and the unresolved branch
writes the `IgdbUnresolved` stamp through `replaceSimilarGames` with an empty list.
`Administration.fs` already treats `similar_game_fetch` as the clearable "SimilarGames"
cache, so the new source value needs no admin change.

Evidence (local copy of harbour DB, 2026-12-15):
- `game_detail` for `legend-of-zelda-the-a-link-to-the-past-2000`: name
  "Legend of Zelda, The - A Link to the Past", `year = 0`, no `steam_app_id`, no `igdb_id`,
  `romm_rom_id = 11`.
- RomM `/api/roms/11`: `igdb_id: null`, only `hasheous_id: 6225`, no `first_release_date`.
- `similar_game_fetch` holds an `Igdb` stamp for it with zero `similar_game_cache` rows.
  The read-side healing rule above covers this row.
- The other 11 RomM-only games all have a year and a RomM `igdb_id`, and resolve fine.
