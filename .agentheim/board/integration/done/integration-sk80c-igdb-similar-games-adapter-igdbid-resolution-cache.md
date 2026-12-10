---
id: integration-sk80c
title: IGDB similar-games adapter — non-Steam games get a cached similar-games list from IGDB, resolved via RomM's igdb_id or a strict name + year search, stored as IgdbId on the Game, with the game itself and its duplicates filtered out
status: done
type: feature
context: integration
created: 2026-12-04
completed:
depends_on: [integration-trwd7, games-s7m2k]
blocks: [games-wn573, games-ff2bb]
tags: [similar-games, igdb, romm, game-detail]
related_adrs: [0043, 0092]
related_research: [similar-games-data-sources-2026-12-04]
prior_art: [integration-c115e, games-s7m2k, integration-jkbm1]
---

## Why
Steam's "More like this" (games-s7m2k, ADR-0092) only covers Steam-linked games. RomM retro games and RAWG-only games get no Similar games rail. The spike (integration-c115e) showed IGDB lists are good for franchise games and mixed for the rest, and recommended building this.

## What
**Only for games without a Steam appId.** A Steam-linked game never calls IGDB.

1. **Resolve the library game to an IGDB id**, in order:
   - Stored `IgdbId` on the Game, if present.
   - RomM-linked game: the top-level `igdb_id` of RomM's `GET /api/roms/{id}` (confirmed present and correct for all probed roms).
   - RAWG-only game: `POST /v4/games` with `search "<name>"; fields name, first_release_date, game_type; where first_release_date >= <Jan 1 of year> & first_release_date < <Jan 1 of year+1> & game_type = 0; limit 10;`, then keep only hits whose **normalized name equals** the library game's normalized name (case, punctuation, whitespace folded). Exactly one remaining hit → resolved. Zero or several → **no list, nothing stored** (never guess). A game without a release year is not resolved by search.
   - The first successful resolution is stored as **`IgdbId` on the Game** (Games BC, a new external id beside `RawgId` / `SteamAppId` / `RommRomId`; model it as an event in the Games aggregate the way the existing external ids are).
2. **Fetch the list live** — RomM's `igdb_metadata.similar_games` is always empty: `POST /v4/games` with `fields similar_games.name, similar_games.first_release_date, similar_games.cover.image_id; where id = <igdbId>;`.
3. **Filter**: drop entries whose IGDB id equals the source game's, and entries whose normalized name equals the source game's normalized name (catches regional/duplicate entries such as a second "Disney's The Jungle Book"). Keep IGDB's order.
4. **Map to Steam** with one batched call: `POST /v4/external_games` body `fields game,uid,external_game_source; where game = (<ids>) & external_game_source = 1; limit 500;` (source 1 = Steam; the deprecated `category` filter returns nothing — do not use it). `uid` is the Steam appId as a string. Expect only ~10% of retro entries to have one.
5. **Cover**: build `CoverUrl` from `cover.image_id` as `https://images.igdb.com/igdb/image/upload/t_cover_big/<image_id>.jpg`.
6. **Cache** in the games-s7m2k similar-games cache with `source = Igdb`, same ADR-0043 TTL (30 days).
7. **Contract**: `SimilarGameSource` gains `Igdb`; `SimilarGame.SteamAppId` becomes `int option`; `SimilarGame` gains `IgdbId: int option`. In-library marking at read time matches by `IgdbId` or `SteamAppId` (exact id, never by name).
8. **Throttle**: adapter-owned throttle keeping IGDB under 4 requests/second and 8 open requests (like integration-w7ktb's Steam throttle).

## Acceptance criteria
- [ ] A Steam-linked game never calls IGDB (server test).
- [ ] With no IGDB credential stored, a non-Steam game behaves exactly as today — no rail data, no IGDB call (server test).
- [ ] A RomM-linked game resolves via RomM's `igdb_id`, gets a list, and has `IgdbId` stored on the Game (server test, stubbed RomM + IGDB).
- [ ] A RAWG-only game with exactly one name + year + `game_type = 0` + exact-normalized-name hit gets a list and stores `IgdbId`; an ambiguous search (several exact-name hits) and an empty search each yield no list and store nothing (three server tests).
- [ ] Entries equal to the source game by IGDB id or normalized name are removed from the list (server test using the Jungle Book / Rockman-style shape).
- [ ] The Steam mapping uses `external_game_source = 1` in one batched request per list; entries with a Steam uid carry `SteamAppId`, the rest carry `None` (server test).
- [ ] IGDB entries carry a `CoverUrl` built from `cover.image_id` (server test).
- [ ] The list is cached with `source = Igdb` for the ADR-0043 TTL; a second request within the TTL makes no IGDB call (server test).
- [ ] Entries are marked in-library by `IgdbId` or `SteamAppId` match at read time (server test).
- [ ] The adapter throttle never exceeds 4 requests/second (server test on the throttle).
- [ ] `npm run build` passes: the client compiles against the new optional `SteamAppId` (minimal client change only — a not-owned entry without a Steam appId simply hides "Add to library"; the "Find in RAWG" path is games-wn573).

## Notes
- All query shapes above were verified live in integration-c115e (Outcome §2–§5).
- `IgdbId` lives in the Games BC's Game aggregate; this task touches both Integration (adapter) and Games (the external id event + projection column). Kept as one task by Marco's decision because the id is only written by this adapter.
- Expected quality (spike): good for franchise games, scattershot for standalone/licensed games. Not a defect.


## Verifier note (iteration 1)

**REASONS:**
- Check 5 (README sync) fails: the Games BC README goes stale. The diff adds `Game_igdb_id_set` / `Set_igdb_id` and `Game.IgdbId` / `game_detail.igdb_id` / `GameProjection.findByIgdbId` to the Games aggregate and changes the Games "Similar games" definition, but readmeDelta only edits the Integration README. Stale in .agentheim/knowledge/contexts/games/README.md: line 14 **Game** (external ids list lacks IgdbId); line 179 **Similar games** ("Steam is the only source so far", InLibrary "computed at read time by Steam appId"); lines 187/193 event list lacks `Game_igdb_id_set` (sibling `Game_romm_rom_id_set` is documented at 193).
- Accuracy (non-blocking): the Outcome caveat is wrong — an unresolved game gets `Ok []` from `SimilarGames.igdbFetch`, and `refresh` stamps `similar_game_fetch` with source Igdb, so it caches an empty list for the 30-day TTL rather than re-searching on every view (no IgdbId is stored, so "nothing stored" still holds).
- Checks 1–4, 6–7 pass: 1146/1146 Expecto, client typecheck clean, migration drops only the re-derivable cache tables when igdb_id is missing, ADR-0043/0092 consistent, no credentials/live calls.

**SUGGESTED_FIX:** Add README_DELTA ops for the Games BC README: IgdbId in **Game** external ids; update **Similar games** for the IGDB source, nullable Steam appId and in-library matching by IgdbId or SteamAppId; add `Game_igdb_id_set` to the event list beside `Game_romm_rom_id_set`. Correct the Outcome caveat.

**ITERATION_HINT:** likely-fixable


## Verifier note (iteration 2)

**REASONS:**
- Check 5 (README sync): the Games README **Similar games** bullet (line 179) is still partly stale after the iteration-2 substitutions: (a) it opens with "a Steam-linked game's ordered "More like this" list", which contradicts the new IGDB parenthetical; (b) "Covers are hotlinked from Steam's CDN." is false for IGDB entries (CoverUrl = images.igdb.com t_cover_big).
- All else passes: diff byte-identical to iteration 1, every other delta claim matches the code, Integration README complete, Key commands already covers Set_igdb_id, corrected Outcome caveat matches the code.

**SUGGESTED_FIX:** Two more substitutions in the Games README Similar games bullet: "a Steam-linked game's ordered "More like this" list" → "a game's ordered "More like this" list"; "Covers are hotlinked from Steam's CDN." → "Covers are hotlinked from Steam's CDN for Steam entries and from IGDB's image CDN (`images.igdb.com`, `t_cover_big`) for IGDB entries."

**ITERATION_HINT:** likely-fixable

## Outcome

Non-Steam games now get a Similar games rail from IGDB. Steam-linked games never call IGDB; with no stored IGDB credential a non-Steam game behaves as before (no IGDB or RomM call).

- Games BC: new event Game_igdb_id_set / command Set_igdb_id (idempotent), IgdbId on the aggregate state, game_detail.igdb_id projection column, GameProjection.findByIgdbId (src/Server/Games.fs, GameProjection.fs).
- Integration: src/Server/Igdb.fs gained the adapter (strict search body with game_type = 0 and the year window, similar_games query, one batched external_games request with external_game_source = 1, cover URL from cover.image_id, normalized-name filter) and the Throttle (260 ms start spacing, 8 open). RomM.RomMRomDetail gained IgdbId (top-level igdb_id). Resolution order: stored IgdbId, RomM igdb_id, strict unique name + year search; first successful resolution is recorded via Set_igdb_id.
- src/Server/SimilarGames.fs orchestrates both sources (getSimilarGamesFull with an injectable IgdbDeps record; getSimilarGamesWith keeps the Steam-only entry point). In-library marking at read time matches by IgdbId or SteamAppId, never by name.
- Cache: similar_game_cache gains igdb_id and a nullable steam_app_id; similar_game_fetch gains a source stamp. A pre-existing cache table (old schema) is dropped and refetched on demand (re-derivable cache, ADR-0043). A copy stamped by the other source is treated as never fetched.
- Contract: SimilarGameSource.Igdb, SimilarGame.SteamAppId: int option, SimilarGame.IgdbId. Minimal client change: rail identity key (Steam appId, else negated IGDB id), preview hides Add to library and View on Steam when there is no Steam appId.
- Tests: 18 new (tests/Server.Tests/IgdbSimilarGamesTests.fs) covering every acceptance criterion; 1146/1146 Expecto pass (baseline 1128). Client typechecks with dotnet build src/Client/Client.fsproj. npm run build and npm run test:client could not run here (the & in the repo path breaks the npm/vite-plugin-fable shell spawn); SimilarGames.test.fs was updated to the optional SteamAppId by hand and is unverified.
- Caveat: a game whose IGDB id cannot be resolved (no unique exact hit, or no release year) gets an empty list. The refresh stamps similar_game_fetch with source Igdb, so the empty list is cached for the 30-day TTL. No IgdbId is stored, and there is no repeated search per view.
