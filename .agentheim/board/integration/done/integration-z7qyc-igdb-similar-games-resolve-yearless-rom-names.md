---
id: integration-z7qyc
title: IGDB similar games — resolve year-less, ROM-named games and stop caching unresolved ids
status: done
type: bug
context: integration
created: 2026-12-15
completed:
depends_on: []
blocks: [integration-h4wq8]
tags: [igdb, similar-games, romm]
related_adrs: [ADR-0093]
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

## Verifier note (iteration 1)

**REASONS:**
- Check 6 (ADRs for decisions): the diff adds a new caching policy with no ADR (`ADRS_WRITTEN: none`). `src/Server/SimilarGames.fs` introduces a third cache state beside ADR-0092's two: a persisted `similar_game_fetch.source = "IgdbUnresolved"` stamp (`unresolvedSource`), served as `[]` with no RomM/IGDB call for 24h (`unresolvedRetryAfter`), then retried in the foreground. ADR-0092 (`0092-similar-games-on-demand-cache-with-age-refresh.md`) only defines a 30-day stamped copy and "a failed fetch never stamps"; this departs from that model without amending or extending it.
- Check 6: a second durable choice has no ADR — read-side healing of legacy empty `Igdb` stamps on games with NULL `igdb_id` instead of a data migration. It imposes a lasting constraint: a resolved game must always have `igdb_id` stored, or a genuinely empty IGDB list would be mistaken for an unresolved one.
- The rationale lives only in the task's `## Notes`; task notes don't substitute for an ADR. The README delta records what, not why.
- Everything else passes: all machine-checkable criteria covered by new tests; 1152/1152 Expecto pass from the worktree; scope limited to Igdb.fs, SimilarGames.fs and the test file; README delta anchors exist and bodies match the diff; no `.agentheim/` paths in the diff.

**SUGGESTED_FIX:** Add an ADR in the `ADRS` block — an amendment to ADR-0092 or a new ADR referencing it — recording the `IgdbUnresolved` 24h retry stamp, the options considered (never stamp / 30-day stamp / short retry stamp; read-side healing vs migration) and why each was chosen, and stating the invariant that a resolved IGDB id must always be stored. No code change needed.

**ITERATION_HINT:** likely-fixable

## Outcome

Fixed the IGDB similar-games gap for year-less, ROM-named games. In `src/Server/Igdb.fs`: new pure `moveTrailingArticle`, applied to the search text and to both sides of `pickUniqueHit` (unique-exact-hit rule unchanged); `searchBody` takes `year option` and omits the `first_release_date` window when `None`; `resolveBySearch` always searches. In `src/Server/SimilarGames.fs`: `igdbFetch` reports `Unresolved` separately from `Fetched []`; `refresh` stamps `IgdbUnresolved` with zero rows (no `Set_igdb_id`); `getSimilarGamesFull` serves `[]` without calls for an `IgdbUnresolved` stamp younger than 24h, retries in the foreground after that, and heals legacy empty `Igdb` stamps on games with NULL `igdb_id`. Six new tests in `tests/Server.Tests/IgdbSimilarGamesTests.fs`; the full Expecto suite passes (1152). The retry stamp, the read-side healing and the "resolved id is always stored" invariant are recorded in ADR-0093 (provisional `0093-igdb-unresolved-retry-stamp-and-read-side-healing.md`), which extends ADR-0092's cache model. The human-eye check on harbour remains for after deploy.
