# Protocol

Chronological log of everything that happens in this project.
Newest entries on top.

---

## 2026-12-17 14:13 -- Work session ended
## 2026-11-17 13:38 -- Modeling / Captured: games-cfpnt - Game detail page — always show the Play History card, with an empty state when a game has no play sessions, so its "+" can log the first manual session

**Type:** Modeling / Capture
**BC:** games
**Filed to:** todo
**Summary:** Always render the Play History card on the game detail page with an empty state, so the + button can log the first manual session for untracked (non-Steam/RomM) games like WoW. Client-only.

---

## 2026-09-28 16:20 -- Modeling / Dismissed: integration-f8ncw

**Type:** Modeling / Dismiss
**Dismissed:**
- integration-f8ncw - RomM Play boots the game directly — the game page's Play button starts EmulatorJS via RomM's console-mode route and resumes the rom's newest save state, instead of landing on RomM's pre-game setup screen (integration)

---

## 2026-09-28 16:20 -- Task bounced: integration-f8ncw - RomM Play boots the game directly — the game page's Play button starts EmulatorJS via RomM's console-mode route and resumes the rom's newest save state, instead of landing on RomM's pre-game setup screen

**Type:** Work / Task bounced
**BC:** integration
**From → To:** doing → backlog
**Reason:** Feature reverted on main (fc8a8f7); task is being deleted at the builder's request.

---

## 2026-09-28 15:25 -- Task verified and completed: series-q7vhm - Series detail Next Up card — the "Next episode airs …" line names the episode that airs; when it isn't the Next Up episode shown above it (or the series is caught up), the line spells out its season and episode number

**Type:** Work / Task completion
**Task:** series-q7vhm - Series detail Next Up card — the "Next episode airs …" line names the episode that airs; when it isn't the Next Up episode shown above it (or the series is caught up), the line spells out its season and episode number
**Summary:** Series detail Next Up card's air-date line names the airing episode — 'Airs <date>' when it is the Next Up episode shown above, 'Season N, Episode M airs <date>' when it differs or the series is caught up, generic wording when no cached episode matches
**Duration:** 9m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 3
**Tests added:** 5
**ADRs written:** none

---

## 2026-09-28 15:17 -- Batch started: [integration-f8ncw, series-q7vhm]

**Type:** Work / Batch start
**Tasks:** integration-f8ncw - RomM Play boots the game directly — the game page's Play button starts EmulatorJS via RomM's console-mode route and resumes the rom's newest save state, instead of landing on RomM's pre-game setup screen, series-q7vhm - Series detail Next Up card — the "Next episode airs …" line names the episode that airs; when it isn't the Next Up episode shown above it (or the series is caught up), the line spells out its season and episode number
**Parallel:** yes (2 workers — the whole ready set; different BCs, no shared source files: integration-f8ncw is server-side RomM adapter + redirect route, series-q7vhm is client-only NextUpCard.fs)

---

## 2026-09-28 15:11 -- Modeling / Captured: series-q7vhm - Series detail Next Up card — the "Next episode airs …" line names the episode that airs; when it isn't the Next Up episode shown above it (or the series is caught up), the line spells out its season and episode number

**Type:** Modeling / Capture
**BC:** series
**Filed to:** todo
**Summary:** The Next Up card's air-date line names the episode that airs: 'Airs <date>' when it is the Next Up episode shown above, 'Season N, Episode M airs <date>' when it differs or the series is caught up. Client-only; derived from Seasons by matching NextEpisodeAirDate.

---

## 2026-09-28 15:02 -- Modeling / Captured: integration-f8ncw - RomM Play boots the game directly — the game page's Play button starts EmulatorJS via RomM's console-mode route and resumes the rom's newest save state, instead of landing on RomM's pre-game setup screen

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** RomM's /rom/{id}/ejs player always shows a pre-game setup screen; the Play button will route through a Mediatheca redirect endpoint to RomM's console-mode /console/rom/{id}/play route, which boots immediately, passing ?state= for the rom's newest save state (fresh boot fallback). Ruffle/js-dos/PICO-8 keep their routes.

---

## 2026-09-28 13:21 -- Work session ended

**Type:** Work / Session end
**Duration:** 10m
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** integration-k7tw2: 1
**Commits:** 2
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean

---

## 2026-12-17 14:13 -- Task verified and completed: integration-k7tw2 - IGDB settings card links to the Twitch developer console where the client id and secret are created

**Type:** Work / Task completion
**Task:** integration-k7tw2 - IGDB settings card links to the Twitch developer console where the client id and secret are created
**Summary:** IGDB settings card links to the Twitch developer console where the client id and secret are created
**Duration:** 6m
**Verification:** PASS (iteration 1)
**Files changed:** 1
**Tests added:** 0
**ADRs written:** none

---

## 2026-12-17 14:09 -- Batch started: [integration-k7tw2]

**Type:** Work / Batch start
**Tasks:** integration-k7tw2 - IGDB settings card links to the Twitch developer console where the client id and secret are created
**Parallel:** no (1 worker)

---

## 2026-12-17 14:02 -- Modeling / Captured: integration-k7tw2 - IGDB settings card links to the Twitch developer console where the client id and secret are created

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** IGDB settings card gets a link to the Twitch developer console where its client id and secret are created, matching the TMDB/RAWG/Steam cards.

---

## 2026-12-16 18:36 -- Work session ended

**Type:** Work / Session end
**Duration:** 1h05m
**Completed:** 1 (first-try PASS: 0, re-dispatched: 1, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** games-ff2bb: 2
**Commits:** 3
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task)
**Carry-over:** left behind (user WIP, 3 files)

---

## 2026-12-16 18:35 -- Task verified and completed: games-ff2bb - Add from IGDB — a not-owned IGDB similar-games entry without a Steam appId gets a primary "Add to library" action that creates the game from IGDB data (name, year, genres, summary, cover, backdrop) with IgdbId as its external id; "Find in RAWG" stays as a secondary action

**Type:** Work / Task completion
**Task:** games-ff2bb - Add from IGDB — a not-owned IGDB similar-games entry without a Steam appId gets a primary "Add to library" action that creates the game from IGDB data (name, year, genres, summary, cover, backdrop) with IgdbId as its external id; "Find in RAWG" stays as a secondary action
**Summary:** add a game from IGDB from the Similar games rail — Add_game with no RAWG id plus Set_igdb_id, local cover and backdrop, identity card; Find in RAWG kept as secondary
**Duration:** 53m
**Verification:** PASS (iteration 2)
**Files changed:** 8
**Tests added:** 11
**ADRs written:** none

---

## 2026-12-16 18:26 -- Verification failed: games-ff2bb - Add from IGDB

**Type:** Work / Verification failure
**Task:** games-ff2bb - Add from IGDB
**Iteration:** 1 of 3
**Reasons:** README_DELTA empty while the diff changes documented games language (Find in RAWG entry, new addGameFromIgdb creation path, Game RAWG-id wording, Description sanitizer creation paths); code and tests pass
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-12-16 17:33 -- Batch started: [games-ff2bb]

**Type:** Work / Batch start
**Tasks:** games-ff2bb - Add from IGDB — a not-owned IGDB similar-games entry without a Steam appId gets a primary "Add to library" action that creates the game from IGDB data (name, year, genres, summary, cover, backdrop) with IgdbId as its external id; "Find in RAWG" stays as a secondary action
**Parallel:** no (1 worker — the whole ready set)

---

## 2026-12-15 19:34 -- Modeling / Promoted: games-ff2bb - Add from IGDB — a not-owned IGDB similar-games entry without a Steam appId gets a primary "Add to library" action that creates the game from IGDB data (name, year, genres, summary, cover, backdrop) with IgdbId as its external id; "Find in RAWG" stays as a secondary action

**Type:** Modeling / Promote
**BC:** games
**From → To:** backlog → todo

---

## 2026-12-15 19:34 -- Modeling / Refined: games-ff2bb - Add from IGDB

**Type:** Modeling / Refine
**BC:** games
**Status after:** todo
**Summary:** Shaped as a third creation path modeled on addGameFromSteamCore: new addGameFromIgdb RPC (server fetches IGDB data), reusing Add_game + Set_igdb_id (no new event), duplicate check by IgdbId then name, cover + backdrop downloaded to images/, identity card written at creation. Preview gets IGDB Add to library as primary action with Find in RAWG kept secondary. Out of scope: RAWG linking, IGDB game_modes facets, IGDB in search modal. Added design-system-001 dependency (styleguide gate).

---

## 2026-12-15 19:28 -- Work session ended

**Type:** Work / Session end
**Duration:** 12m
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** integration-h4wq8: 1
**Commits:** 2
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 0% product-facing / 100% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean

---

## 2026-12-15 19:28 -- Task verified and completed: integration-h4wq8 - Resolve a game's IGDB id via RomM's hasheous_id when RomM has no igdb_id and the name search fails

**Type:** Work / Task completion
**Task:** integration-h4wq8 - Resolve a game's IGDB id via RomM's hasheous_id when RomM has no igdb_id and the name search fails
**Summary:** Spike: no Hasheous route for IGDB ids — RomM carries no Hasheous IGDB id and Hasheous has no mapping for the one still-unresolved game
**Duration:** 8m
**Verification:** PASS (iteration 1)
**Files changed:** 0
**Tests added:** 0
**ADRs written:** none

---

## 2026-12-15 19:19 -- Batch started: [integration-h4wq8]

**Type:** Work / Batch start
**Tasks:** integration-h4wq8 - Resolve a game's IGDB id via RomM's hasheous_id when RomM has no igdb_id and the name search fails
**Parallel:** no (1 worker — the whole ready set)

---

## 2026-12-15 18:13 -- Modeling / Promoted: integration-h4wq8 - Resolve a game's IGDB id via RomM's hasheous_id when RomM has no igdb_id and the name search fails

**Type:** Modeling / Promote
**BC:** integration
**From → To:** backlog → todo

---

## 2026-12-15 18:13 -- Modeling / Refined: integration-h4wq8 - Resolve a game's IGDB id via RomM's hasheous_id when RomM has no igdb_id and the name search fails

**Type:** Modeling / Refine
**BC:** integration
**Status after:** todo
**Summary:** Reshaped after integration-z7qyc shipped: the spike first lists the RomM games still unresolved and stops if there are none, then checks RomM's rom JSON for a Hasheous-derived IGDB id, and only then the Hasheous API. Live read-only calls are allowed. The acceptance criteria now name the research note's contents and the two possible outcomes.

---

## 2026-12-15 14:44 -- Work session ended

**Type:** Work / Session end
**Duration:** 25m
**Completed:** 1 (first-try PASS: 0, re-dispatched: 1, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** integration-z7qyc: 2
**Commits:** 2
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean

---

## 2026-12-15 14:44 -- Task verified and completed: integration-z7qyc - IGDB similar games — resolve year-less, ROM-named games and stop caching unresolved ids

**Type:** Work / Task completion
**Task:** integration-z7qyc - IGDB similar games — resolve year-less, ROM-named games and stop caching unresolved ids
**Summary:** IGDB similar games resolve year-less, ROM-named games; unresolved ids get a 24h IgdbUnresolved retry stamp
**Duration:** 22m
**Verification:** PASS (iteration 2)
**Result source:** transcript · layout both+sentinel · sidecar missing (iteration 1: sidecar · layout both+sentinel · sidecar present)
**Files changed:** 3
**Tests added:** 6
**ADRs written:** ADR-0093
**README delta:** README.md §Ubiquitous language anchors "IgdbId" and "IGDB similar-games adapter": appended-fallback — applyReadmeDelta did not find the section and appended both bullets at end of file; the conductor moved them in place over the existing bullets by hand (same behaviour as integration-trwd7 / integration-sk80c)

---

## 2026-12-15 14:38 -- Verification failed: integration-z7qyc - IGDB similar games — resolve year-less, ROM-named games and stop caching unresolved ids

**Type:** Work / Verification failure
**Task:** integration-z7qyc - IGDB similar games — resolve year-less, ROM-named games and stop caching unresolved ids
**Iteration:** 1 of 3
**Reasons:** check 6 — IgdbUnresolved 24h retry stamp extends ADR-0092 without an ADR, read-side healing of legacy empty Igdb stamps (and its stored-igdb_id invariant) without an ADR; all other checks pass (1152/1152)
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-12-15 14:28 -- Batch started: [integration-z7qyc]

**Type:** Work / Batch start
**Tasks:** integration-z7qyc - IGDB similar games — resolve year-less, ROM-named games and stop caching unresolved ids
**Parallel:** no (1 worker — the whole ready set)

---

## 2026-12-15 14:19 -- Modeling / Promoted: integration-z7qyc - IGDB similar games — resolve year-less, ROM-named games and stop caching unresolved ids

**Type:** Modeling / Promote
**BC:** integration
**From → To:** backlog → todo

---

## 2026-12-15 14:19 -- Modeling / Refined: integration-z7qyc - IGDB similar games — resolve year-less, ROM-named games and stop caching unresolved ids

**Type:** Modeling / Refine
**BC:** integration
**Status after:** todo
**Summary:** Root cause pinned (no search without a year; trailing ", The" defeats normalizeName). Decided: 24h IgdbUnresolved retry stamp with read-side healing of old zero-row Igdb stamps, year-less search, trailing-article rule only; acceptance criteria written.
**Split into:** integration-h4wq8 (Hasheous route spike, backlog)

---

## 2026-12-15 14:19 -- Modeling / Captured: integration-h4wq8 - Resolve a game's IGDB id via RomM's hasheous_id when RomM has no igdb_id and the name search fails

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** backlog
**Summary:** Spike split off integration-z7qyc refinement: resolve IGDB ids via RomM hasheous_id as a fourth route.

---

## 2026-12-15 13:55 -- Capture / Captured: integration-z7qyc - IGDB similar games — resolve year-less, ROM-named games and stop caching unresolved ids

**Type:** Capture
**BC:** integration
**Filed to:** backlog
**Summary:** IGDB similar games: stop caching unresolved IGDB ids for 30 days; resolve year-less, ROM-named games (e.g. A Link to the Past) by year-less search with normalised names

---

## 2026-12-13 23:59 -- Work session ended

**Type:** Work / Session end
**Duration:** 9 days wall clock (2026-12-04 20:10 → 2026-12-13; mostly idle waits between hand-backs and two hung test/build runs)
**Completed:** 3 (first-try PASS: 2, re-dispatched: 1, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** integration-trwd7: 1, integration-sk80c: 3, games-wn573: 1
**Commits:** 7
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (3 tasks)
**Carry-over:** none — working tree clean

---

## 2026-12-13 23:59 -- Task verified and completed: games-wn573 - Similar games rail — a not-owned IGDB entry without a Steam appId opens a preview with "Find in RAWG", which opens the game search modal with the name filled in; IGDB entries show their IGDB cover

**Type:** Work / Task completion
**Task:** games-wn573 - Similar games rail — a not-owned IGDB entry without a Steam appId opens a preview with "Find in RAWG", which opens the game search modal with the name filled in; IGDB entries show their IGDB cover
**Summary:** Similar games preview offers Find in RAWG for not-owned entries without a Steam appId, opening the game search modal with the name prefilled
**Duration:** 35m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Client checks:** client typecheck 0 errors / 0 warnings (test files compiled in); the 5 new client tests were not executed (`npm run test:client` blocked by the `&` in the repo path); a first verifier stalled during the build without a verdict and was retried (not counted as an iteration)
**Files changed:** 7
**Tests added:** 5
**ADRs written:** none

---

## 2026-12-10 16:01 -- Batch started: [games-wn573]

**Type:** Work / Batch start
**Tasks:** games-wn573 - Similar games rail — a not-owned IGDB entry without a Steam appId opens a preview with "Find in RAWG", which opens the game search modal with the name filled in; IGDB entries show their IGDB cover
**Parallel:** no (1 worker — the whole ready set)

---

## 2026-12-08 14:03 -- Task verified and completed: integration-sk80c - IGDB similar-games adapter — non-Steam games get a cached similar-games list from IGDB, resolved via RomM's igdb_id or a strict name + year search, stored as IgdbId on the Game, with the game itself and its duplicates filtered out

**Type:** Work / Task completion
**Task:** integration-sk80c - IGDB similar-games adapter — non-Steam games get a cached similar-games list from IGDB, resolved via RomM's igdb_id or a strict name + year search, stored as IgdbId on the Game, with the game itself and its duplicates filtered out
**Summary:** IGDB similar-games adapter for games without a Steam appId — IgdbId resolution (stored, RomM igdb_id, strict name+year) stored as Game_igdb_id_set, filtered list, batched Steam mapping, cached as source Igdb, throttled
**Duration:** 1h05m
**Verification:** PASS (iteration 3)
**Result source:** sidecar · layout both+sentinel · sidecar present
**README delta:** games/README.md §Ubiquitous language: five in-bullet text substitutions (Game external ids, Similar games bullet) applied by the conductor as exact substring replacements; games/README.md §Key events: Game_igdb_id_set bullet inserted after Game_romm_rom_id_set; integration README §Ubiquitous language: IgdbId + IGDB similar-games adapter bullets placed by hand at the end of the section (applyReadmeDelta falls back to end-of-file for this README, as with integration-trwd7)
**Client checks:** client typecheck on main 0 errors; 1146/1146 Expecto in the worktree on identical code; `npm run test:client` / `vite build` not runnable on this machine (`&` in repo path), so the hand-updated SimilarGames.test.fs is unexecuted
**Files changed:** 14
**Tests added:** 18
**ADRs written:** none

---

## 2026-12-08 13:59 -- Verification failed: integration-sk80c - IGDB similar-games adapter

**Type:** Work / Verification failure
**Task:** integration-sk80c - IGDB similar-games adapter
**Iteration:** 2 of 3
**Reasons:** Games README Similar games bullet still opens with "a Steam-linked game's" list and says covers come only from Steam's CDN
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-12-08 13:57 -- Verification failed: integration-sk80c - IGDB similar-games adapter

**Type:** Work / Verification failure
**Task:** integration-sk80c - IGDB similar-games adapter
**Iteration:** 1 of 3
**Reasons:** Games BC README not updated for Game_igdb_id_set / IgdbId / IGDB similar-games source and in-library matching; Outcome caveat misdescribes unresolved-game caching (code caches an empty Igdb list for the TTL)
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-12-06 14:38 -- Batch started: [integration-sk80c]

**Type:** Work / Batch start
**Tasks:** integration-sk80c - IGDB similar-games adapter — non-Steam games get a cached similar-games list from IGDB, resolved via RomM's igdb_id or a strict name + year search, stored as IgdbId on the Game, with the game itself and its duplicates filtered out
**Parallel:** no (1 worker — the whole ready set; games-wn573 blocked behind it)

---

## 2026-12-06 14:37 -- Task verified and completed: integration-trwd7 - IGDB credential — a Settings card stores the Twitch client id and secret, Test connection checks them, and the adapter keeps a cached Twitch app token that it renews on a 401

**Type:** Work / Task completion
**Task:** integration-trwd7 - IGDB credential — a Settings card stores the Twitch client id and secret, Test connection checks them, and the adapter keeps a cached Twitch app token that it renews on a 401
**Summary:** IGDB credential Settings card, Twitch app-token provider with cached token and one 401 refresh-retry, and Test connection
**Duration:** 20m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**README delta:** README.md §Ubiquitous language: appended-fallback — applyReadmeDelta did not find the section and appended at end of file (under Open questions); conductor moved the "IGDB credential" bullet to the end of ## Ubiquitous language by hand
**Client checks:** dotnet typecheck clean, 1128/1128 Expecto on main; `npm run test:client` and `vite build` could not run on this machine (the `&` in the repo path breaks vite-plugin-fable's shell-spawned dotnet), so IgdbCard.test.fs was not executed
**Files changed:** 11
**Tests added:** 12
**ADRs written:** none

---

## 2026-12-04 20:10 -- Batch started: [integration-trwd7]

**Type:** Work / Batch start
**Tasks:** integration-trwd7 - IGDB credential — a Settings card stores the Twitch client id and secret, Test connection checks them, and the adapter keeps a cached Twitch app token that it renews on a 401
**Parallel:** no (1 worker — the whole ready set; integration-sk80c and games-wn573 blocked in a chain behind it)

---

## 2026-12-04 20:09 -- Modeling / Dismissed: integration-g9wtb

**Type:** Modeling / Dismiss
**Dismissed:**
- integration-g9wtb - IGDB as a second similar-games source — games without a Steam appId (RAWG-only and RomM retro games) get a Similar games list from IGDB, using Twitch credentials entered in Settings (integration)

---

## 2026-12-04 20:08 -- Modeling / Refined: integration-g9wtb - IGDB as a second similar-games source

**Type:** Modeling / Refine
**BC:** integration
**Status after:** backlog (superseded by children)
**Summary:** Applied spike integration-c115e findings: RomM top-level igdb_id for resolution, strict name + year search (game_type = 0, exact normalized name), live IGDB list call (RomM caches none), duplicate/self filtering, external_game_source = 1 Steam mapping (~10% coverage), IGDB cover URLs, cached Twitch token refreshed on 401. Find in RAWG kept as the main not-owned path; Add from IGDB captured as a backlog idea.
**Split into:** integration-trwd7 (todo), integration-sk80c (todo), games-wn573 (todo), games-ff2bb (backlog)

---

## 2026-12-04 19:56 -- Work session ended

**Type:** Work / Session end
**Duration:** 12m
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** integration-c115e: 1
**Commits:** 2
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 0% product-facing / 100% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean

---

## 2026-12-04 19:55 -- Task verified and completed: integration-c115e - Spike — use live IGDB calls with Marco's Twitch credentials to check how good IGDB's similar_games lists are for about 5 of his retro games, whether RomM exposes the IGDB id it matched, and the working external_games query for Steam ids. The result decides whether integration-g9wtb is built or dismissed.

**Type:** Work / Task completion
**Task:** integration-c115e - Spike — use live IGDB calls with Marco's Twitch credentials to check how good IGDB's similar_games lists are for about 5 of his retro games, whether RomM exposes the IGDB id it matched, and the working external_games query for Steam ids. The result decides whether integration-g9wtb is built or dismissed.
**Summary:** IGDB spike — RomM exposes igdb_id, similar_games lists good for franchises and mixed otherwise, ~10% Steam coverage; recommend building integration-g9wtb in a narrowed form
**Duration:** 9m
**Verification:** PASS (iteration 1)
**Files changed:** 0
**Tests added:** 0
**ADRs written:** none

---

## 2026-12-04 19:51 -- Batch started: [integration-c115e]

**Type:** Work / Batch start
**Tasks:** integration-c115e - Spike — use live IGDB calls with Marco's Twitch credentials to check how good IGDB's similar_games lists are for about 5 of his retro games, whether RomM exposes the IGDB id it matched, and the working external_games query for Steam ids. The result decides whether integration-g9wtb is built or dismissed.
**Parallel:** no (1 worker — the whole ready set)

---

## 2026-12-04 19:46 -- Modeling / Refined: integration-g9wtb - IGDB as a second similar-games source

**Type:** Modeling / Refine
**BC:** integration
**Status after:** backlog
**Summary:** Marco decided: spike first (dismiss if lists are poor); RomM igdb_id or name+year resolution, ambiguous match shows nothing; new IgdbId external id on Game for exact in-library matching; not-owned non-Steam entries get a Find in RAWG button; SimilarGame.SteamAppId becomes optional. Draft acceptance criteria written; stays in backlog behind the spike.
**Split into:** integration-c115e (spike, todo)

---

## 2026-12-04 19:46 -- Modeling / Captured: integration-c115e - Spike — use live IGDB calls with Marco's Twitch credentials to check how good IGDB's similar_games lists are for about 5 of his retro games, whether RomM exposes the IGDB id it matched, and the working external_games query for Steam ids. The result decides whether integration-g9wtb is built or dismissed.

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** Spike split out of integration-g9wtb refinement: live IGDB probes (list quality, RomM igdb_id, external_games Steam query, name+year search) decide build vs dismiss.

---

## 2026-12-04 13:38 -- Work session ended

**Type:** Work / Session end
**Duration:** 2h47m
**Completed:** 3 (first-try PASS: 1, re-dispatched: 2, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** series-rb4nx: 3, games-s7m2k: 1, games-h4xqd: 3
**Commits:** 6
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (3 tasks)
**Carry-over:** none — working tree clean

---

## 2026-12-04 13:38 -- Task verified and completed: games-h4xqd - Game detail page — a Similar games poster rail under Overview; games already in the library and games not yet owned look different, and a game not yet owned opens a preview with an Add to library button

**Type:** Work / Task completion
**Task:** games-h4xqd - Game detail page — a Similar games poster rail under Overview; games already in the library and games not yet owned look different, and a game not yet owned opens a preview with an Add to library button
**Summary:** game detail Overview tab gets a Similar games poster rail; in-library cards link to the game, not-owned cards open a paper-overlay preview with Add to library; duplicate prompt shared with the search modal
**Duration:** 44m
**Verification:** PASS (iteration 3)
**Files changed:** 9
**Tests added:** 22
**ADRs written:** none
**Result source:** sidecar · layout both+sentinel · sidecar present

---

## 2026-12-04 13:24 -- Verification failed: games-h4xqd - Game detail page Similar games rail

**Type:** Work / Verification failure
**Task:** games-h4xqd - Game detail page — a Similar games poster rail under Overview
**Iteration:** 2 of 3
**Reasons:** design-check still not clean — rule 7 class-based btn buttons (preview footer, DesignSystem.duplicatePrompt), rule 2 marker opacity 0.9, rule 8 raw Tailwind on in-library card title and preview description; Outcome claimed no violations
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-12-04 13:10 -- Verification failed: games-h4xqd - Game detail page Similar games rail

**Type:** Work / Verification failure
**Task:** games-h4xqd - Game detail page — a Similar games poster rail under Overview
**Iteration:** 1 of 3
**Reasons:** design-check not run and new lines violate rules 2/8 (text opacity /60, /80; raw Tailwind year line), view-side card/preview criteria have no test or manual note, duplicate prompt copied from SearchModal
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-12-04 12:53 -- Batch started: [games-h4xqd]

**Type:** Work / Batch start
**Tasks:** games-h4xqd - Game detail page — a Similar games poster rail under Overview; games already in the library and games not yet owned look different, and a game not yet owned opens a preview with an Add to library button
**Parallel:** no (1 worker — the whole ready set)

---

## 2026-12-04 12:53 -- Task verified and completed: games-s7m2k - Similar games, server side — a Steam-linked game's "More like this" list is fetched on demand, cached, and served with each entry marked as in the library or not

**Type:** Work / Task completion
**Task:** games-s7m2k - Similar games, server side — a Steam-linked game's "More like this" list is fetched on demand, cached, and served with each entry marked as in the library or not
**Summary:** Steam-linked games get an on-demand, 30-day-cached More like this list via getSimilarGames, each entry marked in-library at read time
**Duration:** 23m
**Verification:** PASS (iteration 1)
**Files changed:** 9
**Tests added:** 12
**ADRs written:** ADR-0092
**Result source:** sidecar · layout both+sentinel · sidecar present

---

## 2026-12-04 12:24 -- Batch started: [games-s7m2k]

**Type:** Work / Batch start
**Tasks:** games-s7m2k - Similar games, server side — a Steam-linked game's "More like this" list is fetched on demand, cached, and served with each entry marked as in the library or not
**Parallel:** no (1 worker — games-h4xqd held back: depends_on games-s7m2k)

---

## 2026-12-04 12:24 -- Task verified and completed: series-rb4nx - Dashboard series card shows the default rewatch session instead of all sessions combined (yellow season rail, episode dots, Next Up, Play). Hovering the friend avatars shows the series' other sessions as greyer rings, and clicking one switches the card to that session for this view only.

**Type:** Work / Task completion
**Task:** series-rb4nx - Dashboard series card shows the default rewatch session instead of all sessions combined (yellow season rail, episode dots, Next Up, Play). Hovering the friend avatars shows the series' other sessions as greyer rings, and clicking one switches the card to that session for this view only.
**Summary:** dashboard series card scopes rail/dots/Next Up/Play to the default rewatch session, carries every session in its payload, and the avatar stack switches sessions view-only
**Duration:** 1h33m
**Verification:** PASS (iteration 3)
**Files changed:** 10
**Tests added:** 8
**ADRs written:** none
**Result source:** sidecar · layout both+sentinel · sidecar present
**README delta:** README.md §Ubiquitous language anchor "Next Up": appended-fallback from applyReadmeDelta (CRLF README; the section was not matched); the conductor discarded it and applied the replace by hand to the existing bullet at line 20, which matched the expected text verbatim

---

## 2026-12-04 11:58 -- Verification failed: series-rb4nx - Dashboard series card shows the default rewatch session

**Type:** Work / Verification failure
**Task:** series-rb4nx - Dashboard series card shows the default rewatch session instead of all sessions combined
**Iteration:** 2 of 3
**Reasons:** top-level WatchWithFriends assertion is vacuous (default session in the test has no friends), so the `WatchWithFriends = d.Friends` wiring is untested; gaps (b) and (c) closed
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-12-04 11:30 -- Verification failed: series-rb4nx - Dashboard series card shows the default rewatch session

**Type:** Work / Verification failure
**Task:** series-rb4nx - Dashboard series card shows the default rewatch session instead of all sessions combined
**Iteration:** 1 of 3
**Reasons:** 3-session server test has no session with friends (friend resolution rewrite untested), "You" placeholder criterion has no test, SessionSwitch.select doc comment mismatch
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-12-04 11:03 -- Modeling / Captured: integration-g9wtb - IGDB as a second similar-games source — games without a Steam appId (RAWG-only and RomM retro games) get a Similar games list from IGDB, using Twitch credentials entered in Settings

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** backlog
**Summary:** IGDB as second similar-games source for games without a Steam appId (RAWG-only, RomM retro), behind optional Twitch credentials in Settings. Backlog: id resolution, import path for non-Steam results and list quality need live IGDB calls first.

---

## 2026-12-04 11:03 -- Modeling / Captured: games-h4xqd - Game detail page — a Similar games poster rail under Overview; games already in the library and games not yet owned look different, and a game not yet owned opens a preview with an Add to library button

**Type:** Modeling / Capture
**BC:** games
**Filed to:** todo
**Summary:** UI half of Similar games: poster rail under the Overview tab; library games link to their page with status badge, games not in the library are set apart and open a paper-overlay preview with Add to library (addGameFromSteam, lands in Backlog).

---

## 2026-12-04 11:03 -- Modeling / Captured: games-s7m2k - Similar games, server side — a Steam-linked game's "More like this" list is fetched on demand, cached, and served with each entry marked as in the library or not

**Type:** Modeling / Capture
**BC:** games
**Filed to:** todo
**Summary:** Server half of Similar games: Steam More-like-this scraped on demand (morelike page #released + one keyless GetItems batch call), cached 30 days in the metadata cache tier, served via getSimilarGames with in-library marking computed at read time.

---

## 2026-12-04 11:00 -- Batch started: [series-rb4nx]

**Type:** Work / Batch start
**Tasks:** series-rb4nx - Dashboard series card shows the default rewatch session instead of all sessions combined (yellow season rail, episode dots, Next Up, Play). Hovering the friend avatars shows the series' other sessions as greyer rings, and clicking one switches the card to that session for this view only.
**Parallel:** no (1 worker — the whole ready set)

---

## 2026-12-04 10:17 -- Modeling / Captured: series-rb4nx - Dashboard series card shows the default rewatch session instead of all sessions combined (yellow season rail, episode dots, Next Up, Play). Hovering the friend avatars shows the series' other sessions as greyer rings, and clicking one switches the card to that session for this view only.

**Type:** Modeling / Capture
**BC:** series
**Filed to:** todo
**Summary:** Dashboard series card scopes rail/dots/Next Up/Play to the default rewatch session; hovering avatars reveals other sessions as greyer rings, click switches the card view-only.

---

