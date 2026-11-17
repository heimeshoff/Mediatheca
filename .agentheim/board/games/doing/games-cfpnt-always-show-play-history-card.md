---
id: games-cfpnt
title: Game detail page — always show the Play History card, with an empty state when a game has no play sessions, so its "+" can log the first manual session
status: doing
type: bug
context: games
created: 2026-11-17
completed:
depends_on: [design-system-001]
blocks: []
tags: [game-detail, play-session, frontend]
related_adrs: []
related_research: []
prior_art: [games-fbf3j, games-zex36]
---

## Why

Games that no sync tracks (non-Steam, non-RomM — e.g. World of Warcraft added via
RAWG) start with zero play sessions. The Play History card is hidden while a game
has no sessions, and the "+" button that adds a manual session lives inside that
card. So there is no way to log the first session for such a game, and therefore
no way to ever record its playtime by hand.

## What

In `src/Client/Pages/GameDetail/Views.fs` the card is gated by
`isCardVisible = not (List.isEmpty model.PlaySessions) || editState <> EditIdle`
(~line 1244). Drop that gate so the card always renders on the game detail page.
When `model.PlaySessions` is empty and no draft is being added, the card body shows
a short empty-state line (e.g. "No play sessions yet"), styled like the existing
muted italic empty states on the page (e.g. the HLTB "No HLTB data available"
line). The header "+" button (dispatching `Add_session_clicked`) is present in
that state and opens the existing inline draft editor; saving goes through the
existing `addManualPlaySession` path.

Client-only. No server, API or event changes.

## Acceptance criteria

- [ ] The Play History card renders for a game with zero play sessions (no visibility gate on `model.PlaySessions` being non-empty).
- [ ] With zero sessions and `EditIdle`, the card shows an empty-state message and the "+" add-session button.
- [ ] Clicking "+" on an empty card opens the inline draft editor; while adding, the empty-state message is not shown alongside the editor.
- [ ] Saving a manual session from the empty card adds it to the list and the game's total playtime, using the existing `addManualPlaySession` flow.
- [ ] Games with sessions render the card exactly as before.
- [ ] `npm run build` succeeds.

## Notes

- Discovered while trying to log World of Warcraft playtime by hand.
- Manual sessions are capped at 24h each, and "prior (pre-tracking) playtime" can
  only be set by Steam sync today. Logging years of play for a non-Steam game needs
  a separate feature (a manual "set prior playtime" action). It is out of scope
  here and not yet captured.
