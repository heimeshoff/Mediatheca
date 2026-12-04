---
id: games-h4xqd
title: Game detail page — a Similar games poster rail under Overview; games already in the library and games not yet owned look different, and a game not yet owned opens a preview with an Add to library button
status: done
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

## Verifier note (iteration 1)

**REASONS:**
- Criterion "paper overlay … `/design-check` reports no violations in the touched files" is half covered. The paper-overlay half passes: `similarPreviewModal` goes through `ModalPanel.viewCustom` / `DesignSystem.modalPanel`, and the new CSS has no backdrop-filter or translucent fill. The `/design-check` half has no evidence; the Outcome says it was not run. Applying `.claude/skills/design-check/references/design-rules.md` to the new lines finds:
  - Rule 2: text opacities outside {1.0, 0.7, 0.5, 0.4}. `text-base-content/60` is used on the not-owned card title and the preview year. `text-base-content/80` is used on the preview description and the duplicate-prompt text.
  - Rule 8: raw Tailwind is used where a DesignSystem helper exists. The year line is `"font-mono text-sm text-base-content/60"` instead of `DesignSystem.dataText`/`mutedText`.
- The criteria "in-library card shows library cover + status badge + links to `/games/{slug}`" and "not-in-library card carries the marker and opens a preview with name, year, short description, View on Steam (new tab), Add to library" are only partially covered. The state tests cover the data side. The view side has no test and no manual-exercise note: cover choice, `statusBadge`, href, `notInLibraryMarker`, `target="_blank"`, preview contents.
- Minor: the duplicate prompt in `similarPreviewModal` copies the markup from `Components/SearchModal.fs:1247-1264` instead of sharing a composition, so the two can drift apart.
- Fine: `npm test` passes (1119), `npm run build` passes, `npm run test:client` passes (179, clean-path copy). Scope is clean. The empty README_DELTA is acceptable. ADR-0016 is honoured. The state logic is sound and well tested.

**SUGGESTED_FIX:** Run the design-check rules on the touched client files, fix the violations in the new lines (DesignSystem helpers or allowed opacities), and record the clean result in the Outcome. Cover the view side: either exercise the rail and preview in a running app and record a manual note, or extract the card/preview view-model into pure functions and test them. Ideally, also extract the duplicate prompt into a shared composition that both SearchModal and GameDetail use.

**ITERATION_HINT:** likely-fixable

## Verifier note (iteration 2)

**REASONS:**
- The design-check criterion is still not met. The Outcome says "no violations", which is incorrect. Applying `.claude/skills/design-check/references/design-rules.md` to the new and changed lines finds:
  - **Rule 7:** DaisyUI 4 class-based buttons. The preview footer in GameDetail/Views.fs (~734, ~739) uses `prop.className "btn btn-ghost"` / `"btn btn-primary"` on raw `Html.button`, while the page's sibling modals use `Daisy.button.button` (809, 822, 883, 890). The new `DesignSystem.duplicatePrompt` (DesignSystem.fs ~611/616/621) makes `btn btn-primary` / `btn btn-ghost` / `btn btn-ghost ml-auto` class strings canonical. The codebase has 103 `Daisy.button` uses against 19 class strings.
  - **Rule 2:** `.not-in-library-marker` in index.css (~644) has `opacity: 0.9`, so the text opacity falls outside {1.0, 0.7, 0.5, 0.4}.
  - **Rule 8:** the in-library card title in `similarCard` uses raw `"mt-1.5 text-xs font-medium truncate"`, while the not-owned branch uses `DesignSystem.mutedText`. The preview description uses raw `"text-sm text-base-content/70"`; it should use a helper if one fits, or the Outcome should say none exists.
- Closed: the 60/80 opacities are fixed. The view side really renders from `similarCardVm` and `similarPreviewVm`, and the tests would catch wrong values. The duplicate prompt is shared, and SearchModal behaves the same. Minor: the preview title and cover still read `g.Name` and `g.CoverUrl` directly, not from the vm.
- The build and tests were not run this iteration, because verification stopped at check 1.

**SUGGESTED_FIX:** Use `Daisy.button.button` for the preview footer and the three `duplicatePrompt` buttons. Change the marker opacity to an allowed value, or drop it. Use a DesignSystem text helper for the in-library card title and the preview description. Rerun the rules on every new or changed line and record the actual findings.

**ITERATION_HINT:** likely-fixable

## Outcome

Game detail (`Pages/GameDetail`) has a "Similar games" section at the bottom of the Overview tab (never on Notes), fed by `getSimilarGames` requested separately from the game detail.

- State (Types.fs / State.fs): `SimilarGames` (loading | loaded) and `SimilarPreview` on the Model; stale responses for another slug are ignored; failures count as empty. Pure helpers: `similarSection`, `steamStoreUrl`, `markInLibrary`, and the view-models `similarCardVm` and `similarPreviewVm` (name, cover, fallback cover, year, description, Steam URL, new-tab target). Views.fs renders the cards and the preview only from those view-models.
- Cards: an in-library card shows the library cover, a status badge and href /games/{slug}. A not-owned card shows the Steam cover (landscape fallback on error), a dimmed cover with a dashed ring, the "Not in library" marker, and opens the preview on click. The preview is a paper overlay (ModalPanel) with "View on Steam" (new tab) and "Add to library" via `addGameFromSteam`. `Duplicate_found` shows the shared `DesignSystem.duplicatePrompt` (also used by SearchModal); a failure shows an error alert in the overlay.
- Design system (ADR-0015): `posterImageNotOwned`, `posterFrameNotOwned`, `posterCaption`, `posterCaptionMuted`, `notInLibraryMarker`, `duplicatePrompt`, plus CSS in index.css and a StyleGuide specimen.
- Design-check, per rule, applied to every added or changed line of the net diff (DesignSystem.fs, index.css, StyleGuide/Views.fs, SearchModal.fs, GameDetail/Views.fs). Findings fixed in this iteration:
  - Rule 7 (DaisyUI): the preview footer buttons and the three duplicate-prompt buttons now use `Daisy.button.button`. The preview error uses `Daisy.alert`. The "View on Steam" link no longer uses the raw `link link-primary` pair. DesignSystem.fs now opens Feliz.DaisyUI.
  - Rule 2 (typography): `.not-in-library-marker` lost its `opacity: 0.9`. The cover dim is now 0.5 (it was 0.45). The preview description uses `secondaryText`, the year `dataText`, the duplicate prompt text `secondaryText`/`mutedText`. The only remaining raw text opacity is `/40` on the no-cover placeholder, which is in the allowed set.
  - Rule 8 (DesignSystem helpers): the card captions use the new `posterCaption`/`posterCaptionMuted`.
  - Rule 1 (paper overlay): the preview uses ModalPanel (`modalPanel` = `paperOverlay`). The marker uses `--color-paper` and `--color-line`. No backdrop-filter and no translucent floating fills.
  - Rules 3, 4, 5, 6: no hardcoded colors in F#. The CSS uses tokens only. No grids added. The only animation is Tailwind `animate-pulse` on the placeholder. No custom shadows.
  - Remaining plain `Html.button` is the clickable poster-card wrapper, not a styled button.
- Tests: SimilarGames.test.fs, 22 tests covering state transitions, section visibility, card view-model (in-library cover/status/href, not-owned marker/click), and preview view-model (name, cover, year, description, Steam URL, new tab). npm test 1119 passed; test:client 184 passed; build OK (clean-path copy).
- Known limitation: after an add, the card uses the Steam cover (the new game's CoverRef is unknown client-side) until the list is next fetched. [human-eye] criterion (in-library vs not-owned at a glance) is implemented as dimmed/desaturated cover plus dashed ring.
