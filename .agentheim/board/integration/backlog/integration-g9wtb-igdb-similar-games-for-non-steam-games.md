---
id: integration-g9wtb
title: IGDB as a second similar-games source — games without a Steam appId (RAWG-only and RomM retro games) get a Similar games list from IGDB, using Twitch credentials entered in Settings
status: backlog
type: feature
context: integration
created: 2026-12-04
completed:
depends_on: [games-s7m2k]
blocks: []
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

## Acceptance criteria
Not yet written — the open questions below decide them.

## Notes
**Open questions — to settle in refinement, most need a live IGDB call with Marco's Twitch credentials:**
1. **Resolving a library game to an IGDB id.** For RomM games: does RomM's rom API expose the `igdb_id` it matched the ROM with (RomM's default metadata priority puts IGDB first)? If so, RomM games resolve exactly, with no name matching. For RAWG-only games: IGDB has no RAWG id, so this is a name + release-year search — how reliable is it, and what happens on an ambiguous or missing match (show nothing, or let the user pick)?
2. **Importing a similar game that has no Steam appId.** games-h4xqd's "Add to library" goes through `addGameFromSteam`. An IGDB-only result (most retro titles) has no appId; the only existing import path is a RAWG name search. Is that acceptable, should the preview offer "search RAWG for this" instead of a direct add, or does such an entry get a preview without an add button?
3. **In-library matching for entries without a Steam appId.** games-s7m2k matches on Steam appId only. IGDB entries need a second key — an IGDB id stored on the library game (a new external id, like `RommRomId`?) or name matching.
4. **Current `external_games` filter syntax.** The `category` field is deprecated in favour of `external_game_source`; the exact query for "Steam uid of these IGDB games" is unverified.
5. **Quality.** How `similar_games` is computed is undocumented. Worth eyeballing the lists for a handful of Marco's retro games before building the whole path — if they are poor, this task should be dismissed rather than built.

- Research: `.agentheim/knowledge/research/similar-games-data-sources-2026-12-04.md`, section 3. IGDB limits as documented: 4 requests/second, free for non-commercial use under the Twitch Developer Service Agreement. The reviewer could only confirm these against an old indexed copy of the IGDB docs — re-check the live page.
- Likely splits once the questions are answered: Settings card + token handling; the adapter and cache write; the import path for non-Steam results.
- Frontend parts (Settings card, any preview change) depend on `design-system-001`.
