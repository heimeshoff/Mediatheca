---
slug: hasheous-igdb-id-route-2026-12-15
title: Can Hasheous (or RomM) supply a game's IGDB id when RomM has no igdb_id?
date: 2026-12-15
context: integration
related_tasks: [integration-h4wq8]
related_adrs: [ADR-0092, ADR-0093]
---

# Can Hasheous (or RomM) supply a game's IGDB id when RomM has no igdb_id?

**Verdict: no. Do not add a Hasheous resolution step.** Live read-only calls, 2026-12-15, against the RomM instance, hasheous.org and IGDB. No credentials appear here.

## 1. Games still unresolved after integration-z7qyc

Source: local copy of the harbour DB (13 RomM-linked games) plus a live `GET /api/roms/{id}` for each.

| Game | Year | romm_rom_id | hasheous_id | RomM igdb_id | Status |
|---|---|---|---|---|---|
| Legend of Zelda, The - A Link to the Past | 0 | 11 | 6225 | null | resolves by name now (IGDB 1026, only exact-normalized `game_type = 0` hit) |
| 2-in-1 Super Mario Bros. + Duck Hunt | 0 | 810 | 23443 | null | **unresolved** (IGDB search for the full name returns nothing; IGDB only has the bundle "Super Mario Bros. / Duck Hunt", id 69638, `game_type` 3, which the strict rule rejects) |

The other 11 RomM-linked games all have a RomM `igdb_id`. So one game is unresolved, and it does have a `hasheous_id`, so the spike continued.

## 2. Does RomM's rom JSON carry a Hasheous-derived IGDB id?

No. `GET /api/roms/{id}` has top-level `igdb_id`, `hasheous_id`, and a `hasheous_metadata` object, but `hasheous_metadata` contains only boolean match flags. `igdb_metadata` is `{}` for both misses.

Redacted sample (rom 11):

```json
{
  "igdb_id": null,
  "hasheous_id": 6225,
  "igdb_metadata": {},
  "hasheous_metadata": {
    "tosec_match": true, "mame_arcade_match": false, "mame_mess_match": false,
    "nointro_match": true, "redump_match": false, "mame_redump_match": false,
    "whdload_match": false, "ra_match": true, "fbneo_match": true, "puredos_match": false
  }
}
```

## 3. Does the Hasheous API map a hasheous_id (or hash) to an IGDB id?

- Endpoint: `GET https://hasheous.org/api/v1/DataObjects/Game/{hasheous_id}` (the object type is part of the path; a bare id returns 400). Hash lookups also exist: `GET /api/v1/Lookup/ByHash/{md5|sha1|sha256|crc}/{hash}` and `POST /api/v1/Lookup/ByHash`. Swagger: `/swagger/v1/swagger.json`.
- Auth: none needed for these reads. Rate limits: none advertised in headers or swagger; behind Cloudflare; only a handful of calls were made, so no limit was measured.
- Response shape: `id`, `name`, `signatureDataObjects[]` (ROM-set signatures with Name/Year/Platform), and `metadata[]` with one entry per source (IGDB, TheGamesDb, RetroAchievements, Steam, ...). The IGDB entry carries `status`, `matchMethod`, `link` and, when mapped, `id`.
- Mapped example (Mega Man X, 4684): IGDB `status: Mapped`, `matchMethod: Automatic`, `id: "1741"`, which equals the `igdb_id` RomM already holds for that rom.
- The two games without a RomM `igdb_id` (6225, 23443): IGDB `status: NotMapped`, `matchMethod: NoMatch`, with the next re-search scheduled about 5 months out.

Result: Hasheous resolved 0 of the 2 games lacking a RomM `igdb_id` (and 0 of the 1 still unresolved by name). Hasheous's IGDB mapping comes from the same kind of matching RomM relies on, so it adds nothing where RomM is empty.

## 4. Decision

Do not pursue a fourth, Hasheous-based route. The resolution order stays: stored id -> RomM `igdb_id` -> strict name search (ADR-0093 `IgdbUnresolved` stamp when none). Rom 810 stays unresolved by design: the strict exact-name rule exists to avoid guessing, and its only candidate is an IGDB bundle entry with a different name.

Revisit only if a game appears with all of: a `hasheous_id`, no RomM `igdb_id`, a failing name search, and an IGDB entry shown as `Mapped` in `GET /api/v1/DataObjects/Game/{id}`. If that happens, the cheapest design is a step between RomM `igdb_id` and name search that reads the IGDB `metadata` entry's `id` (stored through `Set_igdb_id`, per ADR-0093), injected as a seam beside the existing `IgdbDeps` in `src/Server/SimilarGames.fs`.
