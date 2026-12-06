---
id: integration-trwd7
title: IGDB credential — a Settings card stores the Twitch client id and secret, Test connection checks them, and the adapter keeps a cached Twitch app token that it renews on a 401
status: done
type: feature
context: integration
created: 2026-12-04
completed:
depends_on: [design-system-001]
blocks: [integration-sk80c]
tags: [similar-games, igdb, settings, twitch]
related_adrs: [0043]
related_research: [similar-games-data-sources-2026-12-04]
prior_art: [integration-c115e, integration-dhctm]
---

## Why
IGDB similar games (split from integration-g9wtb) need a Twitch developer application's client id and secret. The spike (integration-c115e) confirmed the token flow live. This task is the credential foundation the IGDB adapter (integration-sk80c) builds on.

## What
- A Settings card "IGDB" beside the existing RAWG / Steam / RomM cards: client id + client secret fields, Save, and "Test connection". Same shape and paper-overlay / DesignSystem conventions as the existing integration cards.
- Server stores the two values with the other integration settings. The secret is never returned to the client in clear text (same handling as the existing secret-bearing settings).
- A small Twitch token provider in Integration: `POST https://id.twitch.tv/oauth2/token?client_id=…&client_secret=…&grant_type=client_credentials` returns `access_token`, `expires_in` (observed ≈ 65 days) and `token_type: bearer`. Cache the token in memory with its expiry; refresh it before expiry and **once** after an IGDB 401, then retry the request once.
- "Test connection" = get a token and make one cheap IGDB call (e.g. `POST /v4/games` body `fields name; limit 1;` with `Client-ID` + `Authorization: Bearer` headers).
- With no credential stored nothing calls Twitch or IGDB — IGDB stays fully optional.

## Acceptance criteria
- [ ] Saving client id + secret persists them; reloading Settings shows the id and a masked secret, never the secret's value (server test on the settings API).
- [ ] Test connection reports success for a working credential and a named failure (bad credentials / network / IGDB error) otherwise — token-provider and test-connection logic covered by server tests with a stubbed HTTP handler.
- [ ] The token provider reuses a cached token until expiry, and on a 401 from IGDB refreshes once and retries once; a second 401 surfaces as a failure (server tests).
- [ ] With no IGDB credential stored, no Twitch or IGDB request is made (server test).
- [ ] The Settings card follows the design system (design-check clean for the touched view files).
- [ ] No credential value appears in a test fixture, a log line or the repo.

## Notes
- Spike facts: integration-c115e Outcome §1 (token shape, ~65-day lifetime) and §6 (rate limit 4 req/s, 8 open requests; free non-commercial use under the Twitch Developer Service Agreement — confirmed against the live docs 2026-12-04).
- Prior art for a secret-bearing Settings card: integration-dhctm (Audible).
- Marco's own credentials currently live in his Windows user environment (`IGDB_CLIENT_ID` / `IGDB_CLIENT_SECRET`) for manual checks; the app reads them only from its settings.

## Outcome

Built the IGDB credential foundation (integration-trwd7).

- `src/Server/Igdb.fs` (new, compiled after Steam.fs): `IgdbConfig`, `IgdbError` (NotConfigured | BadCredentials | NetworkError | IgdbHttpError), in-memory `TokenCache` (injectable clock, keyed on the credential pair, refresh 12h before expiry), `getToken`, `post` (Apicalypse POST to `https://api.igdb.com/v4/<endpoint>` with `Client-ID` + Bearer; on a 401 refreshes once and retries once, second 401 surfaces as `IgdbHttpError (401, _)`), and `testConnection` (forced token fetch + `fields name; limit 1;` on `games`). No credential => no HTTP call. integration-sk80c should reuse `Igdb.post` / `TokenCache`; Api.create currently owns one cache instance (`igdbTokenCache`) - sk80c can hoist it if its adapter needs the same instance.
- Shared: `IgdbSettingsDto {ClientId; SecretConfigured}`, `SetIgdbSettingsRequest {ClientId; ClientSecret option}`, and `getIgdbSettings` / `setIgdbSettings` / `testIgdbConnection` on `IMediathecaApi`. Settings stored as `igdb_client_id` / `igdb_client_secret` (SettingsStore); saving invalidates the token cache. Api.create signature is unchanged.
- Settings page: new "IGDB" integration card (client id, masked secret, Save, Test connection) following the RomM card conventions; Types/State/Views updated.
- Tests: `tests/Server.Tests/IgdbTests.fs` (token reuse/expiry refresh, 401 retry-once, second 401 fails, no-credential no-call, named test-connection failures) and `IgdbApiTests.fs` (persistence, secret never in the encoded response incl. string search, keep-secret on None, no-call without credential, success/bad-credentials). Client reducer tests in `src/Client/Pages/Settings/IgdbCard.test.fs`. All fake credentials. Full Expecto suite: 1128 passed, 0 failed.
- Verification caveat: `npm run test:client` and `vite build` cannot run from this worktree on this machine (the `&` in the path `media&hobby` breaks the shell-spawned vitest/vite-plugin-fable child processes); `dotnet build src/Client/Client.fsproj` (the typecheck step of `npm run build`) succeeds with 0 warnings/errors, but the new client test file `IgdbCard.test.fs` was not executed. Worth running `npm run test:client` and `npm run build` from the main tree after merge.
