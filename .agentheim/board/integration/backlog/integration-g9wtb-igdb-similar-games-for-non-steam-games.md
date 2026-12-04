---
id: integration-g9wtb
title: IGDB as a second similar-games source — games without a Steam appId (RAWG-only and RomM retro games) get a Similar games list from IGDB, using Twitch credentials entered in Settings
status: backlog
type: feature
context: integration
created: 2026-12-04
completed:
depends_on: [games-s7m2k, integration-c115e]
blocks: [integration-trwd7, integration-sk80c, games-wn573]
tags: [similar-games, igdb, settings, game-detail]
related_adrs: [0043]
related_research: [similar-games-data-sources-2026-12-04]
prior_art: []
---

## Why
Steam's "More like this" (games-s7m2k) only covers Steam-linked games. Retro games played through RomM and games known only to RAWG get no Similar games rail at all. Marco chose on 2026-12-04 to accept a new credential to close that gap. IGDB is the only source found that offers per-game similar games for console and retro titles on a free, non-commercial plan (RAWG's own similar-games route is Business-plan only).

## What
A new IGDB adapter in Integration and a Settings card for its credential, feeding the similar-games cache games-s7m2k introduces (its `source` column exists for this).

- **Credential:** a Twitch developer application's client id and client secret, entered in Settings like the RAWG key. The adapter exchanges them for an app access token (`POST https://id.twitch.tv/oauth2/token`, `grant_type=client_credentials`) and renews it on expiry. Without the credential nothing changes — IGDB stays entirely optional.
- **Lookup:** resolve the library game to an IGDB game id, read its `similar_games`, expand those ids to name, cover and release year, and map each to a Steam appId where IGDB knows one (`external_games`).
- **Serving:** Steam stays the source for games with a Steam appId; IGDB is used only for games without one.

### Decisions (refinement 2026-12-04, Marco)
1. **Spike first.** integration-c115e checks list quality, RomM id exposure and the `external_games` query with live calls. If its recommendation is *dismiss*, this task is dismissed, not built.
2. **Resolving a library game to an IGDB id:** RomM games use the IGDB id RomM matched (if the spike confirms RomM exposes it). RAWG-only games use an IGDB name + release-year search. **An ambiguous or missing match shows nothing** — no rail and no picker, so a wrong list can never appear.
3. **A stored IGDB id on the Game.** A new external id `IgdbId` on the Game (Games BC, beside `RawgId` / `SteamAppId` / `RommRomId`) is set from RomM's id or the first successful resolution. It is the key for in-library matching of IGDB entries (exact match, never by name) and saves resolving the same game again.
4. **Not-owned IGDB entries without a Steam appId:** the preview shows **"Find in RAWG"**, which opens the existing game search modal with the name filled in. Marco picks the match. There is no direct add for these entries. Entries that *do* have a Steam appId keep games-h4xqd's "Add to library" via `addGameFromSteam`.
5. **Contract change:** `SimilarGame.SteamAppId` (today a non-optional `int`) becomes optional and gains an `IgdbId: int option`. `SimilarGameSource` gains `Igdb`.

## Acceptance criteria
Draft — finalised after integration-c115e reports, when this task is split.
- [ ] With no IGDB credential stored, a non-Steam game's detail page behaves exactly as today (no rail, no IGDB call), proven by a server test.
- [ ] Settings stores the Twitch client id + secret, and "Test connection" reports success or a named failure. The adapter renews an expired token once and retries.
- [ ] A RomM-linked game with an IGDB id gets its similar games from IGDB, cached in the games-s7m2k cache with `source = Igdb` for the ADR-0043 TTL.
- [ ] A RAWG-only game whose name + year search yields exactly one IGDB hit gets a list and has `IgdbId` stored. An ambiguous or empty search yields no list and stores nothing (test both).
- [ ] A Steam-linked game never calls IGDB.
- [ ] IGDB entries are marked in-library by `IgdbId` or `SteamAppId` match at read time.
- [ ] A not-owned entry with a Steam appId offers "Add to library". One without offers "Find in RAWG", which opens the search modal with the name filled in.
- [ ] Adapter requests stay within IGDB's documented rate limit (adapter-owned throttle, like integration-w7ktb's Steam throttle).

## Notes
- **Likely split after the spike:** (a) Settings card + Twitch token handling; (b) adapter, `IgdbId` on Game, resolution and cache write; (c) the "Find in RAWG" preview path in the rail (frontend).
- Frontend parts (Settings card, preview change) depend on `design-system-001`.
- `IgdbId` belongs to the Games BC's Game aggregate (a new event, or an extension of the existing external-id events). Model it there when splitting.
- Research: `.agentheim/knowledge/research/similar-games-data-sources-2026-12-04.md`, section 3. IGDB limits as documented: 4 requests/second, free for non-commercial use under the Twitch Developer Service Agreement. The spike re-checks the live page.

## Split (2026-12-04, after integration-c115e)
The spike recommended **build**, with corrections. This task is superseded by:
- integration-trwd7 — IGDB credential Settings card + Twitch token (todo)
- integration-sk80c — adapter, `IgdbId` on Game, RomM `igdb_id` / strict name + year (`game_type = 0`, exact normalized name) resolution, duplicate filtering, `external_game_source = 1` Steam mapping, IGDB cover URLs, cache (todo)
- games-wn573 — "Find in RAWG" preview + IGDB covers in the rail (todo)
- games-ff2bb — "Add from IGDB" direct add (backlog idea)

Decisions 2–5 above still hold, with the spike's corrections applied in the child tasks. Decision 4 stays: Find in RAWG, now the main path since only ~10% of retro similar entries have a Steam appId.
