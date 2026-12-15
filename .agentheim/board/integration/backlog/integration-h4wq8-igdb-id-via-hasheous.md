---
id: integration-h4wq8
title: Resolve a game's IGDB id via RomM's hasheous_id when RomM has no igdb_id and the name search fails
status: backlog
type: spike
context: integration
created: 2026-12-15
completed:
depends_on: [integration-z7qyc]
blocks: []
tags: [igdb, similar-games, romm, hasheous]
related_adrs: []
related_research: []
prior_art: [integration-sk80c]
---

## Why
Some RomM roms carry no `igdb_id` but do carry a `hasheous_id`. Hasheous matches ROMs by file
hash and can map to IGDB metadata. For example, A Link to the Past is rom 11 with
`hasheous_id: 6225`. A hash-based route would resolve games that name search cannot, such as
compilations and No-Intro-tagged names, without guessing.

## What
Find out whether Hasheous exposes an IGDB id for a `hasheous_id` (endpoint, auth, rate
limits, response shape, reliability). If it does, add it as a fourth IGDB-id resolution
route: stored id → RomM `igdb_id` → **Hasheous** → name search.

If, mid-spike, the mitigation is already known and cheap, record it and stop.

## Acceptance criteria
- [ ] A short research note answers: can a `hasheous_id` be turned into an IGDB id, by which
      call, and with what auth or limits.
- [ ] Either a refined follow-up feature task for the Hasheous route, or a recorded decision
      not to pursue it, with the reason.

## Notes
Split off from integration-z7qyc's refinement on 2026-12-15, where the builder chose to
handle Hasheous separately.
