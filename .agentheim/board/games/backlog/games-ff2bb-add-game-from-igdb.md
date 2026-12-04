---
id: games-ff2bb
title: Add from IGDB — let a not-owned IGDB similar-games entry be added to the library directly from IGDB data, instead of only through Find in RAWG
status: backlog
type: feature
context: games
created: 2026-12-04
completed:
depends_on: [integration-sk80c]
blocks: []
tags: [similar-games, igdb, add-game]
related_adrs: []
related_research: [similar-games-data-sources-2026-12-04]
prior_art: [games-h4xqd]
---

## Why
The IGDB spike (integration-c115e) showed only ~10% of retro similar-game entries have a Steam appId, so nearly every not-owned IGDB card ends in "Find in RAWG" (games-wn573) — a search step and a manual pick. A direct "Add from IGDB" would make adding a retro game from the rail one click.

## What
Open idea, not refined. A game created from IGDB data (name, year, cover, description, genres) with `IgdbId` as its external id, alongside today's RAWG and Steam add paths.

## Acceptance criteria
- [ ] To be defined in refinement.

## Notes
- Open questions: does a game added from IGDB still get RAWG enrichment later (match by IgdbId/name)? Which IGDB fields map onto the Game aggregate? Does this need a new "added from IGDB" event or an extension of the existing add events? Cover hotlinked or cached via the images/ cache?
- Captured 2026-12-04 at Marco's request during the integration-g9wtb split.
