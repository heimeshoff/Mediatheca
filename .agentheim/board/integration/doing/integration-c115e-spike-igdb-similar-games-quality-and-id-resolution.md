---
id: integration-c115e
title: Spike — use live IGDB calls with Marco's Twitch credentials to check how good IGDB's similar_games lists are for about 5 of his retro games, whether RomM exposes the IGDB id it matched, and the working external_games query for Steam ids. The result decides whether integration-g9wtb is built or dismissed.
status: doing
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
