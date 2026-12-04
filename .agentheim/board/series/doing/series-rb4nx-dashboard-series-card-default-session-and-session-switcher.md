---
id: series-rb4nx
title: Dashboard series card shows the default rewatch session instead of all sessions combined (yellow season rail, episode dots, Next Up, Play). Hovering the friend avatars shows the series' other sessions as greyer rings, and clicking one switches the card to that session for this view only.
status: doing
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
