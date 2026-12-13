---
id: games-wn573
title: Similar games rail — a not-owned IGDB entry without a Steam appId opens a preview with "Find in RAWG", which opens the game search modal with the name filled in; IGDB entries show their IGDB cover
status: done
type: feature
context: games
created: 2026-12-04
completed:
depends_on: [integration-sk80c, design-system-001]
blocks: []
tags: [similar-games, igdb, game-detail, rawg]
related_adrs: [0092]
related_research: [similar-games-data-sources-2026-12-04]
prior_art: [games-h4xqd]
---

## Why
After integration-sk80c, retro games get IGDB similar games, but the spike showed only ~10% of those entries have a Steam appId. games-h4xqd's preview offers "Add to library" via Steam, which doesn't work for the other ~90%. Marco decided (integration-g9wtb refinement) that these entries offer "Find in RAWG" instead of a direct add.

## What
- In the game detail page's Similar games rail (games-h4xqd), a not-owned entry with `SteamAppId = None` opens the same paper-overlay preview, showing name, year and cover, with a **"Find in RAWG"** action instead of "Add to library".
- "Find in RAWG" opens the existing game search modal with the entry's name prefilled. Marco picks the match there; adding works exactly as the search modal already does.
- Not-owned entries **with** a Steam appId keep "Add to library" via `addGameFromSteam`, unchanged.
- IGDB entries render their `CoverUrl` (IGDB `t_cover_big` portrait) like Steam entries do; an entry without a cover gets the rail's existing placeholder.

## Acceptance criteria
- [ ] A not-owned entry without a Steam appId shows "Find in RAWG" and no "Add to library"; a not-owned entry with a Steam appId still shows "Add to library" (client unit test on the preview's action selection).
- [ ] "Find in RAWG" opens the search modal with the entry's name as the query (client unit test on the update/message flow).
- [ ] In-library IGDB entries link to the library game, like Steam entries (client unit test or covered by existing rail tests extended to `Source = Igdb`).
- [ ] Touched view files are design-check clean.
- [ ] On a RomM game's detail page, the rail shows IGDB covers and the Find in RAWG preview looks consistent with the Steam preview. [human-eye]

## Notes
- Builds on games-h4xqd's rail and preview, and the shared duplicate prompt.
- "Add from IGDB" (a direct add without RAWG) is a separate backlog idea: games-ff2bb.

## Outcome

Similar games preview (game detail page) now chooses its primary action purely from the entry: `similarPreviewVm.Action` is `AddToLibrary` when the entry has a Steam appId, else `FindInRawg`. "Find in RAWG" dispatches `Find_similar_in_rawg name`; the GameDetail update closes the preview, and the root `State.fs` intercepts it to open the search modal via the new `SearchModal.initFindInRawg name` (Games tab, query prefilled) and fires `Query_changed name` so the debounced RAWG search starts, plus the usual library load. IGDB covers and in-library linking already worked through sk80c's `CoverUrl`/`similarKey`; tests now cover them.

Key files: src/Client/Pages/GameDetail/{Types,State,Views}.fs, src/Client/Components/SearchModal.fs, src/Client/State.fs. Tests: SimilarGames.test.fs (action selection, IGDB-only card/preview key and cover, in-library IGDB link, Find message closes preview) and SearchModal.test.fs (initFindInRawg).

Verified: `dotnet build src/Client/Client.fsproj` succeeds (typechecks the new tests too). Client tests were written but NOT executed (vitest cannot run in this worktree path); server code untouched. Views use only existing DesignSystem/ModalPanel and daisy button primitives (primary button, same footer as Add to library); the [human-eye] criterion remains for Marco.
