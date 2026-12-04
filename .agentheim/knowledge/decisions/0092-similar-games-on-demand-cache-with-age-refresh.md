---
id: ADR-0092
title: Similar games are fetched on demand and refreshed by age, not by a cursor-driven backfill
scope: games
status: accepted
date: 2026-12-04
related_tasks: [games-s7m2k]
related_adrs: [0043, 0059]
---

# ADR-0092: Similar games are fetched on demand and refreshed by age, not by a cursor-driven backfill

## Context

The Games BC's four existing metadata caches (facets, Deck compatibility, release dates, descriptions) are filled by nightly cursor-driven backfills. A "More like this" list costs two storefront requests per game, and most library games are never opened in a given month, so backfilling hundreds of games nightly would spend the throttled Steam budget (ADR-0066) on data nobody views.

## Decision

The list is a cache-tier datum (ADR-0043): tables `similar_game_cache` and `similar_game_fetch`, registered `Cache "SimilarGames"` in `Administration.tableRegistry`, never an event and never read by a projection handler. It is fetched the first time it is requested. When the cached copy is older than 30 days it is served immediately while a background refresh runs. A failed fetch (network, non-200, missing `#released` container) never stamps `fetched_at`, serves the cached copy or an empty list, and is retried on the next call, with one retry on a connection-level failure. The in-library mark is computed at read time by Steam appId, never cached. Covers are hotlinked from Steam's CDN rather than downloaded. The orchestrator (`SimilarGames.getSimilarGamesWith`) takes the clock and the background runner as parameters so tests need neither sleeping nor real concurrency.

## Consequences

Only the very first view of a game waits (about 3 s under the throttle). There is no job to schedule or monitor. A second source (integration-g9wtb) adds rows with a different `source` value, with no schema change. Markup drift in Steam's undocumented morelike page degrades to an empty list.