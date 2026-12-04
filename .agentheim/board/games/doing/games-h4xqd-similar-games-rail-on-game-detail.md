---
id: games-h4xqd
title: Game detail page — a Similar games poster rail under Overview; games already in the library and games not yet owned look different, and a game not yet owned opens a preview with an Add to library button
status: doing
type: feature
context: games
created: 2026-12-04
completed:
depends_on: [games-s7m2k, design-system-001]
blocks: []
tags: [similar-games, game-detail, poster-rail]
related_adrs: [0016]
related_research: [similar-games-data-sources-2026-12-04]
prior_art: [games-t69rb, games-k3vps, games-q7vnd]
---

## Why
Looking at a game, Marco wants to see what else is like it, and to tell at a glance which of those he already has and which he doesn't. The ones he has are a nudge to go play; the ones he doesn't are candidates to add.

## What
A **Similar games** section at the bottom of the Overview tab's content column on the game detail page (`Pages/GameDetail`), fed by `getSimilarGames` (games-s7m2k).

- **Layout:** a horizontal poster rail of 2:3 covers in the source's order, section header in the italic display voice like the page's other sections. Built from the existing poster-rail and poster-card compositions in `DesignSystem.fs`; a landscape fallback cover is fitted inside the 2:3 frame the way games-q7vnd does for off-ratio box art.
- **Loading:** the list is requested separately from the game detail itself, so the page never waits for it. While it loads, the section shows a placeholder rail; if the list comes back empty, the whole section (header included) is absent.
- **In the library:** the card shows the library game's own cover and its status badge (`DesignSystem.LifecycleStatus`), and clicking it navigates to that game's detail page.
- **Not in the library:** the card is visibly set apart — the Steam cover dimmed, with a "Not in library" marker — and clicking it opens a **preview** in a paper overlay (ADR-0016): cover, name, release year, short description, a "View on Steam" link, and an **Add to library** button.
- **Add to library** calls the existing `addGameFromSteam` with the entry's appId, so the game lands in Backlog exactly as a Steam search import does, including the existing duplicate prompt ("open existing" / "add as duplicate" / cancel) when `Duplicate_found` comes back. On success the overlay closes, the user stays on the current page, and that card now renders as in the library.

## Acceptance criteria
- [ ] On a game whose `getSimilarGames` list is non-empty, the Overview tab shows a "Similar games" section below the existing Overview content with one card per entry, in list order; the Notes tab does not show it.
- [ ] On a game whose list is empty (including every game without a Steam appId), no Similar games header or rail is rendered.
- [ ] The game detail page renders its existing content before the similar-games response arrives; navigating to another game discards the previous game's list and requests the new one.
- [ ] A card for a game in the library shows that game's library cover and status badge and links to `/games/{slug}`.
- [ ] A card for a game not in the library carries the "Not in library" marker and opens the preview overlay with name, release year, short description, "View on Steam" link (`https://store.steampowered.com/app/{appid}/`, new tab) and "Add to library".
- [ ] "Add to library" adds the game with status Backlog via `addGameFromSteam`; afterwards the overlay is closed, the route is unchanged, and the card renders as in the library with a Backlog badge, without a page reload. A `Duplicate_found` outcome shows the existing duplicate prompt; a failure shows an error in the overlay and leaves the card unchanged.
- [ ] The state transitions (list loaded, preview opened/closed, add succeeded/failed, slug changed) are covered by client unit tests (`npm run test:client`).
- [ ] The preview uses the paper-overlay composition (`DesignSystem.paperOverlay`), with no translucency or `backdrop-filter`; `/design-check` reports no violations in the touched files.
- [ ] In-library and not-in-library cards are told apart at a glance in the rail, without reading the marker text. [human-eye]
- [ ] `npm run build` and `npm run test:client` pass.

## Notes
- Decided with Marco 2026-12-04: placement is a poster rail under Overview (not a card in the right-hand column); a game not in the library opens a preview first rather than being added on one click or just linking out.
- The right-hand card column and the Overview/Notes tab frame are described in the Games README under "Game detail page layout" (games-t69rb) — the rail is content-column content, so it belongs to the Overview tab only.
- A library game with status Dismissed still counts as in the library and shows its (muted) Dismissed badge.
- If a new reusable composition is needed for the "not in library" card treatment, it goes into `DesignSystem.fs` with a StyleGuide specimen (ADR-0015), not into the page's own view code.
