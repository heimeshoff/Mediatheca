---
topic: Data sources for a "similar games" list per video game
date: 2026-12-04
requested_by: caller
related_tasks: []
---

# Research: Similar-games data sources

## Question
Which external sources can supply a similar-games list for a game that carries a RAWG id, optionally a Steam appId, optionally a RomM id, and which fits a single-user self-hosted app best?

## Summary
- **Steam `/recommended/morelike/app/{appid}/` works without login** (fetched live for app 620, via a WebFetch proxy, not the app's own HttpClient). It returned 18 "Similar to Portal 2" items with appIds, names and capsule images, plus unrelated sections (upcoming, free, demos, new releases, top sellers). It is HTML scraping with no documented contract. Best quality for Steam games; zero credential.
- **RAWG `/games/{id}/suggested` is NOT on the free plan.** The RAWG pricing page lists "Similar games" under Business [3]; a third-party summary says Business/Enterprise only [7]. Free plan = 20,000 req/month, non-commercial per pricing page [3] (the ToS page says free commercial use up to limits [4]; the two pages disagree).
- **IGDB `similar_games` is the best non-Steam source** (array of IGDB game ids, free for non-commercial use, needs a Twitch client id and secret, 4 req/s) [5]. Costs: a new credential, and mapping IGDB ids to Steam appId (via `external_games`, uid) or RAWG id (name matching only, unverified).
- **DIY tag overlap** (Steam store tags / SteamSpy tags with vote counts, RAWG tags/genres) is feasible and fully local but needs data for every candidate game, not just library games. Candidates outside the library are the problem. No source found that benchmarks it against Steam's own "More like this".
- **Recommended chain:** Steam morelike (if appId) -> IGDB similar_games (if user supplies Twitch credentials, for non-Steam/retro) -> local RAWG tag/genre overlap among library + cached games as a last resort. Details below.

## Findings

### 1. Steam "More like this"
- Live fetch of `https://store.steampowered.com/recommended/morelike/app/620/` returned the "Similar items" page for Portal 2. The page content loaded without login; the page also contains sign-in links and the fetch tool reported a redirect to a login URL, but content was present. No age gate appeared (Portal 2 is not age-gated; mature titles NOT tested) [1].
- "Similar to Portal 2" section: 18 items with appId + name (400 Portal, 2001120 Split Fiction, 1426210 It Takes Two, 49520 Borderlands 2, ...). Capsule images present (~75 tiles in total across 6 sections). The other sections (Upcoming, Free, Demo, New Releases, Top Sellers) are generic and must be ignored by a parser. Note some demo tiles had mismatched link vs image ids, so parse the app id from the link href and be careful with image URLs [1].
- Results looked mixed: includes unreleased/recent games and a few odd matches (e.g. Call of Duty: WWII, Far Cry 6 for Portal 2). Cover images can be built from the standard `cdn` capsule URL by appId (UNVERIFIED pattern; use appdetails `header_image` as the known path).
- The store app page `https://store.steampowered.com/app/620/` as rendered by the fetch tool had NO "More like this" block (only a soundtrack "Recommended" DLC item) and 20 user tags. The block may be JS-loaded, so it is not a reliable source [2].
- NOT VERIFIED live: any JSON variant (`IStoreBrowseService`, `IStoreQueryService`, `/recommended/morelike` ajax). I did not find or confirm a documented per-app similar-games JSON endpoint. NOT VERIFIED: behaviour from a server IP, rate limits, age-gate with `birthtime`/`mature_content` cookies for mature games, and Steam ToS stance on scraping (the app already scrapes the store at ~1 req/1.5 s, same risk class). Regional/currency variance is visible (prices in euros), so pass `cc`/`l` if you need stable output.
- Not documented by Valve as an API, so markup can change without notice. Treat as best-effort; cache per appId and fail soft.

### 2. RAWG
- Pricing page lists plans: Free 20,000 requests/month, non-commercial; Business 50,000/month, commercial; Enterprise 1,000,000/month. "Similar games based on computer vision" is a data feature, and "Similar games" is listed under Business [3]. The docs page I fetched did not name `/games/{id}/suggested` [3]. A search summary states `games/{id}/suggested` is restricted to business/enterprise and describes it as visually similar games [7]. The Business price shown appeared to be $149/m but attribution was ambiguous [3]. NOT VERIFIED with a live call (would need the user key; I had no way to run an authenticated call).
- Free-plan terms: attribution and an active link back to RAWG on every page where RAWG data is used; the ToS (updated 2021) does not explicitly permit caching/storing API data [4]. This matters since the app caches RAWG data in SQLite, but is already in place.
- Other RAWG routes: `/games/{id}/game-series` (same series) and `/games/{id}/additions` are documented in public RAWG API descriptions but I could not confirm them on the docs page fetched [3]; UNVERIFIED here. Tag/genre filtering via `/games?tags=...&genres=...&ordering=-rating` is standard and available on the free plan (UNVERIFIED live). This is the only free "similarity" route on RAWG and costs 1 request per query.

### 3. IGDB
- Auth: register a Twitch developer app, POST `https://id.twitch.tv/oauth2/token` with client_id, client_secret, `grant_type=client_credentials` -> access_token with `expires_in`; each call sends `Client-ID` and `Authorization: Bearer` headers [5].
- Limits: 4 requests/second, up to 8 open requests, 429 on excess [5].
- Terms: free for non-commercial use under the Twitch Developer Service Agreement; commercial needs partnership [5]. A personal self-hosted app qualifies. The user must create their own Twitch app (same pattern as the RAWG key).
- `similar_games` on Game: "Array of Game IDs" [5]. I found no documentation of how it is computed or its accuracy (searched; nothing) [6]. Coverage for retro/console titles is expected to be better than Steam/RAWG-based options because IGDB is console-heavy (general knowledge; UNVERIFIED).
- Mapping: `external_games` has `uid` (the other service's id) and `game` (IGDB id); Steam = category 1, GOG = 5, but the `category` field is marked deprecated in favour of `external_game_source` [5]. Community wrappers query `external_games` with `uid = "<steamAppId>"` and a Steam filter to get the IGDB id [6]; exact current filter syntax UNVERIFIED. IGDB has no RAWG id, so RAWG <-> IGDB needs name (+ release year) matching or going through Steam appId. Returning IGDB similar games to an importable id requires a second `external_games` call to get Steam uid (batchable in one query with `where game = (ids)`), and many retro games have no Steam id, leaving only name + IGDB cover for the "not in library" row, and then a RAWG name search to import. No live IGDB call was possible (credential).

### 4. Other sources (brief)
- **SteamSpy** `api.php`: `appdetails` returns tags with vote counts, genre, owners; 1 req/s (60 s for `all`), data refreshed daily; also `tag` and `genre` listings [8]. No similar-games request. Good for DIY. Steam-only. Service has historically been intermittently unreliable (general knowledge, UNVERIFIED).
- **GOG, OpenCritic, Wikidata:** not checked in depth; no similar-games endpoint known to me. Wikidata has Steam appId / IGDB id properties that can map ids (mass-import blog [6]) but no similarity. Treat as not useful for this.
- **Community datasets** (Steam games datasets on Hugging Face etc.) exist but are static dumps [6]; not suitable for a live library.

### 5. DIY similarity
- Steam store page tags (weighted by rank order only; the page showed 20 tags [2]) or SteamSpy tags with vote counts [8]; Steam genres/categories from appdetails (already fetched). RAWG offers tags and genres per game (no weights; UNVERIFIED live).
- Practice: many hobby projects use cosine similarity over tag vectors, with votes as weights, sometimes plus TF-IDF of descriptions [9][10]. One academic project removed play-mode tags (co-op, singleplayer) as non-descriptive [10]. I found NO benchmark comparing tag similarity against Steam's own "More like this", so "how good" is unanswered. Steam's feature is presumably behavioural/collaborative (UNVERIFIED), so tag overlap would differ and tend to return same-genre popular titles.
- Fundamental limit: local similarity only ranks games whose tags you hold. For out-of-library candidates you need a candidate pool: RAWG `/games?tags=` queries (cost: requests) or SteamSpy `tag` lists, then tags per candidate (extra fetches). Without a pool it can only rank library games and will not suggest new ones.

## Comparison

| Source | Credential | Steam | Non-Steam / retro | Data returned | Ids for import | Reliability / ToS risk | Call cost |
|---|---|---|---|---|---|---|---|
| Steam morelike HTML | none | good (18 items seen) | none | appId, name, capsule image | Steam appId | Undocumented HTML, can break; scraping grey area, same class as existing scraping; age-gate untested | 1 page / game, throttled 1.5 s, cache |
| RAWG `/suggested` | RAWG key + Business plan | n/a | n/a | "visually similar games" | RAWG id | Not on free plan [3][7]; unverified live | 1 / game |
| RAWG tags/genre query | RAWG key (free) | ok | ok (RAWG covers consoles) | games, cover, ids; no similarity ranking | RAWG id | Official API; free plan 20k/month non-commercial, attribution [3][4] | 1+ per game, quota |
| IGDB `similar_games` | Twitch client id + secret | good via external_games | best expected | IGDB ids (expand for name/cover) | IGDB id -> Steam uid via external_games; RAWG by name | Official; free non-commercial [5] | token + 1-2 queries; 4 req/s |
| SteamSpy | none | tags w/ votes | none | tags, genre, owners | appId | Unofficial, 1 req/s [8] | 1 / game |
| DIY tag overlap | none beyond above | ok | ok via RAWG tags | computed | whatever pool provides | Local; quality unbenchmarked | Needs candidate-pool fetches |

## Recommendation
1. **Steam appId present:** scrape `recommended/morelike/app/{appid}/`, parse only the "Similar to" section (appId from hrefs), cache in SQLite with the other third-party metadata, refresh in the nightly backfill. For names/images use the existing appdetails path (header_image). Fail soft if markup changes. Verify mature-game behaviour (send age-gate cookies as the existing scraper does) before shipping.
2. **No Steam appId (retro/RomM, RAWG-only):** if the user is willing to create a Twitch app, use IGDB `similar_games`. Resolve the game to an IGDB id by name + year search (or RAWG-stored external ids if any), and map results to Steam appIds via `external_games` where possible; otherwise import via RAWG name search. Make the IGDB credential optional.
3. **Last fallback (no credentials):** local similarity from RAWG genres/tags (RAWG `/games?genres=&tags=` pool, rank by tag Jaccard/cosine), labelled as "same genre/tags" rather than "similar".
4. Do not rely on RAWG `/suggested` unless the user has a Business key.

## Addendum — direct verification from the development machine (2026-12-04)

Run with plain `curl` (browser User-Agent, no cookies, no login) after the report was written; closes several of the open questions below.

- `recommended/morelike/app/{appid}/` returned HTTP 200 and ~160 KB of HTML for both app 620 (Portal 2) and app 1091500 (Cyberpunk 2077, a mature-rated title) — **no age gate, no cookies needed**. One of three requests failed at connection level and succeeded on retry, so a retry is warranted.
- The similar list is the container `<div class="recommendation_area_ctn similar_grid_ctn" id="released">`. It held exactly **18** `a.similar_grid_capsule` entries for both apps, each with `data-ds-appid="…"`. The generic sections that follow (Upcoming Releases, Free Games, Free Demo, New Releases, Top Sellers) are separate containers (`id="demogames3"`, `"newreleases"`, `"topselling"`, …) introduced by `h2.morelike_section_divider` — a parser takes `#released` only.
- The entries carry **no game name** (no `alt` text) — only the appId, tag ids and a landscape capsule image.
- `https://api.steampowered.com/IStoreBrowseService/GetItems/v1/?input_json=…` answers **without an API key**, accepts many appIds in one call, and returns per item: `name`, `type` (0 = game), `basic_info.short_description`, `release.steam_release_date`, and `assets` (`asset_url_format` plus `library_capsule` = `library_600x900.jpg`, the portrait poster; `header`; `main_capsule`). So names, descriptions and poster-shaped covers for all 18 similar games cost **one** extra call, not 18 `appdetails` calls.
- Net cost of a Steam similar-games lookup: 2 HTTP requests per game.
- Still unverified: rate-limit behaviour under sustained use, and behaviour from the production server's IP.

## Sources
1. https://store.steampowered.com/recommended/morelike/app/620/ — live fetch 2026-12-04 via WebFetch (proxy, not server IP).
2. https://store.steampowered.com/app/620/ — live fetch 2026-12-04; no similar block, tags listed.
3. https://rawg.io/apidocs — plan limits, "Similar games" under Business (fetched 2026-12-04; summarised by fetch tool).
4. https://rawg.io/tos_api — API terms, updated 2021-03-01.
5. https://api-docs.igdb.com/ — auth, limits, non-commercial terms, similar_games, external_games fields (fetched 2026-12-04).
6. Web search results on IGDB external_games lookup (community Go wrappers; Wikidata Steam import blog https://connorshea.gitlab.io/blog/mass-import-wikidata.html) — secondary.
7. Web search results on RAWG suggested endpoint (https://pypi.org/project/rawg/, withone.ai summaries) — secondary, single-source claim.
8. https://steamspy.com/api.php — API methods, 1 req/s, tags with votes.
9. https://awesome.ecosyste.ms/projects/github.com%2Fadrianklessa%2Fsteamscout and DataCamp notebook — hobby tag-cosine projects, no benchmark.
10. https://homepages.tuni.fi/konstantinos.stefanidis/docs/qauca19.pdf — GameRecs, vote-weighted tags.

## Open questions
- Does morelike work from the server (IP, headers), for age-gated apps, and what is the rate-limit behaviour? Needs a live test from the app's HttpClient.
- Real RAWG `/suggested` response on a free key (expect 401/403) and existence of `/game-series` in current docs; needs the user key.
- IGDB live calls (token, `similar_games`, `external_games` filter syntax) need Twitch credentials.
- Any JSON endpoint for Steam similar games (`IStoreBrowseService` etc.): not found.
- Quality comparison of tag-overlap vs Steam morelike: no source found.
- Tools available to me did not include a shell, so all "live" checks were WebFetch only.
