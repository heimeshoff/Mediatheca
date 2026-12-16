# Games

## Purpose
Owns the **Game aggregate** — video games with lifecycle status, play modes, family ownership, and Steam / HowLongToBeat metadata. Source of truth for "what am I playing", "how long did it take me", "who shares this title".

## Classification
**core** — One of the three media-type BCs.

## Actors
Single user.

## Ubiquitous language

- **Game** — a video game in the library. Carries a RAWG id (canonical metadata) — except an IGDB-only game created from the Similar games rail (games-ff2bb), which has no RAWG id at all (`RawgId = None`) and is identified by its IGDB id — and optionally a Steam appId, a RomM rom id (`RommRomId`, mirroring `SteamAppId` — games-rmxg2, ADR-0088) and/or an IGDB id (`IgdbId`, recorded by the similar-games adapter — integration-sk80c).
- **Status** — lifecycle position, exactly five states (remodeled 2026-08-01,
  games-status-vocabulary-reconcile): `Backlog | InFocus | Retired | Abandoned | Dismissed`.
  `Playing` never exists as a status — `InFocus` covers "actively playing" alongside
  near-future intent and want-to-recommend. `OnHold` was removed as a distinction that
  never mattered (existing OnHold games upcast to InFocus). `Retired` (renamed from
  `Completed`) means "played enough for now" — a contented stop, not necessarily beaten,
  return possible; distinct from `Abandoned` (stopped because it's actively boring).
  `Dismissed` is a Backlog game never intended to be played, soft-hidden from default
  lists, rendered as a muted badge variant. Any recognized play session (Steam sync or
  manual) promotes a game from **any** non-InFocus status — including Retired, Abandoned,
  Dismissed — to InFocus (task 048, reaffirmed in the same remodel). The single source of
  `In Focus` for games (unlike Movies/Series where it's a separate flag).
- **Play time** — total minutes played: `PriorPlayTimeMinutes` (accumulated before tracking
  began, dateless) plus the sum of every **play session** (below). Games-p6vkz (2026-08-01):
  play sessions are first-class events, not a republished total.
- **Play session** — one gaming day's worth of playtime for one game. Natural key `(gameSlug, gamingDay)` — no synthetic id; two deltas landing on the same day merge (summed), never overwrite. Source is `SteamSync`, `Manual`, or `RomM` (games-rmxg2, ADR-0088) — a `RomM`-sourced record additionally carries `RommSessionIds: Set<string>`, the ids of the contributing RomM sessions (empty for the other two sources).
- **Prior playtime** — playtime accumulated before session tracking began, recorded once per
  game (`Prior_play_time_recorded`, refused if already set). No date — never appears in the
  Journal diary, only in the total. A first Steam observation over 960 minutes (16h) is
  treated as prior playtime rather than a fabricated single-day session; at or under 960
  minutes it's dated correctly and recorded as a real session (`Games.PriorPlayTimeThresholdMinutes`).
- **Gaming day** — the calendar day a session is attributed to, offset from midnight by the
  sync hour plus a 30-minute grace window (`PlaytimeTracker.toGamingDay`), so a late-night
  session or an early-morning sync attribute to the previous day, not today.
- **Steam observed total** — `ActiveGame.SteamObservedMinutes`: prior playtime plus every
  Steam-sourced session delta *as originally recorded*, never reduced by a later correction,
  move, or removal. This is what makes the Steam sync's cursor derivable from the event log
  rather than external imperative state — see ADR-0050.
- **Family owner** — a friend who owns the game in their library / on shared accounts. Multiple allowed.
- **Played with (friend)** — friend has played this with the user. Grows via the manual `Add_played_with`/`Remove_played_with` commands, or is implied the first time a friend is attached to a **play-session** (above, games-zex36/ADR-0091) — session-friend removal never retracts it; only the manual `Remove_played_with` does.
- **HLTB hours** — three estimates from HowLongToBeat: main, main+extras, completionist.
- **Play mode** — the retired free-text predecessor to **play facets** (below),
  labels like "Singleplayer", "Co-op", "Competitive". Fully cut over as of
  games-v4nqe (ADR-0053): `Add_play_mode`/`Remove_play_mode`/`Categorize_game`
  (and the description/short-description/website-url/HLTB/Steam-last-played
  setters carried alongside the same emission cutover) are deleted from
  `GameCommand`; `Game_play_mode_added`/`Game_play_mode_removed`/
  `Game_categorized`/`Game_description_set`/`Game_short_description_set`/
  `Game_website_url_set`/`Game_hltb_hours_set`/`Game_steam_last_played_set`
  stay in the codec (old streams still deserialize) but their `evolve` and
  `GameProjection.handleEvent` arms are explicit no-ops, matching the
  `Game_store_added` precedent. `game_list.hltb_hours` and
  `game_detail.description`/`short_description`/`website_url`/
  `hltb_hours`/`hltb_main_plus_hours`/`hltb_completionist_hours`/`play_modes`/
  `steam_last_played` are dropped from the projection schema entirely.
  `genres` is deliberately NOT among them (ADR-0055, amending ADR-0043) — see
  **Identity card**, below.
- **Play facets** (ADR-0053) — seven typed facets (`Solo`, `CoopCouch`,
  `CoopOnline`, `VersusCouch`, `VersusOnline`, `RemotePlayTogether`, `Vr`)
  superseding the 302-distinct-string `play_modes` free text. Two-fold:
  `PlayFacets` is the **cache-derived default**, mechanically derived from
  Steam Store category ids (`FacetDerivation.deriveFacets`,
  `src/Server/FacetDerivation.fs`) and written to `game_metadata_cache`'s
  facet columns by a resumable throttled backfill job (`GameFacetBackfill.fs`)
  or imperatively at Steam-fetch command time (`Api.fs`/`PlaytimeTracker.fs`,
  games-v4nqe) — never carried by an event. `PlayFacetsOverride` is the
  **manual correction**, event-sourced (`Game_play_facets_overridden` /
  `Override_play_facets`) for non-Steam games and for correcting Steam's own
  mis-categorization; all seven fields are `option`, `None` meaning "defer to the cache".
  `FacetDerivation.merge` composes the two at query time (override wins where set),
  wired into both `GameListItem.PlayFacets` and `GameDetail.PlayFacets`/
  `PlayFacetsOverride` (games-v4nqe) — the client must send the raw
  `PlayFacetsOverride` back on the next `overrideGamePlayFacets` call, never the
  merged `PlayFacets` value (that would freeze every cache-derived field as a
  permanent manual override). See ADR-0053 and ADR-0054 (the live-verified
  Steam category-id table, including the one judgment call the source
  decision log left open: a bare "Multi-player" tag with no other
  multiplayer signal resolves to `CoopOnline`).
  **UI (games-j6wkr):** `Components/PlayFacetsDisplay.fs` is the shared
  badge/control vocabulary consumed by `Pages/GameDetail` (hero badges + a "Play
  Facets" panel of seven Auto/On/Off segmented controls, VR getting the
  4-option Auto/No VR/Supported/VR only variant) — `Pages/Games`, which used to
  render the badges on list cards with a client-side facet filter, was deleted by
  design-system-fryq7; the Dashboard's per-media Games tab has no play-facet
  badges or filters of its own. Badges cap at 4 — Solo,
  Co-op (couch/online sub-label), Versus (couch/online sub-label), and a
  standalone Couch summary badge that fires on any couch-playable mode.
  Segmented controls always render the merged `PlayFacets` for display but
  POST a single-field-changed `PlayFacetsOverride`, built via
  `Shared.PlayFacetsOverride`'s `withX` functions (`GameDetail/State.fs`'s
  `Override_*` message arms) — the ADR-0053 trap guard, covered by
  `PlayFacetsOverrideTests.fs`.
- **Deck compatibility** (`DeckCompatibility`, games-b8xnw, ADR-0043/ADR-0045/ADR-0059) —
  Steam's own Deck-readiness verdict (`Verified`/`Playable`/`Unsupported`/`Unknown`),
  cache-tier only — no event, no override, no aggregate involvement at all (unlike
  play facets, this isn't something Marco is likely to know better than Valve's own
  testing). Written to `game_metadata_cache.deck_compat` by a resumable throttled
  backfill job (`GameDeckCompatBackfill.fs`, reusing `GameFacetBackfill.fs`'s shape)
  walking its OWN cursor column, `deck_compat_fetched_at` — deliberately separate from
  the play-facets backfill's `fetched_at`, since the two jobs run on independent
  schedules against different sources and a shared cursor would let one job's stamp
  silently exempt the other's work for the same game. The unofficial
  `ajaxgetdeckappcompatibilityreport` endpoint this feature was originally framed
  around is DEAD (verified live, ADR-0059) — Valve retired it; the verdict is scraped
  instead from the `data-hardwarecompatibility="{...}"` attribute embedded in each
  store app page's own HTML (`Steam.fs`'s `getDeckCompatibility`/
  `decodeDeckCompatFromHtml`/`mapDeckCompatCategory`), which needs Steam's age-gate
  cookies to render for Mature-rated titles. Read straight through (no merge) into
  `GameListItem.DeckCompat`/`GameDetail.DeckCompat`, rendered as a colored badge
  alongside the play-facet badges (`Components/PlayFacetsDisplay.fs`'s
  `deckCompatBadge`) — `Unknown` renders nothing.
- **Metadata cache slice** (games-v4nqe) — description/short_description/website_url,
  cache-only (`game_metadata_cache`, `MetadataCache.upsertGameIdentityCard`/
  `tryGetGameIdentityCard` — the type's own name predates this rename and is kept for
  now). Written by the creation code path immediately after `Add_game` succeeds
  (never `GameProjection.handleEvent` — ADR-0045's hard constraint) and by every
  Steam-fetch call site thereafter, scoped to an `INSERT ... ON CONFLICT DO UPDATE`
  slice that never touches the facet/category-id/`fetched_at` columns on the same
  row. `genres` is deliberately NOT in this slice — see **Identity card**, below.
- **Identity card** (ADR-0043's term) — an externally-sourced field that stays a
  `game_list`/`game_detail` projection column, read directly, never cache-joined,
  because it is written exclusively by an event that carries it and never by a
  refresh path: `Name`, `Year`, `CoverRef`/`BackdropRef`, `Genres`. `games-v4nqe`
  iteration 1 briefly moved `Genres` to the cache slice above; ADR-0055 reverted
  that — no refresh path in this codebase ever re-derives Game genres (RAWG genre
  search only ever runs at creation time), so it fails the cache tier's
  re-derivability test and stays here, matching Series' identity-card treatment of
  its own `Genres` (ADR-0048).
- **Release date** (`ReleaseDateInfo`, games-ev65k, ADR-0043/ADR-0045/ADR-0060) — Steam's own
  release-date fact for a Steam-linked game, cache-tier only — no event, no override (like
  Deck compatibility, this isn't a user judgment call). `game_metadata_cache` carries the raw
  Steam display string (`release_date_raw`, always shown verbatim — "25 Oct, 2026"/"October
  2026"/"2026"/"Coming soon"), a best-effort parsed sortable ISO date
  (`release_date_parsed`, `ReleaseDateParsing.tryParseSortable` — month-year sorts as the 1st of
  that month, bare year as 1 January, unparseable/TBA stays `NULL`; ADR-0060 records the
  reasoning), and Steam's own `coming_soon` flag. Written by the creation code path and every
  Steam-fetch call site in `Api.fs` (mirroring how those same sites already write play facets)
  and by a resumable throttled backfill (`GameReleaseDateBackfill.fs`) walking its OWN
  `release_date_fetched_at` cursor. Unlike the facets/Deck-compat backfills' permanent
  "never fetched" cursor, this one's steady-state candidate query
  (`MetadataCache.findGamesNeedingReleaseDateBackfill`) keeps re-polling a game while it is
  still `coming_soon`, unparseable, or future-dated — self-draining only once a game is
  confirmed released with a past parsed date, so slipped release dates correct themselves.
  `GameProjection.readReleaseDateInfo` computes `IsUnreleased` once, server-side
  (`ComingSoon OR a parsed date still in the future` — deliberately NOT "unparseable implies
  unreleased", see ADR-0060) — the single flag the list-card badge
  (`Components/PlayFacetsDisplay.fs`'s `releaseDateBadge`), the detail-page treatment
  (`releaseDateHero`), and the Dashboard Games tab's Upcoming rail (moved off the standalone Games list page — deleted by design-system-fryq7 — onto the Dashboard by intelligence-qh8mj) (`GameProjection.getUpcomingGames`,
  soonest-first, TBA/unparseable last, absent when nothing is unreleased) all share, so the
  three surfaces can never disagree about what counts as upcoming.
- **Stores** — e.g. Steam, GOG. A game can be in multiple.
- **Steam library date** — when the game first appeared in the user's Steam library (sync metadata).
- **Search source toggles** (games-k3vps) — the global search modal's Games tab can pull from
  RAWG and/or Steam store search, chosen per-search via two session-local checkboxes (RAWG
  checked, Steam unchecked by default on every open — never persisted). `searchSteamGames`
  (`Shared.fs`) is a thin `Steam.searchSteamByName` wrapper mirroring `searchRawgGames`'s
  `(query, year option)` shape; `searchSteamForGame` (the slug-bound re-link flow on an
  already-imported game's detail page) is unchanged and unrelated. Importing a Steam search
  result goes through `addGameFromSteam` -> `Api.addGameFromSteamCore`, which mirrors the
  Steam-library import's "no match — create new game" branch: `Name`/`Year`/`Genres` (`[]` —
  no RAWG lookup in this path) ride `Add_game`, `Game_steam_app_id_set` follows, and
  description/short_description/website_url/facets land in `game_metadata_cache` via the
  creation code path directly (never `GameProjection.handleEvent`, ADR-0043/ADR-0045).
  Duplicate detection (by `steam_app_id` then case-insensitive name) reuses the existing
  `AddGameOutcome`/`Duplicate_found` shape so the client's one duplicate-prompt flow ("open
  existing" / "add as duplicate" / cancel) serves both RAWG and Steam imports. Cross-source
  dedup between simultaneous RAWG and Steam results is deliberately out of scope — both render
  in the merged poster grid with a RAWG/Steam source badge, and the user picks which to import.
- **Game detail page layout** (games-t69rb): the two-column grid is the page frame, not a per-tab concern — the right-hand card column (Links, play facets, friends/family owners, catalogs, …) is mounted unconditionally beside the content column; only the content column's children swap between the Overview and Notes tabs (`Pages/GameDetail/Views.fs`). **Notes-first default:** a game opens on the Notes tab if its notes document already has content, Overview otherwise — server-computed once per `getGameDetail` call as `GameDetail.HasNotesContent` (`JournalBlock.hasContent` in `Shared.fs`, re-derived fresh from `notes_blocks` (Curation) every time, never cached — ADR-0043's re-derivability test; a block counts as content if it carries non-whitespace `Content` or an `ImageRef`/`Url`). The rule applies only on a page's first load for a game (`GameDetail/State.fs`'s `Game_loaded`, gated on `model.Game.IsNone`) — never on the refetches every command triggers afterward, so a tab the user picked by hand survives a status/rating/friend edit. Navigating to a different game re-applies the rule, since the root `State.fs` re-runs `Pages.GameDetail.State.init` (resetting `Game` to `None`) on every slug change. The cover/backdrop image picker (opened by "Change cover"/"Change backdrop") also offers manual control alongside the candidate grid — an upload-a-file input and a paste-a-URL field (games-hm3sf) — both converging server-side on one shared validate-save-command helper (`Api.fs`'s `saveGameImageAndReplace`) that writes the fixed `posters/game-{slug}.jpg`/`backdrops/game-{slug}.jpg` ref and fires `Game_cover_replaced`/`Game_backdrop_replaced` exactly as a picked candidate does.
- **Description sanitizer** (games-r1tx4) — one shared HTML-subset sanitizer (`DescriptionSanitizer.sanitize`, lifted out of `Audible.fs`; allowlist `p`/`br`/`b`/`strong`/`i`/`em`/`ul`/`ol`/`li`, attributes always dropped, every other tag unwrapped to its own text) is shared by `Audible.fs`, `Steam.fs` (sanitizes `about_the_game`/`detailed_description` at decode time via `Steam.storeDescription`), and `Rawg.fs`. Its sanitized output only ever lands in the `game_metadata_cache` identity card (`MetadataCache.upsertGameIdentityCard`), written imperatively on every creation path (RAWG's `addGame`, and all Steam creation sites: `runSteamFamilyImport`'s new-game branch, `addGameFromSteamCore`, the Steam library import's new-game branch, and `PlaytimeTracker`'s scheduled-sync new-game path, and IGDB's `addGameFromIgdbCore`, whose plain-text `summary` is written as-is) — never the `ProjectionHandler` (ADR-0045). The `Game_added_to_library` event payload's `Description` field stays plain text on every one of those paths — Steam sites project the sanitized HTML down through `DescriptionSanitizer.toPlainText` (turns `<br>`/`</p>`/`</li>` into a newline, drops every other allowed tag, collapses repeat newlines, trims) before it rides the event; RAWG already wrote the plain `description_raw`. No HTML ever rides an event (ADR-0043), on any source. `src/Client/Pages/GameDetail/Views.fs` renders both `game.Description` and `game.ShortDescription` (cache-sourced) through `RichText.render` instead of `prop.text`.
- **Description backfill** (games-fffvm, ADR-0043/ADR-0045/ADR-0081) — a fourth resumable throttled backfill (mirroring `GameFacetBackfill.fs`/`GameDeckCompatBackfill.fs`/`GameReleaseDateBackfill.fs`) that re-fetches every already-cached game's description through games-r1tx4's sanitizer: Steam-linked via the storefront (`Steam.storeDescription`, already sanitized at decode time), RAWG-only via RAWG's game-details endpoint (`Rawg.getGameDetails`, sanitized by the job itself — `Description` falling back to `DescriptionRaw`). Walks its OWN `description_fetched_at` cursor (`MetadataCache.findGamesNeedingDescriptionBackfill`, a LEFT JOIN — the RAWG-only legacy population games-v4nqe's seed never created a row for is still a candidate), stamped by `MetadataCache.stampDescriptionFetched` exactly when a sanitizer-output description is genuinely written — never on a short_description/website_url-only refresh (`Api.fs`'s `updateGameIdentityCache` stamps iff its `description` parameter is `Some`; `upsertGameIdentityCard` itself stays stamp-free since it's shared with description-less refreshes). Steam wins when a game has both a `steam_app_id` and a `rawg_id`; both ids are read from `game_detail`, never `game_metadata_cache`'s own stale one-time-seeded `rawg_id`. A blank RAWG API key skips a RAWG candidate without an HTTP call, counted separately in `BackfillResult.Skipped` (neither an error nor a success). Registered as the `"Game description backfill"` `JobSpec` at `description_backfill_hour` (default 08:00 local, an hour clear of the release-date backfill's 07:00).
- **Deck-compat retry backoff** (games-wkyf0, ADR-0084) — a fetch that returns `Error` (store page without the `data-hardwarecompatibility` attribute — delisted apps, age-gate redirects, tools/DLC) or throws no longer gets retried every single night forever. `game_metadata_cache.deck_compat_failed_attempts`/`deck_compat_last_attempt_at` (bookkeeping only — `deck_compat`/`deck_compat_fetched_at` above stay untouched by a failure) drive `MetadataCache.findGamesNeedingDeckCompatBackfill`'s own backoff: a game with N failed attempts is skipped until `min(2^N, 30)` days have passed since its last attempt (2, 4, 8, 16, then a flat 30-day ceiling), and every failure kind — a Steam `Error` result and an unhandled exception alike — backs off the same way on purpose (ADR-0084: one rule is easier to pin than an unevidenced transient/permanent classifier, and the badge is never time-critical). A genuine success (`MetadataCache.upsertGameDeckCompat`) resets both bookkeeping columns; ADR-0084 amends ADR-0059's 'same retry semantics as GameFacetBackfill' claim, which no longer holds for this job. The backfill takes its clock as a parameter (`GameDeckCompatBackfill.runBackfill`'s `now`), so the backoff is testable without sleeping; `BackfillResult` and the scheduled job's summary line report a failed fetch (`Failed`) separately from a success and an exception (`Errors`).
- **Deck-compat age-based re-check** (games-kfpqp, ADR-0087) — a second cohort in `MetadataCache.findGamesNeedingDeckCompatBackfill`, next to the never-fetched one: a game whose recorded verdict's age exceeds a per-verdict limit (Unknown 30 days, Playable/Unsupported 90, Verified 180 — shorter for the verdict most likely still in flux, longer for a confirmed-working game least likely to regress) is re-fetched so a Valve verdict change (Unknown becoming Playable/Verified, a Playable-to-Verified bump, a downgrade) reaches an already-stamped game — until now nothing ever revisited a game once `deck_compat_fetched_at` was stamped. Capped at 25 due re-checks per run, oldest `deck_compat_fetched_at` first, counted only after games-wkyf0's failed-attempt backoff filter (a due re-check still inside its backoff never consumes a cap slot) — the never-fetched cohort stays uncapped, so a newly added game is still picked up the next morning. A successful re-check overwrites `deck_compat` and re-stamps `deck_compat_fetched_at` via `upsertGameDeckCompat`, which now takes the job's injected `now` instead of stamping `DateTime.UtcNow` itself, so the stamp and the age-limit comparison share one clock; a failed re-check goes through the same `recordDeckCompatFailedAttempt` backoff as a never-fetched game, leaving the recorded verdict/stamp untouched. `BackfillResult` gains `Rechecks` (candidates from the re-check cohort) and `VerdictsChanged` (successful re-checks whose verdict differs from the one on record), both broken out in the scheduled job's summary line alongside first fetches, `Failed`, and `Errors`. A stored `deck_compat` that is NULL or unrecognised decodes as Unknown for age-limit purposes. The intervals and the cap are plain constants next to the cursor query, not settings — cheap to tune once real Valve verdict-change data exists.
- **Play-session friends** — friends attached to an individual play session (games-zex36, ADR-0091), separate from the game-level **Played with** set below. `ActiveGame.PlaySessionFriends: Map<string, Set<string>>` (gaming day -> friend slugs) is a parallel map, not a richer `PlaySessions` value — its keys are always a subset of `PlaySessions`' keys and it never holds an empty set. `Friend_added_to_play_session`/`Friend_removed_from_play_session` are the events; `Play_session_moved` carries (unions) a day's friends to its destination, `Play_session_removed` drops the day's friends outright (load-bearing — otherwise a later session recorded on the same day would inherit the old friends). Adding a friend to a session also adds them to **Played with** the first time, emitted by `decide` as a second event (`Game_played_with`) in the same call, never derived in `evolve` or a read model.
- **Similar games** — a game's ordered "More like this" list (sourced from Steam for a Steam-linked game; a game without a Steam appId gets its list from IGDB instead, only when an IGDB credential is stored — integration-sk80c; an IGDB entry's Steam appId is nullable). A third party's description, so cache tier (ADR-0043): tables `similar_game_cache` (per game slug and position) and `similar_game_fetch` (per-game fetched-at stamp), never an event, never touched by projection rebuilds. Fetched on demand and refreshed when older than 30 days (stale copy served while refreshing), not by a backfill (ADR-0092). Covers are hotlinked from Steam's CDN for Steam entries and from IGDB's image CDN (`images.igdb.com`, `t_cover_big`) for IGDB entries. The `SimilarGame.InLibrary` mark is computed at read time by IgdbId or Steam appId (exact ids, never by name) and never cached.
- **Find in RAWG** (games-wn573) — the Similar games preview action for a not-owned entry. For an entry with no Steam appId and no IGDB id it is the primary action; for an IGDB entry without a Steam appId (games-ff2bb) it is the secondary action beside the primary IGDB "Add to library". It closes the preview and opens the game search modal on the Games tab with the entry's name as the query, so the user picks the RAWG match and adds it through the normal search-modal flow. Entries with a Steam appId keep the direct Steam "Add to library" action.
- **Add from IGDB** (games-ff2bb) — the third game creation path, beside RAWG's `addGame` and Steam's `addGameFromSteam`: `addGameFromIgdb` (`AddGameFromIgdbRequest = { IgdbId; SkipDuplicateCheck }`) -> `Api.addGameFromIgdbCore`. The server fetches the game from IGDB itself (one throttled `POST /v4/games`); with no stored IGDB credential it returns Error before any call or write. Duplicate check by `IgdbId`, then exact case-insensitive name (`Duplicate_found`), skipped by `SkipDuplicateCheck`. It emits `Add_game` (`RawgId = None`, `RawgRating = None`, genres from IGDB, plain-text `summary` as `Description`, `Year = 0` when IGDB has no release date) followed by the idempotent `Set_igdb_id` — no new event. The cover (`posters/game-{slug}.jpg`) and backdrop (first artwork, else first screenshot; `backdrops/game-{slug}.jpg`) are downloaded into the local image cache, `None` on absence or failure without failing the add. The identity card (`MetadataCache.upsertGameIdentityCard`) is written on this creation path with the summary (ADR-0043/ADR-0045); no RAWG lookup and no play facets from IGDB. In the Similar games preview an IGDB entry without a Steam appId shows "Add to library" as the primary action, keyed by the rail key (negated IGDB id).

## Aggregates

- **Game** — protects: status transitions follow the lifecycle DU; play time settable any time after `Game_added_to_library`; family owners and played-with are sets. HLTB hours are no longer aggregate-settable (games-v4nqe demoted `Set_hltb_hours`/`Game_hltb_hours_set` — HLTB hours are cache-derived, `MetadataCache.upsertGameHltbHours`). Play time is a two-fold: `TotalPlayTimeMinutes` (`PriorPlayTimeMinutes` + Σ session minutes, what the user asserts happened) and `SteamObservedMinutes` (what Steam has told us, never reduced by correction/move/removal) — the second fold is what makes the Steam sync cursor derivable rather than externally-guarded state (ADR-0050). A parallel cursor, `ImportedRommSessionIds` (a `Set<string>` of RomM session ids already imported, also never reduced by a later edit), gives `RomM`-sourced sessions the same idempotent-sync property, keyed on session identity rather than a running total (games-rmxg2, ADR-0088). `PlayFacetsOverride` (ADR-0053) is cache-blind by construction: no invariant here ever reads `game_metadata_cache`, so a redundant-but-harmless override is accepted as normal, self-correcting state, not refused. Only recording a *new* session promotes to InFocus; correcting, moving, removing a session, or recording prior playtime never does.

## Key events

`Game_added_to_library`, `Game_categorized` (legacy, evolve/projection no-op since games-v4nqe), `Game_cover_replaced`, `Game_backdrop_replaced`, `Game_personal_rating_set`, `Game_status_changed`, `Game_hltb_hours_set` (legacy, evolve/projection no-op since games-v4nqe), `Game_store_added`/`Game_store_removed` (legacy, evolve/projection no-op since the pre-existing four-part-rule precedent), `Game_family_owner_added`, `Game_family_owner_removed`, `Game_recommended_by`, `Game_recommendation_removed`, `Want_to_play_with`, `Removed_want_to_play_with`, `Game_played_with`, `Game_played_with_removed`, `Game_steam_app_id_set`, `Game_play_time_set` (legacy, evolve no-op since games-p6vkz), `Prior_play_time_recorded`, `Play_session_recorded`, `Play_session_minutes_corrected`, `Play_session_moved`, `Play_session_removed`, `Steam_observed_total_reconciled`, `Game_description_set` (legacy, evolve/projection no-op since games-v4nqe), `Game_short_description_set` (legacy, same), `Game_website_url_set` (legacy, same), `Game_play_mode_added`/`Game_play_mode_removed` (legacy, evolve/projection no-op since games-v4nqe — superseded by `Game_play_facets_overridden`), `Game_steam_library_date_set`, `Game_steam_last_played_set` (legacy, evolve/projection no-op since games-v4nqe — redundant with `game_play_session`, derived at query time), `Game_play_facets_overridden` (ADR-0053 — the play-facets manual correction).

All "legacy, evolve/projection no-op" events stay in the codec (`Games.Serialization`
still deserializes them; `evolve`/`GameProjection.handleEvent` are explicit no-ops,
the `Game_store_added` precedent) so pre-cutover event streams keep replaying without
error or corrupted state — only their commands are gone.
- `Game_romm_rom_id_set` (games-rmxg2, ADR-0088) mirrors `Game_steam_app_id_set` — links a game to its RomM rom id, backing `GameProjection.findByRommRomId`.
- `Game_igdb_id_set` (integration-sk80c) mirrors `Game_romm_rom_id_set` — records the IGDB id the similar-games adapter resolved (from RomM's `igdb_id` or a strict name + year search); command `Set_igdb_id` is idempotent; backs `GameProjection.findByIgdbId` and the `game_detail.igdb_id` column.
- `Friend_added_to_play_session`/`Friend_removed_from_play_session` (games-zex36, ADR-0091) — attach/detach a friend on one gaming day's session; the projection's `game_play_session_friend` table (owned by `PlaySessionProjection`) mirrors `game_play_session`'s natural-key, no-synthetic-id shape.

## Key commands

Direct counterparts to the still-live events above (see `Games.fs` for the full
list). `Categorize_game`, `Set_hltb_hours`, `Set_description`,
`Set_short_description`, `Set_website_url`, `Add_play_mode`, `Remove_play_mode`,
`Set_steam_last_played` are deleted from `GameCommand` (games-v4nqe) — their
event counterparts above are legacy-only now.
- `Add_friend_to_play_session`/`Remove_friend_from_play_session` (games-zex36) — the play-session-friend counterparts to `Add_played_with`/`Remove_played_with`; refused with `Error "Play session not found"` if the named day has no session.

## Relationships with other contexts

- **Upstream of:** Journal (publishes play-time changes / status transitions used to derive play sessions), Intelligence.
- **Downstream of:** Friends.
- **Downstream of:** Integration (RAWG metadata adapter, Steam adapter, HLTB adapter — see also `PlaytimeTracker.fs`).
- **Consumed by:** Curation.

## Frontend gate

Frontend tasks in this BC **must** `depends_on` the design-system styleguide task. See [[design-system]].

## Open questions

None currently. (games-p6vkz, 2026-08-01, closed the standing question about
modeling play sessions as first-class events — see ADR-0050.)
