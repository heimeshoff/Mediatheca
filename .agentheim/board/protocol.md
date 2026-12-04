# Protocol

Chronological log of everything that happens in this project.
Newest entries on top.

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
**Duration:** 15m (batch started 13:06)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0 (1 RESULT re-emit via SendMessage to the same worker — sidecar rejected missing-block for three-backtick fences again, same as the previous session; not a lost result)
**Lost-result escalations:** 0
**Dispatches:** design-system-v3qh6: 1
**Commits:** 2
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean except the empty `.worktrees/design-system-k4tw8` directory from the previous session (still held busy by a lingering handle — safe to delete later). 1 RESULT sidecar removed. Verifier ran npm run build + Vitest 151/151 on the fast-forwarded tree and re-measured the computed hover styles itself; Expecto not run (client-only change). Criterion 6 [human-eye] pending builder eye-check on Games in focus / Currently Reading / TV Series Next Up hovers on the All tab.

---

## 2026-09-28 13:20 -- Task verified and completed: design-system-v3qh6 - Games, Books and Series poster hovers get the same smooth mechanism the Movies filmstrip got in design-system-k4tw8 — one shared transform-scale rule on a permanent compositor layer

**Type:** Work / Task completion
**Task:** design-system-v3qh6 - Games, Books and Series poster hovers get the same smooth mechanism the Movies filmstrip got in design-system-k4tw8 — one shared transform-scale rule on a permanent compositor layer
**Summary:** Games, Books and Series poster hovers and the Next-episode hero card share the filmstrip's transform-scale rule on a permanent compositor layer (will-change: transform on .poster-image-container and the renamed .poster-hover-scale)
**Duration:** 13m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present (re-emitted once via SendMessage — first write used three-backtick fences, parser rejected missing-block)
**Files changed:** 3
**Tests added:** 1
**ADRs written:** none

---

## 2026-09-28 13:06 -- Batch started: [design-system-v3qh6]

**Type:** Work / Batch start
**Tasks:** design-system-v3qh6 - Games, Books and Series poster hovers get the same smooth mechanism the Movies filmstrip got in design-system-k4tw8 — one shared transform-scale rule on a permanent compositor layer
**Parallel:** no (1 worker — the only ready task)

---

## 2026-09-28 11:43 -- Modeling / Captured: design-system-v3qh6 - Games, Books and Series poster hovers get the same smooth mechanism the Movies filmstrip got in design-system-k4tw8 — one shared transform-scale rule on a permanent compositor layer

**Type:** Modeling / Capture
**BC:** design-system
**Filed to:** todo
**Summary:** Builder confirmed the k4tw8 filmstrip hover fix; Games/Books posters get the same permanent compositor layer (will-change: transform on .poster-image-container) and the All-tab Next-episode hero card moves off Tailwind's group-hover:scale path onto the shared transform-scale rule.

---

## 2026-09-28 11:27 -- Work session ended

**Type:** Work / Session end
**Duration:** 18m (batch started 11:10)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0 (1 RESULT re-emit via SendMessage to the same worker — sidecar rejected missing-block for three-backtick fences; not a lost result)
**Lost-result escalations:** 0
**Dispatches:** design-system-k4tw8: 1
**Commits:** 2
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean except an empty `.worktrees/design-system-k4tw8` directory (worktree deregistered and branch deleted; directory held busy by a lingering shell handle — safe to delete later). 1 RESULT sidecar removed. Verifier ran npm run build + Vitest 150/150 on the fast-forwarded tree; Expecto not run (client-only change). Criterion 5 [human-eye] pending builder eye-check on the All tab filmstrip.

---

## 2026-09-28 11:26 -- Task verified and completed: design-system-k4tw8 - Movies filmstrip poster hover jitters vertically — on hover-in the poster nudges down before it zooms, on hover-out it shrinks back then nudges up; the Games/Books/Series poster cards scale cleanly and are the reference

**Type:** Work / Task completion
**Task:** design-system-k4tw8 - Movies filmstrip poster hover jitters vertically — on hover-in the poster nudges down before it zooms, on hover-out it shrinks back then nudges up; the Games/Books/Series poster cards scale cleanly and are the reference
**Summary:** Movies filmstrip poster hover scales through the shared poster-card transform rule and stays on a permanent compositor layer (will-change: transform), removing the promote/demote raster-snap nudge
**Duration:** 25m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present (re-emitted once via SendMessage — first sidecar used three-backtick fences, missing-block)
**Files changed:** 4
**Tests added:** 1
**ADRs written:** none

---

## 2026-09-28 11:10 -- Batch started: [design-system-k4tw8]

**Type:** Work / Batch start
**Tasks:** design-system-k4tw8 - Movies filmstrip poster hover jitters vertically — on hover-in the poster nudges down before it zooms, on hover-out it shrinks back then nudges up; the Games/Books/Series poster cards scale cleanly and are the reference
**Parallel:** no (1 worker — the only ready task)

---

## 2026-09-28 11:07 -- Modeling / Promoted: design-system-k4tw8 - Movies filmstrip poster hover jitters vertically — on hover-in the poster nudges down before it zooms, on hover-out it shrinks back then nudges up; the Games/Books/Series poster cards scale cleanly and are the reference

**Type:** Modeling / Promote
**BC:** design-system
**From → To:** backlog → todo

---

## 2026-09-28 11:07 -- Modeling / Refined: design-system-k4tw8 - Movies filmstrip poster hover jitters vertically

**Type:** Modeling / Refine
**BC:** design-system
**Status after:** todo
**Summary:** After the bounce (getBoundingClientRect showed zero drift on both unfixed and fixed code), the builder chose the layer-snap direction. The working hypothesis is sub-pixel raster snapping when Chrome promotes and demotes the compositor layer at transition start and end. The fix applies the salvaged mechanism-unification patch and adds `will-change: transform` to `.filmstrip-poster`. The geometry criterion was dropped and replaced by computed-style checks plus the builder's eye-check; next suspects (poster-shine illusion, FLIP wrapper) are noted for a follow-up.

---

## 2026-09-28 01:30 -- Work session ended

**Type:** Work / Session end
**Duration:** 1h21m (batch started 00:08)
**Completed:** 5 (first-try PASS: 2, re-dispatched: 3, skipped: 0)
**Bounced:** 1 — design-system-k4tw8 (filmstrip jitter not reproducible by the criterion's own getBoundingClientRect method across headless/headed Chromium, DPR 1/1.25/1.5 and two layouts; iteration-1 mechanism unification salvaged to .agentheim/salvage/design-system-k4tw8-bounced.patch)
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** series-zdqwm: 1, games-hm3sf: 2, books-r8cfn: 2, games-q7vnd: 3, games-zex36: 1, design-system-k4tw8: 2
**Commits:** 9
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (5 tasks)
**Carry-over:** none — working tree clean (11 stranded RESULT sidecars removed). Full suite green on main after integration: npm run build, Vitest 149/149, Expecto 1106/1106.

---

## 2026-09-28 01:25 -- Task bounced: design-system-k4tw8 - Movies filmstrip poster hover jitters vertically — on hover-in the poster nudges down before it zooms, on hover-out it shrinks back then nudges up; the Games/Books/Series poster cards scale cleanly and are the reference

**Type:** Work / Task bounced
**BC:** design-system
**From → To:** doing → backlog
**Reason:** Reproduced the task's own prescribed methodology exactly (fixture DB, temp DATA_DIR, real decoded PNG posters, booted the built server on 127.0.0.1:5103, Dashboard All tab's actual "Movies to Watch" filmstrip, getBoundingClientRect sampled via requestAnimationFrame across the full 300ms hover-in/hover-out transition) and found ZERO measurable vertical drift on BOTH the unfixed (pre-iteration-1) code and the current fixed code. Method validated (not a false negative): raw per-frame samples show the poster's width smoothly interpolating 130px -> 136.5px (exactly 1.05x) over ~300ms while its vertical centre stays at exactly the same value on every single frame (max delta ~1e-5px, floating-point noise) -- so getBoundingClientRect is genuinely observing the live scale transition, it just never sees any translate. Tested across: headless + headed Chromium; deviceScaleFactor 1, 1.25, 1.5; an ample-space layout (3 items, each grown to 308px, no scroll) and a scroll-engaged layout (14 items at their 130px flex-basis, overflow-x-auto active); first/middle/last(-clipped-edge) tiles; both hover directions. Tile wrapper and caption rects never moved in any run either. Criterion 2 (shared `.poster-card`/`.poster-image-container` transform mechanism, done in iteration 1) stands and is left in place per the dispatch's instruction, but criterion 1's claimed vertical jitter could not be reproduced by the acceptance criterion's own prescribed method under a genuine, thorough attempt -- escalating rather than claiming it's met. Possible explanations outside this method's reach: a real (non-"Chrome for Testing") browser/GPU-driver-specific compositing artifact only visible via actual screen capture/pixel diffing, not layout-geometry sampling; or the reported motion is a perceptual illusion from the `.poster-shine` diagonal-gradient hover overlay fading in/out over the poster, not an actual position change. Builder should decide whether to close this as unreproducible-as-specified, retarget the acceptance criterion to a pixel/screenshot-based check, or ask for a screen recording from the original report.

---

## 2026-09-28 01:21 -- Task verified and completed: games-zex36 - Games — attach friends to individual play sessions like Movies' watch sessions; adding one also adds them to the game's Played with set, and the Friend page shows the shared play dates

**Type:** Work / Task completion
**Task:** games-zex36 - Games — attach friends to individual play sessions like Movies' watch sessions; adding one also adds them to the game's Played with set, and the Friend page shows the shared play dates
**Summary:** Games attach friends to individual play sessions; the first attach also adds them to Played with (decide-emitted, ADR-0091), and the Friend page shows real shared play dates
**Duration:** 37m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 16
**Tests added:** 22
**ADRs written:** none

---

## 2026-09-28 01:15 -- Task verified and completed: games-q7vnd - Game poster cards show off-ratio box art whole — NES/SNES (and any clearly non-2:3) covers fit inside the 2:3 frame with soft bands above and below, like books-r8cfn does for book covers; true 2:3 covers (Steam) keep today's fill

**Type:** Work / Task completion
**Task:** games-q7vnd - Game poster cards show off-ratio box art whole — NES/SNES (and any clearly non-2:3) covers fit inside the 2:3 frame with soft bands above and below, like books-r8cfn does for book covers; true 2:3 covers (Steam) keep today's fill
**Summary:** Game poster cards pick object-fit per loaded cover — near-2:3 art keeps cover, off-ratio NES/SNES/screenshot art letterboxes via the shared poster-image--contain modifier (5% tolerance)
**Duration:** 44m
**Verification:** PASS (iteration 3)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 6
**Tests added:** 7
**ADRs written:** none

---

## 2026-09-28 01:11 -- Verification failed: games-q7vnd - Game poster cards show off-ratio box art whole

**Type:** Work / Verification failure
**Task:** games-q7vnd - Game poster cards show off-ratio box art whole — NES/SNES (and any clearly non-2:3) covers fit inside the 2:3 frame with soft bands above and below, like books-r8cfn does for book covers; true 2:3 covers (Steam) keep today's fill
**Iteration:** 2 of 3
**Reasons:** OUTCOME claims PosterCard.view is wired to PosterFit.onImageLoad, only viewForRoute (games route) is — code passes every other check
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-28 01:04 -- Verification failed: games-q7vnd - Game poster cards show off-ratio box art whole

**Type:** Work / Verification failure
**Task:** games-q7vnd - Game poster cards show off-ratio box art whole — NES/SNES (and any clearly non-2:3) covers fit inside the 2:3 frame with soft bands above and below, like books-r8cfn does for book covers; true 2:3 covers (Steam) keep today's fill
**Iteration:** 1 of 3
**Reasons:** 10% tolerance band (0.600–0.733) swallows real portrait NES boxes (~0.71), the NES test uses a square input so it hides the gap
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-28 01:03 -- Verification failed: design-system-k4tw8 - Movies filmstrip poster hover jitters vertically

**Type:** Work / Verification failure
**Task:** design-system-k4tw8 - Movies filmstrip poster hover jitters vertically — on hover-in the poster nudges down before it zooms, on hover-out it shrinks back then nudges up; the Games/Books/Series poster cards scale cleanly and are the reference
**Iteration:** 1 of 3
**Reasons:** jitter never reproduced — measured the StyleGuide placeholder specimen, which showed 0.000px drift before and after the fix, root cause unconfirmed, criterion 2 (shared transform mechanism) met
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-28 00:45 -- Batch started: [games-q7vnd, games-zex36, design-system-k4tw8]

**Type:** Work / Batch start
**Tasks:** games-q7vnd - Game poster cards show off-ratio box art whole — NES/SNES (and any clearly non-2:3) covers fit inside the 2:3 frame with soft bands above and below, like books-r8cfn does for book covers; true 2:3 covers (Steam) keep today's fill, games-zex36 - Games — attach friends to individual play sessions like Movies' watch sessions; adding one also adds them to the game's Played with set, and the Friend page shows the shared play dates, design-system-k4tw8 - Movies filmstrip poster hover jitters vertically — on hover-in the poster nudges down before it zooms, on hover-out it shrinks back then nudges up; the Games/Books/Series poster cards scale cleanly and are the reference
**Parallel:** yes (3 workers — wave 2 of 2; all remaining ready tasks. games-q7vnd and design-system-k4tw8 both near poster-card CSS/Dashboard Views.fs — merge-ordered q7vnd first)

---

## 2026-09-28 00:45 -- Task verified and completed: books-r8cfn - Dashboard book poster cards all share one size and show the whole cover — the Books tab rails (Currently Reading / Recently Finished / Recently Added) and the All tab's Reading card stop sizing each card from its image and stop cropping covers to the 2:3 frame

**Type:** Work / Task completion
**Task:** books-r8cfn - Dashboard book poster cards all share one size and show the whole cover — the Books tab rails (Currently Reading / Recently Finished / Recently Added) and the All tab's Reading card stop sizing each card from its image and stop cropping covers to the 2:3 frame
**Summary:** Dashboard book poster cards share the games rail's fixed width and show the whole cover via a reusable poster-image--contain modifier
**Duration:** 36m
**Verification:** PASS (iteration 2)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 6
**Tests added:** 1
**ADRs written:** none

---

## 2026-09-28 00:37 -- Task verified and completed: games-hm3sf - Game detail page — "Change cover" / "Change backdrop" also accept an uploaded image file or a pasted image URL, downloaded to the server's images/ cache, for manual control when RAWG and Steam offer the wrong art

**Type:** Work / Task completion
**Task:** games-hm3sf - Game detail page — "Change cover" / "Change backdrop" also accept an uploaded image file or a pasted image URL, downloaded to the server's images/ cache, for manual control when RAWG and Steam offer the wrong art
**Summary:** Game detail cover/backdrop picker accepts an uploaded image file or a pasted image URL, both through one validate-save-command helper onto the fixed image refs
**Duration:** 44m
**Verification:** PASS (iteration 2)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 7
**Tests added:** 9
**ADRs written:** none

---

## 2026-09-28 00:30 -- Verification failed: books-r8cfn - Dashboard book poster cards all share one size and show the whole cover

**Type:** Work / Verification failure
**Task:** books-r8cfn - Dashboard book poster cards all share one size and show the whole cover — the Books tab rails (Currently Reading / Recently Finished / Recently Added) and the All tab's Reading card stop sizing each card from its image and stop cropping covers to the 2:3 frame
**Iteration:** 1 of 3
**Reasons:** duplicated comment block in bookReadingPosterCard, uniform-size e2e spec seeds only coverless books so never exercises the mixed-cover rail, spec run unconfirmed by a runner
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-28 00:25 -- Verification failed: games-hm3sf - Game detail page — "Change cover" / "Change backdrop" also accept an uploaded image file or a pasted image URL

**Type:** Work / Verification failure
**Task:** games-hm3sf - Game detail page — "Change cover" / "Change backdrop" also accept an uploaded image file or a pasted image URL, downloaded to the server's images/ cache, for manual control when RAWG and Steam offer the wrong art
**Iteration:** 1 of 3
**Reasons:** 25 MB cap tests use all-zero fixtures that the magic-byte check already rejects, so neither test would fail without the cap
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-28 00:18 -- Task verified and completed: series-zdqwm - Series detail hero — move the upcoming air date ("Next episode airs …" / "Returns …") out of the genre/status/rating row and into the Next Up card, which now also shows when caught up and on mobile

**Type:** Work / Task completion
**Task:** series-zdqwm - Series detail hero — move the upcoming air date ("Next episode airs …" / "Returns …") out of the genre/status/rating row and into the Next Up card, which now also shows when caught up and on mobile
**Summary:** Series detail hero moves the upcoming air date into the Next Up card, which now also shows when caught up and on mobile
**Duration:** 11m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 4
**Tests added:** 5
**ADRs written:** none

---

## 2026-09-28 00:06 -- Batch started: [books-r8cfn, games-hm3sf, series-zdqwm]

**Type:** Work / Batch start
**Tasks:** books-r8cfn - Dashboard book poster cards all share one size and show the whole cover — the Books tab rails (Currently Reading / Recently Finished / Recently Added) and the All tab's Reading card stop sizing each card from its image and stop cropping covers to the 2:3 frame, games-hm3sf - Game detail page — "Change cover" / "Change backdrop" also accept an uploaded image file or a pasted image URL, downloaded to the server's images/ cache, for manual control when RAWG and Steam offer the wrong art, series-zdqwm - Series detail hero — move the upcoming air date ("Next episode airs …" / "Returns …") out of the genre/status/rating row and into the Next Up card, which now also shows when caught up and on mobile
**Parallel:** yes (3 workers — wave 1 of 2; 6 ready, cap 3. games-q7vnd held to wave 2 to reuse books-r8cfn's soft-letterbox composition; games-zex36 held to wave 2 (shares GameDetail/Api.fs/Shared.fs with games-hm3sf); design-system-k4tw8 held to wave 2 (poster-card CSS near books-r8cfn))

---

## 2026-09-28 00:01 -- Modeling / Captured: games-q7vnd - Game poster cards show off-ratio box art whole — NES/SNES (and any clearly non-2:3) covers fit inside the 2:3 frame with soft bands above and below, like books-r8cfn does for book covers; true 2:3 covers (Steam) keep today's fill

**Type:** Modeling / Capture
**BC:** games
**Filed to:** todo
**Summary:** Game poster cards fit clearly off-2:3 box art (NES/SNES from RomM, also RAWG screenshots) with contain + the soft letterbox shared with books-r8cfn; near-2:3 Steam covers keep cover. Fit decided client-side from natural aspect ratio.

---

## 2026-09-27 23:58 -- Work session ended

**Type:** Work / Session end
**Duration:** 20m (batch started 23:40)
**Completed:** 2 (first-try PASS: 2, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** games-fbf3j: 1, integration-q3cg7: 1
**Commits:** 4
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (2 tasks)
**Carry-over:** none — working tree clean. Note: games-fbf3j's code, INDEX edit and completion entry were swept into b3bddf6 (a concurrent modeling capture of games-hm3sf) while the squash-merge sat staged on main; d9e76b2 carries the remaining task-file move.

---

## 2026-09-27 23:58 -- Modeling / Captured: books-r8cfn - Dashboard book poster cards all share one size and show the whole cover — the Books tab rails (Currently Reading / Recently Finished / Recently Added) and the All tab's Reading card stop sizing each card from its image and stop cropping covers to the 2:3 frame

**Type:** Modeling / Capture
**BC:** books
**Filed to:** todo
**Summary:** Books dashboard poster cards lack the fixed rail width (so each sizes from its image) and crop square covers via object-cover; give them the games cards' fixed width and show the whole cover with object-contain in the kept 2:3 frame.

---

## 2026-09-27 23:53 -- Task verified and completed: integration-q3cg7 - RomM sync fails outright when any play session has a null rom_id — skip orphaned sessions instead of rejecting the whole page

**Type:** Work / Task completion
**Task:** integration-q3cg7 - RomM sync fails outright when any play session has a null rom_id — skip orphaned sessions instead of rejecting the whole page
**Summary:** RomM sync skips orphaned play sessions (null or absent rom_id) at the wire boundary instead of rejecting the whole page; paging keeps using the raw page count
**Duration:** 13m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 3
**Tests added:** 5
**ADRs written:** none

---

## 2026-09-27 23:52 -- Modeling / Captured: design-system-k4tw8 - Movies filmstrip poster hover jitters vertically — on hover-in the poster nudges down before it zooms, on hover-out it shrinks back then nudges up; the Games/Books/Series poster cards scale cleanly and are the reference

**Type:** Modeling / Capture
**BC:** design-system
**Filed to:** todo
**Summary:** All-tab Movies to Watch filmstrip posters nudge down/up around the hover zoom; align the filmstrip tile's hover with the .poster-card transform mechanism the Games/Books/Series cards use.

---

## 2026-09-27 23:49 -- Modeling / Captured: series-zdqwm - Series detail hero — move the upcoming air date ("Next episode airs …" / "Returns …") out of the genre/status/rating row and into the Next Up card, which now also shows when caught up and on mobile

**Type:** Modeling / Capture
**BC:** series
**Filed to:** todo
**Summary:** Move the upcoming air date (episode or season-return) from the hero's genre/status/rating row into the Next Up card; the card now also renders when caught up with a known air date, and on mobile.

---

## 2026-09-27 23:47 -- Modeling / Captured: games-hm3sf - Game detail page — "Change cover" / "Change backdrop" also accept an uploaded image file or a pasted image URL, downloaded to the server's images/ cache, for manual control when RAWG and Steam offer the wrong art

**Type:** Modeling / Capture
**BC:** games
**Filed to:** todo
**Summary:** Game detail image picker gains two manual entry points beside the RAWG/Steam candidate grid: upload a file, or paste an image URL the server downloads. Both converge on the existing fixed-ref save + Replace_cover/Replace_backdrop path, with new magic-byte and size validation.

---

## 2026-09-27 23:47 -- Task verified and completed: games-fbf3j - Game detail page — show a game's entire play history in the Play History card instead of only the 10 most recent sessions

**Type:** Work / Task completion
**Task:** games-fbf3j - Game detail page — show a game's entire play history in the Play History card instead of only the 10 most recent sessions
**Summary:** Game detail page — Play History card shows a game's entire play history instead of only the 10 most recent sessions
**Duration:** 6m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 1
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-27 23:45 -- Modeling / Captured: games-zex36 - Games — attach friends to individual play sessions like Movies' watch sessions; adding one also adds them to the game's Played with set, and the Friend page shows the shared play dates

**Type:** Modeling / Capture
**BC:** games
**Filed to:** todo
**Summary:** Friends on individual play sessions (new Friend_added/removed_to_play_session events, parallel PlaySessionFriends map); adding one emits Game_played_with; Friend page gains real play dates. ADR-0091.

---

## 2026-09-27 23:39 -- Batch started: [games-fbf3j, integration-q3cg7]

**Type:** Work / Batch start
**Tasks:** games-fbf3j - Game detail page — show a game's entire play history in the Play History card instead of only the 10 most recent sessions, integration-q3cg7 - RomM sync fails outright when any play session has a null rom_id — skip orphaned sessions instead of rejecting the whole page
**Parallel:** yes (2 workers)

---

## 2026-09-27 23:38 -- Modeling / Captured: games-fbf3j - Game detail page — show a game's entire play history in the Play History card instead of only the 10 most recent sessions

**Type:** Modeling / Capture
**BC:** games
**Filed to:** todo
**Summary:** Remove the 10-session cap on the game detail Play History card so the entire play history renders inline.

---

## 2026-09-27 23:36 -- Modeling / Captured: integration-q3cg7 - RomM sync fails outright when any play session has a null rom_id — skip orphaned sessions instead of rejecting the whole page

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** RomM play-session decoder rejects the whole page when one session has rom_id null (orphaned session of a deleted rom), wedging every sync. Skip orphans at the wire boundary.

---

## 2026-09-27 22:59 -- Work session ended

**Type:** Work / Session end
**Duration:** 31m (batch started 22:29)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** integration-t4q7k: 1
**Commits:** 2
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean

---

## 2026-09-27 22:58 -- Task verified and completed: integration-t4q7k - Wire companion-PDF download into the one-time "Import library" bootstrap path

**Type:** Work / Task completion
**Task:** integration-t4q7k - Wire companion-PDF download into the one-time "Import library" bootstrap path
**Summary:** Wire companion-PDF download into the one-time Import library bootstrap — Api.create gains pdfBasePath, the import's observe closure downloads each item's companion PDF, AudibleImportResult reports PdfsDownloaded
**Duration:** 29m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 25
**Tests added:** 4
**ADRs written:** none

---

## 2026-09-27 22:29 -- Batch started: [integration-t4q7k]

**Type:** Work / Batch start
**Tasks:** integration-t4q7k - Wire companion-PDF download into the one-time "Import library" bootstrap path
**Parallel:** no (1 worker)

---

## 2026-09-27 22:27 -- Modeling / Promoted: integration-t4q7k - Wire companion-PDF download into the one-time "Import library" bootstrap path

**Type:** Modeling / Promote
**BC:** integration
**From → To:** backlog → todo

---

## 2026-09-27 22:27 -- Modeling / Refined: integration-t4q7k - Wire companion-PDF download into the one-time "Import library" bootstrap path

**Type:** Modeling / Refine
**BC:** integration
**Status after:** todo
**Summary:** Builder picked an explicit `pdfBasePath` parameter on `Api.create` (after `imageBasePath`). Rejected: chaining the progress sync after import, deriving the path from imageBasePath's parent, and dismissing the task. The download runs at the top of the import's `observe` closure, so matched, created and duplicate-found items are all covered. `AudibleImportResult` gains `PdfsDownloaded` and the Settings import summary shows it. Acceptance criteria sharpened into Expecto tests plus the full build and test suite.
**ADRs written:** 0090 amendment (reverses §2)

---

## 2026-09-27 13:49 -- Work session ended

**Type:** Work / Session end
**Duration:** 42m (batch started 13:12)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** integration-qqpq9: 1
**Commits:** 3
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean

---

## 2026-09-27 13:48 -- Task verified and completed: integration-qqpq9 - Audible companion PDFs — the nightly Audible sync (plus a one-time backfill) downloads the companion PDF of every library title that has one, and the book detail page links to it, opening in a new tab

**Type:** Work / Task completion
**Task:** integration-qqpq9 - Audible companion PDFs — the nightly Audible sync (plus a one-time backfill) downloads the companion PDF of every library title that has one, and the book detail page links to it, opening in a new tab
**Summary:** Audible companion PDFs — the nightly Audible sync downloads each library title's companion PDF via an adp-signed request, serves it at /pdfs/<asin>.pdf, and the book detail page links to it in a new tab
**Duration:** 35m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 19
**Tests added:** 15
**ADRs written:** 0090

---

## 2026-09-27 13:12 -- Batch started: [integration-qqpq9]

**Type:** Work / Batch start
**Tasks:** integration-qqpq9 - Audible companion PDFs — the nightly Audible sync (plus a one-time backfill) downloads the companion PDF of every library title that has one, and the book detail page links to it, opening in a new tab
**Parallel:** no (1 worker)

---

## 2026-09-27 13:11 -- Modeling / Promoted: integration-qqpq9 - Audible companion PDFs — the nightly Audible sync (plus a one-time backfill) downloads the companion PDF of every library title that has one, and the book detail page links to it, opening in a new tab

**Type:** Modeling / Promote
**BC:** integration
**From → To:** backlog → todo

---

## 2026-09-27 13:08 -- Work session ended

**Type:** Work / Session end
**Duration:** 20m (batch started 12:55)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** integration-cc7ab: 1
**Commits:** 2
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 0% product-facing / 100% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean

---

## 2026-09-27 13:08 -- Task verified and completed: integration-cc7ab - Spike — find an auth route that downloads an Audible companion PDF without a login, testing signed x-adp requests first and the refresh-token-to-website-cookie exchange second, and report an ADR-0074 amendment for the first one that works

**Type:** Work / Task completion
**Task:** integration-cc7ab - Spike — find an auth route that downloads an Audible companion PDF without a login, testing signed x-adp requests first and the refresh-token-to-website-cookie exchange second, and report an ADR-0074 amendment for the first one that works
**Summary:** spike — adp-signed companion-file request (following its redirect) downloads Audible companion PDFs; ADR-0089 amends ADR-0074
**Duration:** 12m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 1
**Tests added:** 0
**ADRs written:** 0089

---

## 2026-09-27 12:55 -- Batch started: [integration-cc7ab]

**Type:** Work / Batch start
**Tasks:** integration-cc7ab - Spike — find an auth route that downloads an Audible companion PDF without a login, testing signed x-adp requests first and the refresh-token-to-website-cookie exchange second, and report an ADR-0074 amendment for the first one that works
**Parallel:** no (1 worker)

---

## 2026-09-27 12:49 -- Modeling / Refined: integration-qqpq9 - Audible companion PDFs

**Type:** Modeling / Refine
**BC:** integration
**Status after:** backlog
**Summary:** Bounced worker proved bearer-only auth cannot download the companion PDF (companion-file 302s to Amazon sign-in; CloudFront pdf_url 403s even with stored website_cookies). Builder chose spike-then-feature: qqpq9 now depends on a spike that picks the auth route and amends ADR-0074; the Download bullet points at that route, with a link-out fallback if no route works.
**Split into:** integration-cc7ab (spike, todo)

---

## 2026-09-27 12:49 -- Modeling / Captured: integration-cc7ab - Spike — find an auth route that downloads an Audible companion PDF without a login, testing signed x-adp requests first and the refresh-token-to-website-cookie exchange second, and report an ADR-0074 amendment for the first one that works

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** Split out of integration-qqpq9's refinement after its bearer-only download bounced: a stop-loss spike tests signed x-adp requests, then the refresh-token-to-cookie exchange, against Do Not Die and reports an ADR-0074 amendment for the first route that works.

---

## 2026-09-27 12:32 -- Work session ended

**Type:** Work / Session end
**Duration:** 30m (batch started 12:01)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 1 (integration-qqpq9 — Audible companion-file download refuses bearer auth: companion-file/<asin> 302s to Amazon sign-in, CloudFront pdf_url 403s even with stored website cookies; needs an ADR-0074 amendment)
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** integration-q748k: 1, integration-qqpq9: 1
**Commits:** 4
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean

---

## 2026-09-27 12:31 -- Task verified and completed: integration-q748k - RomM play button — a RomM-linked game whose platform RomM can play in the browser shows a Play button in the game page hero that opens RomM's web player for that rom in a new browser tab

**Type:** Work / Task completion
**Task:** integration-q748k - RomM play button — a RomM-linked game whose platform RomM can play in the browser shows a Play button in the game page hero that opens RomM's web player for that rom in a new browser tab
**Summary:** add RomM Play button to the game detail hero, backed by a romm_rom_platform lookup and RomM.playerRouteFor
**Duration:** 29m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 11
**Tests added:** 14
**ADRs written:** none

---

## 2026-09-27 12:05 -- Task bounced: integration-qqpq9 - Audible companion PDFs — the nightly Audible sync (plus a one-time backfill) downloads the companion PDF of every library title that has one, and the book detail page links to it, opening in a new tab

**Type:** Work / Task bounced
**BC:** integration
**From → To:** doing → backlog
**Reason:** Recorded live evidence (via the supplied auth file, marketplace `de`, bearer access token minted through `Audible.refreshAccessToken`'s own `/auth/token` flow) shows the companion-PDF download is not reachable with ADR-0074's bearer-only auth, matching the task's own named stop condition. `GET /1.0/library?response_groups=product_desc,pdf_url` decodes fine and returns items carrying a `pdf_url` (e.g. a real title's `pdf_url` pointed at `https://d2fahduf2624mg.cloudfront.net/post_purchase_docs/.../*.pdf`, `is_pdf_url_available` was `null` on every item seen), so the detect/decode half of this task is low-risk. But both plausible download paths refuse the bearer token: (1) `GET https://www.audible.de/companion-file/<asin>` with `Authorization: Bearer <token>` returns HTTP 302 redirecting to `www.amazon.de/ap/signin` (Amazon's login page) -- byte-identical behaviour to sending the exact same request with no Authorization header at all, i.e. the endpoint ignores the bearer token entirely and demands a real logged-in browser session; (2) fetching the `pdf_url` CloudFront link directly returns HTTP 403 with a CloudFront `AccessDenied` XML body -- both unauthenticated and with the auth file's own stored `website_cookies` attached (5 cookies present in the file; still 403), confirming the link needs CloudFront *signed* cookies minted by a live, successful web-session hit of the companion-file page, not the static cookies quickstart happened to capture. This is exactly the task's Notes/spawn-prompt stop clause ("if the companion-file endpoint refuses a bearer token -- e.g. it needs signed x-adp-* requests or website cookies -- stop and bounce... adding request signing/cookie-session auth is a decision that amends ADR-0074, not something to slip in"). Implementing a fix (a login-derived, refreshed CloudFront-signed-cookie session, or x-adp request signing) is a decision this worker is not authorized to make. No repo files were written; no fixtures, tokens, or cookies were committed (verified via `git status`/`git diff --stat` in the worktree, both empty).

---

## 2026-09-27 11:40 -- Batch started: [integration-q748k, integration-qqpq9]

**Type:** Work / Batch start
**Tasks:** integration-q748k - RomM play button — a RomM-linked game whose platform RomM can play in the browser shows a Play button in the game page hero that opens RomM's web player for that rom in a new browser tab, integration-qqpq9 - Audible companion PDFs — the nightly Audible sync (plus a one-time backfill) downloads the companion PDF of every library title that has one, and the book detail page links to it, opening in a new tab
**Parallel:** yes (2 workers — both touch src/Shared/Shared.fs and src/Server/Api.fs; merge-ordered q748k then qqpq9)

---

## 2026-09-27 11:33 -- Modeling / Captured: integration-q748k - RomM play button — a RomM-linked game whose platform RomM can play in the browser shows a Play button in the game page hero that opens RomM's web player for that rom in a new browser tab

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** Play button in the game detail hero for RomM-linked games on browser-playable platforms; opens RomM's web player (/rom/{id}/ejs|ruffle|jsdos|pico8) in a new tab. Server builds the URL from romm_base_url + rom id + a sync-cached platform slug.

---

## 2026-09-27 11:26 -- Modeling / Captured: integration-qqpq9 - Audible companion PDFs — the nightly Audible sync (plus a one-time backfill) downloads the companion PDF of every library title that has one, and the book detail page links to it, opening in a new tab

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** Nightly Audible sync (with natural backfill) downloads companion PDFs to DATA_DIR/pdfs; book detail links to them in a new tab. Wire shape and bearer-auth acceptance of the companion-file endpoint are unverified — bounce if bearer is refused.

---

## 2026-09-26 10:19 -- Work session ended

**Type:** Work / Session end
**Duration:** 27m (resumed 09:52, integration 10:20)
**Completed:** 1 (first-try PASS: 0, re-dispatched: 1, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** integration-jkbm1: 2 (iteration 1 on 2026-09-25, iteration 2 this session after the builder supplied a read-only RomM token for recorded fixtures)
**Commits:** 2
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean

---

## 2026-09-26 10:19 -- Task verified and completed: integration-jkbm1 - RomM adapter — on a scheduled sync, import play sessions from the self-hosted RomM instance for the platforms picked in Settings (Nintendo by default), linking or creating a Game only for roms that have played sessions

**Type:** Work / Task completion
**Task:** integration-jkbm1 - RomM adapter — on a scheduled sync, import play sessions from the self-hosted RomM instance for the platforms picked in Settings (Nintendo by default), linking or creating a Game only for roms that have played sessions
**Summary:** add RomM adapter with sessions-first play-session sync, Settings card and scheduled RomM sync job
**Duration:** 26m (iteration 2, 09:53-10:19; iteration 1 took 27m on 2026-09-25)
**Verification:** PASS (iteration 2)
**Result source:** sidecar · layout leading+sentinel · sidecar present
**Files changed:** 34
**Tests added:** 33
**ADRs written:** none

---

## 2026-09-25 18:04 -- Work session ended

**Type:** Work / Session end
**Duration:** 32m (batch started 17:33)
**Completed:** 0 (first-try PASS: 0, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 1 (integration-jkbm1 — paused by builder after iteration 1, awaiting a RomM token for recorded fixtures)
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** integration-jkbm1: 1
**Commits:** 2
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** none — no tasks completed this session
**Carry-over:** .agentheim/board/integration/doing/integration-jkbm1-romm-adapter-nintendo-games-and-playtime.md: committed (verifier + salvage notes); .worktrees/integration-jkbm1: kept (owner: integration-jkbm1, paused after iteration 1, salvaged: .agentheim/salvage/integration-jkbm1-escalated-iter1.patch)

---

## 2026-09-25 18:04 -- Verification failed — escalating to user: integration-jkbm1 - RomM adapter

**Type:** Work / Verification failure
**Task:** integration-jkbm1 - RomM adapter
**Iteration:** 1 of 3
**Reasons:** re-dispatch needs a read-only RomM Client API Token to record real fixtures (every /api/* endpoint answers 401 without one); builder chose to pause rather than accept spec-derived fixtures
**Iteration hint:** likely-fixable
**Next:** escalated to user — paused; worktree .worktrees/integration-jkbm1 kept, salvaged to .agentheim/salvage/integration-jkbm1-escalated-iter1.patch

---

## 2026-09-25 18:01 -- Verification failed: integration-jkbm1 - RomM adapter

**Type:** Work / Verification failure
**Task:** integration-jkbm1 - RomM adapter
**Iteration:** 1 of 3
**Reasons:** criterion 1 (Settings persistence / token-never-returned / Nintendo pre-check) untested, criterion 13 fixtures hand-authored rather than recorded from the live RomM instance, fetchRomMPlatforms never clears romm_last_error on success, Set_romm_rom_id result discarded in RomMSync.resolveSlug
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-25 17:33 -- Batch started: [integration-jkbm1]

**Type:** Work / Batch start
**Tasks:** integration-jkbm1 - RomM adapter — on a scheduled sync, import play sessions from the self-hosted RomM instance for the platforms picked in Settings (Nintendo by default), linking or creating a Game only for roms that have played sessions
**Parallel:** no (1 worker) — the only ready task across all BCs

---

## 2026-09-25 17:19 -- Modeling / Promoted: integration-jkbm1 - RomM adapter — on a scheduled sync, import play sessions from the self-hosted RomM instance for the platforms picked in Settings (Nintendo by default), linking or creating a Game only for roms that have played sessions

**Type:** Modeling / Promote
**BC:** integration
**From → To:** backlog → todo

---

## 2026-09-25 17:19 -- Modeling / Refined: integration-jkbm1 - RomM adapter

**Type:** Modeling / Refine
**BC:** integration
**Status after:** todo
**Summary:** Second pass after games-rmxg2 shipped. Builder decisions: only roms with at least one closed play session are linked/created (sessions-first sync via one paged GET /api/play-sessions, rom_id optional per live schema); an ambiguous name(+year) match is skipped and reported, never guessed; kept as one task (no frontend/backend split). Sharpened: gaming day = PlaytimeTracker.toGamingDay with playtime_sync_hour on UTC->local start_time, one Record_romm_play_session per (game, gaming day); added design-system-001 to depends_on (styleguide gate for the Settings card).
**ADRs written:** none

---

## 2026-09-25 13:57 -- Work session ended

**Type:** Work / Session end
**Duration:** 24m (batch started 13:34, integration 13:58)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** games-rmxg2: 1
**Commits:** 2
**Vision-conformance:** none — batch aligns with vision
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean

---

## 2026-09-25 13:57 -- Task verified and completed: games-rmxg2 - Games — RomM as a third play-session source, with a RomM rom id as external identity and a session-id cursor; fixes PlaySessionProjection mapping every non-Manual source to SteamSync

**Type:** Work / Task completion
**Task:** games-rmxg2 - Games — RomM as a third play-session source, with a RomM rom id as external identity and a session-id cursor; fixes PlaySessionProjection mapping every non-Manual source to SteamSync
**Summary:** add RomM as a third play-session source with rom-id identity and session-id cursor
**Duration:** 21m45s
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 8
**Tests added:** 15
**ADRs written:** none

---

## 2026-09-25 13:34 -- Batch started: [games-rmxg2]

**Type:** Work / Batch start
**Tasks:** games-rmxg2 - Games — RomM as a third play-session source, with a RomM rom id as external identity and a session-id cursor; fixes PlaySessionProjection mapping every non-Manual source to SteamSync
**Parallel:** no (1 worker) — the only ready task across all BCs

---

## 2026-09-25 13:33 -- Modeling / Promoted: games-rmxg2 - Games — RomM as a third play-session source, with a RomM rom id as external identity and a session-id cursor; fixes PlaySessionProjection mapping every non-Manual source to SteamSync

**Type:** Modeling / Promote
**BC:** games
**From → To:** backlog → todo

---

## 2026-09-25 13:33 -- Modeling / Refined: integration-jkbm1 - RomM adapter

**Type:** Modeling / Refine
**BC:** integration
**Status after:** backlog
**Summary:** Builder decisions: RomM already holds real play sessions (playtime in scope now); RomM rom id stored as a new external id on Game, matched on first sync by normalized name + year, unmatched games created from RomM metadata; rom_user status/completion/rating ignored; Settings platform picker with Nintendo pre-selected. Orchestrator split the Games-aggregate change into games-rmxg2 (RomM source, rom-id identity, session-id cursor, PlaySessionProjection mapping fix) and chose a scheduled ScheduledJobs cadence with a Sync-now button and an ADR-0065-shaped token rejection. integration-jkbm1 now depends on games-rmxg2 and stays in backlog until it ships.
**Split into:** games-rmxg2
**ADRs written:** 0088

---

## 2026-09-25 13:33 -- Modeling / Captured: games-rmxg2 - Games — RomM as a third play-session source, with a RomM rom id as external identity and a session-id cursor; fixes PlaySessionProjection mapping every non-Manual source to SteamSync

**Type:** Modeling / Capture
**BC:** games
**Filed to:** backlog
**Summary:** Split out of integration-jkbm1 during refinement: the Games-aggregate half of the RomM import (RomM play-session source, RomM rom id as external identity, session-id cursor per ADR-0088, PlaySessionProjection three-way source mapping fix). Blocks integration-jkbm1.

---

## 2026-09-25 11:39 -- Modeling / Captured: integration-jkbm1 - RomM adapter — import Nintendo games' metadata and play sessions from the self-hosted RomM instance via its REST API

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** backlog
**Summary:** New RomM adapter to import Nintendo games metadata and play sessions from the self-hosted RomM instance via its REST API (Client API Token, /api/roms, /api/play-sessions). Backlog: identity matching, session idempotency cursor and Games session-source change still open.

---

## 2026-09-23 23:41 -- Modeling / Dismissed: games-b76z3

**Type:** Modeling / Dismiss
**Dismissed:**
- games-b76z3 - Research IGDB as a third game-metadata source next to RAWG and Steam — time-to-beat as a scheduled backfill replacing the manual HowLongToBeat scrape (989 of 1026 games have no estimate), game/multiplayer modes as a cross-check of Steam-derived play facets, franchise/collection links, and external_games as a Steam-appId join key — and weigh Twitch client-credential access against what RAWG plus Steam give (games)

---

## 2026-09-23 17:26 -- Modeling / Promoted: games-b76z3 - Research IGDB as a third game-metadata source next to RAWG and Steam — time-to-beat as a scheduled backfill replacing the manual HowLongToBeat scrape (989 of 1026 games have no estimate), game/multiplayer modes as a cross-check of Steam-derived play facets, franchise/collection links, and external_games as a Steam-appId join key — and weigh Twitch client-credential access against what RAWG plus Steam give

**Type:** Modeling / Promote
**BC:** games
**From → To:** backlog → todo

---

## 2026-09-23 17:26 -- Modeling / Refined: games-b76z3 - Research IGDB as a third game-metadata source next to RAWG and Steam

**Type:** Modeling / Refine
**BC:** games
**Status after:** backlog
**Summary:** Reordered the spike's pressures against the live library (1026 games, 1021 Steam-linked, 5 RAWG-only, 1 without a RAWG id; HLTB hours cached for 37 games because the fetch is manual per game, no backfill job): time to beat via a scheduled IGDB backfill is now the lead question, play facets are a cross-check of the ADR-0054 derivation rather than a gap, and the identity-card question was corrected to slug-is-identity / RawgId-is-optional (per tactical-modeler) — the spike gathers field-quality and external_games evidence, any re-sourcing of identity-card fields becomes a follow-up decision task. Pinned a ten-game sample with current Mediatheca values, added a per-question acceptance criterion for time-to-beat, identity card, facets and external ids (one [human-eye]), added Integration adapter constraints for follow-ups, fixed the stray ADR-0065 stop-loss citation, and tightened the title under the ADR-0060 cap. No split, no ADR.
**Split into:** none
**ADRs written:** none

---

## 2026-09-23 17:15 -- Modeling / Captured: games-b76z3 - Research IGDB as a supplement to, or successor of, RAWG for game metadata — game modes / multiplayer modes for non-Steam play facets, franchise and collection links, time-to-beat as a HowLongToBeat scraping replacement, external-id mapping to Steam appIds — and weigh the Twitch client-credential cost against the RAWG identity-card migration question (ADR-0055)

**Type:** Modeling / Capture
**BC:** games
**Filed to:** backlog
**Summary:** Research spike: IGDB as supplement to or successor of RAWG for game metadata (game modes for non-Steam play facets, franchise links, time-to-beat vs HLTB scraping, Steam appId mapping), weighing Twitch credential cost against the ADR-0055 identity-card migration. Triggered by the RomM comparison research of 2026-09-23. Filed to backlog; executed via the research skill.

---

## 2026-09-23 17:02 -- Research: RomM vs. Mediatheca — games capability gap analysis

**Type:** Research
**Requested by:** user
**Report:** knowledge/research/romm-vs-mediatheca-2026-09-23.md
**Review:** PASS (iteration 3)
**Summary:**
- RomM is a ROM file server + browser emulator; its file-serving, emulation, save/state sync, netplay, patching and companion-app surface is out of scope for Mediatheca's catalogue/journal by design.
- In-scope gaps: smart/rule-based and virtual collections (Curation has only manual catalogs, across all media), RetroAchievements, and persisted/per-game achievement history (Mediatheca already shows a live, cached Steam recent-achievements dashboard card).
- Multi-user, permission groups, OIDC and API tokens are real RomM capabilities but out of scope for a single-user, no-auth app.

---

## 2026-09-18 13:34 -- Work session ended

**Type:** Work / Session end
**Duration:** 36m (batch started 12:58, integration 13:33)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** games-kfpqp: 1
**Commits:** 3 (1 batch-start, 1 integration, 1 session-end)
**Vision-conformance:** none — batch aligns with vision (vision.md carries no "What success looks like" / "Non-goals" sections; judged against Out of Scope and the Design Principles: games-kfpqp keeps the re-check cohort entirely in the cache tier — no event, no Projected column — so Replayable holds, and the timer stays the only trigger)
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean (1 stranded RESULT sidecar swept; the games-kfpqp worktree torn down with its root node_modules junction unlinked first, main node_modules intact at 210 entries). Session-start churn: 0 recognized machine-shape commits, 0 human commits. RESULT transport: the worker's first sidecar was rejected missing-block (no BACKLOG_ITEMS block, which is required even when empty); the same worker re-emitted it via SendMessage and the second write parsed clean — no re-dispatch, no lost-result budget spent. A background watch on main src/ and tests/ stayed clean for the whole worker run (the spawn prompt carried the explicit worktree-path rule). Squash-merge clean; ADR-0087 kept its provisional number. Conductor edits: ADR-0087 frontmatter id normalised from ADR-0087 to the house style 0087, amended_by: [0087] backlink on ADR-0084, 0087 appended to the task's related_adrs. Gates: the verifier ran npm run build OK and Expecto 1001/1001 in a worktree whose src/ and tests/ are byte-equal to the final main (single-task batch, no sibling); Vitest not re-run (no client or shared file changed; 125/125 at the previous session end). Nothing was listening on port 5000 at session end — not checked at session start, so whether the builder's dev server was up before is unknown. Behaviour for the builder to know: from the next 06:00 run the Deck-compat job re-fetches up to 25 already-stamped games a night (Unknown older than 30 days first come due), and its summary line now reads fetched (first fetches, re-checks, verdicts changed), failed, errors. todo/ is empty across every BC.

---

## 2026-09-18 13:32 -- Task verified and completed: games-kfpqp - Deck-compat job — re-check already recorded verdicts once they pass an age limit (Unknown 30 days, Playable/Unsupported 90, Verified 180), capped per night, so Valve's verdict changes reach existing games

**Type:** Work / Task completion
**Task:** games-kfpqp - Deck-compat job — re-check already recorded verdicts once they pass an age limit (Unknown 30 days, Playable/Unsupported 90, Verified 180), capped per night, so Valve's verdict changes reach existing games
**Summary:** The Deck-compat backfill re-checks already-recorded verdicts once they pass a per-verdict age limit (Unknown 30 days, Playable/Unsupported 90, Verified 180), capped at 25 due re-checks per run (oldest first, counted after the failed-attempt backoff filter), so a Valve verdict change reaches games the job already fetched once; the job summary reports first fetches, re-checks and changed verdicts separately (ADR-0087).
**Duration:** 33m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present (first sidecar write was rejected `missing-block` — no BACKLOG_ITEMS block; the same worker re-emitted it via SendMessage, no re-dispatch)
**Files changed:** 5
**Tests added:** 10
**ADRs written:** 0087

---

## 2026-09-18 12:58 -- Batch started: [games-kfpqp]

**Type:** Work / Batch start
**Tasks:** games-kfpqp - Deck-compat job — re-check already recorded verdicts once they pass an age limit (Unknown 30 days, Playable/Unsupported 90, Verified 180), capped per night, so Valve's verdict changes reach existing games
**Parallel:** no (1 worker — games-kfpqp is the whole ready set; todo/ is otherwise empty across every BC)

---

## 2026-09-18 12:54 -- Modeling / Promoted: games-kfpqp - Deck-compat job — re-check already recorded verdicts once they pass an age limit (Unknown 30 days, Playable/Unsupported 90, Verified 180), capped per night, so Valve's verdict changes reach existing games

**Type:** Modeling / Promote
**BC:** games
**From → To:** backlog → todo

---

## 2026-09-18 12:54 -- Modeling / Refined: games-kfpqp - Deck-compat job — age-based re-check of recorded verdicts

**Type:** Modeling / Refine
**BC:** games
**Status after:** todo
**Summary:** Reconciled the task against what games-wkyf0 shipped (ADR-0084). Pinned that the 25-per-run cap is taken after the failed-attempt backoff filter so games in backoff cannot occupy every slot; that upsertGameDeckCompat takes the injected now instead of stamping UtcNow itself; that an unrecognised stored verdict counts as Unknown; that BackfillResult gains Rechecks and VerdictsChanged (the only evidence for tuning the intervals later); and added an ADR acceptance criterion, since games-wkyf0's verifier failed iteration 1 on a cursor-shape decision without one. No split.

---

## 2026-09-18 12:41 -- Work session ended

**Type:** Work / Session end
**Duration:** 2h02m (first batch started 10:44, last integration 12:43)
**Completed:** 3 (first-try PASS: 1, re-dispatched: 2, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** games-wkyf0: 2, books-wk67x: 2, integration-fn3yx: 1
**Commits:** 6 (2 batch-start, 3 integration, 1 session-end)
**Vision-conformance:** none — batch aligns with vision (vision.md carries no "What success looks like" / "Non-goals" sections; judged against Out of Scope and the Design Principles: games-wkyf0 keeps its failure bookkeeping in the cache tier, no event and no Projected column, so Replayable holds; books-wk67x makes history append-only while the legacy day+source removal replays with its original meaning and a full rebuild yields the same rows; integration-fn3yx keeps the third-party position inside the Audible call path and events only the user's own listening observation)
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (3 tasks)
**Carry-over:** none — working tree clean (5 stranded RESULT sidecar files swept; all three task worktrees and the detached suite-check worktree torn down with their root node_modules junctions unlinked first, main node_modules intact at 210 entries). Incident: the books-wk67x worker edited nine source files in the MAIN tree instead of its worktree for about 20 minutes; spotted via git status during the games-wkyf0 integration (whose scoped commit was unaffected), relocated by file copy into the worktree (all nine verified byte-identical), main restored with git checkout, safety patch kept at .agentheim/salvage/books-wk67x-stray-main-edits.patch; the integration-fn3yx spawn prompt carried an explicit worktree-path rule and a background watch on main, and stayed clean. Session-start churn: 0 recognized machine-shape commits, 0 human commits. Verification: games-wkyf0 iteration 1 failed on check 6 only (no ADR for the backoff cursor diverging from ADR-0059's retry semantics — ADR-0084 added, no code change); books-wk67x iteration 1 failed on a half-covered client-test criterion (the History list's newest-first sort sat private in Views.fs — extracted to BookDetail/History.fs with tests) plus a stale doc comment; integration-fn3yx passed first try. ADR numbering: books-wk67x's provisional 0084 collided with the games ADR integrated first; re-minted as 0085 in iteration 2, and the conductor patched the two code comments still citing ADR-0084 (Books.fs, Shared.fs) at integration. Conductor edits: amended_by backlinks on ADR-0059, ADR-0076 and ADR-0082; the integration README's legacy-repair clause corrected to Remove_reading_progress_entry. Every squash-merge was clean. Gates on merged main after games + books: npm run build OK, Expecto 981/981 (suite-check worktree, the builder's dev server untouched), Vitest 125/125; integration-fn3yx's verifier ran build + Expecto 991/991 in a worktree byte-equal to the final main. Behaviour change for the builder to know: under ADR-0086 a never-started, unfinished Audible title (status DoesNotExist) now gets NO history entry at all, from the sync and from a fresh import alike, where ADR-0082 had recorded a 0 % prior. Builder follow-ups, all [human-eye]: the book detail History list with several same-day entries and per-row remove (books-wk67x); the first boot after deploy migrates book_progress in place (rename + recreate + copy) — a projection rebuild afterwards recovers any entry the old same-day collapse had hidden; the next nightly Audible sync takes about a minute longer (one metadata call per title) and should show real minute positions (integration-fn3yx); the Deck-compat job summary now reports failed fetches separately (games-wkyf0). games-kfpqp is unblocked in backlog (its dependency games-wkyf0 is done) and needs a modeling promote.

---

## 2026-09-18 12:41 -- Task verified and completed: integration-fn3yx - Audible sync decides on listened minutes and calculates the percent — position comes from `last_position_heard`, not the library listing's unreliable `percent_complete`; fixes the decoder that reads that endpoint at the wrong nesting level (reverses ADR-0082's "the sync never fetches last-listened").

**Type:** Work / Task completion
**Task:** integration-fn3yx - Audible sync decides on listened minutes and calculates the percent — position comes from `last_position_heard`, not the library listing's unreliable `percent_complete`; fixes the decoder that reads that endpoint at the wrong nesting level (reverses ADR-0082's "the sync never fetches last-listened").
**Summary:** The Audible sync decides on listened minutes and calculates the percent from last_position_heard's true position_ms, fetched for every library item through the metadata throttle, instead of trusting the library listing's percent_complete; the last-position decoder now reads the real content_metadata nesting it always missed (ADR-0086).
**Duration:** 33m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**README delta:** conductor correction after applying — integration README §Ubiquitous language "Audible" bullet: the legacy-repair clause named `Remove_reading_progress_observation`, stale since books-wk67x (ADR-0085) moved the repair to `Remove_reading_progress_entry`; corrected in place (the worker's replace op itself disposed `applied`)
**Files changed:** 4
**Tests added:** 10
**ADRs written:** 0086

---

## 2026-09-18 12:05 -- Batch started: [integration-fn3yx]

**Type:** Work / Batch start
**Tasks:** integration-fn3yx - Audible sync decides on listened minutes and calculates the percent — position comes from `last_position_heard`, not the library listing's unreliable `percent_complete`; fixes the decoder that reads that endpoint at the wrong nesting level (reverses ADR-0082's "the sync never fetches last-listened").
**Parallel:** no (1 worker — integration-fn3yx is the whole ready set now that books-wk67x is done; todo/ is otherwise empty across every BC)

---

## 2026-09-18 12:04 -- Task verified and completed: books-wk67x - Reading history appends, never overwrites — a prior is set once and no later listening data replaces it, and any change in position or percent adds a NEW history entry even on the same day from the same source (reverses ADR-0076 §2's same-day collapse).

**Type:** Work / Task completion
**Task:** books-wk67x - Reading history appends, never overwrites — a prior is set once and no later listening data replaces it, and any change in position or percent adds a NEW history entry even on the same day from the same source (reverses ADR-0076 §2's same-day collapse).
**Summary:** Reading-progress history is append-only: a prior or observation is never overwritten by later listening data, even same day and same source; entries are identified by the recording event's store position, the no-op rule compares percent AND position, removal names one entry by id (the old day+source removal replays unchanged), and book_progress migrates to one row per entry (ADR-0085).
**Duration:** 1h17m
**Verification:** PASS (iteration 2)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 16
**Tests added:** 14
**ADRs written:** 0085

---

## 2026-09-18 11:46 -- Verification failed: books-wk67x - Reading history appends, never overwrites (append-only entries keyed by event position, prior immutable, no-op on percent AND position)

**Type:** Work / Verification failure
**Task:** books-wk67x - Reading history appends, never overwrites (append-only entries keyed by event position, prior immutable, no-op on percent AND position)
**Iteration:** 1 of 3
**Reasons:** the client-test acceptance criterion is half covered — removal-by-id dispatch is pinned, but no test covers the History list keeping two same-day same-source rows or its new newest-first `(ObservedOn, EntryId)` sort, which sits private in `Views.fs` (house pattern: a DTO-only seam like `BookDetail/Progress.fs`); plus a stale `getReadingStats` doc comment naming the dropped primary key. Runner green: build OK, Expecto 977/977, Vitest 122/122
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-18 11:11 -- Task verified and completed: games-wkyf0 - Deck-compat job — stop re-fetching permanently failing games every night by recording failed attempts and retrying them on a growing delay

**Type:** Work / Task completion
**Task:** games-wkyf0 - Deck-compat job — stop re-fetching permanently failing games every night by recording failed attempts and retrying them on a growing delay
**Summary:** The Deck-compat backfill records failed fetches (Error result or exception) as an attempt count and timestamp on game_metadata_cache and skips a failing game until min(2^attempts, 30) days have passed instead of re-fetching it every night; a success resets the bookkeeping, and the job summary reports failed fetches separately (ADR-0084).
**Duration:** 25m
**Verification:** PASS (iteration 2)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 4
**Tests added:** 4
**ADRs written:** 0084

---

## 2026-09-18 11:02 -- Verification failed: games-wkyf0 - Deck-compat job — stop re-fetching permanently failing games every night by recording failed attempts and retrying them on a growing delay

**Type:** Work / Verification failure
**Task:** games-wkyf0 - Deck-compat job — stop re-fetching permanently failing games every night by recording failed attempts and retrying them on a growing delay
**Iteration:** 1 of 3
**Reasons:** check 6 (ADRs for decisions) — the backoff cursor diverges from the permanent `fetched_at IS NULL` drain shape ADR-0059 says this job reuses, and no ADR records the `min(2^N, 30)` schedule, the single shared failure policy, or the reset-on-success choice (precedent: ADR-0060); checks 1–5 pass, build + 972/972 Expecto green
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-18 10:44 -- Batch started: [books-wk67x, games-wkyf0]

**Type:** Work / Batch start
**Tasks:** books-wk67x - Reading history appends, never overwrites — a prior is set once and no later listening data replaces it, and any change in position or percent adds a NEW history entry even on the same day from the same source (reverses ADR-0076 §2's same-day collapse)., games-wkyf0 - Deck-compat job — stop re-fetching permanently failing games every night by recording failed attempts and retrying them on a growing delay
**Parallel:** yes (2 workers — books-wk67x and games-wkyf0 are the whole ready set; integration-fn3yx held back, depends_on books-wk67x which is not yet done)

---

## 2026-09-18 10:39 -- Modeling / Captured: integration-fn3yx - Audible sync decides on listened minutes and calculates the percent — position comes from `last_position_heard`, not the library listing's unreliable `percent_complete`; fixes the decoder that reads that endpoint at the wrong nesting level (reverses ADR-0082's "the sync never fetches last-listened").

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** The Audible sync stops trusting the library listing's percent_complete (seen resetting to 0.0 at playback start) and instead fetches last_position_heard per title, decides on minutes and calculates the percent. Includes the decoder fix for the content_metadata nesting that made every import prior fall back to today's date.

---

## 2026-09-18 10:39 -- Modeling / Captured: books-wk67x - Reading history appends, never overwrites — a prior is set once and no later listening data replaces it, and any change in position or percent adds a NEW history entry even on the same day from the same source (reverses ADR-0076 §2's same-day collapse).

**Type:** Modeling / Capture
**BC:** books
**Filed to:** todo
**Summary:** Builder ruling after the 2026-09-18 Audible incident: reading history becomes append-only. A prior is never overwritten, and any change in position or percent adds a new entry even on the same day from the same source, reversing ADR-0076 section 2's same-day collapse.

---

## 2026-09-18 10:21 -- Modeling / Captured: games-kfpqp - Deck-compat job — re-check already recorded verdicts once they pass an age limit (Unknown 30 days, Playable/Unsupported 90, Verified 180), capped per night, so Valve's verdict changes reach existing games

**Type:** Modeling / Capture
**BC:** games
**Filed to:** backlog
**Summary:** Adds an age-based re-check cohort to the Deck-compat job (Unknown 30 days, Playable/Unsupported 90, Verified 180; 25 re-checks per run) so Valve's verdict changes reach existing games. Fully refined; waits in backlog on games-wkyf0, which edits the same cursor query.

---

## 2026-09-18 10:21 -- Modeling / Captured: games-wkyf0 - Deck-compat job — stop re-fetching permanently failing games every night by recording failed attempts and retrying them on a growing delay

**Type:** Modeling / Capture
**BC:** games
**Filed to:** todo
**Summary:** The Deck-compat job is the only writer of the verdict, so it stays scheduled; this fixes its one real cost. Failed fetches are recorded and retried on a growing delay (2 to 30 days) instead of every night, and reported in the job summary.

---

## 2026-09-18 03:56 -- Work session ended

**Type:** Work / Session end
**Duration:** 3h11m (first batch started 00:45, last integration 03:53, main gates green 03:56)
**Completed:** 6 (first-try PASS: 4, re-dispatched: 2, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** integration-sfmxg: 1, books-xyqyb: 1, books-xntts: 1, books-d4wtc: 2, integration-dtdbb: 3, integration-dvbjp: 1
**Commits:** 11 (4 batch-start, 6 integration, 1 session-end)
**Vision-conformance:** none — batch aligns with vision (vision.md carries no "What success looks like" / "Non-goals" sections; judged against Out of Scope and the Design Principles: integration-sfmxg is the Goodreads removal the Out of Scope list itself records; books-d4wtc / integration-dtdbb / integration-dvbjp keep every reading-progress prior and finish date in events and every third-party position in the Audible call path, so Replayable holds; books-xntts changes only the add-time request and the cache-tier description; books-xyqyb dates an event the user already emits)
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (6 tasks)
**Carry-over:** none — working tree clean (9 stranded RESULT sidecar files swept; all six task worktrees torn down with their root node_modules junctions unlinked first, main node_modules intact at 210 entries; the detached suite-check worktree used for Expecto on main torn down the same way. Every squash-merge auto-merged cleanly, including the three parallel books tasks that all touched Shared.fs / Api.fs / BookDetail Views. On main after the last integration: npm run build OK, Vitest 120/120, Expecto 968/968 (run in the suite-check worktree because the builder's dotnet watch server holds Server.dll; the server survived, pid changed on each rebuild). Session-start churn: 0 recognized machine-shape commits, 0 human commits. A concurrent modeling session ran alongside: it wrote ADR-0082 and promoted books-d4wtc, books-xyqyb, integration-dtdbb, integration-dvbjp mid-run, all picked up by the Phase 2 re-scan; integration-sfmxg's provisional ADR-0082 was renumbered to ADR-0083 by finalizeAdrNumbering. Verification: books-d4wtc iteration 1 failed (NULL-unsafe progress_kind filter on migrated DBs — fixed with COALESCE + Init-time backfill), integration-dtdbb iteration 1 failed (legacy repair left an already-Finished book's finished_at on the import day — fixed with an explicit Change_status) and iteration 2 failed (no counting-stub test for the nightly sync never calling the metadata endpoint — test added); every other task passed first try. README deltas: 12 ops across integration / books / journal all applied; one conductor correction (integration-dtdbb's iteration-3 block named a non-existent section, corrected to Ubiquitous language before applying). Conductor edits for integration-sfmxg: ADR-0078 superseded_by, ADR-0075 amended_by + note, knowledge/index.md books line, books README Actors / Downstream-of / open-question bullet. Builder follow-ups, all [human-eye]: the book detail hero finished-date picker (books-xyqyb); a prior row rendering muted as "starting position" (books-d4wtc); the Settings → Audible card after deploy — the single remaining "Import library" click runs integration-dtdbb's legacy repair, settles whether the metadata endpoint accepts bearer-only auth, and stamps audible_library_imported_at so the button disappears (integration-dtdbb / integration-dvbjp); an Open Library refresh on an affected book repairing its Markdown description (books-xntts))

---

## 2026-09-18 03:52 -- Task verified and completed: integration-dvbjp - The nightly Audible sync creates a Book for every unmatched library ASIN (same create path as the import, then an ordinary observation) and "Import library" becomes a true one-time bootstrap — stamped `audible_library_imported_at` on its first populated run, refused by the API and hidden by the Settings card afterwards

**Type:** Work / Task completion
**Task:** integration-dvbjp - The nightly Audible sync creates a Book for every unmatched library ASIN (same create path as the import, then an ordinary observation) and "Import library" becomes a true one-time bootstrap — stamped `audible_library_imported_at` on its first populated run, refused by the API and hidden by the Settings card afterwards
**Summary:** The nightly Audible sync now creates a Book for every unmatched library ASIN (via a single shared create path, Api.createBookFromAudibleItem, also used by the one-time import) and observes it as an ordinary reading-progress entry, never a prior; "Import library" is a true one-time bootstrap, stamping audible_library_imported_at after its first populated run and refusing every later call, with the Settings card hiding the button and showing the imported-on date instead.
**Duration:** 39m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 9
**Tests added:** 7
**ADRs written:** none

---

## 2026-09-18 03:14 -- Batch started: [integration-dvbjp]

**Type:** Work / Batch start
**Tasks:** integration-dvbjp - The nightly Audible sync creates a Book for every unmatched library ASIN (same create path as the import, then an ordinary observation) and "Import library" becomes a true one-time bootstrap — stamped `audible_library_imported_at` on its first populated run, refused by the API and hidden by the Settings card afterwards
**Parallel:** no (1 worker — integration-dvbjp is the whole ready set after integration-dtdbb integrated; todo/ is otherwise empty across every BC)

---

## 2026-09-18 03:14 -- Task verified and completed: integration-dtdbb - Audible priors carry the last-listened day — import and nightly sync fetch `last_position_heard` (`GET /1.0/content/{asin}/metadata`) only for books with no Audible progress row yet, date the prior (and so the finished date) to Audible's `last_updated`, use `position_ms` for the position, and "Import library" repairs the import-day observations written before priors existed

**Type:** Work / Task completion
**Task:** integration-dtdbb - Audible priors carry the last-listened day — import and nightly sync fetch `last_position_heard` (`GET /1.0/content/{asin}/metadata`) only for books with no Audible progress row yet, date the prior (and so the finished date) to Audible's `last_updated`, use `position_ms` for the position, and "Import library" repairs the import-day observations written before priors existed
**Summary:** Audible priors now carry Audible's own last-listened day: "Import library" fetches GET /1.0/content/{asin}/metadata?response_groups=last_position_heard (throttled, bearer-only) exactly once per book with no Audible progress row yet, records Record_prior_reading_progress dated/positioned from that response (degrading gracefully to today's date on any failure), re-dates finished_at for an already-Finished book via an explicit Change_status, leaves the nightly sync untouched (pinned by a counting-stub test), and repairs pre-existing import-day observations into correctly-dated priors.
**Duration:** 1h02m
**Verification:** PASS (iteration 3)
**Result source:** sidecar · layout both+sentinel · sidecar present
**README delta:** integration README §Ubiquitous language anchor "Audible": applied — the worker's iteration-3 block named a non-existent section ("Bounded contexts"); the conductor corrected it to "Ubiquitous language" (where the anchor and expected text match byte-for-byte, as the iteration-2 block had stated) before applying, avoiding an appended-fallback duplicate bullet
**Files changed:** 9
**Tests added:** 17
**ADRs written:** none

---

## 2026-09-18 02:58 -- Verification failed: integration-dtdbb - Audible priors carry the last-listened day (import-only last_position_heard fetch, legacy repair)

**Type:** Work / Verification failure
**Task:** integration-dtdbb - Audible priors carry the last-listened day (import-only last_position_heard fetch, legacy repair)
**Iteration:** 2 of 3
**Reasons:** acceptance criterion 4 has no regression-catching test — no runProgressSync exercise uses the counting metadata stub, so a sync that started calling /1.0/content/{asin}/metadata would pass; the zero-Record_prior_reading_progress half is unasserted because the only candidate test runs against a book that already carries a prior row (the two commands emit the same event there); the matched-no-row-book-synced-first-time scenario is not exercised anywhere. The iteration-1 finished_at re-dating defect is confirmed closed.
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-18 02:39 -- Verification failed: integration-dtdbb - Audible priors carry the last-listened day (import-only last_position_heard fetch, legacy repair)

**Type:** Work / Verification failure
**Task:** integration-dtdbb - Audible priors carry the last-listened day (import-only last_position_heard fetch, legacy repair)
**Iteration:** 1 of 3
**Reasons:** legacy repair of an already-Finished book does not re-date finished_at (Books.decide emits no status event for a prior on a Finished book and only Book_status_changed writes finished_at, so the repaired book keeps its import-day finish date — the exact defect the task exists to fix), the legacy-repair test uses a not-finished fixture and asserts nothing about FinishedAt
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-18 02:11 -- Batch started: [integration-dtdbb]

**Type:** Work / Batch start
**Tasks:** integration-dtdbb - Audible priors carry the last-listened day — import and nightly sync fetch `last_position_heard` (`GET /1.0/content/{asin}/metadata`) only for books with no Audible progress row yet, date the prior (and so the finished date) to Audible's `last_updated`, use `position_ms` for the position, and "Import library" repairs the import-day observations written before priors existed
**Parallel:** no (1 worker — integration-dtdbb is the whole ready set after books-d4wtc integrated; integration-dvbjp stays in todo, blocked on integration-dtdbb)

---

## 2026-09-18 02:10 -- Task verified and completed: books-d4wtc - Prior reading progress — the bulk import's `Record_prior_reading_progress` command yields a `Prior_reading_progress_recorded` event for a book its source has not reported on before (never InFocus-promoting, finishing with its own date; the nightly sync and Manual keep producing ordinary observations), projected as `kind = 'prior'` so the History list, the Hours Listened stat and any future Reading day never mistake an import's starting position for a listening session

**Type:** Work / Task completion
**Task:** books-d4wtc - Prior reading progress — the bulk import's `Record_prior_reading_progress` command yields a `Prior_reading_progress_recorded` event for a book its source has not reported on before (never InFocus-promoting, finishing with its own date; the nightly sync and Manual keep producing ordinary observations), projected as `kind = 'prior'` so the History list, the Hours Listened stat and any future Reading day never mistake an import's starting position for a listening session
**Summary:** Added Prior_reading_progress_recorded (event) and Record_prior_reading_progress (command) to the Books aggregate per ADR-0082 — a source's first-ever reported position seeds Observations like an ordinary observation but never promotes to InFocus, finishes with its own date at 100%/Finished, and delegates to the existing Observe_reading_progress logic once that source already has an entry. Projected as book_progress.kind / book_list.progress_kind / book_detail.progress_kind ('prior' | 'observation'), excluded from HoursListenedThisYear (NULL-tolerant, with an Init-time backfill for pre-migration rows), round-tripped through ReadingProgressDto.Kind, and rendered muted with a 'starting position' label in the History list.
**Duration:** 41m30s
**Verification:** PASS (iteration 2)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 7
**Tests added:** 13
**ADRs written:** none

---

## 2026-09-18 01:53 -- Verification failed: books-d4wtc - Prior reading progress — Record_prior_reading_progress → Prior_reading_progress_recorded, projected as kind = 'prior'

**Type:** Work / Verification failure
**Task:** books-d4wtc - Prior reading progress — Record_prior_reading_progress → Prior_reading_progress_recorded, projected as kind = 'prior'
**Iteration:** 1 of 3
**Reasons:** getReadingStats HoursListenedThisYear filter `bl.progress_kind <> 'prior'` is NULL-unsafe on a migrated DB (ALTER TABLE adds progress_kind nullable with no backfill, so every existing row is filtered out and the stat silently returns None until an operator rebuild; same asymmetry yields false drift in the shadow-replay check), Books README `## Key events` / `## Key commands` lists get no README_DELTA op for the new event and command
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-18 01:51 -- Task verified and completed: books-xntts - Open Library import takes the work's canonical English edition (`cover_edition_key`, language-filtered fallback) instead of the first of hundreds of unordered `edition_key`s, and converts the work's Markdown description into the sanitized HTML subset at import and refresh — no more Spanish titles/covers on an English work, no more literal `[link](url)` lists

**Type:** Work / Task completion
**Task:** books-xntts - Open Library import takes the work's canonical English edition (`cover_edition_key`, language-filtered fallback) instead of the first of hundreds of unordered `edition_key`s, and converts the work's Markdown description into the sanitized HTML subset at import and refresh — no more Spanish titles/covers on an English work, no more literal `[link](url)` lists
**Summary:** Open Library import now prefers the work's canonical edition (cover_edition_key, with a documented blind-fallback ceiling when absent) instead of an arbitrary unordered edition_key, honours the search hit's own cover/title at add time, and converts Open Library's Markdown work descriptions into the same sanitized HTML subset (OpenLibrary.descriptionToHtml) at decode time so lists/links/bold no longer render as literal Markdown text.
**Duration:** 22m30s
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 8
**Tests added:** 23
**ADRs written:** none

---

## 2026-09-18 01:46 -- Task verified and completed: books-xyqyb - Manual finish stamps today's local date and the hero's finished-date line is click-to-edit — `Set_book_status Finished` sends `Some localToday` instead of `None` (no more UTC-midnight drift), and the `finished {date}` line opens an `EditableDateInput` whose commit re-dates the finish via `setBookStatus slug Finished (Some picked)`

**Type:** Work / Task completion
**Task:** books-xyqyb - Manual finish stamps today's local date and the hero's finished-date line is click-to-edit — `Set_book_status Finished` sends `Some localToday` instead of `None` (no more UTC-midnight drift), and the `finished {date}` line opens an `EditableDateInput` whose commit re-dates the finish via `setBookStatus slug Finished (Some picked)`
**Summary:** Manual Finished status changes now stamp today's local date instead of None (no more UTC-midnight drift), and the book detail hero's finished-date line is click-to-edit via EditableDateInput, re-dating through Commit_finished_date; setBookStatus rejects a future effectiveOn at the API edge.
**Duration:** 17m30s
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 6
**Tests added:** 6
**ADRs written:** none

---

## 2026-09-18 01:27 -- Batch started: [books-xntts, books-d4wtc, books-xyqyb]

**Type:** Work / Batch start
**Tasks:** books-xntts - Open Library import takes the work's canonical English edition (`cover_edition_key`, language-filtered fallback) instead of the first of hundreds of unordered `edition_key`s, and converts the work's Markdown description into the sanitized HTML subset at import and refresh — no more Spanish titles/covers on an English work, no more literal `[link](url)` lists, books-d4wtc - Prior reading progress — the bulk import's `Record_prior_reading_progress` command yields a `Prior_reading_progress_recorded` event for a book its source has not reported on before (never InFocus-promoting, finishing with its own date; the nightly sync and Manual keep producing ordinary observations), projected as `kind = 'prior'` so the History list, the Hours Listened stat and any future Reading day never mistake an import's starting position for a listening session, books-xyqyb - Manual finish stamps today's local date and the hero's finished-date line is click-to-edit — `Set_book_status Finished` sends `Some localToday` instead of `None` (no more UTC-midnight drift), and the `finished {date}` line opens an `EditableDateInput` whose commit re-dates the finish via `setBookStatus slug Finished (Some picked)`
**Parallel:** yes (3 workers — books-xntts, books-d4wtc, books-xyqyb are the whole ready set after integration-sfmxg integrated; integration-dtdbb and integration-dvbjp stay in todo, blocked on books-d4wtc → integration-dtdbb. Merge-order advisory: all three touch Shared.fs / Api.fs and d4wtc + xyqyb both touch BookDetail; squash-merge sequentially in verifier-return order)

---

## 2026-09-18 01:25 -- Task verified and completed: integration-sfmxg - Remove the Goodreads integration — delete the adapter, the shelf/progress sync job, the Settings card and the API surface, and drop the Goodreads progress source and external id from the Book model; Audible and Open Library remain the only book sources

**Type:** Work / Task completion
**Task:** integration-sfmxg - Remove the Goodreads integration — delete the adapter, the shelf/progress sync job, the Settings card and the API surface, and drop the Goodreads progress source and external id from the Book model; Audible and Open Library remain the only book sources
**Summary:** Removed the Goodreads integration end-to-end — deleted the adapter, the shelf/progress sync job, the Settings card and the five API members, dropped ProgressSource.Goodreads and GoodreadsBookId from the Book model (effective-progress precedence is now Manual > Audible), and fixed the ~twenty Api.create test call sites; Audible and Open Library remain the only book sources. ADR-0083 supersedes 0078 and amends 0075.
**Duration:** 38m27s
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 44
**Tests added:** 2
**ADRs written:** 0083

---

## 2026-09-18 01:22 -- Modeling / Refined: integration-dtdbb - Notes updated for the one-time import ruling

**Type:** Modeling / Refine
**BC:** integration
**Status after:** todo
**Summary:** Dropped the note that later 'Import library' clicks keep recording priors; integration-dvbjp makes the import one-time and the sync create unmatched books. The live instance's single remaining click after deploy is this task's legacy repair run.
**ADRs written:** 0082 (Consequences amended)

---

## 2026-09-18 01:22 -- Modeling / Captured: integration-dvbjp - The nightly Audible sync creates a Book for every unmatched library ASIN (same create path as the import, then an ordinary observation) and "Import library" becomes a true one-time bootstrap — stamped `audible_library_imported_at` on its first populated run, refused by the API and hidden by the Settings card afterwards

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** Builder ruling: 'Import library' is one-time only and the nightly Audible sync creates a Book for every unmatched ASIN through the import's own create path, then observes it as an ordinary history row (never a prior, never a metadata call) — reversing integration-jjvg2's never-creates rule. The import stamps audible_library_imported_at after its first populated run; the API refuses and the Settings card hides the button afterwards. Depends on integration-dtdbb so the live instance's one remaining click is the legacy repair run. ADR-0082 Consequences amended.

---

## 2026-09-18 01:16 -- Modeling / Refined: integration-dtdbb - Only "Import library" records priors and fetches the last-listened day; the nightly sync is untouched

**Type:** Modeling / Refine
**BC:** integration
**Status after:** todo
**Summary:** Same builder ruling: `runProgressSync` no longer calls `getLastPositionHeard` or records priors — a book with no Audible row synced for the first time gets a `kind = 'observation'` row dated to the sync day. `importAudibleLibraryImpl` alone issues `Record_prior_reading_progress` (with the metadata call) for books without an Audible row, and plain `Observe_reading_progress` (no metadata call) for the rest; legacy repair unchanged. AC rewritten accordingly.
**ADRs written:** none

---

## 2026-09-18 01:16 -- Modeling / Refined: books-d4wtc - Prior reading progress is the bulk import's command, never an aggregate inference

**Type:** Modeling / Refine
**BC:** books
**Status after:** todo
**Summary:** Builder ruling: a prior exists only for the bulk "Import library" run; a title first seen by the nightly sync — even with yesterday's listening — is an ordinary history row. The aggregate cannot tell first-import from first-sync by state, so the intent rides a new command `Record_prior_reading_progress` (prior when the source has no entry yet, otherwise identical to `Observe_reading_progress`); `Observe_reading_progress` is unchanged and never yields a prior. Task What/AC, title and INDEX line updated; ADR-0082 §2, §7, Consequences and Alternatives amended in place.
**ADRs written:** 0082 (amended)

---

## 2026-09-18 01:10 -- Modeling / Captured: books-xyqyb - Manual finish stamps today's local date and the hero's finished-date line is click-to-edit — `Set_book_status Finished` sends `Some localToday` instead of `None` (no more UTC-midnight drift), and the `finished {date}` line opens an `EditableDateInput` whose commit re-dates the finish via `setBookStatus slug Finished (Some picked)`

**Type:** Modeling / Capture
**BC:** books
**Filed to:** todo
**Summary:** Manual Finished sends today's local date instead of None (the projection defaulted to the event's UTC append date, so a late-evening finish was dated yesterday), and the hero's 'finished {date}' line becomes click-to-edit via the existing EditableDateInput, committing setBookStatus slug Finished (Some picked) under ADR-0077 §4 re-dating; the edge rejects future dates. Independent of the prior work; depends on the styleguide gate (done). Filed to todo.

---

## 2026-09-18 01:10 -- Modeling / Captured: integration-dtdbb - Audible priors carry the last-listened day — import and nightly sync fetch `last_position_heard` (`GET /1.0/content/{asin}/metadata`) only for books with no Audible progress row yet, date the prior (and so the finished date) to Audible's `last_updated`, use `position_ms` for the position, and "Import library" repairs the import-day observations written before priors existed

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** Wires the 2026-09-18 research finding into import and sync: GET /1.0/content/{asin}/metadata?response_groups=last_position_heard gives last_updated and position_ms, fetched only for books with no Audible progress row, so the prior (and thus finished_at for an already-finished audiobook) is dated to Audible's last-listened day, falling back to today on any failure. 'Import library' also repairs the pre-prior import-day observations already in the live log (remove, re-observe, idempotent). One real call settles the unverified bearer-only auth. Filed to todo; depends on books-d4wtc.

---

## 2026-09-18 01:10 -- Modeling / Captured: books-d4wtc - Prior reading progress — a source's first-ever position report for a book is a `Prior_reading_progress_recorded` event (never InFocus-promoting, finishing with its own date), projected as `kind = 'prior'` so the History list, the Hours Listened stat and any future Reading day never mistake an import's starting position for a listening session

**Type:** Modeling / Capture
**BC:** books
**Filed to:** todo
**Summary:** Builder ask: the first Audible import stamps every title with a same-day observation at its full position, reading like a marathon listening session and setting finished_at to the import day. New event Prior_reading_progress_recorded (name follows Games' Prior_play_time_recorded; 'baseline' is taken in the Books UL): a non-Manual source's first-ever report per book seeds the per-source baseline, never promotes to InFocus, finishes with its own ObservedOn, projects as book_progress.kind = 'prior' and is excluded from Hours Listened and any Reading day. ADR-0082 written (amends 0076 §2, 0077 §5). Filed to todo; blocks integration-dtdbb.

---

## 2026-09-18 00:47 -- Research: Audible finished / last-listened timestamps

**Type:** Research
**Requested by:** user
**Report:** knowledge/research/audible-finished-and-last-listened-timestamps-2026-09-18.md
**Review:** PASS (iteration 1)
**Summary:**
- "Last listened" is reachable: `GET /1.0/content/{asin}/metadata?response_groups=last_position_heard` returns `last_position_heard.last_updated` (a real timestamp) plus `position_ms`/`status`; one authenticated call per ASIN, avoids the DRM `licenserequest` path.
- No confirmed "finished on" date: `is_finished` on `/1.0/library` is boolean-only; `/1.0/stats/status/finished` exists (params `asin`, `start_date`, `continuation_token`) but no response sample was found anywhere; `/1.0/stats/aggregates` is account-level monthly totals only.
- `GET /1.0/annotations/lastpositions?asins=...` is a real batched alternative (AudioSilo uses it chunked) but whether it carries a timestamp is unverified; the Audible app's Listen Log is app-only and non-exportable.

---

## 2026-09-18 00:45 -- Batch started: [integration-sfmxg]

**Type:** Work / Batch start
**Tasks:** integration-sfmxg - Remove the Goodreads integration — delete the adapter, the shelf/progress sync job, the Settings card and the API surface, and drop the Goodreads progress source and external id from the Book model; Audible and Open Library remain the only book sources
**Parallel:** no (1 worker — integration-sfmxg is the whole ready set; books-xntts is blocked on it by depends_on and becomes ready once it integrates)

---

## 2026-09-18 00:39 -- Modeling / Captured: books-xntts - Open Library import takes the work's canonical English edition (`cover_edition_key`, language-filtered fallback) instead of the first of hundreds of unordered `edition_key`s, and converts the work's Markdown description into the sanitized HTML subset at import and refresh — no more Spanish titles/covers on an English work, no more literal `[link](url)` lists

**Type:** Modeling / Capture
**BC:** books
**Filed to:** todo
**Summary:** Bug report from the builder, confirmed against the live Open Library API: the import keeps the first of hundreds of unordered edition_keys (a Spanish edition for The Lord of the Rings) for title/cover, and stores the work's Markdown description raw so its trailing Contains link list renders as literal text. Fix: prefer cover_edition_key with a language-filtered fallback, carry the hit's cover id and title in the request, and convert the Markdown subset into DescriptionSanitizer's HTML subset at getWork decode time so refresh repairs existing rows. Filed to todo; waits on integration-sfmxg because both edit the same OpenLibrary.fs/Api.fs lines.

---

## 2026-09-18 00:33 -- Modeling / Captured: integration-sfmxg - Remove the Goodreads integration — delete the adapter, the shelf/progress sync job, the Settings card and the API surface, and drop the Goodreads progress source and external id from the Book model; Audible and Open Library remain the only book sources

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** Builder decision to drop the Goodreads integration entirely — adapter, shelf/progress sync job, Settings card, API members, and the Goodreads progress-source and external-id cases in the Book model; Audible and Open Library stay. Filed straight to todo: scope is a bounded deletion, and both the dev and live event stores were verified (2026-09-18) to hold zero Goodreads-bearing events, settings or ids, so no replay/upcast concern. vision.md and context-map.md amended in the same capture.

---

## 2026-09-17 16:59 -- Work session ended

**Type:** Work / Session end
**Duration:** 33m (batch started 16:26, integrated 16:56, main gates green 16:58)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** games-fffvm: 1
**Commits:** 3 (1 batch-start, 1 integration, 1 session-end)
**Vision-conformance:** none — batch aligns with vision (vision.md carries no "What success looks like" / "Non-goals" sections; judged against the Design Principles: games-fffvm keeps third-party descriptions in the game_metadata_cache tier on their own cursor, adds no event and touches no projection, so Replayable holds and ADR-0043/ADR-0045 are honored)
**Batch mix:** 0% product-facing / 100% harness / 0% bookkeeping (1 task) — heuristic artifact: games-fffvm is `type: chore` so classifyTask counts it as harness although every file it touched is product source/tests
**Carry-over:** none — working tree clean (2 stranded RESULT sidecar files swept; the games-fffvm worktree torn down with its root node_modules junction unlinked first, main node_modules intact at 206 entries; the squash-merge auto-merged cleanly. On main after the batch: npm run build OK, Vitest 117/117; Expecto 938/938 was run by the verifier in the worktree at the same base main now holds — a single-task batch with no sibling, so not re-run on main where dotnet watch holds Server.dll. Session-start churn: 0 recognized machine-shape commits, 0 human commits. README delta: applied (games README 227 lines). ADR-0081 kept its provisional number. Concept candidate surfaced to the builder: resumable-cache-backfill-jobs (games) — 4 converging artifacts. Builder follow-ups: the [human-eye] check after deploy — one scheduled/Run-now pass of "Game description backfill" on the live library, then a pre-r1tx4 Steam game's detail page showing paragraphs and a RAWG-only game showing a description)

---

## 2026-09-17 16:55 -- Task verified and completed: games-fffvm - Re-sanitize existing game descriptions — a resumable, throttled backfill that re-fetches every already-cached game's description (Steam-linked via the storefront, RAWG-only via RAWG details) through games-r1tx4's sanitizer, so games imported before it gain paragraphs/emphasis and RAWG-only games get the description games-v4nqe silently dropped

**Type:** Work / Task completion
**Task:** games-fffvm - Re-sanitize existing game descriptions — a resumable, throttled backfill that re-fetches every already-cached game's description (Steam-linked via the storefront, RAWG-only via RAWG details) through games-r1tx4's sanitizer, so games imported before it gain paragraphs/emphasis and RAWG-only games get the description games-v4nqe silently dropped
**Summary:** Added a fourth resumable throttled backfill (GameDescriptionBackfill.fs) that re-fetches every already-cached game's description through games-r1tx4's sanitizer — Steam-linked via the storefront, RAWG-only via RAWG details — walking its own description_fetched_at cursor so legacy Steam imports gain paragraphs/emphasis and RAWG-only games get the description games-v4nqe silently dropped; stamped only where a sanitizer-output description is genuinely written, never on a short_description/website_url-only refresh.
**Duration:** 29m19s
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 12
**Tests added:** 10
**ADRs written:** 0081

---

## 2026-09-17 16:25 -- Batch started: [games-fffvm]

**Type:** Work / Batch start
**Tasks:** games-fffvm - Re-sanitize existing game descriptions — a resumable, throttled backfill that re-fetches every already-cached game's description (Steam-linked via the storefront, RAWG-only via RAWG details) through games-r1tx4's sanitizer, so games imported before it gain paragraphs/emphasis and RAWG-only games get the description games-v4nqe silently dropped
**Parallel:** no (1 worker — games-fffvm is the whole ready set across every BC; nothing held back)

---

## 2026-09-17 15:40 -- Modeling / Promoted: games-fffvm - Re-sanitize existing game descriptions — a resumable, throttled backfill that re-fetches every already-cached game's description (Steam-linked via the storefront, RAWG-only via RAWG details) through games-r1tx4's sanitizer, so games imported before it gain paragraphs/emphasis and RAWG-only games get the description games-v4nqe silently dropped

**Type:** Modeling / Promote
**BC:** games
**From → To:** backlog → todo

---

## 2026-09-17 15:40 -- Modeling / Refined: games-fffvm - Re-sanitize existing game descriptions (resumable throttled backfill through games-r1tx4's sanitizer)

**Type:** Modeling / Refine
**BC:** games
**Status after:** todo
**Summary:** Code-grounded the task against the shipped games-r1tx4 diff. Corrected the candidate query (RAWG id comes from game_detail, the cache's rawg_id is a stale one-time seed; legacy RAWG-only games have no cache row, so LEFT JOIN + upserting stamp), pinned the stamping rule (stamp only where sanitizer output is written; short_description/website_url-only refreshes never stamp; upsertGameIdentityCard stays stamp-free), enumerated the seven sanitized write sites, added getRawgConfig to the job signature with a blank-key skip path, dropped the 'stamp rows with neither id' idea (WHERE clause excludes them), confirmed the Jobs tab Run-now comes from the registry with no bespoke trigger, and rewrote the acceptance criteria to match (one [human-eye] post-deploy check). Dependency games-r1tx4 is in done/, so the promote gate is satisfied. Orchestrator not consulted — no open domain question.
**Split into:** none
**ADRs written:** none

---

## 2026-09-17 15:33 -- Work session ended

**Type:** Work / Session end
**Duration:** 53m (batch started 14:40, last integration 15:31, suites on main green 15:33)
**Completed:** 2 (first-try PASS: 1, re-dispatched: 1, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** books-h4mq2: 1, games-r1tx4: 2
**Commits:** 4 (1 batch-start, 2 integration, 1 session-end)
**Vision-conformance:** none — batch aligns with vision (vision.md carries no "What success looks like" / "Non-goals" sections; judged against the Design Principles: books-h4mq2 is an accessibility + e2e test-debt fix with no domain change; games-r1tx4 keeps sanitized descriptions in the game_metadata_cache tier and — after the iteration-1 verifier catch — keeps every Game_added_to_library payload plain text, so Replayable holds and no HTML rides an event)
**Batch mix:** 50% product-facing / 50% harness / 0% bookkeeping (2 tasks) — heuristic artifact: games-r1tx4 is `type: chore` so classifyTask counts it as harness although every file it touched is product source/tests
**Carry-over:** none — working tree clean (3 stranded RESULT sidecars swept; both task worktrees and the throwaway suite-check worktree torn down with their node_modules junctions unlinked first, main node_modules intact at 210 entries; both squash-merges auto-merged cleanly. On main after the batch: npm run build OK, Vitest 117/117; Expecto 928/928 run in a detached suite-check worktree because the builder's dotnet watch server holds Server.dll on main — the server survived. Session-start churn: 0 recognized machine-shape commits, 0 human commits. README deltas: games-r1tx4 applied (games README 227 lines). games-r1tx4 iteration 1 failed verification (sanitized Steam HTML leaked into Game_added_to_library payloads; fixed in iteration 2 via DescriptionSanitizer.toPlainText at all five GameAddedData sites). Builder follow-ups: the [human-eye] check on a freshly added Steam game's description, and the books e2e spec run against an isolated stack — not run this session because ports 5000/5173 were bound)

---

## 2026-09-17 15:30 -- Task verified and completed: games-r1tx4 - Apply the Audible description sanitizer + RichText renderer pattern to game descriptions (Steam/RAWG)

**Type:** Work / Task completion
**Task:** games-r1tx4 - Apply the Audible description sanitizer + RichText renderer pattern to game descriptions (Steam/RAWG)
**Summary:** Game descriptions from Steam and RAWG are sanitized through one shared HTML-subset sanitizer (DescriptionSanitizer, lifted out of Audible.fs) and rendered via RichText on the game detail page, with the sanitized markup confined to game_metadata_cache — the Game_added_to_library event payload stays plain text on every creation path (Steam and RAWG alike), and addGame's RAWG path now writes the identity card it had skipped since games-v4nqe.
**Duration:** 49m52s
**Verification:** PASS (iteration 2)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 12
**Tests added:** 10
**ADRs written:** none

---

## 2026-09-17 15:07 -- Verification failed: games-r1tx4 - Apply the Audible description sanitizer + RichText renderer pattern to game descriptions (Steam/RAWG)

**Type:** Work / Verification failure
**Task:** games-r1tx4 - Apply the Audible description sanitizer + RichText renderer pattern to game descriptions (Steam/RAWG)
**Iteration:** 1 of 3
**Reasons:** README_DELTA claims no HTML ever rides an event but decode-time Steam sanitization now feeds sanitized HTML into Game_added_to_library.Description at three Steam creation paths (Api.fs runSteamFamilyImport new-game branch, addGameFromSteamCore, Steam library import), the Outcome misreports the same (scopes the plain-payload claim to RAWG only and is silent on Steam), and the wrong invariant is load-bearing for games-fffvm
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-17 14:50 -- Task verified and completed: books-h4mq2 - book-detail-progress.spec.ts must open the hero ActionMenu before clicking "Update progress"

**Type:** Work / Task completion
**Task:** books-h4mq2 - book-detail-progress.spec.ts must open the hero ActionMenu before clicking "Update progress"
**Summary:** Gave the ActionMenu trigger an accessible name (`aria-label="More actions"`) in all three menu views, and updated `book-detail-progress.spec.ts` to open the hero menu before each "Update progress" click so the spec matches the post-books-jm7aa DOM path.
**Duration:** 9m37s
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 2
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-17 14:40 -- Batch started: [books-h4mq2, games-r1tx4]

**Type:** Work / Batch start
**Tasks:** books-h4mq2 - book-detail-progress.spec.ts must open the hero ActionMenu before clicking "Update progress", games-r1tx4 - Apply the Audible description sanitizer + RichText renderer pattern to game descriptions (Steam/RAWG)
**Parallel:** yes (2 workers — books-h4mq2 and games-r1tx4 are the whole ready set across 2 contexts; no source-file overlap between them, so merge order is free)

---

## 2026-09-17 14:35 -- Modeling / Promoted: games-r1tx4 - Apply the Audible description sanitizer + RichText renderer pattern to game descriptions (Steam/RAWG)

**Type:** Modeling / Promote
**BC:** games
**From → To:** backlog → todo

---

## 2026-09-17 14:34 -- Modeling / Refined: games-r1tx4 - Apply the Audible description sanitizer + RichText renderer pattern to game descriptions (Steam/RAWG)

**Type:** Modeling / Refine
**BC:** games
**Status after:** todo
**Summary:** Code-site inventory replaced the sketch. Steam: sanitize at decode time in Steam.fs and collapse the seven identical about_the_game/detailed_description selection blocks (Api.fs x6, PlaytimeTracker.fs x1) into one Steam.storeDescription helper; the three private stripHtmlTags copies go. Found a latent RAWG defect: since games-v4nqe, addGame's RAWG path writes description_raw only into the ignored Game_added_to_library payload and never calls upsertGameIdentityCard, so RAWG-only games have an empty description — the task now adds the creation-path cache write with the sanitized RAWG `description` field. The sanitizer is lifted out of Audible.fs into one shared server module. Client: both Description and ShortDescription render via RichText.render. Legacy flattened rows are explicitly out of scope and split into a backfill child. depends_on design-system-001 added (frontend gate). Orchestrator not consulted: the refinement was a call-site inventory of a shipped pattern (books-nvnyk), fully resolved from the code.
**Split into:** games-fffvm (resumable throttled description backfill with a description_fetched_at marker column; depends_on games-r1tx4, stays in backlog)
**ADRs written:** none

---

## 2026-09-17 14:34 -- Modeling / Captured: games-fffvm - Re-sanitize existing game descriptions — a resumable, throttled backfill that re-fetches every already-cached game's description (Steam-linked via the storefront, RAWG-only via RAWG details) through games-r1tx4's sanitizer, so games imported before it gain paragraphs/emphasis and RAWG-only games get the description games-v4nqe silently dropped

**Type:** Modeling / Capture
**BC:** games
**Filed to:** backlog
**Summary:** Split out of games-r1tx4 at refinement: a resumable throttled backfill (fourth instance of the games BC job shape) that re-fetches every legacy game description through r1tx4's sanitizer, keyed on a new description_fetched_at column. Also fills the RAWG-only games left with an empty description since games-v4nqe.

---

## 2026-09-17 14:30 -- Modeling / Promoted: books-h4mq2 - book-detail-progress.spec.ts must open the hero ActionMenu before clicking "Update progress"

**Type:** Modeling / Promote
**BC:** books
**From → To:** backlog → todo

---

## 2026-09-17 14:30 -- Modeling / Refined: books-h4mq2 - book-detail-progress.spec.ts must open the hero ActionMenu before clicking "Update progress"

**Type:** Modeling / Refine
**BC:** books
**Status after:** todo
**Summary:** Refinement found the hero ActionMenu trigger is an icon-only button with no accessible name (SVG child only, no aria-label/title) and no other e2e spec drives an ActionMenu item, so the task's original "copy the existing pattern" pointer had nothing to point at. Scope widened to add `prop.ariaLabel "More actions"` to the trigger in all three ActionMenu views (attribute only, also closes an a11y gap on every detail page), with the spec opening the menu via that role locator before each of its two "Update progress" clicks. The spec's other locators were checked against the post-books-jm7aa BookDetail/Views.fs and still resolve. Run rule sharpened: worker runs the spec only with CI=1 (isolated cold start) and reports "not run — ports bound" if 5000/5173 are busy, never reusing the live dev stack. Added ADR-0027 and the accessibility tag.

---

## 2026-09-17 13:37 -- Work session ended

**Type:** Work / Session end
**Duration:** 1h04m (batch started 12:33, last integration 13:33, suites on main green 13:37)
**Completed:** 3 (first-try PASS: 3, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 1 (books-jm7aa — the worker's first RESULT omitted CONCEPT_CANDIDATE in both header copies; the same worker re-emitted it into the same worktree, same iteration, no code change)
**Lost-result escalations:** 0
**Dispatches:** books-nvnyk: 1, books-depwh: 1, books-jm7aa: 1
**Commits:** 7 (3 batch-start, 3 integration, 1 session-end)
**Vision-conformance:** none — batch aligns with vision (vision.md carries no "What success looks like" / "Non-goals" sections; judged against the Design Principles: Replayable holds — books-nvnyk keeps the sanitized description in the book_metadata_cache tier with no new event, books-depwh and books-jm7aa are display-only view changes on the book detail page)
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (3 tasks)
**Carry-over:** none — working tree clean (3 stranded RESULT sidecars swept; all three worktrees torn down with their node_modules junctions unlinked first, main node_modules intact at 206 entries; every squash-merge auto-merged cleanly, the three tasks ran sequentially since each unblocked the next. On main after the batch: npm run build OK, Vitest 116/116; Expecto 919/919 run in a throwaway detached worktree because the builder's dotnet watch server holds Server.dll on main. Session-start churn: 0 recognized machine-shape commits, 0 human commits. README deltas: books-nvnyk applied; its integration-README Audible sentence was hand-applied on main per the worker's Outcome. New backlog items: games-r1tx4, books-h4mq2)

---

## 2026-09-17 13:32 -- Task verified and completed: books-jm7aa - Book detail hero mirrors the game detail hero — the personal rating sits right of the status badge as a hero control, the reading state closes the hero meta block (finished date when Finished, otherwise a percent progress line), Details print on the page background like the movie synopsis, and Links move to the right column above Recommended By

**Type:** Work / Task completion
**Task:** books-jm7aa - Book detail hero mirrors the game detail hero — the personal rating sits right of the status badge as a hero control, the reading state closes the hero meta block (finished date when Finished, otherwise a percent progress line), Details print on the page background like the movie synopsis, and Links move to the right column above Recommended By
**Summary:** The book detail page's hero now mirrors the game detail hero — a `HeroRating` control sits in the badge row right of the status badge, the reading-state line (progress bar or `finished {date}`) closes the hero meta block, `Details`/`History` render as movie-style page-background sections instead of cards, and the `Links` panel moved to the right column above `Recommended By`; `personalRatingCard`/`progressCard`(as a card)/`detailsCard` are gone from `BookDetail/Views.fs`.
**Duration:** 23m05s
**Verification:** PASS (iteration 1)
**Result source:** re-dispatch · layout both+sentinel · sidecar present
**Files changed:** 1
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-17 13:08 -- Batch started: [books-jm7aa]

**Type:** Work / Batch start
**Tasks:** books-jm7aa - Book detail hero mirrors the game detail hero — the personal rating sits right of the status badge as a hero control, the reading state closes the hero meta block (finished date when Finished, otherwise a percent progress line), Details print on the page background like the movie synopsis, and Links move to the right column above Recommended By
**Parallel:** no (1 worker — books-jm7aa is the only ready task, unblocked by books-depwh and books-nvnyk this session)

---

## 2026-09-17 13:08 -- Task verified and completed: books-depwh - The book detail page's Details card no longer shows a date — the metadata line under the description reads just `Publisher · Language`, dropping the published/release date that Audible imports put at its end

**Type:** Work / Task completion
**Task:** books-depwh - The book detail page's Details card no longer shows a date — the metadata line under the description reads just `Publisher · Language`, dropping the published/release date that Audible imports put at its end
**Summary:** The book detail page's Details card metadata line now reads only `Publisher · Language`, via a new pure `Format.metaLine` helper; the Audible-sourced release date stays in `BookDetail.PublishedDate`/the cache but is no longer read by `detailsCard`.
**Duration:** 8m10s
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 3
**Tests added:** 3
**ADRs written:** none

---

## 2026-09-17 12:59 -- Batch started: [books-depwh]

**Type:** Work / Batch start
**Tasks:** books-depwh - The book detail page's Details card no longer shows a date — the metadata line under the description reads just `Publisher · Language`, dropping the published/release date that Audible imports put at its end
**Parallel:** no (1 worker — books-depwh is the only ready task; books-jm7aa blocked on books-depwh)

---

## 2026-09-17 12:58 -- Task verified and completed: books-nvnyk - Audible-imported book descriptions show their intended formatting (paragraphs, emphasis, lists) instead of raw `<p>`/`<i>` tags — the Audible adapter keeps the publisher summary as a sanitized allowlisted HTML subset (Audible and Audnexus paths alike) and the book detail page renders it through a tag-allowlisting rich-text component, never `innerHTML`

**Type:** Work / Task completion
**Task:** books-nvnyk - Audible-imported book descriptions show their intended formatting (paragraphs, emphasis, lists) instead of raw `<p>`/`<i>` tags — the Audible adapter keeps the publisher summary as a sanitized allowlisted HTML subset (Audible and Audnexus paths alike) and the book detail page renders it through a tag-allowlisting rich-text component, never `innerHTML`
**Summary:** Audible/Audnexus-sourced book descriptions now keep their intended formatting instead of either raw HTML tags or a flattened run-on paragraph — `Audible.sanitizeDescription` (server) allowlists p/br/b/strong/i/em/ul/ol/li and unwraps everything else to its text content before the string ever reaches `book_metadata_cache`, and a new `RichText.render` component (client) renders that string as real Feliz paragraphs/lists/emphasis via a pure hand-rolled tokenizer, never `dangerouslySetInnerHTML`.
**Duration:** 22m17s
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 7
**Tests added:** 10
**ADRs written:** none

---

## 2026-09-17 12:51 -- Modeling / Captured: books-jm7aa - Book detail hero mirrors the game detail hero — the personal rating sits right of the status badge as a hero control, the reading state closes the hero meta block (finished date when Finished, otherwise a percent progress line), Details print on the page background like the movie synopsis, and Links move to the right column above Recommended By

**Type:** Modeling / Capture
**BC:** books
**Filed to:** todo
**Summary:** Builder wants the book detail page to read like the game detail page: rating control right of the status badge in the hero (My Rating card removed), reading state (finished date or percent progress line) closing the hero meta block, Details on the page background movie-style, Links in the right column. Badge sizes measured identical to Games at desktop width; worker re-verifies at phone width. Filed to todo behind books-nvnyk and books-depwh, which both edit detailsCard.

---

## 2026-09-17 12:42 -- Modeling / Captured: books-depwh - The book detail page's Details card no longer shows a date — the metadata line under the description reads just `Publisher · Language`, dropping the published/release date that Audible imports put at its end

**Type:** Modeling / Capture
**BC:** books
**Filed to:** todo
**Summary:** Builder doesn't want the Audible release date at the end of the book Details card's metadata line. Display-only removal in detailsCard for all books; the cached published date is kept.

---

## 2026-09-17 12:34 -- Batch started: [books-nvnyk]

**Type:** Work / Batch start
**Tasks:** books-nvnyk - Audible-imported book descriptions show their intended formatting (paragraphs, emphasis, lists) instead of raw `<p>`/`<i>` tags — the Audible adapter keeps the publisher summary as a sanitized allowlisted HTML subset (Audible and Audnexus paths alike) and the book detail page renders it through a tag-allowlisting rich-text component, never `innerHTML`
**Parallel:** no (1 worker — the only ready task)

---

## 2026-09-17 12:29 -- Modeling / Captured: books-nvnyk - Audible-imported book descriptions show their intended formatting (paragraphs, emphasis, lists) instead of raw `<p>`/`<i>` tags — the Audible adapter keeps the publisher summary as a sanitized allowlisted HTML subset (Audible and Audnexus paths alike) and the book detail page renders it through a tag-allowlisting rich-text component, never `innerHTML`

**Type:** Modeling / Capture
**BC:** books
**Filed to:** todo
**Summary:** Audible-imported book descriptions show literal <p>/<i> tags on /books/{slug}: Audible.fs regex-strips publisher_summary (losing paragraphs/emphasis) while the Audnexus summary fallback (the usual library-import path) passes raw HTML through unstripped. Fix keeps a sanitized allowlisted HTML subset in book_metadata_cache and renders it via a DOMParser-based tag-allowlisting rich-text component (never innerHTML), backward compatible with legacy plain-text and raw-HTML rows. Filed straight to todo — cause traced in code, criteria machine-checkable.

---

## 2026-09-17 00:37 -- Work session ended

**Type:** Work / Session end
**Duration:** 18m (batch started 00:19, last integration 00:34, suites on main green 00:37)
**Completed:** 2 (first-try PASS: 2, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** curation-h4k2p: 1, intelligence-p7k3x: 1
**Commits:** 4 (1 batch-start, 2 integration, 1 session-end)
**Vision-conformance:** none — batch aligns with vision (vision.md carries no "What success looks like" / "Non-goals" sections; judged against the Design Principles: Replayable holds — curation-h4k2p clears a removed item's Notes through an ordinary Notes_saved [] event with the prior snapshots kept, and intelligence-p7k3x removed only read-side queries no surface rendered)
**Batch mix:** 0% product-facing / 100% harness / 0% bookkeeping (2 tasks) — the heuristic files a type: chore touching src/ as harness; in substance both were product code (a server-side removal cascade and a dead-payload prune), reported as the lib classifies it
**Carry-over:** none — working tree clean (2 stranded RESULT sidecars swept; both worktrees torn down with their node_modules junctions unlinked first, main node_modules intact at 210 entries; both squash-merges auto-merged cleanly on src/Server/Api.fs, the file both tasks touched. On main after the batch: npm run build OK, Vitest 108/108; Expecto 914/914 (912 + 2 new) run on the merged tree in a throwaway detached worktree, since the builder's dotnet watch server holds Server.dll on main — that server rebuilt and restarted itself at 00:35:11 after the last commit, confirming the merged server compiles. Session-start churn: 0 recognized machine-shape commits, 0 human commits. Both README deltas disposed applied; the intelligence Retired-paragraph sentence was hand-applied per the worker's Outcome)

---

## 2026-09-17 00:34 -- Task verified and completed: curation-h4k2p - Clear the Notes document (via an ordinary `Notes_saved []` event, never an imperative row delete) and delete its `content/`-prefixed uploaded images when a movie, series, game, or book is removed — a shared helper called from all four `removeX` handlers, restoring the parity the deleted `GameJournal.deleteForGame` gave games

**Type:** Work / Task completion
**Task:** curation-h4k2p - Clear the Notes document (via an ordinary `Notes_saved []` event, never an imperative row delete) and delete its `content/`-prefixed uploaded images when a movie, series, game, or book is removed — a shared helper called from all four `removeX` handlers, restoring the parity the deleted `GameJournal.deleteForGame` gave games
**Summary:** Added a shared clearNotesOnRemoval helper in Api.fs, called from removeMovie/removeSeries/removeGame/removeBook, that clears a removed item's Notes document via an ordinary Notes_saved [] event and deletes its content/-prefixed uploaded images, restoring the parity the deleted GameJournal.deleteForGame gave games.
**Duration:** 14m20s
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 4
**Tests added:** 2
**ADRs written:** none

---

## 2026-09-17 00:34 -- Task verified and completed: intelligence-p7k3x - Prune dead DashboardCrossMediaStats / getRecentActivity / RecentActivityItem payload

**Type:** Work / Task completion
**Task:** intelligence-p7k3x - Prune dead DashboardCrossMediaStats / getRecentActivity / RecentActivityItem payload
**Summary:** Pruned the dead DashboardCrossMediaStats / getRecentActivity / RecentActivityItem payload end to end — Shared types, the Api.fs member and getDashboardAllTab embedding, 12 single-caller feeder queries across Movie/Series/GameProjection, EventStore.getRecentEvents, and trimmed the one Expecto case that touched getGamesBeatenThisYear — while keeping SeriesProjection.getCurrentlyWatchingCount and GameProjection.getGamesCompletedPerYear, which still have live callers.
**Duration:** 13m20s
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 7
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-17 00:19 -- Batch started: [curation-h4k2p, intelligence-p7k3x]

**Type:** Work / Batch start
**Tasks:** curation-h4k2p - Clear the Notes document (via an ordinary `Notes_saved []` event, never an imperative row delete) and delete its `content/`-prefixed uploaded images when a movie, series, game, or book is removed — a shared helper called from all four `removeX` handlers, restoring the parity the deleted `GameJournal.deleteForGame` gave games, intelligence-p7k3x - Prune dead DashboardCrossMediaStats / getRecentActivity / RecentActivityItem payload
**Parallel:** yes (2 workers, full ready set — both tasks touch src/Server/Api.fs, so merge-ordered curation-h4k2p then intelligence-p7k3x; no planning advisory present)

---

## 2026-09-17 00:15 -- Modeling / Promoted: curation-h4k2p - Clear the Notes document (via an ordinary `Notes_saved []` event, never an imperative row delete) and delete its `content/`-prefixed uploaded images when a movie, series, game, or book is removed — a shared helper called from all four `removeX` handlers, restoring the parity the deleted `GameJournal.deleteForGame` gave games

**Type:** Modeling / Promote
**BC:** curation
**From → To:** backlog → todo

---

## 2026-09-17 00:14 -- Modeling / Refined: curation-h4k2p - Clear the Notes document and delete its content/ images on media removal

**Type:** Modeling / Refine
**BC:** curation
**Status after:** backlog
**Summary:** Corrected the scope — all four media types have a removal handler (removeMovie/removeSeries/removeGame/removeBook), not only Series. Orchestrator (tactical-modeler) settled the Notes-document disposition: clear it through an ordinary `Notes_saved []` event via `Save_notes []` (replay-safe, history kept per ADR-0080/0043), never an imperative `notes_blocks` delete and no new event type; read the `content/` refs from the projection first, append, then delete files last (cache tier, ADR-0045/0025). One shared private helper in Api.fs called from all four handlers. Acceptance criteria rewritten as machine-checkable, API-level Expecto test with a real temp image dir specified, old GameJournal code/test located in git history for the worker.
**ADRs written:** none — applies ADR-0080 §5/§6, ADR-0043, ADR-0045, ADR-0025

---

## 2026-09-17 00:10 -- Modeling / Promoted: intelligence-p7k3x - Prune dead DashboardCrossMediaStats / getRecentActivity / RecentActivityItem payload

**Type:** Modeling / Promote
**BC:** intelligence
**From → To:** backlog → todo

---

## 2026-09-17 00:10 -- Modeling / Refined: intelligence-p7k3x - Prune dead DashboardCrossMediaStats / getRecentActivity / RecentActivityItem payload

**Type:** Modeling / Refine
**BC:** intelligence
**Status after:** todo
**Summary:** Re-verified by grep that the three symbols have no consumer under src/Client or tests/. Pinned line references to commit 933bf7b (the capture's had drifted). Extended scope to the h4qk2 end-to-end shape: 12 of the 14 CrossMediaStats feeder queries and EventStore.getRecentEvents are single-caller and go too; getCurrentlyWatchingCount (Series tab) and getGamesCompletedPerYear stay. Corrected the capture's 'no test coverage' claim — one Expecto case asserts on getGamesBeatenThisYear; its two lines are trimmed and the case renamed. Added README-delta instructions (Stats bullet + Retired paragraph). No orchestrator round — grep-verified deletion with a shipped precedent.
**Split into:** none
**ADRs written:** none

---

## 2026-09-17 00:04 -- Work session ended

**Type:** Work / Session end
**Duration:** 24m (batch started 23:41, integrated 00:00)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** curation-kezpv: 1
**Commits:** 3 (1 batch-start, 1 integration, 1 session-end)
**Vision-conformance:** none — batch aligns with vision (vision.md carries no "What success looks like" / "Non-goals" sections; judged against the Design Principles: retiring one-off operator tooling whose job is done keeps the Administration surface honest and touches no event, so Replayable holds — the Entry_media_types_inferred event and the Notes stream stay permanent)
**Batch mix:** 0% product-facing / 100% harness / 0% bookkeeping (1 task) — the heuristic files a type: chore that touches src/ as harness; in substance this was a product-code deletion (Surgery/Health tab tooling), reported as the lib classifies it
**Carry-over:** none — working tree clean (1 stranded RESULT sidecar swept; worktree torn down with its node_modules junction unlinked first, main node_modules intact at 210 entries; on main after the batch: npm run build OK, Vitest 108/108; Expecto not re-run on main because the builder's dotnet watch server (Server.exe, port 5000, restarted 00:00:27) holds Shared.dll — the verifier's run in the source-identical worktree was 912/912. Session-start churn: 1 recognized machine-shape commit (curation-tb0nn dismissal), 0 human commits. README delta for curation-kezpv came back merged twice (worker's expected text lacked the leading bullet dash); the stale bullets were removed by hand before the commit. Builder follow-ups: the [human-eye] criterion — Surgery tab without Gate 1/Gate 2 cards and Health tab without the backfill action, on harbour after deploy; and the verifier's note that the Entry_media_types_inferred projection arm lost its only end-to-end replay case with the drift-regression test the task ordered deleted — worth a small backlog item if wanted)

---

## 2026-09-17 00:00 -- Task verified and completed: curation-kezpv - Retire the one-off Notes migration tooling after the harbour cutover — delete Gate 1 "Migrate to Notes", Gate 2 "Purge legacy stores" (five `IAdminApi` members, DTOs, AdminSurgery sections, `ContentBlockConversion.fs` and tests) and the Health-tab catalog media-type backfill action, once both have run on the live store

**Type:** Work / Task completion
**Task:** curation-kezpv - Retire the one-off Notes migration tooling after the harbour cutover — delete Gate 1 "Migrate to Notes", Gate 2 "Purge legacy stores" (five `IAdminApi` members, DTOs, AdminSurgery sections, `ContentBlockConversion.fs` and tests) and the Health-tab catalog media-type backfill action, once both have run on the live store
**Summary:** Retired the one-off Notes migration tooling (Gate 1 "Migrate to Notes", Gate 2 "Purge legacy stores") and the Health-tab catalog media-type backfill now that all three ran on harbour's live store on 2026-09-16 — five IAdminApi members, their DTOs, server implementations, ContentBlockConversion.fs, CatalogProjection.resolveMediaType / MediaTypeResolution, the AdminSurgery gate cards and AdminHealth backfill card, and their dedicated tests are deleted; Entry_media_types_inferred's permanent event handling and the bulk-delete surgery primitives stay.
**Duration:** 18m00s
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 16
**Tests added:** 0
**ADRs written:** ADR-0080 amendment, ADR-0079 amendment
**README delta:** README.md §Ubiquitous language anchors "Catalog entry" and "Inferred media type": merged — the worker's `expected` text omitted the leading `- ` so the precondition mismatched and both new bullets were appended below the old ones; conductor removed the two stale bullets by hand, observed current text now equals the worker's `body` for both.

---

## 2026-09-16 23:40 -- Batch started: [curation-kezpv]

**Type:** Work / Batch start
**Tasks:** curation-kezpv - Retire the one-off Notes migration tooling after the harbour cutover — delete Gate 1 "Migrate to Notes", Gate 2 "Purge legacy stores" (five `IAdminApi` members, DTOs, AdminSurgery sections, `ContentBlockConversion.fs` and tests) and the Health-tab catalog media-type backfill action, once both have run on the live store
**Parallel:** no (1 worker — curation-kezpv is the only ready task across every BC)

---

## 2026-09-16 23:35 -- Modeling / Promoted: curation-kezpv - Retire the one-off Notes migration tooling after the harbour cutover — delete Gate 1 "Migrate to Notes", Gate 2 "Purge legacy stores" (five `IAdminApi` members, DTOs, AdminSurgery sections, `ContentBlockConversion.fs` and tests) and the Health-tab catalog media-type backfill action, once both have run on the live store

**Type:** Modeling / Promote
**BC:** curation
**From → To:** backlog → todo

---

## 2026-09-16 23:35 -- Modeling / Refined: curation-kezpv - Retire the one-off Notes migration tooling after the harbour cutover (Gate 1, Gate 2, Health-tab media-type backfill)

**Type:** Modeling / Refine
**BC:** curation
**Status after:** todo
**Summary:** The real-world precondition is met and recorded: a read-only inspection of a temp copy of harbour's live store (2026-09-16 23:33 CEST) shows Gate 1 ran at 22:36 CEST (14 `Notes_saved` events, 0 `ContentBlocks-*` streams), Gate 2 between 22:38 and 22:57 CEST (`content_blocks`/`game_journal_blocks` gone, six ADR-0034 pre-purge backups), and the backfill at 22:58 CEST (3 `Entry_media_types_inferred` events, 0 untyped `catalog_entries`). The "builder records the date before promotion" criterion became a Notes fact. Settled the `resolveMediaType` question: the two backfill call sites are its only callers, so it and its `MediaTypeResolution` DU plus three `CatalogProjectionTests` cases are deleted (grep criterion widened accordingly). Named the exact `AdministrationTests.fs` backfill helpers/cases to delete and the Health-tab event guard to keep, the AdminSurgery `Msg`/`PendingAction`/flag members to remove, and added ADR-0080 / ADR-0079 retirement amendments via `ADRS_WRITTEN`. curation-tb0nn's dismissal (23:31) is reflected — no guard ships, no dependency. Orchestrator not consulted: shape fixed by ADR-0080/0079, open items were factual checks.
**Split into:** none
**ADRs written:** none

---

## 2026-09-16 23:31 -- Modeling / Dismissed: curation-tb0nn

**Type:** Modeling / Dismiss
**Dismissed:**
- curation-tb0nn - Guard Gate 1 / Gate 2 previews after the legacy purge — once `content_blocks`/`game_journal_blocks` are dropped both previews return HTTP 500 ("no such table"); with a `tableExists` check they report "legacy stores already purged" with zero owners/streams and Gate 2's confirm stays disabled (curation)

---

## 2026-09-16 23:20 -- Work session ended

**Type:** Work / Session end
**Duration:** 22m (scoped run — builder named curation-n2nkm; curation-tb0nn was ready but not dispatched)
**Completed:** 1 (first-try PASS: 0, re-dispatched: 1, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** curation-n2nkm: 2 (iteration 1 FAIL — formatter carried only the block count, no owner/excerpt/"(empty document)" and no formatEvent-level tests; iteration 2 PASS)
**Commits:** 3 (1 batch-start, 1 integration, 1 session-end)
**Vision-conformance:** none — batch aligns with vision (vision.md carries no "What success looks like" / "Non-goals" sections; judged against the Design Principles: an Administration Health-tab / event-browser formatter for the user's own Notes history serves the Replayable principle and inspects, never mutates, the log)
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean (2 stranded RESULT sidecars swept; worktree torn down with its node_modules junction unlinked first, main node_modules intact at 210 entries; on main after the batch: npm run build OK, Vitest 108/108; Expecto not re-run on main because a dev server was listening on port 5000 — the verifier's run in the source-identical worktree was 922/922). Builder follow-up: the [human-eye] criterion — Health tab on harbour after deploy, Notes_saved gone from the Unformattable list.

---

## 2026-09-16 23:17 -- Task verified and completed: curation-n2nkm - "`Notes_saved` is unformattable — `EventFormatting.formatEvent` dispatches by stream prefix and has no `Notes-` arm, so every Notes stream shows in the Health tab's Unformattable list and renders nothing in the event browser; add `formatNotesEvent` (block count + first text excerpt) and the guard test"

**Type:** Work / Task completion
**Task:** curation-n2nkm - "`Notes_saved` is unformattable — `EventFormatting.formatEvent` dispatches by stream prefix and has no `Notes-` arm, so every Notes stream shows in the Health tab's Unformattable list and renders nothing in the event browser; add `formatNotesEvent` (block count + first text excerpt) and the guard test"
**Summary:** `EventFormatting.formatNotesEvent` now renders a `Notes_saved` event's owner (media type + slug, via `Notes.parseStreamId`), block count, and a truncated first-non-empty-text excerpt (or "(empty document)"), and both the Health-tab guard and two new `formatEvent`-level Expecto cases cover it.
**Duration:** 15m50s
**Verification:** PASS (iteration 2)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 2
**Tests added:** 3
**ADRs written:** none

---

## 2026-09-16 23:07 -- Verification failed: curation-n2nkm - `Notes_saved` is unformattable — add `formatNotesEvent` (block count + first text excerpt) and the guard test

**Type:** Work / Verification failure
**Task:** curation-n2nkm - `Notes_saved` is unformattable — add `formatNotesEvent` (block count + first text excerpt) and the guard test
**Iteration:** 1 of 3
**Reasons:** formatter emits only the block count — owner (media type + slug via Notes.parseStreamId), first text excerpt and "(empty document)" wording all missing; no formatEvent-level Expecto cases added (only the Health-tab guard); worker's ADR-0080 justification misreads "not in the payload" as "not in the rendered details"
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-16 23:01 -- Batch started: [curation-n2nkm]

**Type:** Work / Batch start
**Tasks:** curation-n2nkm - "`Notes_saved` is unformattable — `EventFormatting.formatEvent` dispatches by stream prefix and has no `Notes-` arm, so every Notes stream shows in the Health tab's Unformattable list and renders nothing in the event browser; add `formatNotesEvent` (block count + first text excerpt) and the guard test"
**Parallel:** scoped — builder named curation-n2nkm; 1 other ready task (curation-tb0nn) not dispatched this run

---

## 2026-09-16 22:48 -- Modeling / Captured: curation-n2nkm - "`Notes_saved` is unformattable — `EventFormatting.formatEvent` dispatches by stream prefix and has no `Notes-` arm, so every Notes stream shows in the Health tab's Unformattable list and renders nothing in the event browser; add `formatNotesEvent` (block count + first text excerpt) and the guard test"

**Type:** Modeling / Capture
**BC:** curation
**Filed to:** todo
**Summary:** Seen on harbour after the live Notes migration: Notes_saved is listed as unformattable because EventFormatting.formatEvent has no Notes- prefix arm. Add formatNotesEvent plus the unformattable guard test, same shape as the Entry_media_types_inferred fix.

---

## 2026-09-16 22:30 -- Modeling / Captured: curation-kezpv - Retire the one-off Notes migration tooling after the harbour cutover — delete Gate 1 "Migrate to Notes", Gate 2 "Purge legacy stores" (five `IAdminApi` members, DTOs, AdminSurgery sections, `ContentBlockConversion.fs` and tests) and the Health-tab catalog media-type backfill action, once both have run on the live store

**Type:** Modeling / Capture
**BC:** curation
**Filed to:** backlog
**Summary:** One-off migration tooling (Gate 1, Gate 2, Health-tab media-type backfill) has no retirement plan; delete it end to end once all three have run on harbour. Backlog until the builder confirms the live run.

---

## 2026-09-16 22:30 -- Modeling / Captured: curation-tb0nn - Guard Gate 1 / Gate 2 previews after the legacy purge — once `content_blocks`/`game_journal_blocks` are dropped both previews return HTTP 500 ("no such table"); with a `tableExists` check they report "legacy stores already purged" with zero owners/streams and Gate 2's confirm stays disabled

**Type:** Modeling / Capture
**BC:** curation
**Filed to:** todo
**Summary:** After Gate 2 drops the legacy tables both gate previews return HTTP 500 (no such table); guard the legacy reads with tableExists and report legacy stores already purged. Observed on the dev copy 2026-09-16.

---

## 2026-09-16 20:55 -- Work session ended

**Type:** Work / Session end
**Duration:** 57m
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** curation-j4qqt: 1
**Commits:** 3 (1 batch-start, 1 integration, 1 session-end)
**Vision-conformance:** none — batch aligns with vision (vision.md carries no "What success looks like" / "Non-goals" sections; judged against the Design Principles: retiring ContentBlocks and the plain-storage GameJournal into the event-sourced Notes document serves the Replayable principle per ADR-0080, and both gates are builder-triggered with report-don't-guess previews, consistent with the "Not autonomous" stance)
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task)
**Carry-over:** none — working tree clean (1 stranded RESULT sidecar swept; worktree torn down with its node_modules junction unlinked first, main node_modules intact at 210 entries; on main after the batch: npm run build OK, Vitest 108/108; Expecto not re-run on main because a dev server was listening on port 5000 — the verifier's run in the byte-identical worktree was 919/919). Builder follow-ups: the two [human-eye] criteria — both gates on the Admin Surgery tab, then Gate 1 → Gate 2 → Rebuild-all → Health tab on harbour after deploy. New backlog item curation-h4k2p (Notes image cleanup on media removal).

---

## 2026-09-16 20:52 -- Task verified and completed: curation-j4qqt - Migrate and purge — two builder-triggered Administration gates: "Migrate to Notes" turns every content-block owner and game journal into one `Notes_saved` event (owners resolved by exact slug match, ambiguous/orphan ones reported, never guessed); "Purge legacy stores" bulk-deletes the `ContentBlocks-*` streams under ADR-0034 guardrails and drops both legacy tables; ContentBlocks, GameJournal, its boot migration and all content-block RPC members are deleted (ADR-0080, step 3 of 3)

**Type:** Work / Task completion
**Task:** curation-j4qqt - Migrate and purge — two builder-triggered Administration gates: "Migrate to Notes" turns every content-block owner and game journal into one `Notes_saved` event (owners resolved by exact slug match, ambiguous/orphan ones reported, never guessed); "Purge legacy stores" bulk-deletes the `ContentBlocks-*` streams under ADR-0034 guardrails and drops both legacy tables; ContentBlocks, GameJournal, its boot migration and all content-block RPC members are deleted (ADR-0080, step 3 of 3)
**Summary:** Shipped both ADR-0080 gates — "Migrate to Notes" (exact-match owner resolution, report-don't-guess, one Notes_saved per resolved owner, idempotent) and "Purge legacy stores" (ADR-0034-guarded bulk delete of ContentBlocks-* streams plus DROP of both legacy tables) — on the Admin Surgery tab, then deleted ContentBlocks.fs/ContentBlockProjection.fs/GameJournal.fs and every content-block RPC member, registry entry, and DTO field.
**Duration:** 52m
**Verification:** PASS (iteration 1)
**Result source:** sidecar · layout both+sentinel · sidecar present
**Files changed:** 63
**Tests added:** 7
**ADRs written:** none

---

## 2026-09-16 19:57 -- Batch started: [curation-j4qqt]

**Type:** Work / Batch start
**Tasks:** curation-j4qqt - Migrate and purge — two builder-triggered Administration gates: "Migrate to Notes" turns every content-block owner and game journal into one `Notes_saved` event (owners resolved by exact slug match, ambiguous/orphan ones reported, never guessed); "Purge legacy stores" bulk-deletes the `ContentBlocks-*` streams under ADR-0034 guardrails and drops both legacy tables; ContentBlocks, GameJournal, its boot migration and all content-block RPC members are deleted (ADR-0080, step 3 of 3)
**Parallel:** no (1 worker — the only ready task; nothing held back)

---

## 2026-09-16 19:54 -- Modeling / Promoted: curation-j4qqt - Migrate and purge — two builder-triggered Administration gates: "Migrate to Notes" turns every content-block owner and game journal into one `Notes_saved` event (owners resolved by exact slug match, ambiguous/orphan ones reported, never guessed); "Purge legacy stores" bulk-deletes the `ContentBlocks-*` streams under ADR-0034 guardrails and drops both legacy tables; ContentBlocks, GameJournal, its boot migration and all content-block RPC members are deleted (ADR-0080, step 3 of 3)

**Type:** Modeling / Promote
**BC:** curation
**From → To:** backlog → todo

---

## 2026-09-16 18:44 -- Work session ended

**Type:** Work / Session end
**Duration:** 1h15m
**Completed:** 4 (first-try PASS: 2, re-dispatched: 2, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** journal-k52j1: 1 (iteration-2 PASS after the conductor applied the two non-bullet README edits on main, no worker re-dispatch), books-f3sb2: 1, curation-w9fkq: 2 (+1 ADR-0072 resolve-conflict dispatch after a real merge-back conflict with books-f3sb2 on CatalogProjectionTests.fs; rung-6 two-dot re-verify was the iteration-2 PASS), curation-knqfj: 1
**Commits:** 7 (2 batch-start, 4 integration, 1 session-end)
**Vision-conformance:** none — batch aligns with vision (vision.md carries no "What success looks like" / "Non-goals" sections; judged against Design Principles and the Books arc's "Later: reading activity in the Journal, books in catalogs" — both shipped this session; the Notes editor consolidation serves the Replayable principle per ADR-0043/0080; the media_type backfill repairs ADR-0079's deferred §5)
**Batch mix:** 75% product-facing / 25% harness / 0% bookkeeping (4 tasks) — the 25% is journal-k52j1, a README-only chore with zero source files, which the classifier cannot place as bookkeeping
**Carry-over:** none — working tree clean (5 stranded RESULT sidecars swept; `.agentheim/salvage/curation-w9fkq-merge-conflict.patch` kept, gitignored; all four worktrees torn down — the books-f3sb2 teardown at 18:01 ran before its node_modules junction was unlinked and emptied the main tree's node_modules, restored via npm ci at 18:15; full suite on main after the batch: build OK, Expecto 956/956, Vitest 108/108)

---

## 2026-09-16 18:40 -- Task verified and completed: curation-knqfj - Notes editor on every detail page — `JournalEditor` becomes `NotesEditor` taking `(MediaType, slug)` over `getNotes`/`saveNotes`, mounted where `ContentBlockEditor` sits on Movie/Series/Book detail and on the Game detail tab (label "Notes"); `ContentBlockEditor` and its StyleGuide specimens go, one NotesEditor specimen replaces them (ADR-0080, step 2 of 3)

**Type:** Work / Task completion
**Task:** curation-knqfj - Notes editor on every detail page — `JournalEditor` becomes `NotesEditor` taking `(MediaType, slug)` over `getNotes`/`saveNotes`, mounted where `ContentBlockEditor` sits on Movie/Series/Book detail and on the Game detail tab (label "Notes"); `ContentBlockEditor` and its StyleGuide specimens go, one NotesEditor specimen replaces them (ADR-0080, step 2 of 3)
**Summary:** Notes editor on every detail page — JournalEditor becomes NotesEditor keyed on (MediaType, slug) over getNotes/saveNotes, mounted as a plain panel on Movie/Series/Book detail and on the Game detail tab (relabelled Notes); ContentBlockEditor and its two StyleGuide specimens deleted, one NotesEditor.viewDemo specimen over a fixed sample document replaces them (ADR-0080, step 2 of 3)
**Duration:** 38m
**Verification:** PASS (iteration 1)
**Files changed:** 16
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-16 18:37 -- Task verified and completed: curation-w9fkq - Backfill legacy `catalog_entries` rows with an exact-match-resolved `media_type` via a corrective `Entry_media_types_inferred` event (ambiguous/orphan slugs reported by name, never guessed), self-heal `catalog_entries`' UNIQUE to `(catalog_slug, media_type, movie_slug)` at projection Init, and restore `Add_entry` to strict `(MediaType, slug)` pair identity (ADR-0079 §5 resolved)

**Type:** Work / Task completion
**Task:** curation-w9fkq - Backfill legacy `catalog_entries` rows with an exact-match-resolved `media_type` via a corrective `Entry_media_types_inferred` event (ambiguous/orphan slugs reported by name, never guessed), self-heal `catalog_entries`' UNIQUE to `(catalog_slug, media_type, movie_slug)` at projection Init, and restore `Add_entry` to strict `(MediaType, slug)` pair identity (ADR-0079 §5 resolved)
**Summary:** Backfill legacy catalog_entries media_type via a corrective per-catalog Entry_media_types_inferred event (exact-match resolution against all four *_list tables, ambiguous/orphan slugs reported by name and left untyped, one no-preview IAdminApi action on the Health tab), self-heal catalog_entries' UNIQUE to (catalog_slug, media_type, movie_slug) at every projection Init, and restore Add_entry to strict (MediaType, slug) pair identity via Seq.tryPick (ADR-0079 §5 resolved)
**Duration:** 1h08m
**Verification:** PASS (iteration 2 — iteration 1 failed on a missing checkProjectionDrift test and a missing formatCatalogEvent arm, both added; a real merge-back conflict with books-f3sb2 on CatalogProjectionTests.fs was resolved via the ADR-0072 ladder and the iteration-2 verdict is the rung-6 two-dot re-verify against main)
**Files changed:** 11
**Tests added:** 18
**ADRs written:** none

---

## 2026-09-16 18:16 -- Batch started: [curation-knqfj]

**Type:** Work / Batch start
**Tasks:** curation-knqfj - Notes editor on every detail page — `JournalEditor` becomes `NotesEditor` taking `(MediaType, slug)` over `getNotes`/`saveNotes`, mounted where `ContentBlockEditor` sits on Movie/Series/Book detail and on the Game detail tab (label "Notes"); `ContentBlockEditor` and its StyleGuide specimens go, one NotesEditor specimen replaces them (ADR-0080, step 2 of 3)
**Parallel:** yes (1 worker — second wave; curation-knqfj was held from wave 1 because it overlapped books-f3sb2 on all four detail-page Views.fs and Client.fsproj — books-f3sb2 is now integrated (d81eaab), so knqfj branches from a main that already carries the CatalogManager extraction; dispatched while curation-w9fkq's iteration-2 re-dispatch runs in its own worktree)

---

## 2026-09-16 18:14 -- Verification failed: curation-w9fkq - Backfill legacy catalog_entries media_type via corrective event, self-heal the widened UNIQUE at Init, restore Add_entry pair identity

**Type:** Work / Verification failure
**Task:** curation-w9fkq - Backfill legacy catalog_entries media_type via corrective event, self-heal the widened UNIQUE at Init, restore Add_entry pair identity
**Iteration:** 1 of 3
**Reasons:** the acceptance criterion's `checkProjectionDrift` zero-discrepancy conjunct (after backfill + rebuild) has no test; `Entry_media_types_inferred` is in `handledEventTypes` but has no `EventFormatting.formatCatalogEvent` arm (would surface in UnformattableEventTypes and render nothing in the stream drill-in); `npm run test:client` unverifiable at verification time because the conductor emptied the main tree's node_modules by removing a sibling worktree before unlinking its junction (restored via npm ci)
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-16 18:00 -- Task verified and completed: books-f3sb2 - Book detail page joins catalogs — the catalog pill row + "Add to Catalog" picker on `/books/{slug}` via `getCatalogsForBook` (sending `MediaType.Book`), with the thrice-copied `CatalogManager` modal extracted into `Components/` and consumed by all four detail pages, and `removeBook` cascading the book's catalog entries like the other media types

**Type:** Work / Task completion
**Task:** books-f3sb2 - Book detail page joins catalogs — the catalog pill row + "Add to Catalog" picker on `/books/{slug}` via `getCatalogsForBook` (sending `MediaType.Book`), with the thrice-copied `CatalogManager` modal extracted into `Components/` and consumed by all four detail pages, and `removeBook` cascading the book's catalog entries like the other media types
**Summary:** Book detail page joins catalogs — pill row + "Add to Catalog" picker via getCatalogsForBook / typed AddCatalogEntryRequest { MediaType = Book }, removeBook cascades the book's catalog entries like the other three media types, and the thrice-copied CatalogManager modal is one shared Components/CatalogManager.fs consumed by all four detail pages
**Duration:** 31m
**Verification:** PASS (iteration 1)
**Files changed:** 11
**Tests added:** 7
**ADRs written:** none

---

## 2026-09-16 17:44 -- Task verified and completed: journal-k52j1 - Reading day and Book finished join the Journal's ubiquitous language — a README-only change, because no live activity surface exists to attach code to (the All-tab heatmap/monthly payload was pruned, and `DashboardCrossMediaStats` / `getRecentActivity` are confirmed-dead payload with no client consumer)

**Type:** Work / Task completion
**Task:** journal-k52j1 - Reading day and Book finished join the Journal's ubiquitous language — a README-only change, because no live activity surface exists to attach code to (the All-tab heatmap/monthly payload was pruned, and `DashboardCrossMediaStats` / `getRecentActivity` are confirmed-dead payload with no client consumer)
**Summary:** Reading day and Book finished join the Journal's ubiquitous language — README-only: two UL bullets, Books' three subscribed events in Key events, Books in Purpose/Aggregates/Downstream-of, two open questions recorded; no source or test file touched
**Duration:** 17m
**Verification:** PASS (iteration 2 — iteration 1 failed only on the bullet-only README_DELTA grammar; the conductor applied the two Purpose/Aggregates prose edits from the worker's Outcome on main per the task's Notes, no worker re-dispatch)
**Files changed:** 0
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-16 17:41 -- Verification failed: journal-k52j1 - Reading day and Book finished join the Journal's ubiquitous language (README-only)

**Type:** Work / Verification failure
**Task:** journal-k52j1 - Reading day and Book finished join the Journal's ubiquitous language (README-only)
**Iteration:** 1 of 3
**Reasons:** acceptance criterion 3's Purpose and Aggregates prose edits are unreachable by the bullet-only README_DELTA grammar (reported in the worker's Outcome as conductor hand-edits, not carried by any op); bullets append after Monthly breakdown rather than after Play session (positional insert not expressible)
**Iteration hint:** task-under-specified
**Next:** conductor applied the delta ops plus the two prose edits on main (the task's Notes assign README application to the conductor; curation-cyxbc precedent), then re-verified as iteration 2 without a worker re-dispatch

---

## 2026-09-16 17:29 -- Batch started: [books-f3sb2, curation-w9fkq, journal-k52j1]

**Type:** Work / Batch start
**Tasks:** books-f3sb2 - Book detail page joins catalogs — the catalog pill row + "Add to Catalog" picker on `/books/{slug}` via `getCatalogsForBook` (sending `MediaType.Book`), with the thrice-copied `CatalogManager` modal extracted into `Components/` and consumed by all four detail pages, and `removeBook` cascading the book's catalog entries like the other media types, curation-w9fkq - Backfill legacy `catalog_entries` rows with an exact-match-resolved `media_type` via a corrective `Entry_media_types_inferred` event (ambiguous/orphan slugs reported by name, never guessed), self-heal `catalog_entries`' UNIQUE to `(catalog_slug, media_type, movie_slug)` at projection Init, and restore `Add_entry` to strict `(MediaType, slug)` pair identity (ADR-0079 §5 resolved), journal-k52j1 - Reading day and Book finished join the Journal's ubiquitous language — a README-only change, because no live activity surface exists to attach code to (the All-tab heatmap/monthly payload was pruned, and `DashboardCrossMediaStats` / `getRecentActivity` are confirmed-dead payload with no client consumer)
**Parallel:** yes (3 workers — 4 ready; curation-knqfj held to next wave: cap 3, and it overlaps books-f3sb2 on all four detail-page Views.fs and Client.fsproj, so it merges after f3sb2)

---

## 2026-09-16 17:09 -- Modeling / Promoted: curation-w9fkq - Backfill legacy `catalog_entries` rows with an exact-match-resolved `media_type` via a corrective `Entry_media_types_inferred` event (ambiguous/orphan slugs reported by name, never guessed), self-heal `catalog_entries`' UNIQUE to `(catalog_slug, media_type, movie_slug)` at projection Init, and restore `Add_entry` to strict `(MediaType, slug)` pair identity (ADR-0079 §5 resolved)

**Type:** Modeling / Promote
**BC:** curation
**From → To:** backlog → todo

---

## 2026-09-16 17:09 -- Modeling / Refined: curation-w9fkq - Backfill legacy catalog_entries media_type via corrective event, self-heal the widened UNIQUE at Init, restore Add_entry pair identity

**Type:** Modeling / Refine
**BC:** curation
**Status after:** todo
**Summary:** ADR-0079 §5's open backfill shape resolved (tactical-modeler + architect via orchestrator): a corrective `Entry_media_types_inferred` event per catalog, appended through ADR-0032's compensating path by a single no-preview admin action; resolution is exact-match against all four `*_list` tables with ambiguous/orphan slugs reported by name, never the read-time join-order guess written back (that guess never consults game_list/book_list and a frozen wrong type would drop a row out of its type-scoped lookup and removal cascade). The widened UNIQUE self-heals at projection Init (CREATE TABLE IF NOT EXISTS would otherwise leave the narrow index live until a manual Rebuild-all while the relaxed decide is already live). Add_entry restored to pair identity with Seq.tryPick (tryHead is a latent bug once same-slug entries coexist). Acceptance criteria rewritten as Expecto cases plus one human-eye UI check; README delta drafted in Notes; styleguide gate added for the admin button.
**Split into:** none
**ADRs written:** ADR-0079 amendment (2026-09-16, curation-w9fkq)

---

## 2026-09-16 17:04 -- Modeling / Promoted: journal-k52j1 - Reading day and Book finished join the Journal's ubiquitous language — a README-only change, because no live activity surface exists to attach code to (the All-tab heatmap/monthly payload was pruned, and `DashboardCrossMediaStats` / `getRecentActivity` are confirmed-dead payload with no client consumer)

**Type:** Modeling / Promote
**BC:** journal
**From → To:** backlog → todo

---

## 2026-09-16 17:04 -- Modeling / Refined: journal-k52j1 - Reading day and Book finished join the Journal's ubiquitous language (README-only)

**Type:** Modeling / Refine
**BC:** journal
**Status after:** todo
**Summary:** Premise corrected: besides the heatmap/monthly payload pruned by intelligence-h4qk2, `DashboardCrossMediaStats` and `getRecentActivity`/`RecentActivityItem` turned out to have zero client consumers, so no live activity surface exists to wire reading into. Task reduced to a README-only chore (Reading day + Book finished in the ubiquitous language, Books in the subscribed-events list, Purpose/Aggregates/Relationships extended, two open questions recorded). Dropped: recent-activity entries, monthly breakdown Reading series, cross-media stats fields, Recently Read rail (covered by intelligence-dnv2y). Dependencies cleared (all done; no client change, so no styleguide gate). Follow-up candidate noted, not captured: prune the dead cross-media stats / recent-activity payload in intelligence/.
**Split into:** none
**ADRs written:** none

---

## 2026-09-16 16:55 -- Modeling / Promoted: books-f3sb2 - Book detail page joins catalogs — the catalog pill row + "Add to Catalog" picker on `/books/{slug}` via `getCatalogsForBook` (sending `MediaType.Book`), with the thrice-copied `CatalogManager` modal extracted into `Components/` and consumed by all four detail pages, and `removeBook` cascading the book's catalog entries like the other media types

**Type:** Modeling / Promote
**BC:** books
**From → To:** backlog → todo

---

## 2026-09-16 16:55 -- Modeling / Promoted: curation-knqfj - Notes editor on every detail page — `JournalEditor` becomes `NotesEditor` taking `(MediaType, slug)` over `getNotes`/`saveNotes`, mounted where `ContentBlockEditor` sits on Movie/Series/Book detail and on the Game detail tab (label "Notes"); `ContentBlockEditor` and its StyleGuide specimens go, one NotesEditor specimen replaces them (ADR-0080, step 2 of 3)

**Type:** Modeling / Promote
**BC:** curation
**From → To:** backlog → todo

---

## 2026-09-16 14:36 -- Work session ended

**Type:** Work / Session end
**Duration:** 44m
**Completed:** 3 (first-try PASS: 3, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** intelligence-h4qk2: 1, curation-h98ve: 1, curation-cyxbc: 1
**Commits:** 4
**Vision-conformance:** none — batch aligns with vision (vision.md carries no "What success looks like" / "Non-goals" sections; judged against Design Principles and Out of Scope (v1) — the heatmap prune serves the intent-driven All tab, Notes event-sources the user's own writing per ADR-0043, typed entries fix games in catalogs)
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (3 tasks)
**Carry-over:** none — working tree clean (3 stranded RESULT sidecars swept; `.agentheim/state/whats-next.md` rewritten at session start with the Audible-fix churn advisory, gitignored)

---

## 2026-09-16 14:32 -- Task verified and completed: curation-cyxbc - Typed catalog entries — an entry references `(MediaType, slug)` (ADR-0079): `Entry_added` carries the media type, legacy entries stay untyped and fall back to today's read-time inference, the projection resolves all four media types (fixing games, which render as bare slugs today), `getCatalogsForBook`, type-filtered lookups and removal cascade, and the Shared vocabulary loses its `Movie*` names

**Type:** Work / Task completion
**Task:** curation-cyxbc - Typed catalog entries — an entry references `(MediaType, slug)` (ADR-0079): `Entry_added` carries the media type, legacy entries stay untyped and fall back to today's read-time inference, the projection resolves all four media types (fixing games, which render as bare slugs today), `getCatalogsForBook`, type-filtered lookups and removal cascade, and the Shared vocabulary loses its `Movie*` names
**Summary:** Typed catalog entries (ADR-0079) — Entry_added carries MediaType, legacy entries stay untyped with read-time inference as the NULL fallback, the projection resolves all four media types (fixing games), getCatalogsForBook plus type-filtered lookups and removal cascade, Shared DTOs lose their Movie* names; Add_entry rejects any same-slug add per catalog until the UNIQUE widens (ADR-0079 amendment, follow-up curation-w9fkq)
**Duration:** 38m
**Verification:** PASS (iteration 1)
**Files changed:** 13
**Tests added:** 11
**ADRs written:** none

---

## 2026-09-16 14:28 -- Task verified and completed: curation-h98ve - Notes server core — an event-sourced block document per (MediaType, slug) — `Notes_saved` snapshot stream, `notes_blocks` projection, `getNotes`/`saveNotes` on IMediathecaApi, `HasNotesContent` on all four detail DTOs replacing `GameDetail.HasJournalContent`, registered in every Administration registry; ContentBlocks and GameJournal left untouched (ADR-0080, step 1 of 3)

**Type:** Work / Task completion
**Task:** curation-h98ve - Notes server core — an event-sourced block document per (MediaType, slug) — `Notes_saved` snapshot stream, `notes_blocks` projection, `getNotes`/`saveNotes` on IMediathecaApi, `HasNotesContent` on all four detail DTOs replacing `GameDetail.HasJournalContent`, registered in every Administration registry; ContentBlocks and GameJournal left untouched (ADR-0080, step 1 of 3)
**Summary:** Notes server core (ADR-0080 step 1) — Notes.fs Notes_saved snapshot stream keyed by (MediaType, slug), notes_blocks projection, getNotes/saveNotes on IMediathecaApi, HasNotesContent on all four detail DTOs replacing GameDetail.HasJournalContent, registered in every Administration registry; ContentBlocks and GameJournal untouched
**Duration:** 34m
**Verification:** PASS (iteration 1)
**Files changed:** 49
**Tests added:** 19
**ADRs written:** none

---

## 2026-09-16 14:08 -- Task verified and completed: intelligence-h4qk2 - Prune the dead activity-heatmap payload — DashboardAllTab.ActivityDays/MonthlyBreakdown, their two Shared types and the seven daily/monthly feeder queries go end to end (mirroring intelligence-p4t7k); the All tab stopped rendering them in intelligence-dq8rk and no client reads them

**Type:** Work / Task completion
**Task:** intelligence-h4qk2 - Prune the dead activity-heatmap payload — DashboardAllTab.ActivityDays/MonthlyBreakdown, their two Shared types and the seven daily/monthly feeder queries go end to end (mirroring intelligence-p4t7k); the All tab stopped rendering them in intelligence-dq8rk and no client reads them
**Summary:** Pruned the dead 365-day activity-heatmap / 12-month monthly-breakdown payload end to end — the two Shared types, the two DashboardAllTab fields, the two computation blocks in Api.getDashboardAllTab, all seven feeder queries and the two tests that existed only to exercise them
**Duration:** 13m
**Verification:** PASS (iteration 1)
**Files changed:** 8
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-16 13:54 -- Batch started: [intelligence-h4qk2, curation-cyxbc, curation-h98ve]

**Type:** Work / Batch start
**Tasks:** intelligence-h4qk2 - Prune the dead activity-heatmap payload — DashboardAllTab.ActivityDays/MonthlyBreakdown, their two Shared types and the seven daily/monthly feeder queries go end to end (mirroring intelligence-p4t7k); the All tab stopped rendering them in intelligence-dq8rk and no client reads them, curation-cyxbc - Typed catalog entries — an entry references `(MediaType, slug)` (ADR-0079): `Entry_added` carries the media type, legacy entries stay untyped and fall back to today's read-time inference, the projection resolves all four media types (fixing games, which render as bare slugs today), `getCatalogsForBook`, type-filtered lookups and removal cascade, and the Shared vocabulary loses its `Movie*` names, curation-h98ve - Notes server core — an event-sourced block document per (MediaType, slug) — `Notes_saved` snapshot stream, `notes_blocks` projection, `getNotes`/`saveNotes` on IMediathecaApi, `HasNotesContent` on all four detail DTOs replacing `GameDetail.HasJournalContent`, registered in every Administration registry; ContentBlocks and GameJournal left untouched (ADR-0080, step 1 of 3)
**Parallel:** yes (3 workers — the whole ready set; all three touch src/Shared/Shared.fs and src/Server/Api.fs, so squash-merges are ordered sequentially: intelligence-h4qk2 (smallest, pure prune) first, then curation-cyxbc, then curation-h98ve)

---

## 2026-09-16 13:22 -- Modeling / Captured: curation-j4qqt - Migrate and purge — two builder-triggered Administration gates: "Migrate to Notes" turns every content-block owner and game journal into one `Notes_saved` event (owners resolved by exact slug match, ambiguous/orphan ones reported, never guessed); "Purge legacy stores" bulk-deletes the `ContentBlocks-*` streams under ADR-0034 guardrails and drops both legacy tables; ContentBlocks, GameJournal, its boot migration and all content-block RPC members are deleted (ADR-0080, step 3 of 3)

**Type:** Modeling / Capture
**BC:** curation
**Filed to:** backlog
**Summary:** Step 3 of 3 of ADR-0080: two builder-triggered Administration gates — Migrate to Notes (one `Notes_saved` per resolved legacy owner, ambiguous/orphan slugs reported never guessed, games sourced from game_journal_blocks directly) and Purge legacy stores (bulk stream delete under ADR-0034 guardrails, both legacy tables dropped) — then ContentBlocks, GameJournal, the Composition.fs boot migration and every content-block RPC member are deleted. Builder chose purge over keeping the events as history. Parked in backlog until both parents are done.

---

## 2026-09-16 13:22 -- Modeling / Captured: curation-knqfj - Notes editor on every detail page — `JournalEditor` becomes `NotesEditor` taking `(MediaType, slug)` over `getNotes`/`saveNotes`, mounted where `ContentBlockEditor` sits on Movie/Series/Book detail and on the Game detail tab (label "Notes"); `ContentBlockEditor` and its StyleGuide specimens go, one NotesEditor specimen replaces them (ADR-0080, step 2 of 3)

**Type:** Modeling / Capture
**BC:** curation
**Filed to:** backlog
**Summary:** Step 2 of 3 of ADR-0080: JournalEditor becomes NotesEditor over `(MediaType, slug)`, mounted on Movie/Series/Book detail where ContentBlockEditor sits and on the Game detail tab (label "Notes"); ContentBlockEditor and its StyleGuide specimens retire, one NotesEditor specimen replaces them. Fully refined; parked in backlog only because the promote gate needs curation-h98ve in done/.

---

## 2026-09-16 13:22 -- Modeling / Captured: curation-h98ve - Notes server core — an event-sourced block document per (MediaType, slug) — `Notes_saved` snapshot stream, `notes_blocks` projection, `getNotes`/`saveNotes` on IMediathecaApi, `HasNotesContent` on all four detail DTOs replacing `GameDetail.HasJournalContent`, registered in every Administration registry; ContentBlocks and GameJournal left untouched (ADR-0080, step 1 of 3)

**Type:** Modeling / Capture
**BC:** curation
**Filed to:** todo
**Summary:** Step 1 of 3 of ADR-0080's Notes unification: the event-sourced Notes document stream (one `Notes_saved` snapshot per debounced save, owner `(MediaType, slug)`), `notes_blocks` projection, `getNotes`/`saveNotes`, `HasNotesContent` on all four detail DTOs, full Administration registry wiring. Strictly additive — ContentBlocks and GameJournal untouched until curation-j4qqt. Refined via the orchestrator (tactical-modeler + architect) and filed straight to todo.

---

## 2026-09-16 13:05 -- Modeling / Dismissed: books-n8fpz

**Type:** Modeling / Dismiss
**Dismissed:**
- books-n8fpz - Collapse the three per-type content-block method families (Books, Series, Games) into the one generic IMediathecaApi family — they are byte-identical copies over the single ContentBlocks aggregate; BookDetail and SeriesDetail call the generic methods for all seven operations, and the never-called Games family goes (books)

---

## 2026-09-16 12:54 -- Modeling / Promoted: curation-cyxbc - Typed catalog entries — an entry references `(MediaType, slug)` (ADR-0079): `Entry_added` carries the media type, legacy entries stay untyped and fall back to today's read-time inference, the projection resolves all four media types (fixing games, which render as bare slugs today), `getCatalogsForBook`, type-filtered lookups and removal cascade, and the Shared vocabulary loses its `Movie*` names

**Type:** Modeling / Promote
**BC:** curation
**From → To:** backlog → todo

---

## 2026-09-16 12:53 -- Modeling / Refined: curation-cyxbc - Typed catalog entries (was: Books in catalogs)

**Type:** Modeling / Refine
**BC:** curation
**Status after:** todo
**Summary:** Code-fact check found the catalog entry key is an untyped slug resolved by join order, that games are already broken in catalog detail (`getEntries` never joins `game_list`: raw slug, year 0, no cover, `/movies/` link), that `getCatalogsForGame` is literally the movie lookup, that book removal has no catalog cascade, and that every media type slugs as `slugify(title)-year` so cross-type collisions are refused and the slug-only removal cascade would cross-delete. Builder chose **typed entries** over keeping the untyped slug or renaming DTO fields only ("I am all about specific ubiquitous language in this bounded context") and folded the games fix in. Orchestrator → tactical-modeler settled the shape: `MediaType option` on `Entry_added`/`EntryState` (None only on legacy replays, key omitted when None), a conservative duplicate rule (legacy on either side → slug alone rejects, because the projection's UNIQUE stays), `media_type TEXT NULL` via the idempotent ALTER TABLE guard, read-time join-order inference kept only as the NULL fallback, type filters on `getCatalogsFor*` / the series-children lookup / `getEntriesByMediaSlug`, `RoutePrefix` replaced by `MediaType` + a Shared `MediaType.routePrefix` helper, Shared DTOs renamed (`MediaSlug`/`Title`/`Year`/`PosterRef`), stored JSON key and column kept. Task rewritten with machine-checkable criteria (Expecto serialization + duplicate rule, projection query tests per media type incl. the NULL fallback and a slug-collision case, typed cascade). depends_on gains the done styleguide task; `blocks: [books-f3sb2]`. Follow-ups noted, not captured: widening UNIQUE + strict pair identity after a media_type backfill (ADR-0079 §5); `EventFormatting.crossLinkFields` mislinking non-movie catalog entries (pre-existing).
**Split into:** books-f3sb2 (book detail page catalog pill row + picker with `CatalogManager` extracted into `Components/` for all four pages, and `removeBook` cascading catalog entries; depends_on curation-cyxbc)
**ADRs written:** 0079 (catalog entries typed by MediaType; legacy entries untyped, resolved at read time; stored shapes kept)

---

## 2026-09-16 12:53 -- Modeling / Captured: books-f3sb2 - Book detail page joins catalogs — the catalog pill row + "Add to Catalog" picker on `/books/{slug}` via `getCatalogsForBook` (sending `MediaType.Book`), with the thrice-copied `CatalogManager` modal extracted into `Components/` and consumed by all four detail pages, and `removeBook` cascading the book's catalog entries like the other media types

**Type:** Modeling / Capture
**BC:** books
**Filed to:** backlog
**Summary:** Split out of curation-cyxbc during its 2026-09-16 refinement: the book detail page's catalog pill row + picker (extracting the thrice-copied CatalogManager modal into Components/ with BookDetail as its fourth consumer) and removeBook cascading the book's catalog entries through the type-filtered lookup curation-cyxbc introduces (ADR-0079). depends_on curation-cyxbc.

---

## 2026-09-16 12:47 -- Modeling / Promoted: books-n8fpz - Collapse the three per-type content-block method families (Books, Series, Games) into the one generic IMediathecaApi family — they are byte-identical copies over the single ContentBlocks aggregate; BookDetail and SeriesDetail call the generic methods for all seven operations, and the never-called Games family goes

**Type:** Modeling / Promote
**BC:** books
**From → To:** backlog → todo

---

## 2026-09-16 12:47 -- Modeling / Refined: books-n8fpz - Collapse the three per-type content-block method families (Books, Series, Games) into the one generic IMediathecaApi family

**Type:** Modeling / Refine
**BC:** books
**Status after:** backlog
**Summary:** Code-fact check plus one builder decision. The capture's premise (Books' family is uniquely incomplete, so its fallback to the generic methods is fragile) does not hold: Series has the identical 3-of-7 split, the Games family has no caller at all (GameDetail uses the Game Journal), the three `get*ContentBlocks` variants have no client caller (detail DTOs embed the blocks), and every per-type `Api.fs` body is a byte-identical copy of the generic one with `sessionId = None`. Events, aggregate, stream id and projection are already single. Builder's stated goal — one set of events with one behavior regardless of owning entity — is already true at the event level; the duplication is only the RPC surface. Builder chose **remove all three families** over completing the Book family, a Books-only removal, or an owner-kind key. Task rewritten from a two-way judgment call (`chore`) into a prescribed behavior-preserving `refactor`: twelve `IMediathecaApi` members and their `Api.fs` bodies go, BookDetail and SeriesDetail call the generic family for all seven operations, one Expecto test proves the generic path serves a book and a series slug end to end, no diff on ContentBlocks.fs/ContentBlockProjection.fs/ContentBlocksTests.fs, one books README bullet. Latent cross-media slug collision recorded as out of scope (owner identity, Curation, needs a live-data migration). prior_art set to books-y9kxy, books-f33e2. No orchestrator round — the facts were fully settled by reading the code.
**Split into:** none
**ADRs written:** none

---

## 2026-09-16 12:32 -- Modeling / Promoted: intelligence-h4qk2 - Prune the dead activity-heatmap payload — DashboardAllTab.ActivityDays/MonthlyBreakdown, their two Shared types and the seven daily/monthly feeder queries go end to end (mirroring intelligence-p4t7k); the All tab stopped rendering them in intelligence-dq8rk and no client reads them

**Type:** Modeling / Promote
**BC:** intelligence
**From → To:** backlog → todo

---

## 2026-09-16 12:32 -- Modeling / Refined: intelligence-h4qk2 - Prune the dead activity-heatmap payload (DashboardAllTab.ActivityDays/MonthlyBreakdown) end to end

**Type:** Modeling / Refine
**BC:** intelligence
**Status after:** todo
**Summary:** Code-fact check plus one builder decision. The heatmap + monthly breakdown were real All-tab UI (archive tasks 027/036) that `intelligence-dq8rk` deliberately removed and `intelligence-wecjh` deleted the views for; `intelligence-p4t7k` pruned only the sibling `NewGames` payload, and `intelligence-dnv2y` then added a `Reading` field to the still-dead `ActivityDays` on a false premise. Builder chose **prune, not rebuild** (no Journal page exists, vision lists Journal reading activity as "Later", `journal-k52j1` is itself backlog). Task rewritten from a build-or-prune judgment call (`chore`) into a prescribed end-to-end prune (`refactor`) mirroring p4t7k: two Shared types, two `DashboardAllTab` fields, the `getDashboardAllTab` blocks, the seven feeder queries (`getDaily*Activity` x4, `getMonthly*Minutes` x3), the two tests that exist only for them, and README code-claims retired without deleting any ubiquitous-language term; no client edits, Fable compile is the proof. `journal-k52j1`'s false "dnv2y already puts reading days on the heatmap" premise corrected in its Why/Notes and it now `depends_on` intelligence-h4qk2 (reverse `blocks` edge set). prior_art widened to p4t7k, wecjh, dq8rk, dnv2y.
**Split into:** none
**ADRs written:** none

---

## 2026-09-16 06:27 -- Work session ended

**Type:** Work / Session end
**Duration:** 4h07m (first "Batch started" 02:16 → 06:23)
**Completed:** 9 (first-try PASS: 6, re-dispatched: 3, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** books-y9kxy: 3, integration-c8d4x: 2, integration-dhctm: 1, books-f33e2: 1, integration-wmqn3: 1, books-g7g1j: 1, intelligence-dnv2y: 1, integration-y2ak4: 1, integration-jjvg2: 2
**Commits:** 19 (6 batch starts, 9 task integrations, 1 README reconcile, 1 merge-back arity reconcile, this entry) — plus the modeling/research commits earlier this session (2 research, 1 BC creation, 11 captures, 1 refine)
**Vision-conformance:** none — batch aligns with vision. All nine tasks serve the "Books — Audible + Goodreads" workstream modeling pulled into v1 this session (vision.md updated in the same session: Books left "Out of Scope (v1)", gained an In Focus section, a dashboard tab and a Remaining-v1-Work entry). vision.md still has no "What success looks like"/"Non-goals" headings — `extractVisionSections` returns two empty lists, so the judgement was made against the Books section, "Unified Dashboard" and "Design Principles" (Replayable: every progress observation is an event, ADR-0076; Intent-driven: In Focus books on the All tab).
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (9 tasks)
**Carry-over:** none — working tree clean, no registered worktrees remain; 13 stranded RESULT sidecars (one per iteration) swept from `.worktrees/.results/` and the empty `.worktrees/` removed.

**Result source (all nine tasks, ADR-0080 §6):** sidecar · layout both+sentinel · sidecar present, every iteration — `selectResultSource` picked the sidecar first-try each time; two transcript copies were truncated by the harness (wmqn3's to its last line, f33e2's from the top) and the sidecar rescued both, no repairs.

**Session-start churn note:** 0 recognized machine-shape commits flagged for governed surfaces; the 15 commits between the 2026-09-14 16:13 boundary and this session's first batch were this session's own modeling/research bookkeeping (2 research report commits, 1 `model(books): create` BC-creation commit touching vision.md/context-map.md deliberately, 11 captures, 1 refine) — known cause, no re-alignment task; `whats-next.md` not written.

**Verification history:** books-y9kxy PASS iteration 3 (iter 1: missing finished_at-default test, drift-zero stream lacked the status event, README Status bullet stale; iter 2: Books missing from `handledEventTypesByBoundedContext` so the Health tab would list every Book event as unhandled — fixed with a registry-completeness guard). integration-c8d4x PASS iteration 2 (iter 1: the import's cover download bypassed `OpenLibrary.downloadCover` — no User-Agent, no covers throttle, dead code — and the OLID `edition_key` was fed to the ISBN endpoint). integration-jjvg2 PASS iteration 2 (iter 1: both sync paths cleared `audible_last_error` on an empty library response against ADR-0068, and the import stamped `ObservedOn` in UTC). dhctm, f33e2, g7g1j, wmqn3, dnv2y, y2ak4 PASS iteration 1. **Integrated main, full suite:** the first run after the last squash FAILED to build the test project — `DashboardBooksTests.fs` (new in intelligence-dnv2y, forked before wmqn3/jjvg2 added three `Api.create` parameters) still called the old arity; git had auto-merged every sequential squash without a textual conflict, so no ladder rung fired and each worktree was green in isolation. Reconciled on main by the conductor (three stub arguments, the same every other test call site carries, its own scoped commit), then re-run: build clean, Expecto 906/906, Vitest 102/102 (15 files).

**Builder checks pending ([human-eye] criteria):** the Audible and Goodreads Settings cards read as one of the existing integration cards; the search modal's Books tab feels identical in rhythm to the Games tab with matching source badges; the book detail page reads as the movie page's family with the progress bar as its one extra card; the All-tab Reading card sits beside Games with the same poster cap, progress bars legible at rail size, the Finished pill matching Watched/Retired. Also worth a glance after deploy: paste the `audible-cli` auth file and the Goodreads user id in Settings, then "Import library" / "Sync now" — the first real feeds may surface parser gaps the pinned fixtures could not (German-locale Goodreads status text, an Audible marketplace other than `de`).

**Backlog items filed by workers:** books-n8fpz (Books' content-block method family is missing four operations — BookDetail falls back to the generic bare-slug methods), intelligence-h4qk2 (DashboardAllTab's ActivityDays/MonthlyBreakdown payload has no client consumer — build the heatmap or prune it). Plus the two modeling captured: journal-k52j1, curation-cyxbc.

**Harness notes:** the plugin cache `0.9.6/lib/` is complete; every verb ran from it. Conductor helpers lived in the scratchpad as `.mjs` files written with the Write tool (a Bash heredoc collapses backslashes — three bites, now in memory): `wt.mjs` (worktree + node_modules junction + sidecar clear; `cmd /c rmdir` on the junction before `git worktree remove`, main copy verified intact each time), `assemble.mjs` (full worker prompt into one file, handed by path), `result.mjs` (source ladder → blocks on disk), `assemble-verifier.mjs` (diff against the branch's merge-base, not `main..HEAD` — the latter picked up the reverse of a sibling's merge once main moved on), `integrate.mjs` (squash → README delta with a leading-dash normaliser → ADRs + finalize → outcome → complete → backlog capture → index-add → one scoped commit). One README delta on books-y9kxy disposed `merged` because the worker's `expected` omitted the bullet dash; reconciled by hand in its own scoped commit, and the normaliser prevented a repeat.

---

## 2026-09-16 06:23 -- Task verified and completed: integration-jjvg2 - Audible library import and daily listening-progress sync — "Import Audible library" creates a Book per library title (matched by ASIN) and a scheduled "Audible progress sync" job reads `/1.0/library` `percent_complete`/`is_finished` into `Observe_reading_progress` commands, with the run recorded as a job run and a rejected auth file surfaced as a standing notice

**Type:** Work / Task completion
**Task:** integration-jjvg2 - Audible library import and daily listening-progress sync — "Import Audible library" creates a Book per library title (matched by ASIN) and a scheduled "Audible progress sync" job reads `/1.0/library` `percent_complete`/`is_finished` into `Observe_reading_progress` commands, with the run recorded as a job run and a rejected auth file surfaced as a standing notice
**Summary:** Audible library import (importAudibleLibrary creates a Book per unmatched ASIN from the paged /1.0/library response's own fields, Audnexus filling description/narrators only when thin) and a daily "Audible progress sync" scheduled job (AudibleSync.runProgressSync, matched-by-ASIN books only, never creates one), both funnelling through the pure AudibleSync.percentOf / observationFor (floor, never round; is_finished with no percent → 100; local calendar date) into Observe_reading_progress; a rejected auth file resolves the job run to error with the fixed notice; an empty library response is inconclusive and never clears the standing notice (ADR-0068); Settings shows Import library / Sync progress now with persisted last-import/last-sync via getAudibleSyncStatus. Iteration 2 closed the verifier's two findings.
**Duration:** 44m
**Verification:** PASS (iteration 2)
**Files changed:** 27
**Tests added:** 17
**ADRs written:** none

---

## 2026-09-16 06:09 -- Verification failed: integration-jjvg2 - Audible library import and daily listening-progress sync

**Type:** Work / Verification failure
**Task:** integration-jjvg2 - Audible library import and daily listening-progress sync
**Iteration:** 1 of 3
**Reasons:** both the import and the sync clear audible_last_error on an empty library response (ADR-0068: empty is inconclusive, never clears the standing notice), and the import stamps ObservedOn in UTC while the sync uses the local calendar date
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-16 05:56 -- Task verified and completed: integration-y2ak4 - Goodreads reading progress from the public user-status feed — parse "is on page N of M of Title" / "is N% done with Title" / "finished reading" items from `user_status/list/{id}?format=rss`, join them to currently-reading books by normalized title, and emit `Observe_reading_progress` (source Goodreads) as part of the shelf sync, idempotent across runs

**Type:** Work / Task completion
**Task:** integration-y2ak4 - Goodreads reading progress from the public user-status feed — parse "is on page N of M of Title" / "is N% done with Title" / "finished reading" items from `user_status/list/{id}?format=rss`, join them to currently-reading books by normalized title, and emit `Observe_reading_progress` (source Goodreads) as part of the shelf sync, idempotent across runs
**Summary:** Goodreads reading progress from the public user-status feed: Goodreads.getStatusUpdates and the pure parseProgress recognize page-N-of-M / N%-done / finished / started items (HTML-entity-decoded, case/whitespace tolerant), and GoodreadsSync's new progress step joins them by normalized title (currently-reading shelf items resolved this run, then every library book; any ambiguity is Unmatched, never a guess), floors page/total to a percent, processes oldest-first, emits Observe_reading_progress (source Goodreads) and persists goodreads_last_status_id/at for idempotent re-runs, inside the same "Goodreads shelf sync" job with new Progress counts on its result.
**Duration:** 24m
**Verification:** PASS (iteration 1)
**Files changed:** 7
**Tests added:** 18
**ADRs written:** none

---

## 2026-09-16 05:37 -- Task verified and completed: intelligence-dnv2y - Dashboard Books tab and All-tab "Reading" rail — the All tab's "Books coming soon" placeholder becomes a Currently Reading card (In Focus books with progress bars and source badges, finished books lingering 7 days marked "Finished"), plus a Books tab with Currently Reading, Recently Finished, Recently Added and a reading-stats block, and reading days on the activity heatmap

**Type:** Work / Task completion
**Task:** intelligence-dnv2y - Dashboard Books tab and All-tab "Reading" rail — the All tab's "Books coming soon" placeholder becomes a Currently Reading card (In Focus books with progress bars and source badges, finished books lingering 7 days marked "Finished"), plus a Books tab with Currently Reading, Recently Finished, Recently Added and a reading-stats block, and reading days on the activity heatmap
**Summary:** Dashboard Books presence: the All tab's "Books coming soon" placeholder becomes a Reading card (In Focus books with progress bars and source glyphs, 7-day finished linger via date-string comparison per ADR-0077, expand-in-place keyed on slug) and a new Books tab with Currently Reading / Recently Finished / Recently Added rails plus a stats tile row (Total, In Focus, Finished this year / all time, Pages read, Hours listened), backed by DashboardBookItem / DashboardBooksTab / DashboardBookStats DTOs, new BookProjection queries, four DashboardCardQuery cases and DashboardActivityDay.Reading. The heatmap tooltip line was not built because no client heatmap exists (backlog item filed).
**Duration:** 34m
**Verification:** PASS (iteration 1)
**Files changed:** 10
**Tests added:** 7
**ADRs written:** none

---

## 2026-09-16 05:32 -- Batch started: [integration-jjvg2, integration-y2ak4]

**Type:** Work / Batch start
**Tasks:** integration-jjvg2 - Audible library import and daily listening-progress sync — "Import Audible library" creates a Book per library title (matched by ASIN) and a scheduled "Audible progress sync" job reads `/1.0/library` `percent_complete`/`is_finished` into `Observe_reading_progress` commands, with the run recorded as a job run and a rejected auth file surfaced as a standing notice, integration-y2ak4 - Goodreads reading progress from the public user-status feed — parse "is on page N of M of Title" / "is N% done with Title" / "finished reading" items from `user_status/list/{id}?format=rss`, join them to currently-reading books by normalized title, and emit `Observe_reading_progress` (source Goodreads) as part of the shelf sync, idempotent across runs
**Parallel:** yes (2 workers — integration-jjvg2 and integration-y2ak4 both became ready when integration-wmqn3 integrated; they are the last two todo tasks. intelligence-dnv2y's verifier is still running in its own worktree. Merge order if both pass: y2ak4 (extends GoodreadsSync's job body) then jjvg2 (appends a second JobSpec + Api/Shared tail).)

---

## 2026-09-16 05:32 -- Task verified and completed: integration-wmqn3 - Goodreads adapter, Settings card and daily shelf sync — the user's public Goodreads user id (no key exists, no cookie ever, ADR-0075) drives a sync of the currently-reading / read / to-read shelf feeds into book statuses, ratings and finished dates, importing unknown currently-reading books through Open Library by ISBN

**Type:** Work / Task completion
**Task:** integration-wmqn3 - Goodreads adapter, Settings card and daily shelf sync — the user's public Goodreads user id (no key exists, no cookie ever, ADR-0075) drives a sync of the currently-reading / read / to-read shelf feeds into book statuses, ratings and finished dates, importing unknown currently-reading books through Open Library by ISBN
**Summary:** Goodreads adapter (Goodreads.fs: parseUserId, throttled public review/list_rss shelf-feed fetch/parse with ProfilePrivateOrUnknown / FeedUnavailable / ParseFailed) plus the daily shelf sync (GoodreadsSync.fs: match by Goodreads id / ISBN-13 / ISBN-10, import unmatched currently-reading items via Open Library or the feed's own data, adapter-owned never-demote status mapping with ADR-0077 backdating of read dates, one-time rating seeding, idempotent replay), a Goodreads Settings card (user id or profile URL, Test, shelf opt-ins, Sync now, standing notice) and a "Goodreads shelf sync" scheduled job whose manual trigger shares the ADR-0026 job-run recorder (ADR-0078).
**Duration:** 42m
**Verification:** PASS (iteration 1)
**Files changed:** 27
**Tests added:** 16
**ADRs written:** 0078-goodreads-manual-sync-shares-job-run-recorder-via-wrapper-jobspec.md

---

## 2026-09-16 05:24 -- Task verified and completed: books-g7g1j - Search modal Books tab — Open Library (default on) and Audible (default on, no credential needed) as selectable sources with source badges on a merged cover grid, the existing duplicate-prompt flow for import, library books in the Library tab, and navigation to the new book detail route

**Type:** Work / Task completion
**Task:** books-g7g1j - Search modal Books tab — Open Library (default on) and Audible (default on, no credential needed) as selectable sources with source badges on a merged cover grid, the existing duplicate-prompt flow for import, library books in the Library tab, and navigation to the new book detail route
**Summary:** Search modal Books tab: Open Library and Audible source checkboxes (both on by default, the games-k3vps toggle shape), a merged cover grid with source badges (Audible cards show narrator + runtime), a version-guarded applyBooksSearchResults reducer seam, the duplicate-prompt flow generalized to book imports via pendingImportMediaType / forceDuplicateImport (also fixing the prompt's previously hardcoded Game navigation), and navigation to /books/{slug} on import; the route itself was inherited from books-f33e2.
**Duration:** 26m
**Verification:** PASS (iteration 1)
**Files changed:** 3
**Tests added:** 9
**ADRs written:** none

---

## 2026-09-16 04:58 -- Batch started: [books-g7g1j, intelligence-dnv2y]

**Type:** Work / Batch start
**Tasks:** books-g7g1j - Search modal Books tab — Open Library (default on) and Audible (default on, no credential needed) as selectable sources with source badges on a merged cover grid, the existing duplicate-prompt flow for import, library books in the Library tab, and navigation to the new book detail route, intelligence-dnv2y - Dashboard Books tab and All-tab "Reading" rail — the All tab's "Books coming soon" placeholder becomes a Currently Reading card (In Focus books with progress bars and source badges, finished books lingering 7 days marked "Finished"), plus a Books tab with Currently Reading, Recently Finished, Recently Added and a reading-stats block, and reading days on the activity heatmap
**Parallel:** yes (3 workers — books-g7g1j and intelligence-dnv2y became ready when books-f33e2 integrated and join the still-running integration-wmqn3; integration-jjvg2 and integration-y2ak4 stay blocked on wmqn3. Merge order if all pass: wmqn3 (Shared/Api tail), then dnv2y, then g7g1j.)

---

## 2026-09-16 04:58 -- Task verified and completed: books-f33e2 - Book detail page at /books/{slug} mirroring the movie detail page — cover hero with title/authors/year/format, a reading-progress bar with source badge and a manual "update progress" control (page or percent), the Games-shaped status control, personal rating, description/narrators/series/length from the cache, external links, recommended-by friends, progress history, content blocks, event history and remove

**Type:** Work / Task completion
**Task:** books-f33e2 - Book detail page at /books/{slug} mirroring the movie detail page — cover hero with title/authors/year/format, a reading-progress bar with source badge and a manual "update progress" control (page or percent), the Games-shaped status control, personal rating, description/narrators/series/length from the cache, external links, recommended-by friends, progress history, content blocks, event history and remove
**Summary:** Book detail page at /books/{slug} mirroring MovieDetail: cover hero with format badge, length line and series line, the Games-shaped status control, a reading-progress card with a paper-overlay Update-progress popover (percent or page/total via the pure Progress.buildProgressRequest seam) and a removable history list, personal rating, details/links cards, recommended-by friends, content blocks, event history and remove — wired through Router.fs's new Book_detail page and the root MVU delegation, with a Playwright spec proving 100 % finishes and removal re-derives.
**Duration:** 44m
**Verification:** PASS (iteration 1)
**Files changed:** 15
**Tests added:** 15
**ADRs written:** none

---

## 2026-09-16 04:45 -- Batch started: [integration-wmqn3]

**Type:** Work / Batch start
**Tasks:** integration-wmqn3 - Goodreads adapter, Settings card and daily shelf sync — the user's public Goodreads user id (no key exists, no cookie ever, ADR-0075) drives a sync of the currently-reading / read / to-read shelf feeds into book statuses, ratings and finished dates, importing unknown currently-reading books through Open Library by ISBN
**Parallel:** yes (adds 1 worker beside the still-running books-f33e2 — integration-wmqn3 became ready when integration-dhctm integrated; books-g7g1j and intelligence-dnv2y stay blocked on books-f33e2)

---

## 2026-09-16 04:45 -- Task verified and completed: integration-dhctm - Audible adapter and Settings card — an imported audible-cli auth file (never a login or device registration, ADR-0074) with refresh-token → access-token minting, a "Test connection" that names the customer and marketplace, unauthenticated catalog search and product detail with Audnexus as metadata fallback, and `addBookFromAudible`

**Type:** Work / Task completion
**Task:** integration-dhctm - Audible adapter and Settings card — an imported audible-cli auth file (never a login or device registration, ADR-0074) with refresh-token → access-token minting, a "Test connection" that names the customer and marketplace, unauthenticated catalog search and product detail with Audnexus as metadata fallback, and `addBookFromAudible`
**Summary:** Audible adapter (Audible.fs + Audnexus module) on ADR-0074's imported-auth-file contract — validateAuthFile, locale→host mapping, refreshAccessToken via POST /auth/token, withAccessToken cache/proactive-refresh/retry-once with the fixed "audible auth file rejected: " notice, and no code path that logs in or registers a device — plus unauthenticated catalog search and product detail with Audnexus fallback, the full IMediathecaApi surface (getAudibleStatus never leaks the file, set/clear auth file, test connection, marketplace, searchAudibleBooks, addBookFromAudible) and an Audible Settings card after qBittorrent.
**Duration:** 31m
**Verification:** PASS (iteration 1)
**Files changed:** 25
**Tests added:** 31
**ADRs written:** none

---

## 2026-09-16 04:13 -- Batch started: [integration-dhctm, books-f33e2]

**Type:** Work / Batch start
**Tasks:** integration-dhctm - Audible adapter and Settings card — an imported audible-cli auth file (never a login or device registration, ADR-0074) with refresh-token → access-token minting, a "Test connection" that names the customer and marketplace, unauthenticated catalog search and product detail with Audnexus as metadata fallback, and `addBookFromAudible`, books-f33e2 - Book detail page at /books/{slug} mirroring the movie detail page — cover hero with title/authors/year/format, a reading-progress bar with source badge and a manual "update progress" control (page or percent), the Games-shaped status control, personal rating, description/narrators/series/length from the cache, external links, recommended-by friends, progress history, content blocks, event history and remove
**Parallel:** yes (2 workers — integration-dhctm and books-f33e2 are the whole ready set; the orchestrator's pre-scan found no shared source regions between them. Merge order if both pass: dhctm first (Shared/Api tail-append), then f33e2.)

---

## 2026-09-16 04:13 -- Task verified and completed: integration-c8d4x - Open Library adapter — keyword search, ISBN and work lookup, cover download, an adapter-owned 1 req/s throttle with an identifying User-Agent — plus the `searchOpenLibraryBooks` / `addBookFromOpenLibrary` API that turns a search hit into a Book with its metadata cache slice filled

**Type:** Work / Task completion
**Task:** integration-c8d4x - Open Library adapter — keyword search, ISBN and work lookup, cover download, an adapter-owned 1 req/s throttle with an identifying User-Agent — plus the `searchOpenLibraryBooks` / `addBookFromOpenLibrary` API that turns a search hit into a Book with its metadata cache slice filled
**Summary:** Open Library adapter (OpenLibrary.fs): keyword search, work / ISBN-edition / OLID-edition lookup with best-effort author resolution, cover download, two independent adapter-owned throttles (1s API, 3s covers) and an identifying User-Agent on every request including covers; searchOpenLibraryBooks, addBookFromOpenLibrary (shape-dispatched edition lookup, explicit Isbn13 field, cover routed through downloadCover) and refreshBookFromOpenLibrary (cache slice only) on IMediathecaApi, threaded through Composition and every Api.create test call site. Iteration 2 closed the verifier's two findings (cover download bypassing the adapter; OLID edition_key fed to the ISBN endpoint).
**Duration:** 43m
**Verification:** PASS (iteration 2)
**Files changed:** 19
**Tests added:** 12
**ADRs written:** none

---

## 2026-09-16 03:57 -- Verification failed: integration-c8d4x - Open Library adapter — keyword search, ISBN and work lookup, cover download, an adapter-owned throttle with an identifying User-Agent

**Type:** Work / Verification failure
**Task:** integration-c8d4x - Open Library adapter — keyword search, ISBN and work lookup, cover download, an adapter-owned throttle with an identifying User-Agent
**Iteration:** 1 of 3
**Reasons:** the import's cover download bypasses OpenLibrary.downloadCover (no User-Agent, no covers throttle; downloadCover is dead code), and the edition lookup feeds the search result's OLID edition_key into /isbn/{isbn}.json so a real search hit would 404 and create a book titled by its work key
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-16 03:30 -- Batch started: [integration-c8d4x]

**Type:** Work / Batch start
**Tasks:** integration-c8d4x - Open Library adapter — keyword search, ISBN and work lookup, cover download, an adapter-owned 1 req/s throttle with an identifying User-Agent — plus the `searchOpenLibraryBooks` / `addBookFromOpenLibrary` API that turns a search hit into a Book with its metadata cache slice filled
**Parallel:** no (1 worker — integration-c8d4x is the only ready task now that books-y9kxy is done; integration-dhctm and books-f33e2 both depend on c8d4x's Shared/Api/Composition tail-append landing first, per the orchestrator's ordering)

---

## 2026-09-16 03:29 -- Task verified and completed: books-y9kxy - Book aggregate, projection, metadata cache slice and API — the server core of the new Books BC (identity card, external ids, format, Games-shaped status, event-sourced reading-progress observations, personal rating, recommended-by), registered in every Administration registry, with MediaType.Book threaded through Shared

**Type:** Work / Task completion
**Task:** books-y9kxy - Book aggregate, projection, metadata cache slice and API — the server core of the new Books BC (identity card, external ids, format, Games-shaped status, event-sourced reading-progress observations, personal rating, recommended-by), registered in every Administration registry, with MediaType.Book threaded through Shared
**Summary:** Built the Book aggregate (Books.fs), BookProjection (book_list/book_detail/book_progress), the book_metadata_cache slice, every Administration registry entry (incl. handledEventTypesByBoundedContext with a registry-completeness guard), and the full Remoting API for books plus a fourth content-blocks method family, threading MediaType.Book through Shared and the client's search/navigation with zero incomplete-match warnings. Verifier iterations 1–2 added the finished_at-default test, the status event in the drift-zero rebuild, the README Status bullet correction, and the Health-tab unknown-event registration.
**Duration:** 1h14m
**Verification:** PASS (iteration 3)
**Files changed:** 21
**Tests added:** 36
**ADRs written:** none

---

## 2026-09-16 03:15 -- Verification failed: books-y9kxy - Book aggregate, projection, metadata cache slice and API — the server core of the new Books BC

**Type:** Work / Verification failure
**Task:** books-y9kxy - Book aggregate, projection, metadata cache slice and API — the server core of the new Books BC
**Iteration:** 2 of 3
**Reasons:** Administration.handledEventTypesByBoundedContext has no Books entry, so the Health tab's unknown-event report would list every Book event type as unhandled (criterion 4); the iteration-1 findings are closed
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-16 03:02 -- Verification failed: books-y9kxy - Book aggregate, projection, metadata cache slice and API — the server core of the new Books BC

**Type:** Work / Verification failure
**Task:** books-y9kxy - Book aggregate, projection, metadata cache slice and API — the server core of the new Books BC
**Iteration:** 1 of 3
**Reasons:** no test for the projection's finished_at default when effectiveOn is None, the drift-zero rebuild test omits the Book_status_changed event the criterion names, README "Status" bullet still says any non-InFocus status promotes (aggregate excludes Finished)
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-16 02:16 -- Batch started: [books-y9kxy]

**Type:** Work / Batch start
**Tasks:** books-y9kxy - Book aggregate, projection, metadata cache slice and API — the server core of the new Books BC (identity card, external ids, format, Games-shaped status, event-sourced reading-progress observations, personal rating, recommended-by), registered in every Administration registry, with MediaType.Book threaded through Shared
**Parallel:** no (1 worker — books-y9kxy is the only ready task; the other eight Books tasks all depend on it, directly or transitively)

---

## 2026-09-16 02:15 -- Modeling / Refined: Books integration task set (9 todo tasks) — orchestrator pass before work

**Type:** Modeling / Refine
**BC:** books, integration, intelligence
**Status after:** todo (all nine unchanged)
**Summary:** Orchestrator (tactical-modeler + architect) refined books-y9kxy, integration-c8d4x, integration-dhctm, integration-jjvg2, integration-wmqn3, integration-y2ak4, books-g7g1j, books-f33e2, intelligence-dnv2y in place against the actual code. Found and fixed: a guaranteed Router.fs duplicate-DU-case collision (g7g1j now depends on f33e2, which owns the route); a wrong ContentBlocks "owner key" assumption (no such key exists — a fourth parallel IMediathecaApi method family, as Series/Games do); JournalEditor is game-specific (skipped for books); tail-append collisions in Shared/Api/Composition resolved by ordering (dhctm depends on c8d4x; wmqn3 depends on dhctm; jjvg2 depends on wmqn3); decide rules sharpened (percent outside 0–100 refused not clamped, per-source same-percent no-op, observation removal never reverts status, duplicate-kind external ids refused on add); derived percents floor, never round-half-up, in both syncs; Started status items never emit. Known limitations recorded (removed books resurface under a new slug on the next sync; ContentBlocks streams are bare-slug-keyed across media types).
**ADRs written:** 0077 (Book status changes carry an effective-on date; amends 0076 §5) — written by modeling from the orchestrator's folded text so every worker sees it on disk.
**Dispatch order:** y9kxy → c8d4x → dhctm ∥ f33e2 → wmqn3 ∥ g7g1j ∥ dnv2y → jjvg2 ∥ y2ak4.

---

## 2026-09-16 01:55 -- Modeling / Captured: curation-cyxbc - Books in catalogs — a catalog entry can reference a book (RoutePrefix "books", cover as poster), with `getCatalogsForBook` / add-to-catalog on the book detail page and books in the catalog detail list, the same conformist treatment catalogs give movies, series and games

**Type:** Modeling / Capture
**BC:** curation
**Filed to:** backlog
**Summary:** Books as catalog entries (RoutePrefix books, getCatalogsForBook, Catalogs card on the book page). Backlog: needs the CatalogEntryDto key shape confirmed before promotion.

---

## 2026-09-16 01:55 -- Modeling / Captured: journal-k52j1 - Reading activity in the Journal — fold `book_progress` observation days and `Book_status_changed Finished` into the cross-media activity timeline, "Recently Read" list and monthly breakdown alongside watch sessions, episodes and play sessions

**Type:** Modeling / Capture
**BC:** journal
**Filed to:** backlog
**Summary:** Fold reading days and book finishes into the Journal's recent-activity list, monthly breakdown and cross-media stats. Backlog: needs a decision on entry granularity and rail placement.

---

## 2026-09-16 01:55 -- Modeling / Captured: intelligence-dnv2y - Dashboard Books tab and All-tab "Reading" rail — the All tab's "Books coming soon" placeholder becomes a Currently Reading card (In Focus books with progress bars and source badges, finished books lingering 7 days marked "Finished"), plus a Books tab with Currently Reading, Recently Finished, Recently Added and a reading-stats block, and reading days on the activity heatmap

**Type:** Modeling / Capture
**BC:** intelligence
**Filed to:** todo
**Summary:** Dashboard Books tab and All-tab Reading rail replacing the Books coming soon placeholder: In Focus books with progress bars, 7-day finished linger (b1nz5 pattern), Recently Finished / Recently Added, reading stats, reading days on the heatmap, expand-in-place with FLIP keys.

---

## 2026-09-16 01:55 -- Modeling / Captured: books-f33e2 - Book detail page at /books/{slug} mirroring the movie detail page — cover hero with title/authors/year/format, a reading-progress bar with source badge and a manual "update progress" control (page or percent), the Games-shaped status control, personal rating, description/narrators/series/length from the cache, external links, recommended-by friends, progress history, content blocks, event history and remove

**Type:** Modeling / Capture
**BC:** books
**Filed to:** todo
**Summary:** Book detail page at /books/{slug} mirroring MovieDetail: cover hero, progress bar with source badge and a paper-overlay manual update-progress control, Games-shaped status control, rating, cache-fed details, external links, recommended-by, progress history, content blocks, event history, remove; e2e for the 100 % -> Finished rule.

---

## 2026-09-16 01:55 -- Modeling / Captured: books-g7g1j - Search modal Books tab — Open Library (default on) and Audible (default on, no credential needed) as selectable sources with source badges on a merged cover grid, the existing duplicate-prompt flow for import, library books in the Library tab, and navigation to the new book detail route

**Type:** Modeling / Capture
**BC:** books
**Filed to:** todo
**Summary:** Search modal Books tab with Open Library and Audible source toggles (games-k3vps template), merged cover grid with source badges, the existing duplicate-prompt flow, books in the Library tab, and the /books/{slug} route case.

---

## 2026-09-16 01:55 -- Modeling / Captured: integration-y2ak4 - Goodreads reading progress from the public user-status feed — parse "is on page N of M of Title" / "is N% done with Title" / "finished reading" items from `user_status/list/{id}?format=rss`, join them to currently-reading books by normalized title, and emit `Observe_reading_progress` (source Goodreads) as part of the shelf sync, idempotent across runs

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** Goodreads reading progress from the public user-status RSS feed: parse page-N-of-M / N%-done / finished items, join by normalized title to currently-reading books, emit Observe_reading_progress (source Goodreads) inside the shelf sync, idempotent via a persisted last-status marker. Originally a spike; the review gate verified the feed live, so captured as a feature.

---

## 2026-09-16 01:55 -- Modeling / Captured: integration-wmqn3 - Goodreads adapter, Settings card and daily shelf sync — the user's public Goodreads user id (no key exists, no cookie ever, ADR-0075) drives a sync of the currently-reading / read / to-read shelf feeds into book statuses, ratings and finished dates, importing unknown currently-reading books through Open Library by ISBN

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** Goodreads adapter, Settings card (user id, not a key — no API exists; no cookie ever, ADR-0075) and a daily shelf sync of currently-reading / read / to-read feeds into statuses, ratings and finished dates, importing unknown currently-reading books via Open Library by ISBN.

---

## 2026-09-16 01:55 -- Modeling / Captured: integration-jjvg2 - Audible library import and daily listening-progress sync — "Import Audible library" creates a Book per library title (matched by ASIN) and a scheduled "Audible progress sync" job reads `/1.0/library` `percent_complete`/`is_finished` into `Observe_reading_progress` commands, with the run recorded as a job run and a rejected auth file surfaced as a standing notice

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** Import Audible library (one Book per library title, matched by ASIN, diff-before-enrich) and a scheduled Audible progress sync job that turns /1.0/library percent_complete / is_finished into Observe_reading_progress commands, recorded as job runs; the job never creates books.

---

## 2026-09-16 01:55 -- Modeling / Captured: integration-dhctm - Audible adapter and Settings card — an imported audible-cli auth file (never a login or device registration, ADR-0074) with refresh-token → access-token minting, a "Test connection" that names the customer and marketplace, unauthenticated catalog search and product detail with Audnexus as metadata fallback, and `addBookFromAudible`

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** Audible adapter and Settings card under ADR-0074: an imported audible-cli auth file (never a login or device registration), refresh-token to access-token minting with one retry, Test connection, unauthenticated catalog search and product detail with Audnexus fallback, addBookFromAudible, and the audible auth file rejected standing notice.

---

## 2026-09-16 01:55 -- Modeling / Captured: integration-c8d4x - Open Library adapter — keyword search, ISBN and work lookup, cover download, an adapter-owned 1 req/s throttle with an identifying User-Agent — plus the `searchOpenLibraryBooks` / `addBookFromOpenLibrary` API that turns a search hit into a Book with its metadata cache slice filled

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** Open Library adapter (search.json, /isbn, /works, covers) with an identifying User-Agent and adapter-owned throttles, plus searchOpenLibraryBooks / addBookFromOpenLibrary / refreshBookFromOpenLibrary. The key-less book search and metadata source ADR-0075 picks.

---

## 2026-09-16 01:55 -- Modeling / Captured: books-y9kxy - Book aggregate, projection, metadata cache slice and API — the server core of the new Books BC (identity card, external ids, format, Games-shaped status, event-sourced reading-progress observations, personal rating, recommended-by), registered in every Administration registry, with MediaType.Book threaded through Shared

**Type:** Modeling / Capture
**BC:** books
**Filed to:** todo
**Summary:** Server core of the new Books BC: Book aggregate with identity card, external ids, format, Games-shaped status and event-sourced reading-progress observations (ADR-0076), BookProjection with book_list/book_detail/book_progress, book_metadata_cache slice, every Administration registry, MediaType.Book and the Remoting surface. No UI, no adapters. Filed directly to todo — decisions made in modeling, builder asleep.

---

## 2026-09-16 01:53 -- Research: Audible API surface and listening progress

**Type:** Research
**Requested by:** model
**Report:** knowledge/research/audible-api-surface-and-listening-progress-2026-09-16.md
**Review:** PASS (iteration 3) — iterations 1 and 2 failed on response_groups / image_sizes endpoint attribution (library vs catalog, then search vs detail); each fixed against the raw mkb79 docs. Iteration 1's reviewer also confirmed live that catalog search needs no credential.
**Summary:**
- No official Audible API. Catalog search (`/1.0/catalog/products?keywords=`) and product detail (`/1.0/catalog/products/{asin}`, includes `series`) work unauthenticated on `api.audible.com` and `api.audible.de`; `/1.0/library` (`percent_complete`, `is_finished`, `listening_status`) returns 403 without auth.
- The only route to a library credential is Amazon OAuth + `POST /auth/register` device registration — even the external-browser login variant registers from the calling program. A user-run `audible-cli quickstart` auth file carries `refresh_token`, `adp_token`, `device_private_key`, `locale_code`, `customer_info`; `POST https://api.amazon.<tld>/auth/token` (five form fields, no grant_type) mints 60-minute access tokens from it without any login.
- Audnexus (`api.audnex.us/books/{asin}`) is a live, key-less metadata fallback (cover, narrators, series, description, runtime; no title search; 100 req/min); its maintainer points new work at AudiobookDB but keeps it online.
**Unverified (labelled):** refresh-token lifetime; absence of ban reports is absence of evidence; whether the `x-main` cookie scrape exposes progress; audible-cli export column list.

---

## 2026-09-16 01:52 -- Research: Goodreads reading progress and book metadata sources

**Type:** Research
**Requested by:** model
**Report:** knowledge/research/goodreads-reading-progress-and-book-metadata-sources-2026-09-16.md
**Review:** PASS (iteration 2) — iteration 1 FAIL overturned the report's central negative (the reviewer found the public `user_status/list/{id}?format=rss` feed carries numeric progress); researcher re-verified live and corrected in place
**Summary:**
- The Goodreads developer API is dead (no keys since 2020-12-08, no successor) — the setting a Goodreads integration needs is the user id, not a key.
- Public, key-free, cookie-free RSS feeds still work for a public profile: the shelf feed (`review/list_rss/{id}?shelf=…`, 100-item cap, book id/ISBN/cover/ratings/dates, no progress) and the user-status feed (`user_status/list/{id}?format=rss`, paginated, "is on page N of M of Title" / "N% done with Title" / "is finished with Title" as text, no book id — title-only join).
- Open Library (key-less, ISBN endpoints, covers host, `identifiers.goodreads`, 1–3 req/s by User-Agent) is the fit for search/metadata; Google Books requires a key; Hardcover is the token-based fallback with page progress; StoryGraph has no API.
**Unverified (labelled):** ISBNdb pricing tiers; Hardcover's exact GraphQL shape and limits; Google Books quota figures.

---

## 2026-09-14 16:13 -- Work session ended

**Type:** Work / Session end
**Duration:** 31m (first "Batch started" 15:42 → 16:13)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Lost-result re-dispatches:** 0
**Lost-result escalations:** 0
**Dispatches:** intelligence-b1nz5: 1
**Commits:** 3 (batch start, task integration, this entry)
**Vision-conformance:** none — batch aligns with vision. The one task extends the finished-series 7-day linger to movies and games on the All tab, serving "Unified Dashboard" / "Remaining v1 Work" and the "In Focus" core concept (a finished item visibly leaves the queue instead of vanishing); it touches no "Out of Scope (v1)" item. vision.md still has no "What success looks like"/"Non-goals" headings — `extractVisionSections` returns two empty lists, so this judgement was made against "Unified Dashboard"/"Remaining v1 Work"/"Out of Scope (v1)"/"Design Principles", as the prior four sessions also did.
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task) — `type: feature`, all nine touched files product surfaces under `src/` and `tests/`.
**Carry-over:** none — working tree clean, no registered worktrees remain; `.worktrees/` removed after the one stranded RESULT sidecar (`intelligence-b1nz5.iter-1.md`, its worktree already torn down) was swept.

**Result source (intelligence-b1nz5, ADR-0080 §6):** sidecar · layout both+sentinel · sidecar present — the first task in this project whose worker wrote the sidecar; `selectResultSource` picked it first-try, no repairs.

**Session-start churn note:** 0 recognized machine-shape commits, 0 human commits since the 2026-09-12 20:46 boundary — all three commits in the window (`8c203b6` session-end bookkeeping, `ddd045e` capture, `b637fd2` refine) carry a `[<task-id>]` trailer. Nothing flagged; `whats-next.md` not written.

**Verification history:** intelligence-b1nz5 PASS iteration 1. The verifier re-ran all three suites from the worktree (build exit 0 with only the pre-existing FS0020; Expecto 786/0, up from 769; Vitest 62 / 10 files, up from 61), walked every non-[human-eye] criterion to a named Expecto case in `tests/Server.Tests/DashboardLingerTests.fs`, confirmed the Movies tab and the `MoviesToWatchQuery` card still call the untouched strict query while only the All-tab call sites moved to `getAllTabMoviesToWatch`, and checked that `retired_at` on both paths is `DateTimeOffset.UtcNow.ToString("o")` (EventStore.appendToStream vs the handler), so text comparison against `date('now','-7 days')` is sound. FLIP keys untouched (ADR-0073). No ADR required: the boot-time idempotent backfill follows ADR-0056's automate-at-boot branch and the event-derived column follows the `prior_play_time`/ADR-0044 precedent. README delta on the intelligence `Linger window` bullet disposed `applied` (through the LF-normalise/CRLF-restore wrapper; the upstream `lib/readme-delta.mjs` CRLF bug is still open). The worker found one thing the task didn't foresee: `Projection.replayIntoShadow` (ADR-0031) calls the same `Init` against a shadow connection without an `events` table, so the backfill is wrapped in the same `try/with` idiom the other migrations use.

**Builder checks pending (the one [human-eye] criterion on intelligence-b1nz5):** on the All tab, a movie watched in the last 7 days shows a green "Watched" pill top-left (replacing the In Focus crosshair and the Jellyfin play button) and a game retired in the last 7 days shows a green "Retired" pill — both should read as "done" and sit naturally with the finished series card's green treatment. Also worth a glance after deploy: the `retired_at` backfill runs once at startup and any game retired in the 7 days before the deploy will appear on the Games rail immediately — intended, per the task.

**Harness notes:** the homedir plugin cache `0.9.5/lib/` is complete this session, so every verb ran from it directly (`node <cache>/0.9.5/lib/task-lifecycle-cli.mjs <verb>`), no local-checkout fallback. Two new gotchas: (1) a bash quoted heredoc written through the Bash tool collapses `\\` to `\` inside the file — the scoped-commit runner's cwd came out as `C:srcheimeshoff…` and `execFile('git')` failed with a bare ENOENT that looked like git missing from PATH; writing the runner via the Write tool with forward-slash paths fixed it. (2) `scoped-commit` refuses an already-staged deletion by absolute path (`pathspec did not match`) — pass the deleted `todo/` path only while its deletion is still unstaged. Same as prior sessions: JSON opts in scratchpad files, root `node_modules` junctioned into the worktree and `rmdir`'d before `git worktree remove` (main copy verified intact, 210 entries). Pre-loaded ADRs/prior art/return format were handed to the worker as one assembled scratchpad file rather than pasted inline, to keep the conductor lean; the worker read it and returned in the strict shape first time.

---

## 2026-09-14 16:11 -- Task verified and completed: intelligence-b1nz5 - All-tab dashboard — a watched movie stays on "Movies to Watch" and a retired game stays on "Games" for 7 days, marked finished, the same way a finished series already lingers on "Next episode"

**Type:** Work / Task completion
**Task:** intelligence-b1nz5 - All-tab dashboard — a watched movie stays on "Movies to Watch" and a retired game stays on "Games" for 7 days, marked finished, the same way a finished series already lingers on "Next episode"
**Summary:** A watched movie now lingers on the All-tab "Movies to Watch" rail for 7 days (marked "Watched", any movie — not just In Focus/Jellyfin ones — while the Movies tab's own card stays strictly unwatched-only via a new split query), and a retired game lingers on the "Games" rail for 7 days (marked "Retired") via a new event-derived `game_list.retired_at` column with an idempotent startup backfill for already-retired games — the same "just finished this" linger `SeriesProjection.getDashboardSeriesNextUp` already gives a finished series.
**Duration:** 28m
**Verification:** PASS (iteration 1)
**Files changed:** 9
**Tests added:** 18
**ADRs written:** none

---

## 2026-09-14 15:40 -- Batch started: [intelligence-b1nz5]

**Type:** Work / Batch start
**Tasks:** intelligence-b1nz5 - All-tab dashboard — a watched movie stays on "Movies to Watch" and a retired game stays on "Games" for 7 days, marked finished, the same way a finished series already lingers on "Next episode"
**Parallel:** no (1 worker — intelligence-b1nz5 is the only task in todo/ across every BC; nothing held back by the cap)

---

## 2026-09-14 15:37 -- Modeling / Refined: intelligence-b1nz5 - All-tab dashboard — a watched movie stays on "Movies to Watch" and a retired game stays on "Games" for 7 days, marked finished

**Type:** Modeling / Refine
**BC:** intelligence
**Status after:** todo
**Summary:** Builder asked that already-retired games get their empty retired_at filled from the event that retired them. Added an idempotent startup backfill in GameProjection.createTables: each Retired game with NULL retired_at takes the timestamp of its latest Game_status_changed event whose status is Retired (or legacy Completed), in the same text format the handler writes; plus an Expecto criterion covering re-retire, untouched rows, idempotence and format parity. Ships as code, never run by hand against the live DB.

---

## 2026-09-14 15:29 -- Modeling / Captured: intelligence-b1nz5 - All-tab dashboard — a watched movie stays on "Movies to Watch" and a retired game stays on "Games" for 7 days, marked finished, the same way a finished series already lingers on "Next episode"

**Type:** Modeling / Capture
**BC:** intelligence
**Filed to:** todo
**Summary:** Builder wants finished movies and retired games to linger on the All-tab dashboard like finished series already do (7 days after latest watched episode, green). Movies to Watch keeps any movie watched in the last 7 days (All tab only; Movies tab stays strict); the Games rail keeps games retired in the last 7 days via a new event-derived game_list.retired_at column; both get a finished/retired mark and sort first. Filed to todo: window, movie scope, retirement timestamp and look all decided with the builder.

---

## 2026-09-12 20:46 -- Work session ended

**Type:** Work / Session end
**Duration:** 26m (first "Batch started" 20:18 → 20:46)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** intelligence-cs2dm: 1
**Commits:** 3 (batch start, task integration, this entry)
**Vision-conformance:** none — batch aligns with vision. The one task fixes a remount defect on dashboard card expand/collapse the builder reported on the running app, serving "Unified Dashboard" / "Remaining v1 Work" and the "Intent-driven" design principle; it touches no "Out of Scope (v1)" item. vision.md still has no "What success looks like"/"Non-goals" headings — `extractVisionSections` returns two empty lists, so this judgement was made against "Unified Dashboard"/"Remaining v1 Work"/"Out of Scope (v1)"/"Design Principles", as the prior three sessions also did.
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task) — `type: bug`, both touched files product surfaces (`src/Client/Pages/Dashboard/Views.fs`, `tests/e2e/dashboard-card-collapse-persists.spec.ts`).
**Carry-over:** none — working tree clean, no registered worktrees remain. `.worktrees/` held regenerated .NET `obj/` residue (3 files each) under `design-system-btmdx`, `intelligence-m09d4` and `intelligence-cs2dm` — not registered worktrees, no source, recreated after earlier sessions' teardown (most likely Ionide in VS Code re-restoring the removed worktrees' `Server.fsproj`); deleted as build residue and `.worktrees/` removed.

**Session-start churn note:** 0 recognized machine-shape commits, 0 human commits since the 2026-09-12 19:49 boundary — both commits in the window (`cf88717` session-end bookkeeping, `50c1140` the cs2dm capture) carry a `[<task-id>]` trailer. Nothing flagged; `whats-next.md` not written.

**Verification history:** intelligence-cs2dm PASS iteration 1. The verifier re-ran all three suites from the worktree (build exit 0 with only the pre-existing FS0020; Expecto 769/0; Vitest 61 / 10 files) and also ran the worker's new Playwright spec itself (1 passed, cold-started against an isolated temp `DATA_DIR`, no live DB touched). It confirmed structurally that `prop.ref setContainerRef` still sits on the root of every `[data-flip-key]` in both states and that `#dashboard-expanded-card` remains a sibling of the hidden clone rather than an ancestor — the class of defect that failed intelligence-m09d4's iteration 1 is not reintroduced. README delta on the intelligence `Card grow` bullet disposed `applied` (through the LF-normalise/CRLF-restore wrapper; the upstream `lib/readme-delta.mjs` CRLF bug is still open). The worker could not reproduce symptom 2's exact Movies-tab artifact (no TMDB API key in the sandbox to seed movies; with empty cards the index-remap happens to line up correctly) and confirmed the same root mechanism hermetically on the Games tab instead.

**Builder checks pending (the three [human-eye] criteria on intelligence-cs2dm):** collapsing any dashboard card — the cards reappear in place with no fade-in-up entrance, on the All tab and the Movies tab; Movies tab — expand Recently Watched, let it finish, collapse: Recently Added shows only its own content and both cards are normal collapsed height (and reversed); rapid expand/collapse toggling leaves no stale content, height, or stuck transform. The verifier flagged one residual layout risk worth a glance during these: the collapsed-state outer container changed from `flex flex-col gap-4` to `grid grid-cols-1` (flex-col moved one level down into the keyed wrapper), so horizontal poster rails now sit inside a grid item — collapsed-state rail width should be eyeballed.

**Harness notes:** same as prior sessions — verbs invoked against the local source install at `C:\src\heimeshoff\agentic\agentheim\lib\`; all JSON opts written to scratchpad files; root `node_modules` junctioned into the worktree and removed via `rmdir` before `git worktree remove`, main copy verified intact. Two new notes: (1) the verifier flagged that the worker verified TDD red/green with a bare `git stash` on `Views.fs` — the stash stack is shared across worktrees, so a temporary WIP commit is the safer technique; nothing was lost here. (2) `references/worker-return-format.md` gained an ADR-0080 sidecar-write requirement upstream mid-session; this session's worker prompt predated it and returned in-transcript normally.

---

## 2026-09-12 20:45 -- Task verified and completed: intelligence-cs2dm - Collapsing a dashboard card remounts every collapsed card (fade-in-up replays, and the grown surface's DOM node is repurposed into a sibling card) — give `growingTabArea`'s two render branches stable keys so the collapsed subtree really stays mounted across expand/collapse (ADR-0073 §3/§4)

**Type:** Work / Task completion
**Task:** intelligence-cs2dm - Collapsing a dashboard card remounts every collapsed card (fade-in-up replays, and the grown surface's DOM node is repurposed into a sibling card) — give `growingTabArea`'s two render branches stable keys so the collapsed subtree really stays mounted across expand/collapse (ADR-0073 §3/§4)
**Summary:** growingTabArea now renders one keyed structure in both expand states — a stable prop.key "content" wrapper (always mounted, only its visibility/placement classes change) and a stable prop.key "surface" sibling (mounted only when a card is grown) — so React mounts/unmounts the surface on its own instead of reconciling the two shapes by index, which used to remount every collapsed card on each expand/collapse and could repurpose the surface's DOM node as a sibling card
**Duration:** 25m
**Verification:** PASS (iteration 1)
**Files changed:** 2
**Tests added:** 1
**ADRs written:** none

---

## 2026-09-12 20:17 -- Batch started: [intelligence-cs2dm]

**Type:** Work / Batch start
**Tasks:** intelligence-cs2dm - Collapsing a dashboard card remounts every collapsed card (fade-in-up replays, and the grown surface's DOM node is repurposed into a sibling card) — give `growingTabArea`'s two render branches stable keys so the collapsed subtree really stays mounted across expand/collapse (ADR-0073 §3/§4)
**Parallel:** no (1 worker — intelligence-cs2dm is the only task in todo/ across every BC; nothing held back by the cap)

---

## 2026-09-12 20:12 -- Modeling / Captured: intelligence-cs2dm - Collapsing a dashboard card remounts every collapsed card (fade-in-up replays, and the grown surface's DOM node is repurposed into a sibling card) — give `growingTabArea`'s two render branches stable keys so the collapsed subtree really stays mounted across expand/collapse (ADR-0073 §3/§4)

**Type:** Modeling / Capture
**BC:** intelligence
**Filed to:** todo
**Summary:** Two builder-reported symptoms after design-system-btmdx — collapse still fades the initial items, and on the Movies tab collapsing Recently Watched leaves Recently Added showing Recently Watched's large tiles with its own content below — share one root cause: growingTabArea's two render branches (flat list vs invisible-wrapper + surface) are unkeyed, so React reconciles them by index and remounts every collapsed card on each expand and collapse (replaying chromeClass's animate-fade-in-up) and repurposes the surface node as a sibling card. Fix: stable prop.key on the always-present content wrapper and on the surface, so the collapsed subtree really stays mounted as ADR-0073 §3/§4 already describe. Filed straight to todo: root cause read from code, criteria concrete.

---

## 2026-09-12 19:49 -- Work session ended

**Type:** Work / Session end
**Duration:** 23m (first "Batch started" 19:29 → 19:52)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** design-system-btmdx: 1
**Commits:** 3 (batch start, task integration, this entry)
**Vision-conformance:** none — batch aligns with vision. The one task removes a fade the builder rejected on the running dashboard card grow, serving "Remaining v1 Work → Unified Dashboard" and the "Intent-driven" design principle; it touches no "Out of Scope (v1)" item. vision.md still has no "What success looks like"/"Non-goals" headings — `extractVisionSections` returns two empty lists, so this judgement was made against "Remaining v1 Work"/"Out of Scope (v1)"/"Design Principles", as the 2026-09-10 and 2026-09-12 18:22 sessions also did.
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task) — `type: bug`, both touched files product surfaces under `src/Client/`.
**Carry-over:** none — working tree clean, no registered worktrees remain, `.worktrees/` removed.

**Session-start churn note:** 0 recognized machine-shape commits, 0 human commits since the 2026-09-12 18:22 boundary — both commits in the window (`161bfad` session-end bookkeeping, `09d8a0b` the btmdx capture) carry a `[<task-id>]` trailer. Nothing flagged; `whats-next.md` not written.

**Verification history:** design-system-btmdx PASS iteration 1. The verifier independently confirmed the two judgement calls the worker made beyond the spec's letter: (1) the "no `FadeIn` under `src/Client/`" criterion is met in intent — the only surviving matches are the pre-existing, unrelated `DesignSystem.animateFadeIn`/`animateFadeInUp` Tailwind class tokens, present unchanged on the batch-start commit; (2) `src/Client/Pages/StyleGuide/Views.fs` was correctly left untouched — the "Grow Transition" caption never claimed size-changed items fade. README delta on the design-system `Motion primitive` bullet disposed `applied` (through the LF-normalise/CRLF-restore wrapper noted last session; the upstream `lib/readme-delta.mjs` CRLF bug is still open).

**Builder checks pending (the two [human-eye] criteria on design-system-btmdx):** expanding and collapsing a dashboard card — every item present in both views only moves, no item fades in or out at either end, on a poster rail (Movies to Watch), a list card that re-flows into tiles (Recently Finished), and a games card; and the StyleGuide "Grow Transition" specimen's four tiles travel without fading.

**Harness notes:** same three as the 18:22 entry, unchanged — verbs invoked against the local source install at `C:\src\heimeshoff\agentic\agentheim\lib\` (cached 0.9.2/0.9.3 unusable); all JSON opts written to scratchpad files; root `node_modules` junctioned into the worktree and removed via `rmdir` before `git worktree remove`, main copy verified intact. One new note: hand-composing a `scoped-commit` path list inside a bash-quoted `node -e` string stripped every backslash from the Windows paths (`git add` refused them as outside the repository) — building the list from a small `.mjs` script taking the paths as argv worked first time.

---

## 2026-09-12 19:48 -- Task verified and completed: design-system-btmdx - Surviving FLIP items must never fade — drop `FadeIn` from `Motion.fs` so an item present in both the collapsed and expanded view only ever translates (ADR-0073 §1 amended)

**Type:** Work / Task completion
**Task:** design-system-btmdx - Surviving FLIP items must never fade — drop `FadeIn` from `Motion.fs` so an item present in both the collapsed and expanded view only ever translates (ADR-0073 §1 amended)
**Summary:** Dropped `FadeIn` from the FLIP motion primitive — `FlipMove` is now `{ Key; Dx; Dy }`, `Flip.play` emits translate-only WAAPI keyframes unconditionally, and `Flip.plan` drops a pure resize with no position delta as a sub-threshold move; a surviving item only ever translates (ADR-0073 §1/§9, already amended)
**Duration:** 15m
**Verification:** PASS (iteration 1)
**Files changed:** 2
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-12 19:31 -- Batch started: [design-system-btmdx]

**Type:** Work / Batch start
**Tasks:** design-system-btmdx - Surviving FLIP items must never fade — drop `FadeIn` from `Motion.fs` so an item present in both the collapsed and expanded view only ever translates (ADR-0073 §1 amended)
**Parallel:** no (1 worker — design-system-btmdx is the only task in todo/ across every BC; nothing held back by the cap)

---

## 2026-09-12 19:23 -- Modeling / Captured: design-system-btmdx - Surviving FLIP items must never fade — drop `FadeIn` from `Motion.fs` so an item present in both the collapsed and expanded view only ever translates (ADR-0073 §1 amended)

**Type:** Modeling / Capture
**BC:** design-system
**Filed to:** todo
**Summary:** Surviving FLIP items must never fade. Flip.plan sets FadeIn on any size change and Flip.play layers opacity 0->1 on those items, but plan only ever returns keys present in BOTH snapshots — so the fade's only audience is the surviving items, which should read as one continuous motion. Drop FadeIn from FlipMove and make Flip.play translate-only unconditionally; the threshold carve-out for size-only changes goes with it. ADR-0073 §1 and §9 amended in place as part of this capture. Filed straight to todo: decision settled, criteria concrete.

---

## 2026-09-12 18:22 -- Work session ended

**Type:** Work / Session end
**Duration:** 1h32m (first "Batch started" 16:51 → 18:23)
**Completed:** 2 (first-try PASS: 1, re-dispatched: 1, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** design-system-m2v88: 1, intelligence-m09d4: 2
**Commits:** 5 (2 batch start, 2 task integration, this entry)
**Vision-conformance:** none — batch aligns with vision. Both tasks serve "Remaining v1 Work → Unified Dashboard" ("individual tabs will grow over time with more stats and intelligence") and the "Intent-driven" design principle; neither touches an "Out of Scope (v1)" item, and the admin-console boundary clause's tie-break (media experience wins) is not in play since this session was entirely media experience. vision.md still has no "What success looks like"/"Non-goals" headings — `extractVisionSections` returns two empty lists, so this judgement was made against "Remaining v1 Work"/"Out of Scope (v1)"/"Design Principles", as the 2026-09-10 session also did. The stale "Trakt.tv / Jellyfin sync (v2)" Out-of-Scope line remains a vision-text staleness, not a drift signal.
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (2 tasks) — both `type: feature`, all touched files product surfaces under `src/Client/`.
**Carry-over:** none — working tree clean, no registered worktrees remain, `.worktrees/` removed.

**Session-start churn note:** 0 recognized machine-shape commits, 3 human commits since the 2026-09-10 20:07 boundary. `74e1ab8` (expandable dashboard cards) is the surface both tasks build on and was already re-grounded by the 2026-09-12 16:45 modeling pass; `0a343bb` (qBittorrent 5.x login contract, ADR-0072) is recorded as a hotfix at 2026-09-11 09:50; `1dfb0b5` is the ADR-0078 two-root layout migration itself — a pure path move. Nothing needed re-alignment.

**Verification history:** design-system-m2v88 PASS iteration 1. intelligence-m09d4 FAIL iteration 1 → PASS iteration 2. The iteration-1 FAIL was a genuine catch, not a nit: `tabArea` deliberately keeps the collapsed subtree mounted `invisible`, so while a card is grown every item's `data-flip-key` exists twice in the DOM; `Motion.Flip.play` resolves its element with `querySelector`, which returns the first (hidden) match, so on expand every transform landed on an invisible clone and no item visibly travelled — the exact behaviour the task exists to replace, and the hazard ADR-0073 already names as its rejection reason (a) against the View Transitions API. The same pass also caught that the task's `## What` requirement for card-scoped flip keys had been deferred to a self-filed follow-up bug (`intelligence-fk3p9`) rather than implemented. Iteration 2 fixed both — scoping only the *play* lookup (never the snapshot, which must still span the whole container for the before→after key connection to survive the subtree swap) and threading a required `card: DashboardCard` parameter through every renderer so a missing scope is a compile error — and dropped the follow-up as fixed rather than carried.

**Builder checks pending (the six [human-eye] criteria on intelligence-m09d4 — never a worker/verifier action):** expanding a poster rail (Movies to Watch) — posters slide upward to the top of the viewport, no whole-list fade, fetched posters fill below without disturbing them; a list card re-flowing into tiles (Recently Finished, Most Watched With) — no text stretching, the tier that takes `Flip.plan`'s `FadeIn` size-changed path; collapse mirrors expand within the same ~0.5s budget; `prefers-reduced-motion: reduce` shows no travel; rapid expand/collapse toggling leaves nothing stuck. Plus design-system-m2v88's own StyleGuide "Grow Transition" specimen. The verifier flagged one asymmetry worth watching, within doctrine: the effect scrolls on expand only (ADR-0073 §6), so on collapse the document shortens and the browser may clamp `scrollTop`, and because boxes are viewport coordinates that clamp is carried into the travel.

**Harness notes:** (1) **`lib/readme-delta.mjs` silently mis-applies every delta on a CRLF file.** `SECTION_HEADER_RE = /^## (.+)$/` never matches a line ending in `\r` (JS `.` excludes line terminators; `$` without `/m` demands true end-of-string), so `findSectionLineRange` returns null for every section, `applyReadmeDelta` reports `appended-fallback`, and the bullet lands at the END of the document with the stale one left in place — a silent duplicate, not a refusal. Hit on the design-system README (CRLF); reverted and re-applied through an LF-normalise/CRLF-restore wrapper, disposition then `applied`. Suggested fix upstream: `/^## (.+?)\r?$/` or normalise inside `applyReadmeDelta`, plus a CRLF fixture. (2) The homedir→cache→semver-max bootstrap resolves to cached plugin `0.9.2`, whose `lib/` predates `scoped-commit.mjs`, `layout-migration.mjs`, `merge-conflict-ladder.mjs` and the `migrate`/`bounce`/`log`/`index-add` verbs; the `0.9.3` cache entry is a partial copy with no `lib/` at all. Every verb this session was therefore invoked against the local source install at `C:\src\heimeshoff\agentic\agentheim\lib\`. (3) Inline-JSON CLI arguments remain unusable under Git Bash — Windows backslash paths break JSON escaping and backticked identifiers are eaten by command substitution inside double quotes; all opts were written to scratchpad files and read in-process. One protocol `Reasons:` line was written with its backticked identifiers stripped by this and repaired in place. (4) Root `node_modules` junctioned into each worktree for `npm run build`/`test:client`, removed via `rmdir` before `git worktree remove`; main copy verified intact both times.

---

## 2026-09-12 18:20 -- Task verified and completed: intelligence-m09d4 - Dashboard card expand/collapse grows in place — the card surface and its already-rendered items travel to their expanded positions in ~0.5s via the design-system FLIP primitive, later-fetched items join below without disturbing them, and the 50ms scroll guess in State.fs is retired (ADR-0073)

**Type:** Work / Task completion
**Task:** intelligence-m09d4 - Dashboard card expand/collapse grows in place — the card surface and its already-rendered items travel to their expanded positions in ~0.5s via the design-system FLIP primitive, later-fetched items join below without disturbing them, and the 50ms scroll guess in State.fs is retired (ADR-0073)
**Summary:** Wired the design-system FLIP primitive into the dashboard card expand/collapse — growingTabArea snapshots on click and plays item travel plus the card-box height grow from one useLayoutEffect against the visible face, card-scoped flip keys, and the 50ms scroll guess in State.fs retired
**Duration:** 52m
**Verification:** PASS (iteration 2)
**Files changed:** 4
**Tests added:** 1
**ADRs written:** none

---

## 2026-09-12 17:57 -- Verification failed: intelligence-m09d4 - Dashboard card expand/collapse grows in place

**Type:** Work / Verification failure
**Task:** intelligence-m09d4 - Dashboard card expand/collapse grows in place
**Iteration:** 1 of 3
**Reasons:** expand animates the hidden collapsed clone, not the grown surface — `tabArea` keeps both faces mounted, so every item key appears twice and `Flip.play`'s `querySelector` resolves the first (invisible) match, so no item visibly travels on expand (collapse is unaffected, making the directions asymmetric); the `## What` requirement that flip keys be card-scoped is unimplemented and was deferred to a follow-up bug instead; secondary — the layout effect re-fires on `ExpandedItemsLoaded` and re-issues the instant scroll
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-12 17:21 -- Batch started: [intelligence-m09d4]

**Type:** Work / Batch start
**Tasks:** intelligence-m09d4 - Dashboard card expand/collapse grows in place — the card surface and its already-rendered items travel to their expanded positions in ~0.5s via the design-system FLIP primitive, later-fetched items join below without disturbing them, and the 50ms scroll guess in State.fs is retired (ADR-0073)
**Parallel:** no (1 worker — intelligence-m09d4 is the only ready task across every BC; it unblocked this session when its dependency design-system-m2v88 completed. Nothing held back by the cap)

---

## 2026-09-12 17:20 -- Task verified and completed: design-system-m2v88 - Grow / shared-element FLIP motion primitive — a new `Motion.fs` with a pure `Flip.plan`, a WAAPI `snapshot`/`play`/`growSurface` shell, `flipKey`, a reduced-motion gate, `--duration-grow` (0.5s) / `--ease-grow` tokens, and a StyleGuide specimen (ADR-0073)

**Type:** Work / Task completion
**Task:** design-system-m2v88 - Grow / shared-element FLIP motion primitive — a new `Motion.fs` with a pure `Flip.plan`, a WAAPI `snapshot`/`play`/`growSurface` shell, `flipKey`, a reduced-motion gate, `--duration-grow` (0.5s) / `--ease-grow` tokens, and a StyleGuide specimen (ADR-0073)
**Summary:** Shipped the grow/shared-element FLIP motion vocabulary — src/Client/Motion.fs (pure Flip.plan, DOM shell snapshot/play/growSurface/cancel, flipKey, prefersReducedMotion, growDurationMs/growEasing mirroring new --duration-grow/--ease-grow CSS tokens) plus a live "Grow Transition" StyleGuide specimen, per ADR-0073
**Duration:** 17m
**Verification:** PASS (iteration 1)
**Files changed:** 6
**Tests added:** 8
**ADRs written:** none

---

## 2026-09-12 16:51 -- Batch started: [design-system-m2v88]

**Type:** Work / Batch start
**Tasks:** design-system-m2v88 - Grow / shared-element FLIP motion primitive — a new `Motion.fs` with a pure `Flip.plan`, a WAAPI `snapshot`/`play`/`growSurface` shell, `flipKey`, a reduced-motion gate, `--duration-grow` (0.5s) / `--ease-grow` tokens, and a StyleGuide specimen (ADR-0073)
**Parallel:** no (1 worker — design-system-m2v88 is the only ready task across every BC; intelligence-m09d4 is in todo/ but blocked on it via depends_on and is held for the next wave, not capped out)

---

## 2026-09-12 16:45 -- Modeling / Refined: intelligence-m09d4 - Dashboard card expand/collapse grows in place

**Type:** Modeling / Refine
**BC:** intelligence (and design-system-m2v88's Box/snapshot wording)
**Status after:** todo
**Summary:** Builder ran the app expecting the captured tasks to be built; nothing had been — what they saw is 74e1ab8's `animate-fade-in-up` on the expanded surface. Their description of the intended effect (existing movies slide upward to the top of the screen, new entries fill the rest below) is now the poster-rail acceptance criterion. Consequences: the scroll-into-view becomes instant and runs before the after-snapshot; FLIP boxes are viewport coordinates (not document coordinates) so the travel carries the scroll shift; the expanded surface drops `animate-fade-in-up`. ADR-0073 amended in place (decision 1 coordinates, decision 6, new 6a) — unshipped, no worker has read it.
**Split into:** none
**ADRs written:** none (0073 amended)

---

## 2026-09-12 16:40 -- Modeling / Captured: intelligence-m09d4 - Dashboard card expand/collapse grows in place — the card surface and its already-rendered items travel to their expanded positions in ~0.5s via the design-system FLIP primitive, later-fetched items join below without disturbing them, and the 50ms scroll guess in State.fs is retired (ADR-0073)

**Type:** Modeling / Capture
**BC:** intelligence
**Filed to:** todo
**Summary:** Intelligence half of the dashboard card grow animation: wire the FLIP primitive into expand/collapse so the card surface and its already-rendered items travel to their expanded positions in ~0.5s, later-fetched items append without disturbing them, and State.fs's 50ms scroll guess is retired (ADR-0073). Depends on design-system-m2v88.

---

## 2026-09-12 16:40 -- Modeling / Captured: design-system-m2v88 - Grow / shared-element FLIP motion primitive — a new `Motion.fs` with a pure `Flip.plan`, a WAAPI `snapshot`/`play`/`growSurface` shell, `flipKey`, a reduced-motion gate, `--duration-grow` (0.5s) / `--ease-grow` tokens, and a StyleGuide specimen (ADR-0073)

**Type:** Modeling / Capture
**BC:** design-system
**Filed to:** todo
**Summary:** Design-system half of the dashboard card grow animation: a reusable key-based FLIP motion primitive (pure Flip.plan + WAAPI shell, flipKey, reduced-motion gate, --duration-grow 0.5s token, StyleGuide specimen), per ADR-0073. Filed straight to todo: technique settled, criteria concrete.

---

## 2026-09-11 09:50 -- Hotfix: qBittorrent 5.x login contract (integration)

**Type:** Hotfix / Conductor
**Trigger:** first live "Test connection" against qBittorrent 5.2.3 reported "authentication failed" while qBittorrent's log recorded `WebAPI login success` for the same request.
**Root cause:** integration-qb7tk implemented the 4.x wiki contract (HTTP 200 `Ok.`/`Fails.`, cookie `SID`); 5.x answers a good login with HTTP 204 + cookie `QBT_SID_<port>` and a bad one with HTTP 401. Additionally the shared `HttpClient`'s cookie jar replayed the session cookie on the next login. Verified against `release-5.2.3` source and a single live probe (one `invalid credentials` entry in qBittorrent's log, username `mediatheca-probe`).
**Decision:** ADR-0072 — `Session` carries the cookie name, success = 2xx + session cookie, 401/403 → `AuthFailed`, dedicated `UseCookies=false` client for qBittorrent.
**Outcome:** fix + tests, redeployed via `/deploy`. No task file (hotfix on a shipped task); ADR + README updated.

## 2026-09-10 20:07 -- Work session ended

**Type:** Work / Session end
**Duration:** 27m (first "Batch started" 19:40 → 20:07)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** integration-mqsd3: 1
**Commits:** 3 (batch start, task completion, this entry)
**Vision-conformance:** none — batch aligns with vision. The one shipped task is the UI half of "Remove local copy" (integration BC, generic): a paper-overlay dialog (ADR-0016) over integration-r4vzm's plan/execute API, client-tested per ADR-0064, reload-don't-patch after success so the projection stays the source of truth. vision.md still has no "What success looks like"/"Non-goals" headings; judged against "Remaining v1 Work"/"Out of Scope (v1)"/"Design Principles". The stale "Trakt.tv / Jellyfin sync (v2)" Out-of-Scope line remains a vision-text staleness, not a drift signal.
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task) — `type: feature`, all touched files product surfaces.
**Carry-over:** none — working tree clean, no registered worktrees remain, `.worktrees/` removed.

**Session-start churn note:** 0 recognized machine-shape commits, 0 human commits since the 2026-09-10 19:16 boundary — both commits (21564bd refine, 65da8af promote) carry the integration-mqsd3 trailer. Nothing to re-align.

**Verification history:** iteration 1 PASS — `npm run build` clean, 759 server tests (+1 in `SeriesProjectionReadsTests.fs`), 43 client tests (+14 in `LocalCopyRemovalDialog.test.fs`). Verifier audited paper-overlay conformance by hand against `design-rules.md` (the design-check Skill is not in the verifier's toolset): no backdrop-filter, no translucent fills, no colour literals. Two advisory nits, not violations: the action pill repeats the sibling "Search on IPTorrents" raw Tailwind string; per-torrent rows use `velvetCard` inside the modal (opaque, non-floating content). Task Outcome says "16 test cases", runners show 15 — immaterial.

**Builder checks pending (post-deploy, live on harbour — never a worker/verifier action):** after a successful removal the movie page shows neither "Play in Jellyfin" nor "Remove local copy" without a browser reload or a Jellyfin sync, and the series page loses "Remove local copy"; plus the three [human-eye] criteria — hit-and-run copy legible without a warning wall, pack warning visibly more prominent than the ratio flag, the outcome reads as progress not a log dump. The r4vzm builder checks (curl the plan/execute API, ssh-verify files gone, play-state preserved, `JELLYFIN_MEDIA_ROOT`/`QBITTORRENT_DOWNLOAD_ROOT` match harbour's mounts) are still outstanding from the previous session.

**Harness notes:** (1) cached plugin 0.9.2 `checkpoint` again omitted the vacated `doing/` path from its manifest — staged explicitly, git recorded the move as a rename. (2) The `claim`/`checkpoint` CLI's inline-JSON third argument fails under Git Bash with Windows backslash paths ("Bad escaped character"); worked around by writing the opts JSON to the scratchpad and reading it in-process. (3) Root `node_modules` junctioned into the worktree for `npm run build`/`test:client`, removed via `rmdir` before `git worktree remove`; main copy verified intact. (4) Board is empty across every BC; follow-ups named in the task (series "Play in Jellyfin" link, season-level and single-episode removal, hard-refuse hit-and-run mode) are uncaptured.

---

## 2026-09-10 20:04 -- Task verified and completed: integration-mqsd3 - "Remove local copy" — the action on the movie and series detail pages, with a paper-overlay confirmation dialog showing the resolved path, the case, and one acknowledged row per matched torrent (ratio, seeding time, hit-and-run flag, pack warning), then the step-by-step outcome; UI over integration-r4vzm's plan/execute API

**Type:** Work / Task completion
**Task:** integration-mqsd3 - "Remove local copy" — the action on the movie and series detail pages, with a paper-overlay confirmation dialog showing the resolved path, the case, and one acknowledged row per matched torrent (ratio, seeding time, hit-and-run flag, pack warning), then the step-by-step outcome; UI over integration-r4vzm's plan/execute API
**Summary:** Shipped the "Remove local copy" button and paper-overlay dialog on the movie and series detail pages — a shared LocalCopyRemovalDialog phase machine (Planning/PlanFailed/Confirming/Removing/Finished) over integration-r4vzm's plan/execute API with pure acknowledgedHashes/canRemove/outcomeRows seams, plus SeriesDetail.JellyfinId populated by SeriesProjection.getBySlug
**Duration:** 24m
**Verification:** PASS (iteration 1)
**Files changed:** 13
**Tests added:** 15
**ADRs written:** none

---

## 2026-09-10 19:39 -- Batch started: [integration-mqsd3]

**Type:** Work / Batch start
**Tasks:** integration-mqsd3 - "Remove local copy" — the action on the movie and series detail pages, with a paper-overlay confirmation dialog showing the resolved path, the case, and one acknowledged row per matched torrent (ratio, seeding time, hit-and-run flag, pack warning), then the step-by-step outcome; UI over integration-r4vzm's plan/execute API
**Parallel:** no (1 worker — integration-mqsd3 is the only ready task across every BC; nothing held back)

---

## 2026-09-10 19:38 -- Modeling / Promoted: integration-mqsd3 - "Remove local copy" — the action on the movie and series detail pages, with a paper-overlay confirmation dialog showing the resolved path, the case, and one acknowledged row per matched torrent (ratio, seeding time, hit-and-run flag, pack warning), then the step-by-step outcome; UI over integration-r4vzm's plan/execute API

**Type:** Modeling / Promote
**BC:** integration
**From → To:** backlog → todo

---

## 2026-09-10 19:38 -- Modeling / Refined: integration-mqsd3 - "Remove local copy" UI (second pass, code-grounded after integration-r4vzm shipped)

**Type:** Modeling / Refine
**BC:** integration
**Status after:** todo (promoted in the same session — see the Promoted entry above)
**Summary:** Checked every client seam against the code as it stands after integration-r4vzm: the two `IMediathecaApi` members and their wire types in `Shared.fs`, the movie page's action row and its existing "Remove movie" confirm, the series page's action row and model, `ModalPanel`/`DesignSystem.modalPanel`, the `*.test.fs` harness and `Client.fsproj` test block. Two corrections: (1) `Shared.SeriesDetail` carries no `JellyfinId` and the series page never loads the Jellyfin server URL, so the series entry point needs one small server addition — the DTO field, populated in `SeriesProjection.getBySlug` via r4vzm's `JellyfinStore.getSeriesJellyfinId`, mirroring `MovieProjection`; the task is no longer "pure client work". (2) No client test inspects an Elmish `Cmd`, and the tests' `Unchecked.defaultof<IMediathecaApi>` is `null` in Fable, so the dialog is specified as a shared `Components/LocalCopyRemovalDialog.fs` phase machine (`Planning | PlanFailed | Confirming of plan * ticked | Removing of acknowledged | Finished of outcome`) whose `update` takes a plain effects record, with pure `acknowledgedHashes`/`canRemove` seams — every criterion is now assertable on the model. Wire shapes corrected to what shipped (`removeLocalCopy` takes a tuple, `SeedingTimeDays`, `AlreadyGoneInJellyfin` with an empty path, the sync-in-progress refusal is an outcome not an exception). Live-on-harbour criterion marked builder-run after deploy. Orchestrator not re-dispatched — the design decisions were settled in the first pass (r4vzm Notes, ADR-0071); this pass verified seams against code. Readiness gate passed: dependencies design-system-001 and integration-r4vzm are both done.
**Split into:** none
**ADRs written:** none

---

## 2026-09-10 19:16 -- Work session ended

**Type:** Work / Session end
**Duration:** 33m (first "Batch started" 18:43 → 19:16)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** integration-r4vzm: 1
**Commits:** 3 (batch start, task completion, this entry)
**Vision-conformance:** none — batch aligns with vision. The one shipped task is the server-side half of "Remove local copy" (integration BC, generic): projection-only cache invalidation per ADR-0071, the item's play state preserved first through the existing `Record_watch_session` / `Mark_episode_watched` paths (Replayable principle honored, no new event), no UI. vision.md still has no "What success looks like"/"Non-goals" headings; judged against "Remaining v1 Work"/"Out of Scope (v1)"/"Design Principles". The stale "Trakt.tv / Jellyfin sync (v2)" Out-of-Scope line remains a vision-text staleness, not a drift signal.
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task) — `type: feature`, all touched files product surfaces.
**Carry-over:** none — working tree clean, no registered worktrees remain, `.worktrees/` removed.

**Session-start churn note:** 0 recognized machine-shape commits, 0 human commits since the 2026-09-10 18:14 boundary — both commits (ddf508e refine, 0266284 promote) carry the integration-r4vzm trailer. Nothing to re-align.

**Verification history:** iteration 1 PASS — 758 tests (+60 across `LocalCopyRemovalTests.fs`, `JellyfinItemTests.fs`, `JellyfinStoreTests.fs`, `JellyfinImportTests.fs`), `npm run build` clean, the six pinned `JellyfinReauthTests.fs` untouched, no new event case in Movies/Series, mount roots read in `Composition.fs` via env and not seeded into SettingsStore.

**Builder checks pending (post-deploy, live on harbour — never a worker/verifier action):** the two `curl` criteria against `planLocalCopyRemoval` / `removeLocalCopy` (movie → Jellyfin 404, hash gone from `torrents/info`, no `jellyfin_movie` row; series → same plus no `jellyfin_series`/`jellyfin_episode` rows), the ssh check that the files are gone from `/mnt/media/files` [human-eye], and the play-state-preserved check with a movie marked played right before removal. `JELLYFIN_MEDIA_ROOT` / `QBITTORRENT_DOWNLOAD_ROOT` env vars default to `/media` / `/downloads` — confirm they match harbour's mounts before the first live removal.

**Harness notes:** (1) cached plugin 0.9.2 `checkpoint` again omitted the vacated `doing/` path from its manifest — staged explicitly, git recorded the move as a rename. (2) Root `node_modules` junctioned into the worktree for `npm run build`, removed via `rmdir` before `git worktree remove`; main copy verified intact. (3) Board is empty; integration-mqsd3 (the detail-page action + confirmation dialog) sits in backlog blocked on this task, now unblocked for promotion. (4) vision.md has no "## Open questions" section, so the vacuum guard had nothing to surface.

---

## 2026-09-10 19:13 -- Task verified and completed: integration-r4vzm - Local copy removal, server side — a plan-then-execute flow (no UI) that imports the item's Jellyfin play state, deletes the acknowledged torrents with files from qBittorrent, DELETEs the Jellyfin item, verifies both gone, then clears the Jellyfin ids; pure `LocalCopyRemoval.fs` seams, Jellyfin DELETE support, per-item `JellyfinStore` clears (ADR-0071)

**Type:** Work / Task completion
**Task:** integration-r4vzm - Local copy removal, server side — a plan-then-execute flow (no UI) that imports the item's Jellyfin play state, deletes the acknowledged torrents with files from qBittorrent, DELETEs the Jellyfin item, verifies both gone, then clears the Jellyfin ids; pure `LocalCopyRemoval.fs` seams, Jellyfin DELETE support, per-item `JellyfinStore` clears (ADR-0071)
**Summary:** Shipped the server-side Remove local copy flow: planLocalCopyRemoval/removeLocalCopy API members over a pure LocalCopyRemoval.fs (mount-path mapping, deletion scope, torrent matching, seed-risk, plan/execute orchestrators), Jellyfin GET/DELETE /Items/{id} on withReauthRetry, per-item JellyfinStore clears, and the extracted JellyfinImport.syncMovieWatchHistory seam; no UI (integration-mqsd3)
**Duration:** 29m
**Verification:** PASS (iteration 1)
**Files changed:** 24
**Tests added:** 60
**ADRs written:** none

---

## 2026-09-10 18:43 -- Batch started: [integration-r4vzm]

**Type:** Work / Batch start
**Tasks:** integration-r4vzm - Local copy removal, server side — a plan-then-execute flow (no UI) that imports the item's Jellyfin play state, deletes the acknowledged torrents with files from qBittorrent, DELETEs the Jellyfin item, verifies both gone, then clears the Jellyfin ids; pure `LocalCopyRemoval.fs` seams, Jellyfin DELETE support, per-item `JellyfinStore` clears (ADR-0071)
**Parallel:** no (1 worker — integration-r4vzm is the only ready task across every BC; nothing held back)

---

## 2026-09-10 18:33 -- Modeling / Promoted: integration-r4vzm - Local copy removal, server side — a plan-then-execute flow (no UI) that imports the item's Jellyfin play state, deletes the acknowledged torrents with files from qBittorrent, DELETEs the Jellyfin item, verifies both gone, then clears the Jellyfin ids; pure `LocalCopyRemoval.fs` seams, Jellyfin DELETE support, per-item `JellyfinStore` clears (ADR-0071)

**Type:** Modeling / Promote
**BC:** integration
**From → To:** backlog → todo

---

## 2026-09-10 18:31 -- Modeling / Refined: integration-r4vzm - Local copy removal, server side (second pass, code-grounded after integration-qb7tk shipped)

**Type:** Modeling / Refine
**BC:** integration
**Status after:** todo (promoted in the same session — see the Promoted entry above)
**Summary:** Checked every seam the first pass named against the code as it stands after integration-qb7tk: the qBittorrent adapter, `JellyfinStore`, `JellyfinImport`, `Jellyfin.withReauthRetry`/`FetchError`, `JellyfinSync`'s in-progress flag, and the pinned test files all match. Two corrections: (1) torrents now match against the **deletion scope** (the movie's own folder, the bare file when it sits in a library root, the show folder for a series) instead of the Jellyfin file path — the first rule would have classified every ordinary one-folder movie torrent as a `PackAncestor` and pre-unticked it with a warning; the library-root rejection is now "fewer than two segments below the Jellyfin root" instead of hardcoded `movies`/`shows`; a hand-made mixed subfolder is an accepted, visible-by-name hazard. (2) The env-var precedent (`STEAM_DEVICE_NAME`) was deleted with integration-v0xmv; the mount roots now follow `Composition.fs`'s `TMDB_API_KEY`/`STEAM_ID` read without seeding SettingsStore. The two live-on-harbour criteria are marked builder-run after deploy so no worker touches the live system. Dependency integration-qb7tk is done; readiness gate passed.
**Split into:** none
**ADRs written:** none

---

## 2026-09-10 18:14 -- Work session ended

**Type:** Work / Session end
**Duration:** 41m (first "Batch started" 17:33 → 18:14)
**Completed:** 1 (first-try PASS: 0, re-dispatched: 1, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** integration-qb7tk: 2
**Commits:** 3 (batch start, task completion, this entry)
**Vision-conformance:** none — batch aligns with vision. The one shipped task is a qBittorrent adapter + Settings credentials card (integration BC, generic) feeding the "Remove local copy" workstream; it honors the Replayable design principle (third-party state cached, not evented — ADR-0071) and adds no Out-of-Scope (v1) item. vision.md still carries no "What success looks like"/"Non-goals" headings, so the pass was judgment against "Remaining v1 Work"/"Out of Scope (v1)"/"Design Principles". Note: the Out-of-Scope list still names "Jellyfin sync (v2)" although Jellyfin sync shipped long ago — a stale vision line, not a drift signal.
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task) — `formatBatchMixLine` from the source-repo `lib/vacuum-guard.mjs` (installed plugin 0.9.2 carries no such module).
**Carry-over:** none — working tree clean, no registered worktrees remain, `.worktrees/` removed.

**Session-start churn note:** 0 recognized machine-shape commits, 0 human commits since the 2026-09-04 10:55 boundary — all three commits (cbf3dbd capture, 14f09de refine, ab78eff promote) carry task trailers. Nothing to re-align.

**Verification history:** iteration 1 FAIL — acceptance criterion 2 (`testQbittorrentConnection` success + auth-failure shapes) had no test; everything else was already green. Iteration 2 added the two `testConnection` cases plus a SettingsStore round-trip for the three `qbittorrent_*` keys → PASS (705 tests, build clean).

**Builder eye-check pending:** criterion 9 (`[human-eye]`) — the qBittorrent card on Settings beside the Jellyfin card. Structural parity confirmed by the verifier (`integrationCard`/`statusBadge`/`feedbackAlert`/`Daisy.input`), not rendered. Also from the task Notes: once deployed, the harbour fleet docs get a one-line note that mediatheca holds qBittorrent credentials.

**Harness notes:** (1) cached plugin 0.9.2 `checkpoint` again omitted the vacated `doing/` path from its manifest — staged explicitly, git recorded the move as a rename. (2) `checkpoint`'s JSON opts choke on backslash-escaped Windows paths through Bash — forward-slash paths work. (3) Root `node_modules` junctioned into the worktree for `npm run build`, removed via `rmdir` before `git worktree remove`; main copy verified intact. (4) Board is empty after this task; integration-r4vzm (server-side removal flow) sits in backlog blocked on this task, now unblocked for promotion.

---

## 2026-09-10 18:11 -- Task verified and completed: integration-qb7tk - qBittorrent adapter and Settings card — URL, username and password stored and tested from Settings exactly like Jellyfin's, plus a typed-error `Qbittorrent.fs` adapter (login, list torrents with ratio and seeding time, list a torrent's files, delete with files) that integration-r4vzm builds on

**Type:** Work / Task completion
**Task:** integration-qb7tk - qBittorrent adapter and Settings card — URL, username and password stored and tested from Settings exactly like Jellyfin's, plus a typed-error `Qbittorrent.fs` adapter (login, list torrents with ratio and seeding time, list a torrent's files, delete with files) that integration-r4vzm builds on
**Summary:** Shipped the typed qBittorrent adapter (Qbittorrent.fs: login-once-use-once session, torrents/info + files decoders, deleteTorrents primitive, no Origin/Referer) with its Settings card and SettingsStore credential storage, mirroring the Jellyfin card without its ADR-0011 re-auth seam; iteration 2 closed the verifier gap with testConnection success/auth-failure coverage and a SettingsStore round-trip test
**Duration:** 38m
**Verification:** PASS (iteration 2)
**Files changed:** 10
**Tests added:** 12
**ADRs written:** none

---

## 2026-09-10 17:54 -- Verification failed: integration-qb7tk - qBittorrent adapter and Settings card

**Type:** Work / Verification failure
**Task:** integration-qb7tk - qBittorrent adapter and Settings card — URL, username and password stored and tested from Settings exactly like Jellyfin's, plus a typed-error `Qbittorrent.fs` adapter that integration-r4vzm builds on
**Iteration:** 1 of 3
**Reasons:** Acceptance criterion 2 (`testQbittorrentConnection` returns Ok with app version + torrent count / Error naming authentication) has no test coverage — `Qbittorrent.testConnection` and its Api wrapper are never exercised; everything else passed (npm test 702/0, npm run build clean, scope confined, README updated, ADR-0071 point 7 honored)
**Iteration hint:** likely-fixable
**Next:** re-dispatched worker

---

## 2026-09-10 17:33 -- Batch started: [integration-qb7tk]

**Type:** Work / Batch start
**Tasks:** integration-qb7tk - qBittorrent adapter and Settings card — URL, username and password stored and tested from Settings exactly like Jellyfin's, plus a typed-error `Qbittorrent.fs` adapter (login, list torrents with ratio and seeding time, list a torrent's files, delete with files) that integration-r4vzm builds on
**Parallel:** no (1 worker — integration-qb7tk is the only ready task across every BC; nothing held back)

---

## 2026-09-10 17:25 -- Modeling / Promoted: integration-qb7tk - qBittorrent adapter and Settings card — URL, username and password stored and tested from Settings exactly like Jellyfin's, plus a typed-error `Qbittorrent.fs` adapter (login, list torrents with ratio and seeding time, list a torrent's files, delete with files) that integration-r4vzm builds on

**Type:** Modeling / Promote
**BC:** integration
**From → To:** backlog → todo

---

## 2026-09-10 17:40 -- Modeling / Refined: integration-mqsd3 - "Remove local copy" (split three ways: qb7tk adapter → r4vzm server flow → mqsd3 UI)

**Type:** Modeling / Refine
**BC:** integration
**Status after:** backlog (each part promoted separately, see the Promoted entries above)
**Summary:** Orchestrator + architect pass confirmed all five open questions — projection-only removal under ADR-0043 (no domain event; the item's play state is imported first through the existing event paths), warn-never-refuse hit-and-run with named constants, season/episode targets deferred, every matched torrent listed and acknowledged (the tick is not a selection), qBittorrent credentials in SettingsStore with an in-memory per-operation session. Two hazards added: pack torrents whose content path is an ancestor of the target (pre-unticked, extra-file count shown) and a time-of-check race closed by re-matching a fresh torrent list at execute time. Delete order fixed as torrents → Jellyfin item → verify → clear ids so the plan is always re-derivable after a partial failure (no saga state). Mount roots come from env vars with defaults; an unmapped path refuses loudly. The original task was too large for one worker session and is now three sequential tasks.
**Split into:** integration-qb7tk (qBittorrent adapter + Settings card), integration-r4vzm (server-side plan/execute flow, no UI), integration-mqsd3 (detail-page action + confirmation dialog)
**ADRs written:** 0071

---

## 2026-09-10 16:36 -- Modeling / Captured: integration-mqsd3 - "Remove local copy" button (qBittorrent + Jellyfin)

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** backlog
**Summary:** One-click removal of a local copy from the movie/series detail page: import the item's Jellyfin play state, match torrents by path, delete them with files from qBittorrent, DELETE the Jellyfin item, verify both are gone, then clear the Jellyfin id. Feasibility verified live on harbour (paths line up, Jellyfin user may delete, uid 1000 everywhere); open questions on hit-and-run policy, season granularity and event-vs-projection keep it in backlog.

---

## 2026-09-06 14:36 -- Work session ended

**Type:** Work / Session end
**Duration:** 46m (first "Batch started" 13:49 → 14:35)
**Completed:** 2 (first-try PASS: 2, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** intelligence-qh8mj: 1, design-system-fryq7: 1
**Commits:** 5 (2 batch starts, 2 task completions, this entry)
**Vision-conformance:** none — batch aligns with vision. design-system-fryq7 is the vision's own sentence made concrete — "not a catalog to browse, but an intent-driven view of what's next": the three flat list pages and their menu items go, the Dashboard's per-media tabs remain the only browsing surface ("Unified, not siloed"). intelligence-qh8mj grows the Games tab ("Expandable over time") by relocating the Upcoming view rather than inventing a new surface, so nothing named under "Out of Scope (v1)" is touched. vision.md still carries no "What success looks like"/"Non-goals" headings, so the pass was judgment against "Remaining v1 Work"/"Out of Scope (v1)"/"Design Principles", as in prior sessions.
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (2 tasks) — `formatBatchMixLine` over `type: feature` (qh8mj) + `type: refactor` with product-only files (fryq7).
**Carry-over:** left behind (user WIP, 1 file — `src/Client/DesignSystem.fs`, the builder's own filmstrip `scrollbarHidden` edit, present since session start and named as such in fryq7's task Notes); no registered worktrees remain, `.worktrees/` removed.

**Verifier evidence beyond the workers' claims:** qh8mj — confirmed `PlayFacetsDisplay.releaseDateBadge` never degrades to `Html.none` for rail items because `getUpcomingGames` only returns `coming_soon = 1 OR parsed > now` rows; the rail's container class string is byte-identical to the Recently Played / Recently Added rails; `npm run build` clean, `npm test` 686/686 (+1). fryq7 — ran the acceptance grep for `format|navigate "movies|series|games"` in the worktree (empty), confirmed the only surviving `getUpcomingGames` hits are `GameProjection.getUpcomingGames` and its Dashboard caller, confirmed the two symbols the task assumed dead (`DesignSystem.statusBadgeLabel`, `PlayFacetsDisplay.facetBadges`) really have live `GameDetail` consumers (kept, named in the Outcome per the criterion); `npm run test:client` 29/29 across 7 files (up from 20/5), `npm test` 686/686 after one sanctioned re-run of a `JobRuns` timing flake.

**Bookkeeping repairs made on `main` this session (conductor, not worker):** (1) `.agentheim/knowledge/protocol.md` had lost the blank line after the header `---`, so `prependProtocolEntry`'s `\n---\n\n` anchor was inserting new entries below the 12:35 session-end and 12:10 capture entries; re-ordered those two into timestamp order and restored the blank line — every prepend since lands at the top again. (2) `applyReadmeDelta` splits on `\n` while every BC README is CRLF, so qh8mj's `append` disposed `appended-fallback` at end-of-file (moved into `## Ubiquitous language` by hand) and fryq7's `replace` disposed `merged` as a duplicate bullet (collapsed into a true replace by hand); the conductor's delta helper now normalizes CRLF before applying. Worth a plugin-side fix in `lib/readme-delta.mjs`. (3) Cross-BC README edits a worker cannot report in `README_DELTA` (games README "Release date" + "Play facets" bullets, made stale by qh8mj/fryq7) were applied by hand on `main` in fryq7's integrating commit.

**Browser verification not performed this session:** both tasks carry a [human-eye] criterion (Upcoming rail rhythm in the Games tab; Dashboard highlighted on a detail page). Verifiers proved the predicates and classes from source; one glance on the running app is still due.

**Harness notes:** root `node_modules` junctioned into each worktree via `mklink /J` and removed via `rmdir` before `git worktree remove` (main copy verified intact, 206 entries, twice). `scoped-commit` refuses paths whose deletion is already staged by the squash-merge (`pathspec did not match`) — pass only the non-deleted paths; the staged deletions ride the commit anyway. Board is empty after this session — no todo, doing, or backlog work in any BC.

---

## 2026-09-06 14:33 -- Task verified and completed: design-system-fryq7 - Remove the Movies / TV Series / Games items from the main menu (sidebar rail + mobile BottomNav) and delete their three list pages, plus every piece of code only those pages referenced — the Dashboard's per-media tabs already cover what they showed.

**Type:** Work / Task completion
**Task:** design-system-fryq7 - Remove the Movies / TV Series / Games items from the main menu (sidebar rail + mobile BottomNav) and delete their three list pages, plus every piece of code only those pages referenced — the Dashboard's per-media tabs already cover what they showed.
**Summary:** Removed the Movies / TV Series / Games items from the sidebar rail and BottomNav and deleted their three list pages plus every symbol only they kept alive; bare /movies|/series|/games URLs resolve to the Dashboard with the matching tab, and the global search modal now fetches its library snapshot on open
**Duration:** 33m
**Verification:** PASS (iteration 1)
**Files changed:** 28
**Tests added:** 9
**ADRs written:** none

---

## 2026-09-06 14:07 -- Batch started: [design-system-fryq7]

**Type:** Work / Batch start
**Tasks:** design-system-fryq7 - Remove the Movies / TV Series / Games items from the main menu (sidebar rail + mobile BottomNav) and delete their three list pages, plus every piece of code only those pages referenced — the Dashboard's per-media tabs already cover what they showed.
**Parallel:** no (1 worker — design-system-fryq7 became the only ready task once intelligence-qh8mj landed in done/; no other todo task exists in any BC)

---

## 2026-09-06 14:04 -- Task verified and completed: intelligence-qh8mj - Dashboard Games tab gains an "Upcoming" poster rail — the unreleased-games view (soonest-first, TBA last) currently living only on the Games list page moves here before that page is deleted.

**Type:** Work / Task completion
**Task:** intelligence-qh8mj - Dashboard Games tab gains an "Upcoming" poster rail — the unreleased-games view (soonest-first, TBA last) currently living only on the Games list page moves here before that page is deleted.
**Summary:** Dashboard Games tab gains an Upcoming poster rail (soonest-first, TBA last) fed by the existing GameProjection.getUpcomingGames through a new DashboardGamesTab.Upcoming field, absent entirely when nothing is unreleased
**Duration:** 14m
**Verification:** PASS (iteration 1)
**Files changed:** 4
**Tests added:** 1
**ADRs written:** none

---

## 2026-09-06 13:49 -- Batch started: [intelligence-qh8mj]

**Type:** Work / Batch start
**Tasks:** intelligence-qh8mj - Dashboard Games tab gains an "Upcoming" poster rail — the unreleased-games view (soonest-first, TBA last) currently living only on the Games list page moves here before that page is deleted.
**Parallel:** no (1 worker — intelligence-qh8mj is the only ready task; design-system-fryq7 is blocked on it via depends_on and joins the next wave once it lands)

---

## 2026-09-06 13:40 -- Modeling / Refined: design-system-fryq7 - Remove the Movies / TV Series / Games items from the main menu and delete their three list pages

**Type:** Modeling / Refine
**BC:** design-system
**Status after:** todo
**Summary:** Builder resolved the flagged assumption — the Games list page's Upcoming section survives. fryq7 now depends_on intelligence-qh8mj (which moves Upcoming onto the Dashboard Games tab), keeps GameProjection.getUpcomingGames and its Expecto cases, and deletes only the now-unreferenced IMediathecaApi.getUpcomingGames endpoint; PlayFacetsDisplay.releaseDateBadge is expected to survive as the Dashboard rail's badge.
**Split into:** none (companion task intelligence-qh8mj captured separately)
**ADRs written:** none

---

## 2026-09-06 13:40 -- Modeling / Captured: intelligence-qh8mj - Dashboard Games tab gains an "Upcoming" poster rail — the unreleased-games view (soonest-first, TBA last) currently living only on the Games list page moves here before that page is deleted.

**Type:** Modeling / Capture
**BC:** intelligence
**Filed to:** todo
**Summary:** Builder chose to keep the Games list page's Upcoming section when design-system-fryq7 deletes that page: this task moves it onto the Dashboard Games tab first — a new Upcoming field on DashboardGamesTab fed by the existing, tested GameProjection.getUpcomingGames, rendered as a poster rail in the Games tab's section-card chrome, absent when empty. Filed to todo; it blocks design-system-fryq7. No orchestrator round, no ADR.

---

## 2026-09-06 13:35 -- Modeling / Captured: design-system-fryq7 - Remove the Movies / TV Series / Games items from the main menu (sidebar rail + mobile BottomNav) and delete their three list pages, plus every piece of code only those pages referenced — the Dashboard's per-media tabs already cover what they showed.

**Type:** Modeling / Capture
**BC:** design-system
**Filed to:** todo
**Summary:** Builder asked to remove the Movies / TV Series / Games items from the main menu and their target list pages, plus dead code only those pages referenced. Routed to design-system (it owns the sidebar rail + BottomNav); filed straight to todo — the Dashboard's per-media tabs already replace the pages, and the only real entanglement is the global SearchModal being seeded from the three list models, which the task specifies as a fetch-on-open. Flagged that the Games page's Upcoming section (games-ev65k) and getUpcomingGames go with it. Styleguide gate met (design-system-001 done). No orchestrator round, no ADR.

---

## 2026-09-06 12:35 -- Work session ended

**Type:** Work / Session end
**Duration:** 30m (first "Batch started" 12:05 → 12:35)
**Completed:** 2 (first-try PASS: 2, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** intelligence-c3vqm: 1, design-system-hs4vm: 1
**Commits:** 5 (2 batch starts, 2 task completions, this entry) — plus one concurrent `modeling` capture commit (f23d2a9, design-system-hs4vm) that landed on `main` mid-run and was picked up as a new ready task after intelligence-c3vqm completed
**Vision-conformance:** none — batch aligns with vision. Both tasks are visual polish inside the Unified Dashboard workstream: intelligence-c3vqm pins All-tab game posters to the movie filmstrip's size and drops a badge that carried no information (In Focus is already expressed by which section the game sits in — the "Intent-driven" principle survives intact); design-system-hs4vm replaces dead `tailwind-scrollbar` classes on six existing rails with a working design-system primitive and adds no dependency. Neither touches anything named under "Out of Scope (v1)". vision.md carries no "What success looks like"/"Non-goals" headings, so the pass was judgment against "Remaining v1 Work"/"Out of Scope (v1)"/"Design Principles", as in prior sessions.
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (2 tasks, both `type: bug` — one intelligence, one design-system) — hand-classified.
**Carry-over:** none — working tree clean, no registered worktrees remain, `.worktrees/` removed.

**Verifier evidence beyond the workers' claims:** c3vqm — confirmed Tailwind actually emits the arbitrary `grid-cols-[repeat(auto-fill,minmax(0,130px))]` rule into the built stylesheet (not a dead string), that `movieToWatchPosterCard`/`movieToWatchFilmstripItem` keep their conditional crosshair, and that `Icons.crosshairSmFilled` still has three references in Views.fs; `npm test` 685/685. hs4vm — confirmed `.scrollbar-hidden` and its `::-webkit-scrollbar` rule land in the built CSS, the acceptance grep for `scrollbar-thin|-thumb|-track` is empty across `src/Client/`, `package.json`/`package-lock.json` untouched, `index.css` still has exactly two `@plugin` lines, and all six rails keep `overflow-x-auto snap-x snap-mandatory scroll-px-2` byte-identical; `npm run build` clean, `npm test` 685/685.

**Verifier observation, not acted on (scope):** the first `npm test` run for c3vqm errored once on `JobRuns.reconciliation only runs at startup: a row that's genuinely running (guard held) is left alone by a later read` — a `NullReferenceException` in `SqliteConnection.Close()` inside `TempDb.Dispose` (`tests/Server.Tests/TestDb.fs:69`), a teardown race between the test's `Async.Start` background job and scope disposal. Re-run was fully green; hs4vm's run did not reproduce it. Server-side, unrelated to either client diff — a candidate for a small `modeling` capture to de-flake `TestDb.TempDb.Dispose`.

**Browser verification not performed this session:** both changes are viewport-dependent visuals (poster cap across sm/lg/xl; scrollbar paint under the rails). The verifiers proved them from the emitted CSS rather than a running browser, and the local dev database is still empty (populated rails would not render anyway). Worth one glance on the deployed build.

**Harness notes:** (1) Each worktree again needed the root `node_modules` junctioned from the main tree (`mklink /J`, removed via `rmdir` before `git worktree remove`; main copy verified intact, 206 entries, twice). (2) The `checkpoint`/`complete` verbs' opts JSON was written to a scratch file and read back via `process.argv[1]` (not `[2]` — `node -e` shifts argv), as in prior sessions. (3) Board is empty after this session — no todo, doing, or backlog work in any BC.

---
## 2026-09-06 12:10 -- Modeling / Captured: design-system-hs4vm - Hidden-scrollbar primitive — the Dashboard's six horizontal poster rails carry `tailwind-scrollbar` classes for a plugin that was never installed, so the native scrollbar renders under every rail

**Type:** Modeling / Capture
**BC:** design-system
**Filed to:** todo
**Summary:** Builder asked for the Dashboard scrollbars under episodes and movies to be invisible. Investigation found the cause is dead code, not missing styling: all six horizontal poster rails in `Dashboard/Views.fs` carry `scrollbar-thin/-thumb/-track` utilities from the `tailwind-scrollbar` plugin, which is absent from both `package.json` and `index.css`'s `@plugin` directives — so Tailwind 4 emits nothing and the native scrollbar renders. Routed to design-system (scrollbar chrome is cross-cutting visual language) as a `.scrollbar-hidden` / `DesignSystem.scrollbarHidden` primitive covering Chromium and WebKitGTK, adopted at all six rails, with no new plugin dependency. Filed straight to todo — concrete and unambiguous. No orchestrator round, no ADR, no prior art (nothing in any BC has touched scrollbars before).

---

## 2026-09-06 12:34 -- Task verified and completed: design-system-hs4vm - Hidden-scrollbar primitive — the Dashboard's six horizontal poster rails carry `tailwind-scrollbar` classes for a plugin that was never installed, so the native scrollbar renders under every rail

**Type:** Work / Task completion
**Task:** design-system-hs4vm - Hidden-scrollbar primitive — the Dashboard's six horizontal poster rails carry `tailwind-scrollbar` classes for a plugin that was never installed, so the native scrollbar renders under every rail
**Summary:** Minted the .scrollbar-hidden / DesignSystem.scrollbarHidden hidden-scrollbar primitive (Chromium + WebKitGTK) and adopted it at all six Dashboard poster rails, retiring the dead tailwind-scrollbar plugin classes tree-wide.
**Duration:** 15m
**Verification:** PASS (iteration 1)
**Files changed:** 5
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-06 12:18 -- Batch started: [design-system-hs4vm]

**Type:** Work / Batch start
**Tasks:** design-system-hs4vm - Hidden-scrollbar primitive — the Dashboard's six horizontal poster rails carry `tailwind-scrollbar` classes for a plugin that was never installed, so the native scrollbar renders under every rail
**Parallel:** no (1 worker — design-system-hs4vm is the only ready task across every BC after the intelligence-c3vqm re-scan; it was captured to todo by a concurrent modeling session mid-run)

---

## 2026-09-06 12:17 -- Task verified and completed: intelligence-c3vqm - Dashboard All-tab Games — cap poster size to the movie-poster size and drop the redundant In Focus crosshair

**Type:** Work / Task completion
**Task:** intelligence-c3vqm - Dashboard All-tab Games — cap poster size to the movie-poster size and drop the redundant In Focus crosshair
**Summary:** Capped All-tab game poster tiles to a 130px auto-fill grid track (matching the movie filmstrip's fixed 196px height via the existing 2/3 aspect ratio) and dropped the redundant unconditional crosshair badge from game poster cards.
**Duration:** 12m
**Verification:** PASS (iteration 1)
**Files changed:** 1
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-06 12:10 -- Modeling / Captured: intelligence-c3vqm - Dashboard All-tab Games — cap poster size to the movie-poster size and drop the redundant In Focus crosshair

**Type:** Modeling / Capture
**BC:** intelligence
**Filed to:** todo
**Summary:** Two builder complaints about the All tab's Games section, captured as one task after verifying both in code. (1) Game posters are a `grid-cols-2 sm:grid-cols-3` of `1fr` tracks over an `aspect-ratio: 2/3` container, so they scale with the section width and swing hard between `sm` and `xl` (the Games/Books split stays single-column until `xl`) — where movie posters are pinned to the filmstrip's fixed `h-[196px]`. Fix is a hard 130×196 cap. (2) `gameInFocusPosterCard` renders the crosshair badge unconditionally — for games `InFocus` *is* the status and the section lists only InFocus games, so it distinguishes nothing; same reasoning `intelligence-f6cfv` applied to the Next-episode card. The conditional badge on `movieToWatchPosterCard` stays. Filed straight to todo — one file, code facts verified, no orchestrator round needed.

---
## 2026-09-06 11:50 -- Work session ended

**Type:** Work / Session end
**Duration:** 13m (first "Batch started" 11:37 → 11:50)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** intelligence-p4t7k: 1
**Commits:** 3 (1 batch start, 1 task completion, this entry)
**Vision-conformance:** none — batch aligns with vision. intelligence-p4t7k is a pure server-side deletion of a payload the builder already retired (via intelligence-wecjh); it removes per-load work from the Unified Dashboard's All-tab endpoint and touches nothing named under "Out of Scope (v1)". vision.md carries no "What success looks like"/"Non-goals" headings, so the pass was judgment against "Remaining v1 Work"/"Out of Scope (v1)", as in prior sessions.
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task, `type: refactor` in intelligence) — hand-classified.
**Carry-over:** none — working tree clean, no registered worktrees remain, `.worktrees/` removed.

**Verifier evidence beyond the worker's claim:** re-ran `npm test` (685 passed) and `npm run build` (clean Fable compile) from the worktree, confirmed `resolveFriendRefs` survives (GameProjection.fs:527, four call sites in the game-detail projection at 763–766), and confirmed the tree-wide grep for `NewGames|DashboardNewGame|getDashboardNewGames` is empty across `src/` and `tests/`.

**Harness notes:** (1) Worktree again needed the root `node_modules` junctioned from the main tree (`mklink /J`, removed via `rmdir` before `git worktree remove`; main copy verified intact, 206 entries). (2) The `checkpoint` verb's opts JSON was written to a scratch file with forward-slash paths and read back, as in prior sessions. (3) The `work` SKILL.md references `skills/work/references/worker-return-format.md`; in plugin 0.9.2 the file actually lives at the plugin root `references/worker-return-format.md`. (4) Board is empty after this session — no todo or backlog work remains in any BC's `todo/`.

---
## 2026-09-06 11:05 -- Modeling / Refined: intelligence-p4t7k - Prune the New Games dashboard payload — server still computes and ships DashboardAllTab.NewGames but no client code reads it

**Type:** Modeling / Refine
**BC:** intelligence
**Status after:** backlog
**Summary:** Code-fact refinement, no orchestrator round needed. Corrected the record name — the dead field lives on `DashboardAllTab` (the All-tab payload), not `DashboardGameStats` (the Games-tab stats block, untouched). Verified `DashboardNewGame` has only two references (definition + mapper) so it is deleted too; `resolveFriendRefs` stays (still used by the game-detail projection); no test references `DashboardAllTab`; no client code reads `NewGames`. Added the README "Retired" note correction to scope and a grep-clean criterion. No split, no ADR.
**Split into:** none
**ADRs written:** none

---

## 2026-09-06 12:05 -- Batch started: [intelligence-c3vqm]

**Type:** Work / Batch start
**Tasks:** intelligence-c3vqm - Dashboard All-tab Games — cap poster size to the movie-poster size and drop the redundant In Focus crosshair
**Parallel:** no (1 worker — intelligence-c3vqm is the only ready task across every BC, nothing held back)

---

## 2026-09-06 11:49 -- Task verified and completed: intelligence-p4t7k - Prune the New Games dashboard payload — server still computes and ships DashboardAllTab.NewGames but no client code reads it

**Type:** Work / Task completion
**Task:** intelligence-p4t7k - Prune the New Games dashboard payload — server still computes and ships DashboardAllTab.NewGames but no client code reads it
**Summary:** Pruned the dead New Games dashboard payload end to end — removed Shared.DashboardNewGame and DashboardAllTab.NewGames, deleted GameProjection.getDashboardNewGames, removed its call and assignment in Api.fs getDashboardAllTab, and corrected the intelligence README Retired note to name DashboardAllTab and state the prune is complete.
**Duration:** 10m
**Verification:** PASS (iteration 1)
**Files changed:** 4
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-06 11:38 -- Batch started: [intelligence-p4t7k]

**Type:** Work / Batch start
**Tasks:** intelligence-p4t7k - Prune the New Games dashboard payload — server still computes and ships DashboardAllTab.NewGames but no client code reads it
**Parallel:** no (1 worker — intelligence-p4t7k is the only ready task across every BC, nothing held back)

---

## 2026-09-06 11:28 -- Modeling / Promoted: intelligence-p4t7k - Prune the New Games dashboard payload — server still computes and ships DashboardAllTab.NewGames but no client code reads it

**Type:** Modeling / Promote
**BC:** intelligence
**From → To:** backlog → todo

---

## 2026-09-06 10:37 -- Work session ended

**Type:** Work / Session end
**Duration:** 49m (first "Batch started" 09:48 → 10:37)
**Completed:** 3 (first-try PASS: 3, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** intelligence-encn4: 1, intelligence-wecjh: 1, intelligence-f6cfv: 1
**Commits:** 7 (3 batch starts, 3 task completions, this entry) — plus one concurrent `modeling` capture commit (a6ba85a, intelligence-f6cfv) that landed on `main` mid-run and was picked up as a new ready task after intelligence-wecjh completed
**Vision-conformance:** none — batch aligns with vision. All three tasks sit inside the Unified Dashboard workstream (All-tab section chrome, Dashboard/Views.fs code health, Next episode card). The All-tab semantics the vision names survive: the Games section still shows only In Focus games (heading shortened, content unchanged), the Next episode row still shows watch-with friends (as avatars instead of name pills), and the In focus badge drop removes a duplicate signal, not the In Focus sort. The Books placeholder chrome change is a visual stub already introduced by intelligence-dq8rk, not Books (v2) scope. vision.md carries no "What success looks like"/"Non-goals" headings, so the pass was judgment against "Remaining v1 Work"/"Out of Scope (v1)", as in prior sessions.
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (3 tasks, all `type: refactor` in intelligence) — hand-classified; installed plugin 0.9.2 carries no `vacuum-guard.mjs`.
**Carry-over:** none — working tree clean, no registered worktrees remain, `.worktrees/` removed.

**Builder decision recorded mid-run:** intelligence-wecjh's open question (re-wire `newGamesSection` on the Games tab vs. confirm the drop) was put to the builder before dispatch; answer: **confirm the drop**. Both helpers are deleted, the retirement is recorded in the intelligence README, and the worker filed `intelligence-p4t7k` (backlog) for the server-side `NewGames` payload prune.

**Browser smoke check (conductor, Chrome DevTools MCP, served from `main` via `dotnet src/Server/bin/Debug/net9.0/Server.dll` run from the repo root):** after intelligence-wecjh, all four dashboard tabs (All / Movies / TV Series / Games) rendered with their expected sections and empty states and **zero console errors or warnings**; after intelligence-f6cfv, the rebuilt bundle loaded with zero console errors and the All tab's Books column renders as `.section-open` with no `.velvet-card` in `main` (intelligence-encn4 confirmed live). **Caveat:** the local dev database (`~/app/mediatheca/mediatheca.db`) is empty — `getMovies`/`getSeries`/`getGames` all return `[]` — so populated render paths (poster grids, Next episode cards, the new avatar stack) were not exercised in the browser. wecjh's identical-render criterion rests on the verifier's pure-deletion proof (`--diff-algorithm=patience` → 0 added lines, all 54 surviving definitions byte-identical); f6cfv's avatar look is unverified in a browser and worth a glance on the deployed build.

**Verifier observation, not acted on (scope):** `friend.Name.Substring(0, 1)` in `DesignSystem.nextEpisodeHeroCard` throws on an empty friend name; `Friend_added` has no server-side non-empty-name guard. Not reachable via the normal add-friend flow — a candidate for a small `modeling` capture (guard the initial fallback, or validate the name at the aggregate).

**Harness notes:** (1) `dotnet run --project src/Server/Server.fsproj` sets CWD to `src/Server`, and `Composition.fs` resolves static files from `CWD/deploy/public` — the SPA 404s unless the server is launched from the repo root. (2) Each worktree again needed the root `node_modules` junctioned from the main tree (`mklink /J`, removed via `rmdir` before `git worktree remove`; main copy verified intact, 206 entries, three times). (3) The `checkpoint` verb's opts JSON was written to a scratch file with forward-slash paths and read back, as last session. (4) Myers diff of a ~2000-line deletion showed 166 spurious `+` lines; `--diff-algorithm=patience` gave the true pure-deletion view and was handed to the verifier. (5) Board is empty after this session — `intelligence-p4t7k` sits in backlog, unrefined.

---


## 2026-09-06 10:34 -- Task verified and completed: intelligence-f6cfv - Dashboard "Next episode" card — watched-with friends become circular avatars pinned top-left; the In focus badge is dropped

**Type:** Work / Task completion
**Task:** intelligence-f6cfv - Dashboard "Next episode" card — watched-with friends become circular avatars pinned top-left; the In focus badge is dropped
**Summary:** Reworked the Dashboard Next episode hero card so watched-with friends render as an overlapping circular avatar stack pinned top-left (image or initial fallback, click-through to the friend page preserved), and dropped the In-focus badge from the card and its props; ring-white/30 recorded as a card-local adaptation in the intelligence README.
**Duration:** 17m
**Verification:** PASS (iteration 1)
**Files changed:** 3
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-06 10:21 -- Batch started: [intelligence-f6cfv]

**Type:** Work / Batch start
**Tasks:** intelligence-f6cfv - Dashboard "Next episode" card — watched-with friends become circular avatars pinned top-left; the In focus badge is dropped
**Parallel:** no (1 worker — intelligence-f6cfv was promoted mid-run by a concurrent modeling session and became ready when intelligence-wecjh landed; it is the only ready task across every BC, nothing held back)

---

## 2026-09-06 10:20 -- Task verified and completed: intelligence-wecjh - Dashboard Views.fs — delete the ~2000 lines of unreferenced view helpers left behind by the 3a rebuild

**Type:** Work / Task completion
**Task:** intelligence-wecjh - Dashboard Views.fs — delete the ~2000 lines of unreferenced view helpers left behind by the 3a rebuild
**Summary:** Deleted all 43 unreachable view helpers (including newGamesSection/newGameItem, confirmed retired by the builder) from Dashboard/Views.fs, shrinking it from 4418 to 2427 lines with a zero-unreferenced-definitions scan, and recorded the New Games retirement in the intelligence BC README; follow-up intelligence-p4t7k captures the server-side NewGames payload prune.
**Duration:** 21m
**Verification:** PASS (iteration 1)
**Files changed:** 3
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-06 10:12 -- Modeling / Captured: intelligence-f6cfv - Dashboard "Next episode" card — watched-with friends become circular avatars pinned top-left; the In focus badge is dropped

**Type:** Modeling / Capture
**BC:** intelligence
**Filed to:** todo
**Summary:** The hero card built by intelligence-h7v2q renders watched-with friends as name pills at the *bottom* of the scrim, last in a four-item stack — the people you watched with end up the least prominent thing on the card while the tall overlay eats the backdrop. They move to the card's top-left as avatar-only circles (~40px, matching the Jellyfin play button opposite them), overlapping stack with a ring separator per the styleguide `heroCard` pattern, image where available and the uppercased first letter otherwise; the name drops out of the visual and survives as `title`/`alt`, and the friend-link click semantics (preventDefault + stopPropagation, no card click-through) are preserved verbatim. Builder decided in the modeling session that the **In focus badge is no longer needed on this card** — In Focus already earns those series their position through sorting — so the badge block and the `InFocus` prop are deleted outright, which is what frees the corner; `statusBadge` itself stays for the styleguide `heroCard`. Concrete enough for todo directly, orchestrator skipped. Sequenced behind `intelligence-wecjh` (in flight, deletes ~2000 line-referenced lines of the same `Dashboard/Views.fs` this task edits); Series-tab list rows and their page-local `friendPill` are explicitly out of scope.

---

## 2026-09-06 09:57 -- Batch started: [intelligence-wecjh]

**Type:** Work / Batch start
**Tasks:** intelligence-wecjh - Dashboard Views.fs — delete the ~2000 lines of unreferenced view helpers left behind by the 3a rebuild
**Parallel:** no (1 worker — intelligence-wecjh became ready when intelligence-encn4 landed; it is the only remaining task across every BC, nothing held back)

---

## 2026-09-06 09:57 -- Task verified and completed: intelligence-encn4 - Dashboard All-tab — Games and Books drop the card chrome and "Games In Focus" is renamed to "Games"

**Type:** Work / Task completion
**Task:** intelligence-encn4 - Dashboard All-tab — Games and Books drop the card chrome and "Games In Focus" is renamed to "Games"
**Summary:** On the Dashboard All tab, the Games and Books columns now render as open sections (no card chrome) matching the Next episode / Movies to Watch rows above them, and the Games heading was shortened from "Games In Focus" to "Games"; the Games tab keeps its card chrome.
**Duration:** 8m20s
**Verification:** PASS (iteration 1)
**Files changed:** 1
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-06 09:48 -- Batch started: [intelligence-encn4]

**Type:** Work / Batch start
**Tasks:** intelligence-encn4 - Dashboard All-tab — Games and Books drop the card chrome and "Games In Focus" is renamed to "Games"
**Parallel:** no (1 worker — intelligence-encn4 is the only ready task across every BC; intelligence-wecjh is blocked behind it via depends_on and is picked up next wave)

---

## 2026-09-06 09:31 -- Modeling / Captured: intelligence-wecjh - Dashboard Views.fs — delete the ~2000 lines of unreferenced view helpers left behind by the 3a rebuild

**Type:** Modeling / Capture
**BC:** intelligence
**Filed to:** todo
**Summary:** Follow-up to the dead `gamesInFocusSection` spotted while scoping intelligence-encn4 — a transitive-closure scan of `Dashboard/Views.fs` found the single dead helper is one of **43 unreferenced top-level definitions, ~2000 of the file's 4419 lines (45%)**, residue from intelligence-dq8rk's 3a rebuild changing call sites without deleting definitions (F# does not warn on unused module-private lets, so `npm run build` never flagged it). Task carries the full verified inventory with line ranges and a bottom-up deletion order. Two findings surfaced while scoping and recorded rather than acted on: (1) `newGamesSection` is a **latent regression** — dq8rk explicitly kept New Games on the Games tab but `gamesTabView` never calls it, so the worker must ask the builder whether to re-wire or confirm the drop; (2) the server still projects and ships the unrendered `NewGames` payload (`Api.fs:2162`), left out of scope as a follow-up since it touches the `IMediathecaApi` contract. Sequenced behind intelligence-encn4, whose edits are line-referenced into the same file.

---


## 2026-09-06 09:12 -- Modeling / Captured: intelligence-encn4 - Dashboard All-tab — Games and Books drop the card chrome and "Games In Focus" is renamed to "Games"

**Type:** Modeling / Capture
**BC:** intelligence
**Filed to:** todo
**Summary:** The All tab's Games and Books columns still carry velvet-card chrome from the original 3a build while the TV and Movies rows above them are open sections, so the landing page reads as two flat rows followed by two boxes; both columns swap `sectionCard` for the existing `sectionOpen` helper and the Games heading loses its now-redundant "In Focus" qualifier (the All tab shows nothing but In Focus games). Two-line composition change in `Dashboard/Views.fs`, no CSS and no new helper — concrete enough for todo directly, orchestrator skipped. Noted in the task: `gamesInFocusSection` (the list-row variant) is dead code with no callers, deliberately left out of scope.

---

## 2026-09-06 00:28 -- Work session ended

**Type:** Work / Session end
**Duration:** 33m (first "Batch started" 23:54 → 00:28)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** integration-v0xmv: 1
**Commits:** 3 (batch start, task completion, this entry)
**Vision-conformance:** none — batch aligns with vision. The one shipped task is an integration refactor that removes the Steam login/token-mint path and keeps the Steam Family import alive on a user-pasted browser token — it protects the account the whole Steam Import workstream depends on, touches no Out-of-Scope (v1) item and adds no admin-console scope. vision.md carries no "What success looks like"/"Non-goals" headings, so the pass was judgment against "Remaining v1 Work"/"Out of Scope (v1)", as in prior sessions.
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task) — hand-classified; installed plugin 0.9.2 carries no `vacuum-guard.mjs`. `type: refactor` → product-facing.
**Carry-over:** none — working tree clean, no registered worktrees remain, `.worktrees/` removed; the now-empty `spikes/` directory left by the squash-merge's file deletions is gone too.

**Session-start churn note:** 0 recognized machine-shape commits, 0 human commits since the 2026-09-04 10:55 boundary — the single commit (85f103d, the integration-v0xmv capture) carries its task trailer. Nothing to re-align.

**Builder-side, outside the task (from integration-v0xmv Notes):** (1) at `store.steampowered.com/twofactor/manage` remove the "Mediatheca" / "… (SteamKit2)" authorized devices; (2) deploy this change **before** the next family import; (3) fetch a fresh `webapi_token` from your own logged-in browser (`store.steampowered.com/pointssummary/ajaxgetasyncconfig`) and paste it in Settings → Steam Family — never script that step; (4) do not press any Steam-related button on the old deployed build in the meantime. First startup of the new build deletes the stored `steam_family_refresh_token`.

**Harness notes:** (1) the `checkpoint` verb's opts JSON had to be written to a scratch file and read back — Windows backslash paths in an inline bash argument fail its JSON parse; forward-slash paths work. (2) The worktree again needed the root `node_modules` junctioned from the main tree for `npm run build` (removed via `rmdir` before `git worktree remove`; main copy verified intact, 206 entries). (3) Board is empty after this task — no ready work in any BC.

---

## 2026-09-06 00:27 -- Task verified and completed: integration-v0xmv - Remove the Steam Connect QR login and the refresh-token mint path — the Steam Family import runs only on a browser-obtained access token pasted in Settings, and Mediatheca never performs a Steam login or token mint again

**Type:** Work / Task completion
**Task:** integration-v0xmv - Remove the Steam Connect QR login and the refresh-token mint path — the Steam Family import runs only on a browser-obtained access token pasted in Settings, and Mediatheca never performs a Steam login or token mint again
**Summary:** Removed the Steam Connect QR login and the refresh-token mint path end to end (SteamConnect.fs, SteamKit2/QRCoder deps, the spike scripts, the mint-and-retry seam) so the Steam Family import runs only on a browser-obtained access token pasted by the user in Settings; wrote ADR-0070, superseded ADR-0061, and amended ADR-0019/ADR-0067 in place.
**Duration:** 32m13s
**Verification:** PASS (iteration 1)
**Files changed:** 25
**Tests added:** 11
**ADRs written:** 0070 (new); 0019, 0061, 0067 amended in place

---

## 2026-09-05 23:54 -- Batch started: [integration-v0xmv]

**Type:** Work / Batch start
**Tasks:** integration-v0xmv - Remove the Steam Connect QR login and the refresh-token mint path — the Steam Family import runs only on a browser-obtained access token pasted in Settings, and Mediatheca never performs a Steam login or token mint again
**Parallel:** no (1 worker — integration-v0xmv is the only ready task across every BC; nothing held back)

---

## 2026-09-05 23:50 -- Modeling / Captured: integration-v0xmv - Remove the Steam Connect QR login and refresh-token mint path; Steam Family import runs only on a browser-obtained access token pasted in Settings

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** Valve escalated from three hijack alerts to a permanent-ban threat for further misuse of the login API (2026-09-05). ADR-0067's amendment had already pinned the third alert to the SteamKit2 QR ceremony, so the task deletes `SteamConnect.fs`, the `/api/stream/steam-connect` route, the SteamKit2/QRCoder packages, the refresh-token mint path (`mintFamilyAccessToken`, `withTokenRefresh`, `*WithRefresh`), the stored `steam_family_refresh_token` and the spike scripts, and re-promotes the paste-a-token flow (with `ajaxgetasyncconfig` → `webapi_token` instructions) as the only way in. Compliance check of the remaining import shape against the Steam Web API Terms of Use recorded in the task: 2–3 read-only `IFamilyGroupsService` GETs on the user's own browser token, key-authenticated `GetOwnedGames`, throttled public `appdetails`; no login API call of any kind. Worker writes an ADR superseding 0061 and amending 0019/0067 (ladder retired; browser-retrieval fallback closed as will-not-build). Concrete enough for todo directly; orchestrator skipped — the removal seam was fully inventoried from source during capture.

---

## 2026-09-04 10:55 -- Work session ended

**Type:** Work / Session end
**Duration:** 19m (first "Batch started" 10:36 → 10:55)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** integration-zwnh4: 1
**Commits:** 3 (batch start, task completion, this entry)
**Vision-conformance:** none — batch aligns with vision. The one shipped task is an integration bug fix (Steam Connect QR login sends a fixed device identity; ADR-0067 amended with the corrected home-IP hypothesis) — it serves the Steam Import workstream, touches no Out-of-Scope (v1) item and adds no admin-console scope. vision.md carries no "What success looks like"/"Non-goals" headings, so the pass was judgment against "Remaining v1 Work"/"Out of Scope (v1)".
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task) — `formatBatchMixLine` from the source-repo `lib/vacuum-guard.mjs` (installed plugin 0.9.2 carries no such module).
**Carry-over:** none — working tree clean, no registered worktrees remain, `.worktrees/` removed.

**Session-start churn note:** 0 recognized machine-shape commits, 0 human commits since the 2026-09-03 20:14 boundary — the single commit (02ad2a9, the integration-zwnh4 capture) carries its task trailer. Nothing to re-align.

**Verifier observation, not acted on (scope):** ADR-0019 points 2 and 4 still carry the now-retracted "MobileApp-from-datacenter-IP" framing and call browser retrieval "escalation-ladder step 2" (it is step 3 after the ADR-0067 amendment). ADR-0061 Consequences has the same datacenter wording. Neither was in integration-zwnh4 sync list — a candidate for a small follow-up capture via `modeling`.

**Builder-side, outside the task (from integration-zwnh4 Notes):** after Steam recovery, check `store.steampowered.com/twofactor/manage` for the `(SteamKit2)` devices and `steamcommunity.com/dev/apikey` for an unrecognised key; deploy this change before the next Connect Steam; do not click Connect Steam unless an import reports "reconnect required". A fourth alert after this is live for one ordinary usage cycle is the trigger to climb the amended ladder.

**Harness notes:** (1) cached plugin 0.9.2 `checkpoint` again omitted the vacated `doing/` path from its manifest — staged explicitly, git recorded the move as a rename. (2) The worktree needed the root `node_modules` junctioned from the main tree for `npm run build` (removed via `rmdir` before `git worktree remove`; main copy verified intact). (3) Board is empty after this task — no ready work in any BC.

---

## 2026-09-04 10:53 -- Task verified and completed: integration-zwnh4 - Give the Steam Connect QR login a stable, honest device identity — a fixed device name, a "Mobile" website id and a fixed OS type instead of SteamKit2's per-deploy container-id defaults — and amend ADR-0067 with the corrected (home-IP, not datacenter) hypothesis after the third Valve alert

**Type:** Work / Task completion
**Task:** integration-zwnh4 - Give the Steam Connect QR login a stable, honest device identity — a fixed device name, a "Mobile" website id and a fixed OS type instead of SteamKit2's per-deploy container-id defaults — and amend ADR-0067 with the corrected (home-IP, not datacenter) hypothesis after the third Valve alert
**Summary:** The Steam Connect QR login now sends a fixed, honest device identity (a "Mediatheca" device name, STEAM_DEVICE_NAME-overridable, and a Mobile website id matching the MobileApp platform) instead of SteamKit2 per-deploy container-hostname defaults, and ADR-0067 is amended to retract the disproven datacenter-IP hypothesis in favor of the device-fingerprint one after the third Valve alert.
**Duration:** 18m
**Verification:** PASS (iteration 1)
**Files changed:** 6
**Tests added:** 8
**ADRs written:** none

---

## 2026-09-04 10:36 -- Batch started: [integration-zwnh4]

**Type:** Work / Batch start
**Tasks:** integration-zwnh4 - Give the Steam Connect QR login a stable, honest device identity — a fixed device name, a "Mobile" website id and a fixed OS type instead of SteamKit2's per-deploy container-id defaults — and amend ADR-0067 with the corrected (home-IP, not datacenter) hypothesis after the third Valve alert
**Parallel:** no (1 worker — integration-zwnh4 is the only ready task across every BC; nothing held back)

---

## 2026-09-04 10:35 -- Modeling / Captured: integration-zwnh4 - Steam Connect QR login gets a stable, honest device identity; ADR-0067 amended after the third Valve alert

**Type:** Modeling / Capture
**BC:** integration
**Filed to:** todo
**Summary:** The third Valve account alert (2026-09-03 18:54 CEST, Muenster DE) was traced in production container logs to the Connect Steam QR ceremony at 16:54:30 UTC on a container redeployed at 16:39 UTC — not to the import. The alert location proves the production host is residential, disproving ADR-0067's datacenter-IP hypothesis; the enumeration fixes (ADR-0066/0069) were already live. What SteamKit2 sends by default is the real fingerprint: DeviceFriendlyName = "{MachineName} (SteamKit2)" (the random container id per deploy), WebsiteID "Client" on a MobileApp/Android9 session. The task fixes SteamConnect.fs (fixed name, "Mobile" website id, fixed OS type, pure + tested), amends ADR-0067 in place (retract the IP half, discharge ladder step 1, insert this as the cheapest rung before browser retrieval, add the reconnect-loop note), and syncs the README/concept prose. Concrete enough for todo directly.

---

## 2026-09-03 20:14 -- Work session ended

**Type:** Work / Session end
**Duration:** 36m (first "Batch started" 19:38 → 20:14)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** games-t69rb: 1
**Commits:** 3 (batch start, task completion, this entry)
**Vision-conformance:** none — batch aligns with vision. The one shipped task is a Games detail-page UX change (persistent card column, Journal-first default tab) — media-experience work; it touches no Out-of-Scope (v1) item (no trailer playback added, no Books/Trakt/intelligence scope) and adds no admin-console scope.
**Batch mix:** 100% product-facing / 0% harness / 0% bookkeeping (1 task) — hand-classified; installed plugin 0.9.2 carries no `vacuum-guard.mjs`. `type: feature` → product-facing.
**Carry-over:** none — working tree clean, no registered worktrees remain. A stray unregistered `.worktrees/infrastructure-r8kqt/src/Server/obj/` residue (three dotnet build files locked during that session's teardown, 17:36) was found and deleted; `.worktrees/` removed.

**Session-start churn note:** 0 recognized machine-shape commits, 0 human commits since the 18:00 boundary — all six commits carry task trailers (infrastructure-r8kqt runbook records, administration-b3xqf rotation, games-t69rb capture). Nothing to re-align.

**Human-eye pending (games-t69rb):** "switching tabs does not visibly reflow or flash the card column" is unticked in the task file — builder check on a real game page. The Playwright spec `tests/e2e/game-detail-persistent-cards.spec.ts` was written but not executed by the verifier (build + Expecto 685/685 + Vitest 16/16 were).

**Harness notes:** (1) plugin 0.9.2's `checkpoint` manifest again did not fold in the vacated `doing/` path — staged explicitly, git recorded the move as a rename. (2) Worker's `FILES_CHANGED: 20` undercounted its own 22-path FILE_LIST (13 of them one-line `GameJournal.initialize` additions to server test fixtures, mechanical from the new DTO field). (3) Board is empty after this task — no ready work in any BC; vision.md has no "Open questions" section for the vacuum guard to surface.

---

## 2026-09-03 20:11 -- Task verified and completed: games-t69rb - Game detail page — keep the right-hand card column (Links, play facets, friends, …) mounted across the Overview/Journal tabs so switching only swaps the content column, and open on the Journal tab when the game's journal document already has content, Overview otherwise

**Type:** Work / Task completion
**Task:** games-t69rb - Game detail page — keep the right-hand card column (Links, play facets, friends, …) mounted across the Overview/Journal tabs so switching only swaps the content column, and open on the Journal tab when the game's journal document already has content, Overview otherwise
**Summary:** The game detail page two-column grid is now the unconditional page frame — the right-hand card column (Links, play facets, friends, catalogs) stays mounted at the same DOM node across the Overview/Journal tabs — and the page opens Journal-first when the game journal document already has non-blank content, computed server-side via a new shared JournalBlock.hasContent rule.
**Duration:** 32m
**Verification:** PASS (iteration 1)
**Files changed:** 20
**Tests added:** 9
**ADRs written:** none

---

## 2026-09-03 19:38 -- Batch started: [games-t69rb]

**Type:** Work / Batch start
**Tasks:** games-t69rb - Game detail page — keep the right-hand card column (Links, play facets, friends, …) mounted across the Overview/Journal tabs so switching only swaps the content column, and open on the Journal tab when the game's journal document already has content, Overview otherwise
**Parallel:** no (1 worker — games-t69rb is the only ready task across every BC; nothing held back)

---

## 2026-09-03 19:25 -- Modeling / Captured: games-t69rb - Game detail page — persistent right-hand card column across Overview/Journal tabs, Journal-first when the game has journal content

**Type:** Modeling / Capture
**BC:** games
**Filed to:** todo
**Summary:** The game detail page's right-hand cards (Links, play facets, friends, catalogs, …) currently live inside the Overview tab arm and vanish on the Journal tab; the task lifts them out so the tab only swaps the content column. Adds a once-per-load default-tab rule: land on Journal when the game's journal document has a non-blank block, Overview otherwise, recommended via a HasJournalContent flag on the GameDetail DTO. Concrete enough to file straight to todo (styleguide gate design-system-001 already done).

---

## 2026-09-03 18:00 -- Work session ended

**Type:** Work / Session end
**Duration:** 5m (first "Batch started" 17:55 → 18:00)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** administration-b3xqf: 1
**Commits:** 3 (batch start, task completion, this entry)
**Vision-conformance:** none — batch aligns with vision. The one shipped task is a documentation-only chore (README entry reframed as history, ADR-0058 retirement note); it adds no admin-console scope, pulls toward no Out-of-Scope (v1) item, and moves nothing away from Remaining v1 Work.
**Batch mix:** 0% product-facing / 100% harness / 0% bookkeeping (1 task) — `type: chore` touching a BC README and an ADR, which the helper's heuristic classes as harness rather than bookkeeping.
**Carry-over:** none — working tree clean, no registered worktrees remain, `.worktrees/` removed.

**Session-start churn note:** 0 recognized machine-shape commits, 1 human commit since the 17:40 boundary — `2f7e74a Merge branch 'fix-cutover'`, the builder's merge of the previous session's branch into main; it carries no content of its own beyond the already-trailed task commits it integrates. Touches no governed surface; nothing to re-align.

**Builder runbook still pending (from infrastructure-r8kqt):** Part B — delete the three server backups under `/app/data/backups` and the dev-machine stale inventory under `C:\Users\marco\app\mediatheca\backups\`; then `/deploy` and confirm the first boot logs zero `[StartupCutover]` lines with drift 0/7.

**Harness notes:** (1) the `checkpoint` verb rejected a fileList JSON with backslash-escaped `C:\...` paths when passed through Git Bash (`invalid-opts-json`); forward-slash drive-letter paths (`C:/...`) worked. (2) The source-repo `lib/task-lifecycle-cli.mjs` (0.9.2 tree) DID fold the vacated `doing/` path into the checkpoint manifest this time, unlike last session's cached plugin. (3) Board is empty after this task — no ready work remains in any BC.

---

## 2026-09-03 18:00 -- Task verified and completed: administration-b3xqf - Update the administration README's Offline demoted-event filter entry — EventLogFilter.fs and StartupCutover.fs it cross-references were both deleted by infrastructure-r8kqt

**Type:** Work / Task completion
**Task:** administration-b3xqf - Update the administration README's Offline demoted-event filter entry — EventLogFilter.fs and StartupCutover.fs it cross-references were both deleted by infrastructure-r8kqt
**Summary:** Reframed the administration README's Offline demoted-event filter bullet as settled history (purge executed 2026-08-05, tooling retired by infrastructure-r8kqt on 2026-09-03, pointers to the runbook and ADR-0058) and appended a Retirement note to ADR-0058 recording both the CLI subcommand and StartupCutover.fs's playSessionPhase guard as deleted.
**Duration:** 3m30s
**Verification:** PASS (iteration 1)
**Files changed:** 2
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-03 17:55 -- Batch started: [administration-b3xqf]

**Type:** Work / Batch start
**Tasks:** administration-b3xqf - Update the administration README's Offline demoted-event filter entry — EventLogFilter.fs and StartupCutover.fs it cross-references were both deleted by infrastructure-r8kqt
**Parallel:** no (1 worker — administration-b3xqf is the only ready task across every BC; nothing held back)

---

## 2026-09-03 17:51 -- Modeling / Promoted: administration-b3xqf - Update the administration README's Offline demoted-event filter entry — EventLogFilter.fs and StartupCutover.fs it cross-references were both deleted by infrastructure-r8kqt

**Type:** Modeling / Promote
**BC:** administration
**From → To:** backlog → todo

---

## 2026-09-03 17:51 -- Modeling / Refined: administration-b3xqf - Update the administration README's Offline demoted-event filter entry

**Type:** Modeling / Refine
**BC:** administration
**Status after:** todo
**Summary:** Grounded the stale-README follow-up against the tree: README line 28 is the only line naming the deleted `EventLogFilter.fs`/`StartupCutover.fs`; ADR-0052 already carries a retirement note, ADR-0058 does not; the runbook has its executed/retired header. Settled the open question in What: the entry is reframed as settled history (README's existing "retired"/"formerly" convention), the `StartupCutover.fs` compile-dependency anecdote is dropped in favour of a one-clause pointer to ADR-0058 (pointer over restatement), and a matching "Retirement note (2026-09-03)" is added to ADR-0058. Scope pinned to exactly two files, six machine-checkable criteria. No orchestrator round — pure documentation chore, findings were factual.
**Split into:** none
**ADRs written:** none

---

## 2026-09-03 17:40 -- Work session ended

**Type:** Work / Session end
**Duration:** 18m (first "Batch started" 17:22 → 17:40)
**Completed:** 1 (first-try PASS: 1, re-dispatched: 0, skipped: 0)
**Bounced:** 0
**Failed:** 0
**Escalated after verification:** 0
**Dispatches:** infrastructure-r8kqt: 1
**Commits:** 3 (batch start, task completion, this entry)
**Vision-conformance:** none — batch aligns with vision. The one shipped task retires temporary cutover machinery, a dead sync gate, and a fired one-shot CLI (net −1116 lines); it adds no admin-console scope, pulls toward no Out-of-Scope (v1) item, and moves nothing away from Remaining v1 Work.
**Batch mix:** 0% product-facing / 100% harness / 0% bookkeeping (1 task) — hand-classified; installed plugin 0.9.2 carries no `vacuum-guard.mjs`. `type: chore` touching real source (`Composition.fs`, `PlaytimeTracker.fs`, `Program.fs`, both fsprojs, four deleted modules) rather than purely bookkeeping surfaces.
**Carry-over:** none — working tree clean, no registered worktrees remain, `.worktrees/` removed.

**Session-start churn note:** one untrailed human commit since the last session-end boundary — `ed07f87 research for dashboard` (three research reports plus three root-level dashboard notes). Touches no governed surface; nothing to re-align. 0 recognized machine-shape commits, 1 human commit.

**Builder runbook pending (from infrastructure-r8kqt):** Part B — delete the three server backups under `/app/data/backups` and the dev-machine stale inventory under `C:\Users\marco\app\mediatheca\backups\`; then `/deploy` and confirm the first boot logs zero `[StartupCutover]` lines with drift 0/7. The task file's checkboxes for those criteria are deliberately unticked. New backlog item `administration-b3xqf` (administration README's Offline demoted-event filter entry now cross-references deleted files) was filed by the worker and indexed.

**Harness notes, carried forward:** (1) the `checkpoint` verb refuses every path as `outside-worktree` when the fileList is built from Git Bash's `$PWD` (POSIX `/c/...` form) — pass drive-letter paths. (2) Plugin 0.9.2's `checkpoint` manifest did not fold in the vacated `doing/` path; it was staged explicitly, and git recorded the move as a rename. (3) The main-tree `node_modules` junction was required again for `npm run build` and was unlinked before `git worktree remove --force`; main-tree `node_modules` verified intact afterwards (206 entries).

---

## 2026-09-03 17:35 -- Task verified and completed: infrastructure-r8kqt - Retire the one-shot cutover machinery and its backups once production has been stable for two weeks — delete StartupCutover.fs plus its tests and Composition call sites, revert ensureSafeCatchUp to Projection.startAllProjections, and remove the pre-cutover backup files from the server and dev volumes

**Type:** Work / Task completion
**Task:** infrastructure-r8kqt - Retire the one-shot cutover machinery and its backups once production has been stable for two weeks — delete StartupCutover.fs plus its tests and Composition call sites, revert ensureSafeCatchUp to Projection.startAllProjections, and remove the pre-cutover backup files from the server and dev volumes
**Summary:** Retired the one-shot startup-cutover machinery (StartupCutover.fs and its Composition.fs call sites), the dead PlaytimeTracker Steam-sync gate, and the fired EventLogFilter purge CLI, restoring the plain Projection.startAllProjections boot path; ADR-0052 and the purge runbook carry retirement notes. Builder-owned Parts A/B (live and dev backup deletion) and the post-deploy boot check remain as runbook steps.
**Duration:** 13m40s
**Verification:** PASS (iteration 1)
**Files changed:** 12
**Tests added:** 0
**ADRs written:** none

---

## 2026-09-03 17:22 -- Batch started: [infrastructure-r8kqt]

**Type:** Work / Batch start
**Tasks:** infrastructure-r8kqt - Retire the one-shot cutover machinery and its backups once production has been stable for two weeks — delete StartupCutover.fs plus its tests and Composition call sites, revert ensureSafeCatchUp to Projection.startAllProjections, and remove the pre-cutover backup files from the server and dev volumes
**Parallel:** no (1 worker — infrastructure-r8kqt is the only ready task across every BC; nothing held back)

---

## 2026-09-03 17:20 -- Modeling / Promoted: infrastructure-r8kqt - Retire the one-shot cutover machinery and its backups once production has been stable for two weeks — delete StartupCutover.fs plus its tests and Composition call sites, revert ensureSafeCatchUp to Projection.startAllProjections, and remove the pre-cutover backup files from the server and dev volumes

**Type:** Modeling / Promote
**BC:** infrastructure
**From → To:** backlog → todo

---

## 2026-09-03 21:05 -- Modeling / Refined: infrastructure-r8kqt - Retire the one-shot cutover machinery and its backups

**Type:** Modeling / Refine
**BC:** infrastructure
**Status after:** todo
**Summary:** Window-closed grounding pass. Both rollback windows (2026-08-17, 2026-08-19) have elapsed, so the Part A precondition was run read-only from the modeling session: 0 `StartupCutover] Phase` log lines in 24h, container up 3 days healthy, drift check 0 discrepancies across all 7 projections, and `/app/data/backups` holds exactly the three inventoried files. Recorded in Notes that the backups are now expired rollback points, so the one-way-ordering hazard no longer constrains sequencing — Part C (worker) and Part B (builder) may run in either order. Re-grounded every named symbol against the working tree: all present, only fsproj/Composition line hints drifted (noted; task already says re-locate by name). Settled `plan.md`'s disposition — it is tracked (commit 648db9c, "kept for the record"), not untracked as the 2026-08-04 note claimed; it stays, out of scope, same reasoning as the purge runbook. No orchestrator round — third refinement, findings were factual corrections grounded directly in source and production state.
**Split into:** none
**ADRs written:** none

---

