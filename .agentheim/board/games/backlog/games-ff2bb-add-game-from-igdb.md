---
id: games-ff2bb
title: Add from IGDB — a not-owned IGDB similar-games entry without a Steam appId gets a primary "Add to library" action that creates the game from IGDB data (name, year, genres, summary, cover, backdrop) with IgdbId as its external id; "Find in RAWG" stays as a secondary action
status: backlog
type: feature
context: games
created: 2026-12-04
completed:
depends_on: [integration-sk80c, design-system-001]
blocks: []
tags: [similar-games, igdb, add-game]
related_adrs: [0043, 0045, 0092]
related_research: [similar-games-data-sources-2026-12-04]
prior_art: [games-h4xqd, games-wn573, games-k3vps]
---

## Why
The IGDB spike (integration-c115e) showed only ~10% of retro similar-game entries have a Steam appId, so nearly every not-owned IGDB card ends in "Find in RAWG" (games-wn573): a search step and a manual pick. A direct "Add from IGDB" makes adding a retro game from the rail one click.

## What
A third creation path beside RAWG's `addGame` and Steam's `addGameFromSteam`, modeled directly on `addGameFromSteamCore` (`src/Server/Api.fs`).

**Domain: no new event.** The game is created with the existing `Add_game` / `Game_added_to_library` (`RawgId = None`, `RawgRating = None`), then the IGDB id is recorded with the existing idempotent `Set_igdb_id` / `Game_igdb_id_set` (integration-sk80c), the same way the Steam path follows `Add_game` with `Set_steam_app_id`.

**Contract:** a new `addGameFromIgdb: AddGameFromIgdbRequest -> Async<Result<AddGameOutcome, string>>` on `IMediathecaApi`, where `AddGameFromIgdbRequest = { IgdbId: int; SkipDuplicateCheck: bool }`. The server fetches the game data itself. It does not trust client-sent metadata.

**Server flow (`addGameFromIgdbCore`):**
1. No IGDB credential stored → `Error` (nothing written, no IGDB call).
2. Duplicate check, skipped when `SkipDuplicateCheck`: by `IgdbId` (`GameProjection.findByIgdbId`), then by exact case-insensitive name (`GameProjection.findByName`) → `Duplicate_found`, as on the Steam path.
3. One IGDB `POST /v4/games` for the id, requesting name, `first_release_date`, `summary`, `genres.name`, `cover.image_id`, `artworks.image_id`, `screenshots.image_id`, and the official website (verify the `websites` type field name live; IGDB deprecated `category` on several endpoints, see sk80c). Goes through the existing `Igdb` token cache and throttle.
4. Map onto `GameAddedData`: `Name` = IGDB name; `Year` = year of `first_release_date` (0 if absent, the existing unknown-year convention; slug falls back as on the Steam path); `Genres` = IGDB genre names; `Description` = `summary` as plain text (no HTML on the event, ADR-0043); `ShortDescription` = ""; `WebsiteUrl` = official site if present.
5. Images, downloaded into the `images/` cache like the Steam path, never hotlinked. Cover from `cover.image_id` (`t_cover_big` or larger) → `posters/game-{slug}.jpg`. Backdrop from the first artwork, else the first screenshot (`t_1080p`) → `backdrops/game-{slug}.jpg`. No image available or download failed → `None`, and the add still succeeds.
6. Write the identity card (`MetadataCache.upsertGameIdentityCard`) on this creation path, never in the projection (ADR-0045), with the summary as the description.

**Client:** in the Similar games preview, a not-owned entry with `IgdbId = Some _` and `SteamAppId = None` shows **"Add to library"** (IGDB add) as the primary action and **"Find in RAWG"** as a secondary one. `Duplicate_found` uses the same "open existing / add as duplicate / cancel" handling as the other add paths. When the add succeeds, the rail entry flips to in-library (it matches by IgdbId at read time; the list is refetched or marked locally). Entries with a Steam appId keep today's Steam "Add to library", unchanged.

**Out of scope:**
- No RAWG lookup or RawgId, ever, on this path. The game stays IGDB-only.
- No play facets from IGDB `game_modes`. Facets stay Auto/empty and can be overridden by hand.
- No IGDB source in the Games search modal.
- No release-date cache (games-ev65k is Steam-only).

## Acceptance criteria
- [ ] With no IGDB credential stored, `addGameFromIgdb` returns `Error`, writes no event, and makes no IGDB call (server test).
- [ ] Adding an IGDB id not in the library emits `Game_added_to_library` with `RawgId = None`, then `Game_igdb_id_set` with that id; name, year, genres, plain-text description and website come from the stubbed IGDB response (server test).
- [ ] An IGDB response without `first_release_date` creates the game with `Year = 0` and a valid unique slug (server test).
- [ ] A game whose `IgdbId` already exists in the library, or whose name exactly matches an existing game (case-insensitive), returns `Duplicate_found` and writes nothing, unless `SkipDuplicateCheck` is set (two server tests).
- [ ] The cover is downloaded from IGDB's image CDN into `posters/game-{slug}.jpg`, and the backdrop from the first artwork, falling back to the first screenshot, into `backdrops/game-{slug}.jpg`. With no images, `CoverRef`/`BackdropRef` are `None` and the add still succeeds (server tests, stubbed HTTP).
- [ ] The identity card is written with the IGDB summary on this creation path (server test reads `game_metadata_cache`).
- [ ] The event payload never carries HTML (server test with an HTML-looking summary is optional; minimum: the field is the plain `summary` string).
- [ ] After the add, `getSimilarGames` for the source game marks that entry `InLibrary = true` via IgdbId (server test).
- [ ] The Similar games preview for a not-owned entry with `IgdbId = Some _` and `SteamAppId = None` dispatches the IGDB add from its primary action, while "Find in RAWG" stays available (client unit test on `State.update`, or a `Views` test if the project's client tests cover views).
- [ ] `npm run build` and `npm test` pass.
- [ ] In the running app, adding a retro game from the rail opens its new detail page with an IGDB cover and backdrop, and the rail card now shows as owned. [human-eye]

## Notes
- **Template:** `addGameFromSteamCore` in `src/Server/Api.fs` (duplicate check, slug, `Add_game` then external-id command, image downloads, identity card). `Igdb.fs` already has the token cache, `post`, `Throttle`, `coverUrlOf`, and the `escapeApicalypse` helper.
- **Client keying:** `Open_similar_preview` / `Similar_add_completed` in `Pages/GameDetail/Types.fs` were keyed on `steamAppId` (games-h4xqd). sk80c/wn573 introduced a rail identity key (Steam appId, else negated IGDB id). Reuse that key for the IGDB add's in-flight and completed state rather than adding a second keying scheme.
- **Description backfill:** `MetadataCache.findGamesNeedingDescriptionBackfill` only selects games with a `steam_app_id` or `rawg_id`, so an IGDB-only game is never a candidate. That is fine: the summary is written at creation. No stamp is needed, but stamping `description_fetched_at` at add would also be harmless.
- **npm build in the worktree:** the `&` in the repo path broke `npm run build` for integration-sk80c's worker. A worker may need to verify via `dotnet build src/Client/Client.fsproj` plus a build from a path without `&`.
- Refined 2026-12-15 with Marco. Decisions: primary IGDB add with Find in RAWG kept as secondary; IGDB-only (no RAWG linking); cover and backdrop downloaded locally; no facets from game_modes; no new event (reuse `Add_game` + `Set_igdb_id`).
