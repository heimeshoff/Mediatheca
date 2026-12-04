---
id: series-rb4nx
title: Dashboard series card shows the default rewatch session instead of all sessions combined (yellow season rail, episode dots, Next Up, Play). Hovering the friend avatars shows the series' other sessions as greyer rings, and clicking one switches the card to that session for this view only.
status: done
type: feature
context: series
created: 2026-12-04
completed:
depends_on: [design-system-001, design-system-mz9v7]
blocks: []
tags: [dashboard, ui, read-model, series, rewatch-session]
related_adrs: [0048, 0046]
related_research: []
prior_art: [series-ww1rb, series-k4zpn]
---

## Why

The dashboard series card (`seriesNextEpisodeCard` → `DesignSystem` next-episode hero) mixes two scopes.
The friend avatars come from the **default rewatch session**. The yellow season rail and episode dots
(`SeasonsTouched`, `CurrentSeasonWatched`) count an episode as watched if *any* rewatch session watched it.
The Next Up episode (from the `series_next_up` view, ADR-0046) also combines every session. When the builder
rewatches a series with a different person, the card shows progress from all those runs together, which
matches no single run.

## What

1. **Default session scoping.** Every watch-state field on a dashboard series card describes **one** rewatch
   session, by default the series' default rewatch session: `SeasonsTouched`, `CurrentSeasonWatched`,
   `CurrentSeasonNumber`, `ActiveSeasonIndex`, the current-season Next Up index, the Next Up season/episode/title,
   episode still/overview, `JellyfinEpisodeId` (Play target), and the watched/total counts. The Next Up rule
   (furthest-watched frontier, series-k4zpn) is the same; only its input is limited to that session's watch
   records. This changes the scope stated in the Series README's **Next Up** entry for the dashboard. Update
   that entry: the dashboard now scopes to the default rewatch session, as the series-detail page scopes to
   its selected session. The `series_next_up` view and its other users are not changed.
2. **Per-session payload.** `DashboardSeriesNextUp` carries the data for **every** rewatch session of the
   series (id, name, is-default, friends, plus the scoped watch-state/Next Up fields above), so switching
   sessions on the client needs no extra round trip. Build it at query time in
   `SeriesProjection.getDashboardSeriesNextUp` (ADR-0048). Use grouped queries over the whole dashboard slug
   set, as series-ww1rb does, not one query per series. The shape is up to the worker. One option is a
   `Sessions` list with the default session's values still filling the existing top-level fields.
3. **Session switcher on the card.** The top-left avatar stack shows the **displayed** session's people.
   A solo session (no friends) shows a neutral **"You"** placeholder avatar, so every session has something
   to hover and click.
   - If the series has more than one rewatch session, hovering the avatar stack shows each **other** session
     as its own avatar group with a **greyer ring** (muted, not the active `ring-white/30`).
   - Clicking another session's group switches the whole card (rail, dots, Next Up label, still, Play target,
     shown avatars) to that session.
   - The choice is **view-only client state**: no command is sent, the series' default session is unchanged,
     and the card resets to the default when the page reloads.
   - With only one session, hovering does nothing new.
   - Clicking an avatar of the **displayed** session still goes to that friend's page, as it does today. The
     "You" avatar has no link.

## Acceptance criteria

- [ ] `getDashboardSeriesNextUp` scopes the default-session watch-state and Next Up fields to the default rewatch session. A server test proves it: a series with two sessions, where the non-default session watched episodes the default did not, shows only the default session's episodes as watched, and its Next Up follows the default session's frontier.
- [ ] The DTO carries every rewatch session of each dashboard series, each with its own scoped watch-state/Next Up fields, friends and default flag. A server test covers a series with 3 sessions (one solo).
- [ ] The rewatch-session payload is gathered with grouped queries over the dashboard slug set, with no per-series query loop (check by reading the code).
- [ ] The client switches sessions with a pure update function covered by a client unit test (`npm run test:client`). Selecting a session changes the rendered progress props and Next Up label to that session's values. Initial state is the default session, and the selection is never sent to the server.
- [ ] A solo displayed session renders a "You" placeholder avatar in the avatar stack.
- [ ] With more than one session, hovering the avatar stack shows the other sessions as avatar groups with a muted/greyer ring. With one session, nothing extra appears. [human-eye]
- [ ] Clicking another session's group re-renders the card's yellow rail, episode dots, Next Up label, still and Play target for that session, with no page reload or navigation. [human-eye]
- [ ] Series README **Next Up** entry updated to state the dashboard's default-session scoping.
- [ ] `npm run build`, `npm test`, and `npm run test:client` pass.

## Notes

- The builder chose (2026-12-04): Next Up and Play follow the displayed session; solo sessions appear as a "You" avatar; the switch is view-only and resets on reload. It never sends `Set_default_rewatch_session`.
- Prior art: series-ww1rb added the rail/dots fields (it defined them as "any rewatch session", which this task changes). series-k4zpn defined the frontier rule.
- The Series-tab "Next Up" list (`seriesNextUpItemEnhanced`) reads the same DTO, so it also shows the default session after this change. It gets no switcher, because the switcher only belongs on the hero card's avatar stack.
- Use the paper-overlay rules (ADR-0016) only if the hover reveal turns into a floating panel. An inline expanding avatar row is fine, and is probably closer to "pop out as rings".
- Hover does not exist on touch devices. For mobile, a tap on the avatar stack can toggle the reveal; the worker should pick something reasonable and keep it consistent with the design system.

## Verifier note (iteration 1)

**REASONS:**
- Criterion 2 not covered as written: the 3-session server test (tests/Server.Tests/SeriesProjectionReadsTests.fs:399-421) creates "with-bob"/"with-carol" via `createRewatchSession`, which hard-codes `FriendSlugs = []` (lines 112-118) — all three sessions are solo; no assertion checks any session's `Friends` resolve to real `FriendRef`s (slug, name, image).
- The diff replaces `resolveFriendRefs` with a grouped `friendMap` lookup (`anyFriends`/`friendMap`/`friendRefsOf`) and moves top-level `WatchWithFriends` onto `d.Friends`; no test seeds a rewatch session with friends, so a break in per-session or top-level friend resolution would pass every test.
- Criterion 5 ("You" placeholder for a solo displayed session) is not [human-eye] yet has no test and no manual-exercise note; logic sits in private `avatarsOf`/`youAvatar` in src/Client/Pages/Dashboard/Views.fs.
- Checked and fine: criterion-1 scoping test; grouped IN(...) queries with no per-series loop; frontier rule matches `series_next_up` restricted to one session; client update returns `Cmd.none` with test; initial state = default; muted ring only on group-hover/focus-within with non-empty `OtherSessions`.
- Minor: `SessionSwitch.select` doc comment (src/Client/Pages/Dashboard/Types.fs) says selecting the default clears the entry, but code always `Map.add`s — fix comment or code.

**SUGGESTED_FIX:** In the 3-session server test, create at least one non-default session with friend slugs and seed matching `friend_list` rows (a `createRewatchSession` variant taking `FriendSlugs`). Assert that session's `Friends` resolve to the right slug/name/image, the solo session has none, and top-level `WatchWithFriends` equals the default session's friends. Add a client test for the "You" placeholder: extract the friends→avatars mapping into a testable pure function and assert an empty friend list yields a single "You" avatar with `Href = None`.

**ITERATION_HINT:** likely-fixable

## Verifier note (iteration 2)

**REASONS:**
- Gap (a) only half closed: per-session friend resolution is now truly tested ("with-bob" seeded `friend_list` rows, slug/name/image asserted).
- But the top-level `WatchWithFriends` assertion (`Expect.equal dto.WatchWithFriends def.Friends`) is vacuous — the default session in that test has no friends, so both sides are `[]`. SeriesProjection.fs:1343 sets `WatchWithFriends = []` and only line 1544 (`WatchWithFriends = d.Friends`) fills it; deleting or misrouting 1544 passes all 1107 server tests.
- That field is production-relevant: the Series-tab Next Up list renders friend pills from `item.WatchWithFriends` (Views.fs:2092-2096) without going through `SessionSwitch.apply`; a default session with friends is a real case (`Rewatch_session_friend_added` targets any rewatch id).
- Gap (b) closed (`SessionSwitch.avatarsOf []` → one "You" avatar, `Href = None`, tested, used by Views.fs). Gap (c) closed.
- Everything else checks out; `npm run build`, `npm test` (1107), `npm run test:client` (23 files, 162 tests, clean-path copy) all pass.

**SUGGESTED_FIX:** In the 3-session server test (or a new one), give the DEFAULT session at least one friend (e.g. `Series.Rewatch_session_friend_added` for rewatch id "default" plus a seeded `friend_list` row), then assert `dto.WatchWithFriends` is that non-empty resolved list (slug, name, image) and differs from bob's friends, so dropping/misrouting `WatchWithFriends = d.Friends` fails.

**ITERATION_HINT:** likely-fixable

## Outcome

The dashboard series card (All-tab "Next episode" hero) now describes ONE rewatch session instead of the union of all sessions.

**Server** (`src/Server/SeriesProjection.fs`, `src/Shared/Shared.fs`): `DashboardSeriesNextUp` gained `Sessions: DashboardSessionView list` (rewatch id, name, is-default, friends, and its own scoped Next Up season/episode/title, still, overview, Jellyfin id, watched count, current season, season rail, episode dots, active/next-up indices), default session first. The top-level fields of the DTO now hold the DEFAULT session's values (the same furthest-watched frontier rule as series-k4zpn, limited to that session's watch records, evaluated in F# per session). Built at query time with grouped queries over the whole dashboard slug set (episode cache incl. name/overview/still; per-session progress; sessions; jellyfin episode ids; one friend lookup, skipped when no session has friends) — no per-series loop for the session payload. `IsFinished` and the card visibility filter still use series-level totals; the `series_next_up` view and its other users are untouched. The Series-tab "Next Up" poster list reads the same DTO so it also shows the default session, with no switcher.

**Client** (`src/Client/Pages/Dashboard/{Types,State,Views}.fs`, `src/Client/DesignSystem.fs`): view-only `Model.SelectedSessions` (series slug -> rewatch id) with `SelectSeriesSession` msg (returns `Cmd.none`, never calls the API, resets on reload) and pure helpers `SessionSwitch.displayed/apply/select`. `nextEpisodeHeroCard` now always renders the avatar stack of the displayed session (a solo session shows a neutral "You" placeholder avatar with no link, built by the pure `SessionSwitch.avatarsOf`; `NextEpisodeHeroFriend.Href` became `string option`), and with >1 sessions it reveals the OTHER sessions as avatar groups below the stack, with a muted ring (`ring-white/10`, reduced opacity, slight desaturation) on `group-hover` and `group-focus-within` (the stack has `tabIndex 0`, so a tap on touch devices reveals them too). Clicking a group dispatches the selection and the card re-renders rail, dots, Next Up label, still and Play target from that session; the inline reveal is not a floating panel, so the ADR-0016 paper overlay does not apply. Clicking a displayed friend avatar still navigates to the friend's page.

**Tests:** Server (Expecto): the old "any session counts" test was replaced by one proving default-session scoping (non-default watched episodes do not count, Next Up follows the default frontier, count and index are the default's) and one covering a 3-session series (one solo) with per-session fields. Client (Fable.Mocha) `SessionSwitch.test.fs` (6 tests): initial state is the default session; selecting changes progress props, Next Up label, Play target and count; selection returns no command; stale selection falls back to default; `SessionSwitch.avatarsOf` (pure, extracted from Views.fs) gives exactly one non-linking "You" avatar for a solo session and linking avatars for friends. The 3-session server test now gives "with-bob" real friend slugs (seeded `friend_list` rows via `createRewatchSessionWith`/`seedFriend`) and asserts slug/name/image resolution, the solo session has no friends, and the DEFAULT session now has a friend ("erin", via `Rewatch_session_friend_added` plus a seeded `friend_list` row); top-level `WatchWithFriends` is asserted to be exactly that resolved friend (slug, name, image) and to differ from bob's friends. Mutation-checked: deleting `WatchWithFriends = d.Friends` from `SeriesProjection.fs` makes this test fail; the line is restored and the suite is green. `SessionSwitch.select`'s doc comment now matches its code (it always records the choice). `npm run build`, `npm test` (1107 passed), and the client suite (23 files, 162 tests) pass. The two [human-eye] criteria (hover reveal with muted rings; click re-renders the card with no reload) are implemented but not machine-verified.

**Environment note:** `npm run test:client` cannot start from any path containing `&` (vite-plugin-fable spawns its daemon through a shell, so even the main tree fails silently here); the client suite was run from a clean-path copy of the worktree with a real node_modules copy (since removed). It passes there.
