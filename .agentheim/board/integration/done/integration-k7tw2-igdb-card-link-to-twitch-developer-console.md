---
id: integration-k7tw2
title: IGDB settings card links to the Twitch developer console where the client id and secret are created
status: done
type: feature
context: integration
created: 2026-12-17
completed:
depends_on: [design-system-001]
blocks: []
tags: [igdb, settings, twitch, explorability]
related_adrs: []
related_research: []
prior_art: [integration-trwd7]
---

## Why
The IGDB card under Settings asks for a Twitch developer application's client id and secret,
but never says where to get them. The TMDB, RAWG and Steam cards each link to the page where
their credential is created; the IGDB card is the odd one out, so finding (or re-finding) the
Twitch app means leaving the app and searching.

## What
In the IGDB card's intro text (`igdbDetail` in `src/Client/Pages/Settings/Views.fs`), turn the
explanation into the same text + link shape the RAWG card uses (`Html.text` + `Html.a` with
`prop.target "_blank"` and `link link-primary`), pointing at the builder's Twitch application:

`https://dev.twitch.tv/console/apps/2sx3kbjl7m3l0nzdp4e1prmzhy0esk`

Suggested copy: "Optional. A Twitch developer application's client id and secret unlock IGDB as
a similar-games source. Create or manage them in the [Twitch developer console]."

## Acceptance criteria
- [ ] The IGDB card's intro paragraph contains an anchor whose `href` is `https://dev.twitch.tv/console/apps/2sx3kbjl7m3l0nzdp4e1prmzhy0esk`.
- [ ] The anchor opens in a new tab (`target="_blank"`) and uses the same `link link-primary` styling as the RAWG/TMDB/Steam credential links.
- [ ] The link is visible whether or not IGDB is already configured (it sits in the always-shown intro, not behind a configured/unconfigured branch).
- [ ] `npm run build` succeeds.

## Notes
- Single-user app, so linking straight to the builder's own Twitch app (as given) is intended.
  If a generic entry point is ever wanted, `https://dev.twitch.tv/console/apps` is the app list.
- Prior art: integration-trwd7 built the card (credentials masked, Save + Test connection).

## Outcome

`igdbDetail` in `src/Client/Pages/Settings/Views.fs` now renders the intro as text plus an `Html.a` (href `https://dev.twitch.tv/console/apps/2sx3kbjl7m3l0nzdp4e1prmzhy0esk`, `target=_blank`, `link link-primary`), matching the RAWG/TMDB cards. It sits in the always-shown intro paragraph. `npm run build` succeeds.
