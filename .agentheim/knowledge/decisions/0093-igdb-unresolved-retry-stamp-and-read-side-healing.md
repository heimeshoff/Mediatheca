---
id: ADR-0093
title: An unresolved IGDB id gets a 24h retry stamp, and legacy empty Igdb stamps are healed on read
scope: integration
status: accepted
date: 2026-12-15
related_tasks: [integration-z7qyc]
related_adrs: [0092]
---

# ADR-0093: An unresolved IGDB id gets a 24h retry stamp, and legacy empty Igdb stamps are healed on read

## Context

ADR-0092 caches a game's similar-games list with a 30-day age rule and stamps `similar_game_fetch` only on a successful fetch. The IGDB path (integration-sk80c) treated "no IGDB id could be resolved" as a successful empty list and stamped it `Igdb`, so a game that RomM never matched to IGDB and that has no release year (for example `legend-of-zelda-the-a-link-to-the-past-2000`) was not retried for 30 days. The fix makes more such games resolvable (year-less search, ROM-style trailing articles), but some games will stay unresolved, so the cache model must say how an unresolved game is stamped and how existing bad stamps are repaired.

## Decision

1. **Short retry stamp.** When resolution fails (no stored id, no RomM `igdb_id`, no unique search hit), `similar_game_fetch` is stamped with the distinct source `IgdbUnresolved`, zero `similar_game_cache` rows are written, and no `Set_igdb_id` command or event is issued. For a game on the IGDB plan, an `IgdbUnresolved` stamp younger than 24h returns `[]` with no RomM and no IGDB call; an older one runs resolution again in the foreground, as if never stamped. A later successful resolution overwrites it with the normal `Igdb` stamp and list. Transport errors still never stamp (ADR-0092 unchanged).
2. **Read-side healing, no migration.** An `Igdb` stamp with zero cached rows on a game whose `game_detail.igdb_id` is NULL is treated like an `IgdbUnresolved` stamp (24h, then retried).
3. **Invariant: a resolved IGDB id is always stored.** Every successful resolution calls `Set_igdb_id`, so `game_detail.igdb_id` is non-NULL for any game that was ever resolved. This is what makes decision 2 safe: a genuinely empty IGDB list on a resolved game has a stored id, so it is never mistaken for an unresolved one and keeps the 30-day cache. Any future code path that resolves an id without storing it breaks this healing rule.

## Options considered

- **Never stamp an unresolved game.** Simple, but the detail page would fire RomM and IGDB calls on every visit for every unresolvable game. Rejected.
- **Keep the 30-day `Igdb` stamp (status quo).** Cheap, but it hides a game for a month after a fixable miss and makes an unresolved game indistinguishable from a resolved one with an empty list. Rejected: this was the bug.
- **Short retry stamp with a distinct source (chosen).** Bounds the calls to one per game per day, lets a fix or new data take effect within 24h, and keeps unresolved distinguishable from resolved-empty.
- **Data migration to delete or re-stamp existing bad `Igdb` rows.** Needs a one-off migration and a way to tell the rows apart anyway. Rejected in favour of **read-side healing**, which uses the stored-id invariant to identify the legacy rows at read time, needs no migration step, and stops mattering once the rows are retried and rewritten.

## Consequences

`IgdbUnresolved` is a new value of `similar_game_fetch.source`; it lives in the already-registered `SimilarGames` cache, so Administration's clear action needs no change. Unresolvable games (compilations, No-Intro-tagged names) cost at most one resolution attempt per 24h per visit.
