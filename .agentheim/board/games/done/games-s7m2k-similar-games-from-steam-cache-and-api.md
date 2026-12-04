---
id: games-s7m2k
title: Similar games, server side — a Steam-linked game's "More like this" list is fetched on demand, cached, and served with each entry marked as in the library or not
status: done
type: feature
context: games
created: 2026-12-04
completed:
depends_on: []
blocks: [games-h4xqd]
tags: [similar-games, steam, game-detail, metadata-cache]
related_adrs: [0043, 0059, 0092]
related_research: [similar-games-data-sources-2026-12-04]
prior_art: [games-ev65k, games-b8xnw, games-k3vps]
---

## Why
Looking at a game, Marco wants to see what else is like it — both games he already has (a reason to go play one) and games he doesn't (a reason to add one). This task supplies the data; games-h4xqd puts it on the game detail page.

## What
A **similar games** list per game: an ordered list of other games an external source considers similar to this one. In this task the only source is Steam's "More like this", so only Steam-linked games get a list.

**Fetching (2 HTTP requests per game, both without key, login or cookies — verified live 2026-12-04, see the research report's addendum):**
1. `GET https://store.steampowered.com/recommended/morelike/app/{appid}/` — parse only the container with `id="released"` (class `similar_grid_ctn`); each `a.similar_grid_capsule` carries `data-ds-appid`. 18 entries were seen for both test apps. The sections after it (Upcoming Releases, Free Games, Free Demo, New Releases, Top Sellers — other container ids) are generic store filler and must not be read. The entries carry no name.
2. `GET https://api.steampowered.com/IStoreBrowseService/GetItems/v1/?input_json=…` with all appIds from step 1 in one call, requesting `include_basic_info`, `include_assets`, `include_release`. Per item: `name`, `type` (0 = game), `basic_info.short_description`, `release.steam_release_date`, and `assets` (`asset_url_format` + `library_capsule` for the portrait 600x900 cover, `header` as the landscape fallback).

Both calls go through the existing storefront throttle (`Steam.throttleStorefrontCall`).

**Caching (cache tier, ADR-0043 — a third party's description, re-derivable, never an event):** a new table keyed on `(game slug, position)` holding, per similar game: source (`Steam` for now — the column exists so a second source can be added, see integration-g9wtb), Steam appId, name, short description, release year, cover URL (portrait), fallback cover URL (landscape); plus a per-game "fetched at" stamp. Cover images are **hotlinked from Steam's CDN**, not downloaded into `images/` — up to 18 covers per game for games that are mostly never opened is not worth storing.

**When it is fetched — on demand, not by a nightly job:** the list is fetched the first time it is asked for and whenever the cached copy is older than 30 days. A stale copy is still returned immediately while the refresh happens, so only the very first view of a game waits (about 3 s under the throttle). No backfill job: most library games are never opened in any given month, and scraping hundreds of pages nightly for them buys nothing.

**In-library marking is computed at read time, never cached:** each cached entry is matched against the library by Steam appId (`GameProjection.findBySteamAppId`) when the list is served, so adding a game flips its mark everywhere at once, and removing one flips it back.

**API:** a new `IMediathecaApi` method, `getSimilarGames: slug -> Async<SimilarGame list>`. `SimilarGame` carries the cached fields plus `InLibrary: SimilarGameLibraryEntry option` — when present: the library game's slug, name, cover ref and status.

## Acceptance criteria
- [ ] For a game with a Steam appId, `getSimilarGames` returns the entries of the morelike page's `#released` container in Steam's order, each with appId, name, short description, release year and cover URLs; nothing from the page's other sections appears. Covered by a parser test against a saved HTML fixture and a decoder test against a saved `GetItems` JSON fixture.
- [ ] Entries whose `GetItems` `type` is not 0 (game), entries `GetItems` reports as unsuccessful or not visible, and the game itself are left out.
- [ ] An entry whose appId belongs to a library game has `InLibrary` set to that game's slug, name, cover ref and status; all others have `InLibrary = None`. Adding the game to the library afterwards makes the next `getSimilarGames` call return it as in the library, with no re-fetch from Steam.
- [ ] A second call within 30 days makes no HTTP request. A call with a cached copy older than 30 days returns the cached copy and refreshes it, so the following call returns the new list. The clock is a parameter, so both are tested without sleeping.
- [ ] A game without a Steam appId returns an empty list and makes no HTTP request.
- [ ] A failed fetch (network error, non-200, `#released` container missing) returns the cached copy if there is one, an empty list otherwise, never an error to the client; it does not stamp "fetched at", so the next call tries again. One retry on a connection-level failure.
- [ ] No event is appended and no projection handler is involved; rebuilding projections leaves the similar-games cache untouched.
- [ ] `npm test` and `npm run build` pass.

## Notes
- Research: `.agentheim/knowledge/research/similar-games-data-sources-2026-12-04.md` (reviewer verdict PASS; the addendum holds the live-verified markup and the `GetItems` response shape).
- Decided with Marco 2026-12-04: external list only — no similarity computed from the library's own genres or facets. One list, one meaning of "similar".
- Follow the shape of the existing Steam store scrapers in `Steam.fs` (`getDeckCompatibility` / `decodeDeckCompatFromHtml`: a pure decode function over the HTML string, tested separately from the HTTP call) and `MetadataCache.fs` for the table and its queries.
- The morelike page is undocumented HTML and can change without notice — hence the fail-soft criterion. Not verified: rate-limit behaviour under sustained use and behaviour from the production server's IP; the on-demand design keeps volume low.
- A mature-rated app (1091500) returned the full page without age-gate cookies, so none are needed here, unlike the Deck-compat scrape.
- Whether this warrants an ADR (on-demand cache with age refresh instead of the BC's usual cursor-driven backfill) is the worker's call; it is a deliberate departure from the four existing backfills.

## Outcome

Implemented the server side of "similar games" for Steam-linked games.

- **Shared** (`src/Shared/Shared.fs`): `SimilarGameSource` (`SteamStore`), `SimilarGameLibraryEntry` (slug, name, cover ref, status), `SimilarGame` (source, Steam appId, name, short description, release year, portrait `CoverUrl`, landscape `FallbackCoverUrl`, `InLibrary`) and the API method `getSimilarGames: string -> Async<SimilarGame list>`. `SteamAppId` on each entry lets games-h4xqd open a preview with "Add to library" for not-yet-owned entries.
- **Steam adapter** (`src/Server/Steam.fs`): pure `decodeMoreLikeFromHtml` (reads only the `id="released"` container's `data-ds-appid`s and stops at the next section), pure `decodeStoreBrowseItems` (keeps page order and drops non-games, unsuccessful or invisible items and the game itself; builds cover URLs from `asset_url_format`), and `getSimilarGames` (two throttled requests via `throttleStorefrontCall`, one retry on a connection-level failure, never throws).
- **Cache** (`src/Server/MetadataCache.fs`, `Administration.fs`): tables `similar_game_cache` and `similar_game_fetch`, registered as `Cache` in `Administration.tableRegistry`. They are populated by `readSimilarGames` and `replaceSimilarGames`.
- **Orchestration** (`src/Server/SimilarGames.fs`, wired in `Api.fs`): fetch on first request, a 30-day age rule with stale-while-refresh, a fail-soft path that never stamps `fetched_at`, and in-library marking at read time via `GameProjection.findBySteamAppId`.
- **Tests** (`tests/Server.Tests/SimilarGamesTests.fs`, 12 tests): parser against an HTML fixture with filler sections; decoder against a GetItems JSON fixture; two-request and retry behaviour; cache hit with no HTTP; library flip with no re-fetch; stale refresh with an injected clock and background runner; no appId means no HTTP; failure handling; no event appended and the cache surviving a projection rebuild. The full Expecto suite passes (1119 tests). `npm run build` was run from a copy at a path without `&` and passes.
- ADR-0092 records the on-demand departure from the BC's backfills.
- Not verified live: Steam rate limits under sustained use and behaviour from the production IP. No network calls were made.
