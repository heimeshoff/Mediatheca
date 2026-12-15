---
id: integration-h4wq8
title: Resolve a game's IGDB id via RomM's hasheous_id when RomM has no igdb_id and the name search fails
status: done
type: spike
context: integration
created: 2026-12-15
completed:
depends_on: [integration-z7qyc]
blocks: []
tags: [igdb, similar-games, romm, hasheous]
related_adrs: [ADR-0092, ADR-0093]
related_research: [hasheous-igdb-id-route-2026-12-15]
prior_art: [integration-sk80c, integration-z7qyc, integration-c115e]
---

## Why
Some RomM roms carry no `igdb_id` but do carry a `hasheous_id`. Hasheous matches ROMs by file
hash and can map them to IGDB metadata, so a hash-based route could resolve games that name
search cannot, without guessing.

integration-z7qyc has since added a year-less search and the trailing-article rule. The
original example, A Link to the Past (rom 11, `hasheous_id: 6225`), should now resolve by
name. What is probably still unresolved is compilations and No-Intro-tagged names such as
`2-in-1 Super Mario Bros / Duck Hunt`. The spike first finds out whether enough games are
still unresolved to justify a fourth route.

## What
1. **List the misses.** On a local copy of the harbour DB, list every RomM-linked game that is
   still unresolved after integration-z7qyc. These are the games with no `steam_app_id` and no
   stored `igdb_id`, whose `similar_game_fetch` source is `IgdbUnresolved` or which have no
   stamp yet. For each one record its name, year, `romm_rom_id` and `hasheous_id`. If the
   list is empty, or every game on it lacks a `hasheous_id`, record "not needed" and stop.
2. **Check RomM first.** For those roms, look at RomM's own rom JSON
   (`GET /api/roms/{id}` on harbour) for IGDB data that came from Hasheous, such as a
   `hasheous_metadata` / `igdb_metadata` field or an IGDB id nested under it. A field there
   would be the cheapest route, because the adapter already calls that endpoint.
3. **Then check the Hasheous API.** If RomM has nothing, find out whether hasheous.org can
   turn a `hasheous_id` (or the rom's hash) into an IGDB id: the endpoint, auth, rate
   limits, response shape and reliability. Try it on the listed games.
4. **Decide.** Either write a refined follow-up feature task for the route that worked,
   placed in the resolution order stored id → RomM `igdb_id` → **Hasheous** → name search
   unless the findings argue for a different order, or record a decision not to pursue it,
   with the reason.

Live calls are allowed: a handful of read-only requests to hasheous.org and to harbour's RomM
(the same approach as integration-c115e). No credentials, tokens or host secrets go into the
repo, the note or the task.

If, mid-spike, the mitigation is already known and cheap, record it and stop.

## Acceptance criteria
- [ ] A research note in `.agentheim/knowledge/research/` lists the RomM-linked games still
      unresolved after integration-z7qyc (name, year, `romm_rom_id`, `hasheous_id`), or
      states that there are none.
- [ ] The note says whether RomM's rom JSON already carries a Hasheous-derived IGDB id, and
      under which field (or that it does not), with a redacted sample response.
- [ ] If RomM has no such field, the note says whether the Hasheous API turns a
      `hasheous_id` or a hash into an IGDB id, by which call, with what auth and rate limits,
      and how many of the listed games it resolved.
- [ ] The outcome is one of two things: a follow-up feature task in `integration/backlog/`
      naming the chosen route (RomM field or Hasheous API), where it sits in the resolution
      order, and its test seams; or a recorded decision not to pursue it, with the reason
      (for example "no unresolved games left" or "Hasheous has no IGDB mapping").
- [ ] No credentials or harbour hostnames with secrets appear in the note or the task
      (inspect the note).

## Notes
Split off from integration-z7qyc's refinement on 2026-12-15, where the builder chose to
handle Hasheous separately.

Refined 2026-12-15 (builder decisions): keep the spike but list the misses first; live
read-only calls are allowed; check RomM's rom JSON for a Hasheous-derived IGDB id before
calling Hasheous directly.

Context: ADR-0092 (on-demand similar-games cache) and ADR-0093 (the `IgdbUnresolved` 24h
retry stamp, and the rule that a resolved IGDB id is always stored). A follow-up route must
keep ADR-0093's invariant: a Hasheous-resolved id is stored through `Set_igdb_id` like any
other. Code sites: `src/Server/SimilarGames.fs` (`resolveIgdbId`), `src/Server/Igdb.fs`, and
the RomM client used by `RomMSync`.

## Outcome

Spike stopped with a recorded decision: **do not pursue a Hasheous route for IGDB id resolution.** Nothing was persisted and no code changed. Live read-only calls were made to harbour's RomM, hasheous.org and IGDB; scratch scripts and the DB copy lived in the OS scratchpad, outside the repo. No credential, token or host appears here or in the note below.

**1. Misses.** Of the 13 RomM-linked games in the local copy of the harbour DB (2026-12-15), 11 have a RomM `igdb_id` (`GET /api/roms/{id}` returned it) and so resolve through the existing second step. The two with `igdb_id: null` are:
- A Link to the Past (rom 11, hasheous_id 6225): resolves by name now. The live IGDB search for the ROM name returns the base game (id 1026, `game_type` 0) as the only exact-normalized-name hit after `moveTrailingArticle` and the `game_type = 0` filter (the other exact-text hit, 229416, is `game_type` 10 and is filtered out).
- 2-in-1 Super Mario Bros. + Duck Hunt (rom 810, hasheous_id 23443, year 0): still unresolved. IGDB search for the full name returns nothing. IGDB only has "Super Mario Bros. / Duck Hunt" (id 69638, `game_type` 3, a bundle), which the strict exact-name rule correctly rejects.

So exactly one game is still unresolved, and it carries a `hasheous_id`.

**2. RomM first.** RomM's rom JSON has `igdb_id`, `hasheous_id` and a `hasheous_metadata` object, but `hasheous_metadata` holds only match flags (`tosec_match`, `nointro_match`, `ra_match`, `fbneo_match`, `mame_*`, `redump_match`, `whdload_match`, `puredos_match`). No IGDB id is nested anywhere under it, and `igdb_metadata` is `{}` for the two misses. RomM exposes no Hasheous-derived IGDB id.

**3. Hasheous API.** `GET https://hasheous.org/api/v1/DataObjects/Game/{hasheous_id}` works with no auth (hash lookups exist too: `GET /api/v1/Lookup/ByHash/{md5|sha1|sha256|crc}/{hash}`; the swagger is at `/swagger/v1/swagger.json`). The response has `signatureDataObjects` and a `metadata` array with one entry per source; the IGDB entry has `status`, `matchMethod`, `link` and (when mapped) `id`. For a mapped game (Mega Man X, 4684) it reads `status: Mapped, matchMethod: Automatic, id: "1741", link: igdb.com/games/mega-man-x`. For both misses (6225 and 23443) the IGDB entry is `status: NotMapped, matchMethod: NoMatch` with a `nextSearch` months away, so **Hasheous resolved 0 of the 2 games lacking a RomM igdb_id, and 0 of the 1 still unresolved by name.** No rate-limit headers were seen on the few calls (served via Cloudflare); reliability was fine for the handful of calls but no limit was measured.

**4. Decision.** Do not build a Hasheous step. The route could only help games RomM already could not map to IGDB, and Hasheous gets its IGDB mapping from the same kind of matching RomM does, so in practice the two agree (the one still-unresolved game is `NotMapped` in Hasheous too). A fourth step would add an HTTP dependency and a resolution-order step for zero current gain. Revisit if the library grows a game that has a `hasheous_id`, no RomM `igdb_id`, a failing name search, and an IGDB entry marked `Mapped` in Hasheous. Rom 810 itself remains unresolved by design: the strict exact-name rule, which exists to avoid guessing, keeps declining the IGDB bundle entry; the `IgdbUnresolved` stamp (ADR-0093) already gives it an empty rail with a 24h retry, which is the intended behaviour. No follow-up task is needed.

Research note: `.agentheim/knowledge/research/hasheous-igdb-id-route-2026-12-15.md`.
