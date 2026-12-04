---
id: integration-c115e
title: Spike — use live IGDB calls with Marco's Twitch credentials to check how good IGDB's similar_games lists are for about 5 of his retro games, whether RomM exposes the IGDB id it matched, and the working external_games query for Steam ids. The result decides whether integration-g9wtb is built or dismissed.
status: done
type: spike
context: integration
created: 2026-12-04
completed:
depends_on: []
blocks: [integration-g9wtb]
tags: [similar-games, igdb, romm, spike]
related_adrs: [0043]
related_research: [similar-games-data-sources-2026-12-04]
prior_art: [integration-jkbm1]
---

## Why
integration-g9wtb (IGDB as a second similar-games source) rests on unchecked assumptions. Nobody has looked at an IGDB `similar_games` list for a retro game, the RomM rom API might give the IGDB id directly, and the current `external_games` filter syntax is unverified because `category` is deprecated. A few live calls settle all three before any adapter, Settings card or schema change gets built, and they can show the feature isn't worth building at all.

## What
Throwaway probing only. No production code, no Settings card, and nothing persisted.

**Prerequisite (builder):** Marco creates a Twitch developer application (dev.twitch.tv → Applications) and gives the worker its client id and secret through environment variables `IGDB_CLIENT_ID` / `IGDB_CLIENT_SECRET`. The credentials must never be written to the repo, a test fixture or the task Outcome.

1. **Token:** `POST https://id.twitch.tv/oauth2/token?client_id=…&client_secret=…&grant_type=client_credentials`. Record the response shape (`access_token`, `expires_in`, `token_type`).
2. **RomM → IGDB id:** call `GET /api/roms/{id}` on Marco's RomM instance for 2–3 RomM-linked library games and record whether a top-level `igdb_id` (or an id inside `igdb_metadata`) is present and correct.
3. **Quality:** for about 5 of Marco's retro / RomM games (mix NES, SNES and one handheld title if available), fetch `fields name, similar_games.name, similar_games.first_release_date, similar_games.cover.image_id; where id = <igdbId>;` and list the similar games in the Outcome. Give a short judgement per game (good, mixed or poor) and say whether any list is empty.
4. **Steam mapping:** find the working `external_games` query that returns the Steam uid for a batch of IGDB game ids (`where game = (…) & external_game_source = <steam>` or whatever the live API accepts). Record the exact query string and the share of similar-game entries that have a Steam uid.
5. **Name + year resolution (RAWG-only games):** for 2 RAWG-only library games, try `search "<name>"; fields name, first_release_date; where …;` and record whether name + release year gives exactly one hit.
6. **Limits:** check the live IGDB docs page for the rate limit (4 req/s, 8 open requests) and the non-commercial terms, because the research reviewer could only confirm them against an old indexed copy.

**Stop-loss:** if, mid-spike, the mitigation is already known and cheap, record it and stop. In particular, if the first 3 quality checks give clearly poor or empty lists, stop there and recommend dismissing integration-g9wtb. The remaining questions don't matter then.

## Acceptance criteria
- [ ] The task Outcome records, per probed game, its IGDB id, the returned similar-games names, and a good / mixed / poor verdict.
- [ ] The Outcome states whether RomM's `GET /api/roms/{id}` exposes the IGDB id, naming the exact field path from a real response.
- [ ] The Outcome gives the exact, verified `external_games` query for Steam uids and the observed share of similar-game entries that carry one.
- [ ] The Outcome reports the name + year search result for the RAWG-only probes (unique hit / ambiguous / no hit).
- [ ] The Outcome ends with a recommendation: **build** integration-g9wtb (with any corrections to its plan) or **dismiss** it.
- [ ] No credential value appears anywhere in the diff or the Outcome (`git diff` / Outcome contain neither the client id nor the secret).

## Notes
- No code is expected to be committed. If a probe script is useful, keep it outside the repo or delete it before finishing.
- RomM credentials are already stored in Mediatheca's settings (integration-jkbm1). The worker can read them from the local dev DB or ask Marco.
- Research: `.agentheim/knowledge/research/similar-games-data-sources-2026-12-04.md` §3.

## Outcome

Spike run live on 2026-12-04. Nothing was persisted and no code was committed. Probe scripts lived in the session scratchpad outside the repo and read credentials at runtime. No credential value appears in this Outcome.

**1. Token.** `POST https://id.twitch.tv/oauth2/token?client_id=...&client_secret=...&grant_type=client_credentials` returns HTTP 200 with JSON keys `access_token`, `expires_in` (5651507 s, about 65 days) and `token_type` (`bearer`). Later calls send `Client-ID: <id>` and `Authorization: Bearer <token>` to `https://api.igdb.com/v4/<endpoint>` with an Apicalypse body.

**2. RomM exposes the IGDB id.** `GET /api/roms/{id}` returns a top-level **`igdb_id`** (integer). It was present for all 7 probed roms. The ids matched the IGDB entries by name every time, and the IGDB platform lists matched the RomM platform (NES, SNES). `igdb_metadata` holds ratings, genres, platforms and so on. It also has a `similar_games` key, but it was an empty list (`[]`) for all 7 roms, so RomM does not cache IGDB's similar games and a live IGDB call is still needed. No IGDB id resolution is needed for RomM-linked games. Other top-level id fields: `moby_id`, `ss_id`.

**3. Quality of `similar_games`** (query: `fields name, first_release_date, platforms.name, similar_games.name, similar_games.first_release_date, similar_games.cover.image_id; where id = <igdbId>;`). Every list had exactly 10 entries and none was empty. Every probed game was NES or SNES. No handheld title is in the library (every RomM-linked game is nes or snes).

| Game | IGDB id | Similar games | Verdict |
|---|---|---|---|
| Excitebike (NES) | 4600 | Mach Rider (1985); Golf (1984); Clu Clu Land (1984); TrackMania (2003); Wrecking Crew (1985); Elasto Mania (2000); Baseball (1983); Tennis (1984); Summer Games II (1985); Yie Ar Kung-Fu (1984) | mixed: right era and style, some are odd picks |
| Bubble Bobble (NES) | 194444 | Bubble Bobble 4 Friends (2019); Unravel Two (2018); Mega Man X (1993); Astral Ascent (2023); Degrees of Separation (2019); Rockman 2: Dr. Wily no Nazo (1988); Overwhelm (2018); Final Fantasy (1987); Wizball (1987); Legend of Hero Tonma (1989) | poor to mixed: only Bubble Bobble 4 Friends and Wizball fit, the rest is scattershot |
| Mega Man 2 (NES) | 1715 | Mega Man X (1993); Mega Man 6 (1993); Street Fighter 2010: The Final Fight (1990); Medabots AX (2002); Adventure Island II (1991); Super Mario Bros.: The Lost Levels (1986); Rockman 2: Dr. Wily no Nazo (1988); Final Fantasy (1987); Clock Tower (1995); Planet Alpha (2018) | mixed: includes the Japanese edition of itself (Rockman 2) |
| Mega Man X3 (SNES) | 1743 | Mega Man X2; Mega Man X4; Mega Man Zero 2; Mega Man 8; Mega Man 7; Mega Man X8; Mega Man Zero 4; Mega Man Zero; Mega Man ZX; Mega Man X5 | good (a whole series) |
| Mega Man X (SNES) | 1741 | Mega Man 6 (1993); Metroid II (1991); Clock Tower (1995); Rockman 2 (1988); Blaster Master (1988); Street Fighter 2010 (1990); Final Fantasy IV (1991); Final Fantasy (1987); Mega Man ZX (2006); Akumajou Densetsu (1989) | mixed: no X-series sequels, retro action/RPG mix |
| Disney's The Jungle Book (SNES) | 204616 | Hugo: The Quest for the Sunstones (2000); The Goonies (1986); Wardner (1987); Sorcery (1984); Run, Sackboy! Run! (2014); Wiz 'n' Liz (1993); Disney's The Jungle Book (1994); Rayman Mini (2019); Hook (1992); Shin Megami Tensei: Synchronicity Prologue (2017) | poor to mixed: several off-target entries, and it lists another Jungle Book entry |
| Mega Man 7 (SNES) | 1720 | Mega Man 8; Mega Man X2; Mega Man X3; Mega Man 3; Mega Man X; Mega Man (1987); Mega Man Zero 2; Mega Man X4; Mega Man 4; Mega Man II | good |

Summary: 2 good, 3 mixed, 2 poor-to-mixed, 0 empty. The first 3 checks were mixed, mixed and poor-to-mixed, not clearly poor or empty, so the stop-loss did not trigger and the remaining probes were run. Lists are strongest for games in a franchise (the sibling games fill the list) and weakest for standalone arcade or licensed games. Some entries are duplicate or regional entries of the same game, e.g. Rockman 2, Mega Man II, and a second Jungle Book. All 70 entries returned came with data. Cover was requested but not audited per entry.

**4. Steam mapping.** The deprecated `category = 1` filter on `external_games` returned 0 rows, so it must not be used. The working query is:

`POST /v4/external_games` with body `fields game,uid,external_game_source; where game = (<id1>,<id2>,...) & external_game_source = 1; limit 500;`

Source id 1 is `Steam` (confirmed through `POST /v4/external_game_sources` with `fields name; limit 50;`; GOG = 5, Epic = 26, Xbox Marketplace = 31). A row looks like `{"id":201143,"game":6480,"name":"Disney's The Jungle Book","uid":"561110","url":"https://store.steampowered.com/app/561110","external_game_source":1}`, where `uid` is the Steam app id as a string. Across the 7 probed games there were 70 similar-game entries (56 unique games). **7 of 70 entries (10%; 7 of 56 unique, 12.5%) carry a Steam uid.** That is expected for retro titles. Most similar games are not on Steam, so a Steam-only resolution would leave about 90% of the rail unresolvable. For the Steam-linked 10%, one batched query for all similar ids of a game is enough.

**5. Name + year resolution (RAWG-only games).** The query was `search "<name>"; fields name, first_release_date; where first_release_date >= <Jan 1 of year> & first_release_date < <Jan 1 of year+1>; limit 10;`.
- One Must Fall 2097 (1994): **unique hit** (id 14429, "One Must Fall: 2097"). Without the year filter it was also unique.
- DOOM (1993): **ambiguous** with the year filter. It returned Doom (673, the right one) plus 3 fuzzy hits (Lufia & the Fortress of Doom, Space Chase II: Fortress of Doom!, Ishar 2: Messengers of Doom). Adding an exact-name (normalized) match on the returned `name` gives one hit.
- Bonus check, Dune: Awakening (2025): ambiguous with the year filter, because DLC and expansions share the year (id 214394 is the base game, the others are DLC or expansions). The base game was found by adding `game_type = 0` (`game_type` is the current replacement for `category`).
- Conclusion: name + year alone is not enough. It needs a normalized exact-name match plus `game_type = 0` (main game), which in these probes gives exactly one hit.

**6. Limits and terms (live docs at https://api-docs.igdb.com/, fetched today).** "There is a rate limit of 4 requests per second. If you go over this limit you will receive a response with status code 429 Too Many Requests. You are able to have up to 8 open requests at any moment in time." Terms: "The IGDB.com API is free for non-commercial usage under the terms of the Twitch Developer Service Agreement"; commercial use needs a partnership through partner@igdb.com. This confirms what the research reviewer found against the older indexed copy. Mediatheca is a personal, single-user app, which is non-commercial.

**Recommendation: BUILD integration-g9wtb, with these corrections to its plan.**
- Get the IGDB id from RomM's `igdb_id` (top-level field of `GET /api/roms/{id}`) for RomM-linked games. This removes the need for any `external_games` lookup or name+year resolution for them. Use name + year only as a fallback for non-RomM games, with a normalized exact-name match and `game_type = 0` to reach one hit, and treat ambiguity as "no similar games" instead of guessing.
- Do not expect RomM to supply the list: `igdb_metadata.similar_games` was empty for all 7 roms. The adapter must call IGDB `games` with `similar_games.name, similar_games.first_release_date, similar_games.cover.image_id` itself, using a Twitch app-access token (about 65-day lifetime, cache it and refresh on 401).
- Use `external_games ... where game = (...) & external_game_source = 1` (not `category`) to map similar games to Steam app ids, but plan for only about 10% of retro similar entries to have one. A card for the other 90% needs to work from the IGDB id, name, year and cover alone (no Steam uid, no RAWG id), or the rail will mostly be empty for retro games.
- Expect mixed quality: good for franchise games, scattershot for standalone ones. Filter duplicates and regional editions of the source game where easy (compare names, drop the game itself). The feature is useful enough because the 30-day cache means one IGDB call per game per month, far below the 4 req/s and 8 open request limits.
- The IGDB source is only worth building for non-Steam (RomM) games. For Steam-owned games the existing Steam "More like this" source (ADR-0092) already covers the rail, so do not call IGDB for them.
- Caveat for scoping: no handheld title is in the library (all RomM-linked games are nes or snes), so handheld quality was not checked.
