namespace Mediatheca.Server

open System.Net.Http
open Thoth.Json.Net

module Steam =

    type SteamConfig = {
        ApiKey: string
        SteamId: string
    }

    // Internal Steam API response types

    type SteamOwnedGameResponse = {
        AppId: int
        Name: string
        PlaytimeForever: int
        ImgIconUrl: string
        RtimeLastPlayed: int
    }

    type SteamOwnedGamesResponse = {
        GameCount: int
        Games: SteamOwnedGameResponse list
    }

    type SteamVanityUrlResponse = {
        Success: int
        SteamId: string option
        Message: string option
    }

    type SteamFamilyMemberResponse = {
        Steamid: string
    }

    type SteamFamilyGroupResponse = {
        FamilyGroupid: string
        Members: SteamFamilyMemberResponse list
    }

    type SteamSharedLibraryApp = {
        Appid: int
        Name: string
        OwnerSteamids: string list
        RtTimeAcquired: int
    }

    // Decoders

    let private decodeOwnedGame: Decoder<SteamOwnedGameResponse> =
        Decode.object (fun get -> {
            AppId = get.Required.Field "appid" Decode.int
            Name = get.Optional.Field "name" Decode.string |> Option.defaultValue ""
            PlaytimeForever = get.Optional.Field "playtime_forever" Decode.int |> Option.defaultValue 0
            ImgIconUrl = get.Optional.Field "img_icon_url" Decode.string |> Option.defaultValue ""
            RtimeLastPlayed = get.Optional.Field "rtime_last_played" Decode.int |> Option.defaultValue 0
        })

    let private decodeOwnedGamesResponse: Decoder<SteamOwnedGamesResponse> =
        Decode.object (fun get ->
            let response = get.Required.Field "response" (Decode.object (fun get2 -> {
                GameCount = get2.Optional.Field "game_count" Decode.int |> Option.defaultValue 0
                Games = get2.Optional.Field "games" (Decode.list decodeOwnedGame) |> Option.defaultValue []
            }))
            response
        )

    let private decodeVanityUrlResponse: Decoder<SteamVanityUrlResponse> =
        Decode.object (fun get ->
            let response = get.Required.Field "response" (Decode.object (fun get2 -> {
                Success = get2.Required.Field "success" Decode.int
                SteamId = get2.Optional.Field "steamid" Decode.string
                Message = get2.Optional.Field "message" Decode.string
            }))
            response
        )

    let private decodeFamilyMember: Decoder<SteamFamilyMemberResponse> =
        Decode.object (fun get -> {
            Steamid = get.Required.Field "steamid" Decode.string
        })

    // Decoder for GetFamilyGroupForUser — family_groupid is directly under response
    let private decodeFamilyGroupForUserResponse: Decoder<SteamFamilyGroupResponse> =
        Decode.object (fun get ->
            let fg = get.Required.Field "response" (Decode.object (fun get2 -> {
                FamilyGroupid = get2.Required.Field "family_groupid" Decode.string
                Members = get2.Optional.Field "members" (Decode.list decodeFamilyMember) |> Option.defaultValue []
            }))
            fg
        )

    // Decoder for GetFamilyGroup — members directly under response, no family_groupid
    let private decodeFamilyGroupDetailResponse: Decoder<SteamFamilyGroupResponse> =
        Decode.object (fun get ->
            let fg = get.Required.Field "response" (Decode.object (fun get2 -> {
                FamilyGroupid = get2.Optional.Field "family_groupid" Decode.string |> Option.defaultValue ""
                Members = get2.Optional.Field "members" (Decode.list decodeFamilyMember) |> Option.defaultValue []
            }))
            fg
        )

    let private decodeSharedLibraryApp: Decoder<SteamSharedLibraryApp> =
        Decode.object (fun get -> {
            Appid = get.Required.Field "appid" Decode.int
            Name = get.Optional.Field "name" Decode.string |> Option.defaultValue ""
            OwnerSteamids = get.Optional.Field "owner_steamids" (Decode.list Decode.string) |> Option.defaultValue []
            RtTimeAcquired = get.Optional.Field "rt_time_acquired" Decode.int |> Option.defaultValue 0
        })

    let private decodeSharedLibraryApps: Decoder<SteamSharedLibraryApp list> =
        Decode.object (fun get ->
            let response = get.Required.Field "response" (Decode.object (fun get2 ->
                get2.Optional.Field "apps" (Decode.list decodeSharedLibraryApp) |> Option.defaultValue []
            ))
            response
        )

    type SteamStoreDetails = {
        ShortDescription: string
        DetailedDescription: string
        AboutTheGame: string
        WebsiteUrl: string option
        Categories: string list
        /// games-a7dqx: the same categories' stable numeric ids, decoded
        /// alongside `Categories` (hazard 3 — `decodeCategoryDescription`
        /// used to discard `id`, keeping only the localized `description`).
        /// Additive: `Categories` is untouched so existing callers
        /// (`PlaytimeTracker.fs`, `Api.fs`'s description backfill) keep
        /// compiling and behaving exactly as before. `FacetDerivation.deriveFacets`
        /// is the only consumer of this new field so far.
        CategoryIds: int list
        HeaderImageUrl: string option
        /// games-ev65k (ADR-0043): the raw Steam-displayed release date
        /// string (`release_date.date` — "25 Oct, 2026" / "October 2026" /
        /// "2026" / "Coming soon", or "" if Steam sent nothing). Kept
        /// verbatim for display; `ReleaseDateParsing.tryParse` is the only
        /// place this string is interpreted into a sortable date. Additive:
        /// existing callers that never read this field keep compiling and
        /// behaving exactly as before.
        ReleaseDateRaw: string
        /// games-ev65k: Steam's own `release_date.coming_soon` flag — the
        /// authoritative "is this released yet" signal, independent of
        /// whether `ReleaseDateRaw` happens to parse.
        ComingSoon: bool
    }

    type SteamPlayerSummary = {
        Steamid: string
        PersonaName: string
    }

    let private decodePlayerSummary: Decoder<SteamPlayerSummary> =
        Decode.object (fun get -> {
            Steamid = get.Required.Field "steamid" Decode.string
            PersonaName = get.Required.Field "personaname" Decode.string
        })

    let private decodePlayerSummaries: Decoder<SteamPlayerSummary list> =
        Decode.object (fun get ->
            let response = get.Required.Field "response" (Decode.object (fun get2 ->
                get2.Optional.Field "players" (Decode.list decodePlayerSummary) |> Option.defaultValue []
            ))
            response
        )

    /// games-a7dqx: decodes both `id` and `description` (hazard 3 — the
    /// former `decodeCategoryDescription` kept only `description`,
    /// discarding the stable numeric id `FacetDerivation.deriveFacets` needs).
    type private SteamCategory = { Id: int; Description: string }

    let private decodeCategory: Decoder<SteamCategory> =
        Decode.object (fun get -> {
            Id = get.Required.Field "id" Decode.int
            Description = get.Required.Field "description" Decode.string
        })

    /// games-ev65k: `release_date` is an object (`{ coming_soon: bool, date: string }`)
    /// on `appdetails`, always present per Steam's own schema but decoded
    /// defensively (`Optional`) the same way every other field on this
    /// decoder is, in case a given app entry omits it.
    let private decodeReleaseDate: Decoder<bool * string> =
        Decode.object (fun get ->
            let comingSoon = get.Optional.Field "coming_soon" Decode.bool |> Option.defaultValue false
            let date = get.Optional.Field "date" Decode.string |> Option.defaultValue ""
            comingSoon, date)

    let private decodeStoreData: Decoder<SteamStoreDetails> =
        Decode.object (fun get ->
            let categories = get.Optional.Field "categories" (Decode.list decodeCategory) |> Option.defaultValue []
            let comingSoon, releaseDateRaw =
                get.Optional.Field "release_date" decodeReleaseDate |> Option.defaultValue (false, "")
            {
                // games-r1tx4: sanitized at decode time (once, here) rather
                // than at each of the seven call sites that used to run
                // `about_the_game`/`detailed_description` through their own
                // private tag-stripping regex -- makes an unsanitized Steam
                // string unrepresentable downstream, the same placement
                // `Audible.fs`'s decoders already use for book summaries.
                // `short_description` is left untouched: Steam sends it
                // tagless.
                ShortDescription = get.Optional.Field "short_description" Decode.string |> Option.defaultValue ""
                DetailedDescription = get.Optional.Field "detailed_description" Decode.string |> Option.defaultValue "" |> DescriptionSanitizer.sanitize
                AboutTheGame = get.Optional.Field "about_the_game" Decode.string |> Option.defaultValue "" |> DescriptionSanitizer.sanitize
                WebsiteUrl = get.Optional.Field "website" Decode.string
                Categories = categories |> List.map (fun c -> c.Description)
                CategoryIds = categories |> List.map (fun c -> c.Id)
                HeaderImageUrl = get.Optional.Field "header_image" Decode.string
                ReleaseDateRaw = releaseDateRaw
                ComingSoon = comingSoon
            })

    let private decodeStoreAppEntry: Decoder<Result<SteamStoreDetails, string>> =
        Decode.object (fun get ->
            let success = get.Required.Field "success" Decode.bool
            if success then
                let data = get.Required.Field "data" decodeStoreData
                Ok data
            else
                Error "Steam Store API returned success=false"
        )

    /// games-r1tx4: the ONE about-the-game/detailed-description selection
    /// rule -- about-the-game first, detailed-description fallback, ""
    /// otherwise -- collapsing seven identical inline blocks that used to
    /// live across `Api.fs` (x6) and `PlaytimeTracker.fs` (x1). Both fields
    /// are already sanitized at decode time (`decodeStoreData` above), so
    /// this is a plain selection, no further stripping needed.
    let storeDescription (details: SteamStoreDetails) : string =
        if details.AboutTheGame <> "" then details.AboutTheGame
        elif details.DetailedDescription <> "" then details.DetailedDescription
        else ""

    // Helpers

    let unixTimestampToDateString (timestamp: int) : string option =
        if timestamp = 0 then None
        else
            let dt = System.DateTimeOffset.UnixEpoch.AddSeconds(float timestamp).LocalDateTime
            Some (dt.ToString("yyyy-MM-dd"))

    // HTTP helper

    let private fetchJson (httpClient: HttpClient) (url: string) : Async<string> =
        async {
            let! response = httpClient.GetAsync(url) |> Async.AwaitTask
            response.EnsureSuccessStatusCode() |> ignore
            let! body = response.Content.ReadAsStringAsync() |> Async.AwaitTask
            return body
        }

    let private fetchJsonWithToken (httpClient: HttpClient) (url: string) (accessToken: string) : Async<string> =
        let separator = if url.Contains("?") then "&" else "?"
        let urlWithToken = sprintf "%s%saccess_token=%s" url separator accessToken
        fetchJson httpClient urlWithToken

    // ── Storefront throttle (integration-w7ktb) ──
    //
    // Steam's `store.steampowered.com` storefront -- `appdetails` (used by
    // `getSteamStoreDetails`, `getSteamStoreTrailer(s)`, and the search
    // ranking's `fetchStoreMeta`) plus the Deck-compat store-page fetch
    // (`getDeckCompatibility`) -- has an informal ceiling of ~200 requests
    // per 5 minutes, i.e. 1.5s/request. Pacing used to be caller-owned (a
    // copy-pasted `Async.Sleep 300` at three of eleven call sites, 300ms
    // itself ~5x too fast) and failed open on every new caller, including
    // the Family import's per-app loop. It now lives here, inside the
    // Adapter -- the anticorruption layer that already owns everything else
    // about talking to Steam -- so every caller inherits it for free. See
    // ADR-0066.
    //
    // `throttleStorefrontInterval` is `mutable`, not `private`, precisely so
    // tests can drive it fast -- the same public-for-testability precedent
    // `decodeDeckCompatFromHtml` sets below. Production callers never touch
    // it; it defaults to the derived 1500ms ceiling.
    let mutable throttleStorefrontInterval = System.TimeSpan.FromMilliseconds(1500.0)

    let private storefrontGate = new System.Threading.SemaphoreSlim(1, 1)
    let mutable private lastStorefrontCallStartedAt: System.DateTime option = None

    /// Runs `fetch` under the storefront throttle: serializes with every
    /// other gated call (a single `SemaphoreSlim` held for the gate's full
    /// duration -- gate wait AND the fetch itself -- so at most one
    /// storefront request is ever in flight, pinning the family import's
    /// sequential-loop guarantee), and, if fewer than
    /// `throttleStorefrontInterval` has elapsed since the previous gated
    /// call *started*, waits out the remainder first. Exposed (not
    /// `private`) so tests can exercise the gate directly, independent of
    /// any one storefront function.
    let throttleStorefrontCall (fetch: unit -> Async<'a>) : Async<'a> =
        async {
            do! storefrontGate.WaitAsync() |> Async.AwaitTask
            try
                let now = System.DateTime.UtcNow
                match lastStorefrontCallStartedAt with
                | Some last ->
                    let remaining = throttleStorefrontInterval - (now - last)
                    if remaining > System.TimeSpan.Zero then
                        do! Async.Sleep remaining
                | None -> ()
                lastStorefrontCallStartedAt <- Some System.DateTime.UtcNow
                return! fetch ()
            finally
                storefrontGate.Release() |> ignore
        }

    // Public API functions

    let resolveVanityUrl (httpClient: HttpClient) (apiKey: string) (vanityUrl: string) : Async<Result<string, string>> =
        async {
            try
                let url = sprintf "https://api.steampowered.com/ISteamUser/ResolveVanityURL/v1/?key=%s&vanityurl=%s" apiKey (System.Uri.EscapeDataString vanityUrl)
                let! json = fetchJson httpClient url
                match Decode.fromString decodeVanityUrlResponse json with
                | Ok response ->
                    if response.Success = 1 then
                        match response.SteamId with
                        | Some steamId -> return Ok steamId
                        | None -> return Error "Vanity URL resolved but no Steam ID returned"
                    else
                        return Error (response.Message |> Option.defaultValue "Failed to resolve vanity URL")
                | Error e -> return Error (sprintf "Failed to parse response: %s" e)
            with ex ->
                return Error (sprintf "Failed to resolve vanity URL: %s" ex.Message)
        }

    let getOwnedGames (httpClient: HttpClient) (config: SteamConfig) : Async<Mediatheca.Shared.SteamOwnedGame list> =
        async {
            if System.String.IsNullOrWhiteSpace(config.ApiKey) || System.String.IsNullOrWhiteSpace(config.SteamId) then
                return []
            else
                let url = sprintf "https://api.steampowered.com/IPlayerService/GetOwnedGames/v1/?key=%s&steamid=%s&include_appinfo=true&include_played_free_games=true" config.ApiKey config.SteamId
                let! json = fetchJson httpClient url
                match Decode.fromString decodeOwnedGamesResponse json with
                | Ok response ->
                    return response.Games |> List.map (fun g ->
                        { Mediatheca.Shared.SteamOwnedGame.AppId = g.AppId
                          Name = g.Name
                          PlaytimeMinutes = g.PlaytimeForever
                          ImgIconUrl = g.ImgIconUrl
                          RtimeLastPlayed = g.RtimeLastPlayed })
                | Error _ -> return []
        }

    // ── Web API key failure, typed (integration-r8kwd) ──
    //
    // `getOwnedGames` above throws via `fetchJson`'s `EnsureSuccessStatusCode`
    // on any non-2xx, including a revoked/rejected Web API key (401) — that's
    // fine for its own callers (`testSteamApiKey`, `importSteamLibrary`),
    // which already wrap it in their own try/with, but it is NOT fine for a
    // caller that wants to treat "the key was revoked" as a distinguishable,
    // non-fatal outcome rather than an opaque exception. `SteamWebApiError` +
    // `tryGetOwnedGames` give that caller (`runSteamFamilyImport`'s
    // owned-games supplement) a typed alternative without touching
    // `getOwnedGames`'s existing signature/behavior.

    /// A failed Steam Web API key call (`key=` query parameter, e.g.
    /// `IPlayerService/*`), distinguishing a rejected/revoked key (401/403 —
    /// Valve's standard response to a revoked key, including its "account
    /// possibly compromised" remediation) from any other failure.
    type SteamWebApiError =
        | KeyRejected
        | WebApiOtherFailure of string

    /// Shared remedy text for a rejected/revoked Web API key (integration-r8kwd,
    /// integration-k4vqm). Every caller that can hit this outcome — `testSteamApiKey`,
    /// the Family import's owned-games supplement, and the scheduled playtime sync —
    /// names the exact same regenerate action, so the builder sees one consistent
    /// message regardless of which code path caught the rejection.
    let webApiKeyRejectedMessage =
        "Steam Web API key rejected (401) — generate a new key at " +
        "steamcommunity.com/dev/apikey and paste it into Settings → Steam"

    /// GET a Web-API-key-authenticated `url`, returning `Error KeyRejected`
    /// on 401/403 instead of throwing via `EnsureSuccessStatusCode` — mirrors
    /// `fetchJsonWithTokenRejectable`'s non-throwing shape for the
    /// family-token path, but for the unrelated Web API key credential.
    let private fetchJsonRejectable (httpClient: HttpClient) (url: string) : Async<Result<string, SteamWebApiError>> =
        async {
            try
                let! response = httpClient.GetAsync(url) |> Async.AwaitTask
                let status = int response.StatusCode
                if status = 401 || status = 403 then
                    return Error KeyRejected
                elif not response.IsSuccessStatusCode then
                    return Error (WebApiOtherFailure (sprintf "HTTP %d" status))
                else
                    let! body = response.Content.ReadAsStringAsync() |> Async.AwaitTask
                    return Ok body
            with ex ->
                return Error (WebApiOtherFailure ex.Message)
        }

    /// Non-throwing sibling of `getOwnedGames`: surfaces a revoked/rejected
    /// Web API key as `Error KeyRejected` instead of letting
    /// `EnsureSuccessStatusCode` throw an opaque `HttpRequestException`
    /// (integration-r8kwd: that exception used to escape `runSteamFamilyImport`
    /// as a whole and get misattributed to the family token). Missing
    /// config still degenerates to `Ok []`, matching `getOwnedGames`.
    let tryGetOwnedGames (httpClient: HttpClient) (config: SteamConfig) : Async<Result<Mediatheca.Shared.SteamOwnedGame list, SteamWebApiError>> =
        async {
            if System.String.IsNullOrWhiteSpace(config.ApiKey) || System.String.IsNullOrWhiteSpace(config.SteamId) then
                return Ok []
            else
                let url = sprintf "https://api.steampowered.com/IPlayerService/GetOwnedGames/v1/?key=%s&steamid=%s&include_appinfo=true&include_played_free_games=true" config.ApiKey config.SteamId
                let! result = fetchJsonRejectable httpClient url
                match result with
                | Error e -> return Error e
                | Ok json ->
                    match Decode.fromString decodeOwnedGamesResponse json with
                    | Ok response ->
                        return Ok (response.Games |> List.map (fun g ->
                            { Mediatheca.Shared.SteamOwnedGame.AppId = g.AppId
                              Name = g.Name
                              PlaytimeMinutes = g.PlaytimeForever
                              ImgIconUrl = g.ImgIconUrl
                              RtimeLastPlayed = g.RtimeLastPlayed }))
                    | Error e -> return Error (WebApiOtherFailure (sprintf "Failed to parse owned games: %s" e))
        }

    /// Validates a Web API key without depending on any Steam profile's
    /// privacy settings (integration-k4vqm: `testSteamApiKey`'s original
    /// probe hardcoded a third-party SteamID and read an empty
    /// `GetOwnedGames` response — which Steam also returns for any profile
    /// whose Game Details are not Public — as "key may be invalid", which is
    /// simply wrong). Used only when the caller has no `steam_id` of its own
    /// to test against. `ISteamUserStats/GetSchemaForGame` takes no
    /// `steamid` parameter at all — its success depends solely on the key
    /// and a valid `appid`, never on anyone's profile visibility. AppId 440
    /// (Team Fortress 2) is free-to-play and has shipped an achievement
    /// schema for its entire life, so it is always available to probe
    /// against.
    let tryValidateApiKeyOnly (httpClient: HttpClient) (apiKey: string) : Async<Result<unit, SteamWebApiError>> =
        async {
            if System.String.IsNullOrWhiteSpace apiKey then
                return Error (WebApiOtherFailure "No API key provided")
            else
                let url = sprintf "https://api.steampowered.com/ISteamUserStats/GetSchemaForGame/v2/?appid=440&key=%s" apiKey
                let! result = fetchJsonRejectable httpClient url
                match result with
                | Ok _ -> return Ok ()
                | Error e -> return Error e
        }

    /// Non-throwing sibling of `getRecentlyPlayedGames`, for the same reason
    /// `tryGetOwnedGames` exists (integration-k4vqm): the scheduled playtime
    /// sync (`PlaytimeTracker.runSync`) needs to distinguish "the Web API
    /// key was rejected" — a genuine, attributable, persistable failure —
    /// from "genuinely nothing recently played," instead of both collapsing
    /// into either a silent empty list or an opaque thrown
    /// `HttpRequestException`.
    let tryGetRecentlyPlayedGames (httpClient: HttpClient) (config: SteamConfig) : Async<Result<Mediatheca.Shared.SteamOwnedGame list, SteamWebApiError>> =
        async {
            if System.String.IsNullOrWhiteSpace(config.ApiKey) || System.String.IsNullOrWhiteSpace(config.SteamId) then
                return Ok []
            else
                let url = sprintf "https://api.steampowered.com/IPlayerService/GetRecentlyPlayedGames/v1/?key=%s&steamid=%s&include_appinfo=true" config.ApiKey config.SteamId
                let! result = fetchJsonRejectable httpClient url
                match result with
                | Error e -> return Error e
                | Ok json ->
                    match Decode.fromString decodeOwnedGamesResponse json with
                    | Ok response ->
                        return Ok (response.Games |> List.map (fun g ->
                            { Mediatheca.Shared.SteamOwnedGame.AppId = g.AppId
                              Name = g.Name
                              PlaytimeMinutes = g.PlaytimeForever
                              ImgIconUrl = g.ImgIconUrl
                              RtimeLastPlayed = g.RtimeLastPlayed }))
                    | Error e -> return Error (WebApiOtherFailure (sprintf "Failed to parse recently played games: %s" e))
        }

    let getRecentlyPlayedGames (httpClient: HttpClient) (config: SteamConfig) : Async<Mediatheca.Shared.SteamOwnedGame list> =
        async {
            if System.String.IsNullOrWhiteSpace(config.ApiKey) || System.String.IsNullOrWhiteSpace(config.SteamId) then
                return []
            else
                let url = sprintf "https://api.steampowered.com/IPlayerService/GetRecentlyPlayedGames/v1/?key=%s&steamid=%s&include_appinfo=true" config.ApiKey config.SteamId
                let! json = fetchJson httpClient url
                match Decode.fromString decodeOwnedGamesResponse json with
                | Ok response ->
                    return response.Games |> List.map (fun g ->
                        { Mediatheca.Shared.SteamOwnedGame.AppId = g.AppId
                          Name = g.Name
                          PlaytimeMinutes = g.PlaytimeForever
                          ImgIconUrl = g.ImgIconUrl
                          RtimeLastPlayed = g.RtimeLastPlayed })
                | Error _ -> return []
        }

    let downloadSteamCover (httpClient: HttpClient) (appId: int) (slug: string) (imageBasePath: string) : Async<string option> =
        async {
            try
                let url = sprintf "https://steamcdn-a.akamaihd.net/steam/apps/%d/library_600x900.jpg" appId
                let! response = httpClient.GetAsync(url) |> Async.AwaitTask
                if response.IsSuccessStatusCode then
                    let! bytes = response.Content.ReadAsByteArrayAsync() |> Async.AwaitTask
                    let ref = sprintf "posters/game-%s.jpg" slug
                    let destPath = System.IO.Path.Combine(imageBasePath, ref)
                    let dir = System.IO.Path.GetDirectoryName(destPath)
                    if not (System.IO.Directory.Exists(dir)) then
                        System.IO.Directory.CreateDirectory(dir) |> ignore
                    System.IO.File.WriteAllBytes(destPath, bytes)
                    return Some ref
                else
                    return None
            with _ ->
                return None
        }

    let downloadSteamBackdrop (httpClient: HttpClient) (appId: int) (slug: string) (imageBasePath: string) : Async<string option> =
        async {
            try
                let url = sprintf "https://steamcdn-a.akamaihd.net/steam/apps/%d/library_hero.jpg" appId
                let! response = httpClient.GetAsync(url) |> Async.AwaitTask
                if response.IsSuccessStatusCode then
                    let! bytes = response.Content.ReadAsByteArrayAsync() |> Async.AwaitTask
                    let ref = sprintf "backdrops/game-%s.jpg" slug
                    let destPath = System.IO.Path.Combine(imageBasePath, ref)
                    let dir = System.IO.Path.GetDirectoryName(destPath)
                    if not (System.IO.Directory.Exists(dir)) then
                        System.IO.Directory.CreateDirectory(dir) |> ignore
                    System.IO.File.WriteAllBytes(destPath, bytes)
                    return Some ref
                else
                    return None
            with _ ->
                return None
        }

    // ── Family fetches (no mint-and-retry — integration-v0xmv) ──
    //
    // integration-v0xmv removed the mint-and-retry seam (`withTokenRefresh`,
    // `TokenMinter`) and every Steam-login-capable path along with it: the
    // family import runs only against a browser-obtained access token pasted
    // by the user in Settings (ADR-0070). `FamilyFetchError` stays — the
    // 401/403 distinction is still what lets the client tell "paste a fresh
    // token" apart from "Steam is down".

    /// A failed family-API fetch, distinguishing a rejected/expired access
    /// token (the trigger to prompt for a fresh pasted token) from any other
    /// failure.
    type FamilyFetchError =
        | Rejected
        | FamilyOtherFailure of string

    /// GET a family-service `url` with `accessToken`, returning `Error
    /// Rejected` on 401/403 instead of throwing (the plain
    /// `fetchJsonWithToken` above still throws via `EnsureSuccessStatusCode`,
    /// kept for callers that have no refresh token to fall back on) — so
    /// `withTokenRefresh` can decide to mint a fresh token and retry.
    let private fetchJsonWithTokenRejectable (httpClient: HttpClient) (url: string) (accessToken: string) : Async<Result<string, FamilyFetchError>> =
        async {
            try
                let separator = if url.Contains("?") then "&" else "?"
                let urlWithToken = sprintf "%s%saccess_token=%s" url separator accessToken
                let! response = httpClient.GetAsync(urlWithToken) |> Async.AwaitTask
                let status = int response.StatusCode
                if status = 401 || status = 403 then
                    return Error Rejected
                elif not response.IsSuccessStatusCode then
                    return Error (FamilyOtherFailure (sprintf "HTTP %d" status))
                else
                    let! body = response.Content.ReadAsStringAsync() |> Async.AwaitTask
                    return Ok body
            with ex ->
                return Error (FamilyOtherFailure ex.Message)
        }

    /// Family-group fetch distinguishing a rejected/expired token
    /// (`Error Rejected`) from any other failure — the `fetch` lambda
    /// `withTokenRefresh` orchestrates a mint-and-retry around.
    let fetchFamilyGroupForUser (httpClient: HttpClient) (accessToken: string) : Async<Result<SteamFamilyGroupResponse, FamilyFetchError>> =
        async {
            let url = "https://api.steampowered.com/IFamilyGroupsService/GetFamilyGroupForUser/v1/"
            let! result = fetchJsonWithTokenRejectable httpClient url accessToken
            match result with
            | Error e -> return Error e
            | Ok json ->
                match Decode.fromString decodeFamilyGroupForUserResponse json with
                | Ok response -> return Ok response
                | Error e -> return Error (FamilyOtherFailure (sprintf "Failed to parse family group: %s" e))
        }

    let fetchSharedLibraryApps (httpClient: HttpClient) (accessToken: string) (familyGroupId: string) : Async<Result<SteamSharedLibraryApp list, FamilyFetchError>> =
        async {
            let url = sprintf "https://api.steampowered.com/IFamilyGroupsService/GetSharedLibraryApps/v1/?family_groupid=%s" familyGroupId
            let! result = fetchJsonWithTokenRejectable httpClient url accessToken
            match result with
            | Error e -> return Error e
            | Ok json ->
                match Decode.fromString decodeSharedLibraryApps json with
                | Ok apps -> return Ok apps
                | Error e -> return Error (FamilyOtherFailure (sprintf "Failed to parse shared library: %s" e))
        }

    let fetchFamilyGroupDetail (httpClient: HttpClient) (accessToken: string) (familyGroupId: string) : Async<Result<SteamFamilyGroupResponse, FamilyFetchError>> =
        async {
            let url = sprintf "https://api.steampowered.com/IFamilyGroupsService/GetFamilyGroup/v1/?family_groupid=%s" familyGroupId
            let! result = fetchJsonWithTokenRejectable httpClient url accessToken
            match result with
            | Error e -> return Error e
            | Ok json ->
                match Decode.fromString decodeFamilyGroupDetailResponse json with
                | Ok response -> return Ok response
                | Error e -> return Error (FamilyOtherFailure (sprintf "Failed to parse family group details: %s" e))
        }

    /// Fixed, typed message for a rejected/expired family access token
    /// (integration-v0xmv, ADR-0070). Prefixed distinctly from the Web API
    /// key rejection message (ADR-0065 rule 3 — the two credentials require
    /// two different user actions and must never share wording).
    let familyTokenRejectedMessage =
        "family token rejected: your Steam Family access token has expired or " +
        "was rejected — paste a fresh one in Settings → Steam Family"

    let private mapFamilyFetchError = function
        | Rejected -> familyTokenRejectedMessage
        | FamilyOtherFailure m -> m

    /// Plain (non-retrying) family fetches — the only way in (integration-v0xmv):
    /// there is no refresh token to mint a replacement from, so a rejected
    /// token surfaces `familyTokenRejectedMessage` for the caller to show.
    let getFamilyGroupForUser (httpClient: HttpClient) (accessToken: string) : Async<Result<SteamFamilyGroupResponse, string>> =
        async {
            let! r = fetchFamilyGroupForUser httpClient accessToken
            return r |> Result.mapError mapFamilyFetchError
        }

    let getSharedLibraryApps (httpClient: HttpClient) (accessToken: string) (familyGroupId: string) : Async<Result<SteamSharedLibraryApp list, string>> =
        async {
            let! r = fetchSharedLibraryApps httpClient accessToken familyGroupId
            return r |> Result.mapError mapFamilyFetchError
        }

    let getFamilyGroup (httpClient: HttpClient) (accessToken: string) (familyGroupId: string) : Async<Result<SteamFamilyGroupResponse, string>> =
        async {
            let! r = fetchFamilyGroupDetail httpClient accessToken familyGroupId
            return r |> Result.mapError mapFamilyFetchError
        }

    let getPlayerSummaries (httpClient: HttpClient) (apiKey: string) (steamIds: string list) : Async<Result<SteamPlayerSummary list, string>> =
        async {
            if List.isEmpty steamIds then return Ok []
            else
                try
                    let csv = steamIds |> String.concat ","
                    let url = sprintf "https://api.steampowered.com/ISteamUser/GetPlayerSummaries/v2/?key=%s&steamids=%s" apiKey csv
                    let! json = fetchJson httpClient url
                    match Decode.fromString decodePlayerSummaries json with
                    | Ok players -> return Ok players
                    | Error e -> return Error (sprintf "Failed to parse player summaries: %s" e)
                with ex ->
                    return Error (sprintf "Failed to get player summaries: %s" ex.Message)
        }

    // Steam Achievements types and decoders

    type SteamPlayerAchievementResponse = {
        ApiName: string
        Achieved: int
        UnlockTime: int
    }

    type SteamPlayerAchievementsResponse = {
        Success: bool
        Achievements: SteamPlayerAchievementResponse list
        GameName: string
    }

    type SteamSchemaAchievement = {
        Name: string
        DisplayName: string
        Description: string
        Icon: string
    }

    let private decodePlayerAchievement: Decoder<SteamPlayerAchievementResponse> =
        Decode.object (fun get -> {
            ApiName = get.Required.Field "apiname" Decode.string
            Achieved = get.Required.Field "achieved" Decode.int
            UnlockTime = get.Optional.Field "unlocktime" Decode.int |> Option.defaultValue 0
        })

    let private decodePlayerAchievementsResponse: Decoder<SteamPlayerAchievementsResponse> =
        Decode.object (fun get ->
            let ps = get.Required.Field "playerstats" (Decode.object (fun get2 -> {
                Success = get2.Optional.Field "success" Decode.bool |> Option.defaultValue false
                Achievements = get2.Optional.Field "achievements" (Decode.list decodePlayerAchievement) |> Option.defaultValue []
                GameName = get2.Optional.Field "gameName" Decode.string |> Option.defaultValue ""
            }))
            ps
        )

    let private decodeSchemaAchievement: Decoder<SteamSchemaAchievement> =
        Decode.object (fun get -> {
            Name = get.Required.Field "name" Decode.string
            DisplayName = get.Optional.Field "displayName" Decode.string |> Option.defaultValue ""
            Description = get.Optional.Field "description" Decode.string |> Option.defaultValue ""
            Icon = get.Optional.Field "icon" Decode.string |> Option.defaultValue ""
        })

    let private decodeSchemaAchievements: Decoder<SteamSchemaAchievement list> =
        Decode.object (fun get ->
            let game = get.Required.Field "game" (Decode.object (fun get2 ->
                let stats = get2.Optional.Field "availableGameStats" (Decode.object (fun get3 ->
                    get3.Optional.Field "achievements" (Decode.list decodeSchemaAchievement) |> Option.defaultValue []
                ))
                stats |> Option.defaultValue []
            ))
            game
        )

    let getPlayerAchievements (httpClient: HttpClient) (config: SteamConfig) (appId: int) : Async<Result<SteamPlayerAchievementsResponse, string>> =
        async {
            try
                let url = sprintf "https://api.steampowered.com/ISteamUserStats/GetPlayerAchievements/v1/?appid=%d&key=%s&steamid=%s" appId config.ApiKey config.SteamId
                let! json = fetchJson httpClient url
                match Decode.fromString decodePlayerAchievementsResponse json with
                | Ok response -> return Ok response
                | Error e -> return Error (sprintf "Failed to parse achievements: %s" e)
            with ex ->
                return Error (sprintf "Failed to get achievements for appId %d: %s" appId ex.Message)
        }

    let getGameSchema (httpClient: HttpClient) (apiKey: string) (appId: int) : Async<Result<SteamSchemaAchievement list, string>> =
        async {
            try
                let url = sprintf "https://api.steampowered.com/ISteamUserStats/GetSchemaForGame/v2/?appid=%d&key=%s" appId apiKey
                let! json = fetchJson httpClient url
                match Decode.fromString decodeSchemaAchievements json with
                | Ok achievements -> return Ok achievements
                | Error e -> return Error (sprintf "Failed to parse game schema: %s" e)
            with ex ->
                return Error (sprintf "Failed to get game schema for appId %d: %s" appId ex.Message)
        }

    // In-memory cache for achievements
    let private achievementsCache = System.Collections.Concurrent.ConcurrentDictionary<string, (System.DateTime * Result<Mediatheca.Shared.SteamAchievement list, string>)>()
    let private cacheTtl = System.TimeSpan.FromMinutes(5.0)

    let getRecentAchievements (httpClient: HttpClient) (config: SteamConfig) : Async<Result<Mediatheca.Shared.SteamAchievement list, string>> =
        async {
            if System.String.IsNullOrWhiteSpace(config.ApiKey) || System.String.IsNullOrWhiteSpace(config.SteamId) then
                return Error "Steam API key and Steam ID must be configured"
            else
                let cacheKey = sprintf "%s_%s" config.ApiKey config.SteamId
                match achievementsCache.TryGetValue(cacheKey) with
                | true, (cachedAt, cachedResult) when System.DateTime.UtcNow - cachedAt < cacheTtl ->
                    return cachedResult
                | _ ->
                    try
                        // Step 1: Get recently played games
                        let! recentGames = getRecentlyPlayedGames httpClient config
                        if List.isEmpty recentGames then
                            let result = Ok []
                            achievementsCache.[cacheKey] <- (System.DateTime.UtcNow, result)
                            return result
                        else
                            // Step 2: For each game, get achievements
                            let mutable allAchievements : Mediatheca.Shared.SteamAchievement list = []
                            for game in recentGames do
                                let! achievementsResult = getPlayerAchievements httpClient config game.AppId
                                match achievementsResult with
                                | Ok response when response.Success ->
                                    // Get schema for display names and icons
                                    let! schemaResult = getGameSchema httpClient config.ApiKey game.AppId
                                    let schemaMap =
                                        match schemaResult with
                                        | Ok schemas ->
                                            schemas |> List.map (fun s -> s.Name, s) |> Map.ofList
                                        | Error _ -> Map.empty

                                    let recentUnlocked =
                                        response.Achievements
                                        |> List.filter (fun a -> a.Achieved = 1 && a.UnlockTime > 0)
                                        |> List.map (fun a ->
                                            let schema = schemaMap |> Map.tryFind a.ApiName
                                            let displayName = schema |> Option.map (fun s -> s.DisplayName) |> Option.defaultValue a.ApiName
                                            let description = schema |> Option.map (fun s -> s.Description) |> Option.defaultValue ""
                                            let iconUrl = schema |> Option.bind (fun s -> if System.String.IsNullOrEmpty(s.Icon) then None else Some s.Icon)
                                            let unlockTimeStr =
                                                unixTimestampToDateString a.UnlockTime
                                                |> Option.defaultValue ""
                                            ({ GameName = game.Name
                                               GameAppId = game.AppId
                                               AchievementName = displayName
                                               AchievementDescription = description
                                               IconUrl = iconUrl
                                               UnlockTime = unlockTimeStr } : Mediatheca.Shared.SteamAchievement))
                                    allAchievements <- allAchievements @ recentUnlocked
                                | _ -> () // Skip games where achievements API fails

                            // Sort by unlock time descending, take top 10
                            let sorted =
                                allAchievements
                                |> List.sortByDescending (fun a -> a.UnlockTime)
                                |> List.truncate 10
                            let result = Ok sorted
                            achievementsCache.[cacheKey] <- (System.DateTime.UtcNow, result)
                            return result
                    with ex ->
                        let result = Error (sprintf "Failed to fetch achievements: %s" ex.Message)
                        achievementsCache.[cacheKey] <- (System.DateTime.UtcNow, result)
                        return result
        }

    let getSteamStoreDetails (httpClient: HttpClient) (appId: int) : Async<Result<SteamStoreDetails, string>> =
        throttleStorefrontCall (fun () ->
            async {
                try
                    // games-a7dqx: &l=english belt-and-braces (ADR-0053) — the
                    // category ids are stable regardless of locale, but forcing
                    // English keeps `Categories`'/descriptions readable and
                    // consistent for any caller that still displays them.
                    let url = sprintf "https://store.steampowered.com/api/appdetails?appids=%d&l=english" appId
                    let! json = fetchJson httpClient url
                    let appIdKey = string appId
                    match Decode.fromString (Decode.dict decodeStoreAppEntry) json with
                    | Ok dict ->
                        match dict.TryGetValue(appIdKey) with
                        | true, Ok details -> return Ok details
                        | true, Error e -> return Error e
                        | false, _ -> return Error (sprintf "No entry found for appId %d in response" appId)
                    | Error e -> return Error (sprintf "Failed to parse Steam store response: %s" e)
                with ex ->
                    return Error (sprintf "Failed to get Steam store details: %s" ex.Message)
            })

    // Steam Store trailer types and decoders
    //
    // Steam's appdetails API returns movies[] as streaming manifests only:
    // `hls_h264` (.m3u8), `dash_h264` (.mpd), `dash_av1` (.mpd). The old
    // mp4/webm direct-URL fields are gone. We pass the HLS URL to the client
    // and let hls.js (or Safari native) handle playback.

    type SteamMovie = {
        Id: int
        Name: string
        Thumbnail: string option
        HlsH264: string option
        Highlight: bool
    }

    let private decodeSteamMovie: Decoder<SteamMovie> =
        Decode.object (fun get -> {
            Id = get.Required.Field "id" Decode.int
            Name = get.Optional.Field "name" Decode.string |> Option.defaultValue ""
            Thumbnail = get.Optional.Field "thumbnail" Decode.string
            HlsH264 = get.Optional.Field "hls_h264" Decode.string
            Highlight = get.Optional.Field "highlight" Decode.bool |> Option.defaultValue false
        })

    let private movieToTrailerInfo (m: SteamMovie) : Mediatheca.Shared.GameTrailerInfo option =
        match m.HlsH264 with
        | Some url ->
            let secureUrl = url.Replace("http://", "https://")
            let secureThumb =
                m.Thumbnail
                |> Option.map (fun t -> t.Replace("http://", "https://"))
            Some {
                Mediatheca.Shared.GameTrailerInfo.VideoUrl = secureUrl
                ThumbnailUrl = secureThumb
                Title = if System.String.IsNullOrWhiteSpace(m.Name) then None else Some m.Name
            }
        | None -> None

    let getSteamStoreTrailer (httpClient: HttpClient) (appId: int) : Async<Mediatheca.Shared.GameTrailerInfo option> =
        throttleStorefrontCall (fun () ->
            async {
                try
                    // games-a7dqx: &l=english belt-and-braces (ADR-0053) — the
                    // category ids are stable regardless of locale, but forcing
                    // English keeps `Categories`'/descriptions readable and
                    // consistent for any caller that still displays them.
                    let url = sprintf "https://store.steampowered.com/api/appdetails?appids=%d&l=english" appId
                    let! json = fetchJson httpClient url
                    let appIdKey = string appId
                    // Parse manually to extract movies from the nested response
                    match Decode.fromString (Decode.dict (Decode.object (fun get ->
                        let success = get.Required.Field "success" Decode.bool
                        if success then
                            get.Optional.At [ "data"; "movies" ] (Decode.list decodeSteamMovie) |> Option.defaultValue []
                        else
                            []
                    ))) json with
                    | Ok dict ->
                        match dict.TryGetValue(appIdKey) with
                        | true, movies when not (List.isEmpty movies) ->
                            // Prefer highlight trailer, else first
                            let trailer =
                                movies
                                |> List.tryFind (fun m -> m.Highlight)
                                |> Option.orElse (List.tryHead movies)
                            match trailer with
                            | Some t -> return movieToTrailerInfo t
                            | None -> return None
                        | _ -> return None
                    | Error _ -> return None
                with _ ->
                    return None
            })

    /// Returns all trailers for a Steam app, highlight-first, then the rest in API order.
    let getSteamStoreTrailers (httpClient: HttpClient) (appId: int) : Async<Mediatheca.Shared.GameTrailerInfo list> =
        throttleStorefrontCall (fun () ->
            async {
                try
                    // games-a7dqx: &l=english belt-and-braces (ADR-0053) — the
                    // category ids are stable regardless of locale, but forcing
                    // English keeps `Categories`'/descriptions readable and
                    // consistent for any caller that still displays them.
                    let url = sprintf "https://store.steampowered.com/api/appdetails?appids=%d&l=english" appId
                    let! json = fetchJson httpClient url
                    let appIdKey = string appId
                    match Decode.fromString (Decode.dict (Decode.object (fun get ->
                        let success = get.Required.Field "success" Decode.bool
                        if success then
                            get.Optional.At [ "data"; "movies" ] (Decode.list decodeSteamMovie) |> Option.defaultValue []
                        else
                            []
                    ))) json with
                    | Ok dict ->
                        match dict.TryGetValue(appIdKey) with
                        | true, movies when not (List.isEmpty movies) ->
                            // Highlight first, then remaining in original order
                            let highlights = movies |> List.filter (fun m -> m.Highlight)
                            let rest = movies |> List.filter (fun m -> not m.Highlight)
                            let ordered = highlights @ rest
                            return
                                ordered
                                |> List.choose movieToTrailerInfo
                        | _ -> return []
                    | Error _ -> return []
                with _ ->
                    return []
            })

    // ── Steam name search (SteamCommunity SearchApps + fuzzy rescore) ──
    //
    // Valve retired the old `ISteamApps/GetAppList/v2` full-list endpoint, so
    // we use the SteamCommunity storefront search at
    // `steamcommunity.com/actions/SearchApps/<query>` — it returns up to ~10
    // fuzzy-matched app records with `appid`, `name`, `icon`, `logo`.
    //
    // We re-score those candidates locally (exact / substring / token-set) to
    // compute a confidence score (0.0 .. 1.0) that callers can branch on for
    // auto-attach vs. picker. Non-game AppIDs (soundtracks, tools, DLC) are
    // filtered out by fetching Store meta for the top candidates.

    type SteamAppSearchEntry = { AppId: int; Name: string; Icon: string option }

    // SearchApps returns `appid` as a STRING (unlike most Steam APIs which
    // return it as an int). Handle both just in case.
    let private decodeAppIdField: Decoder<int> =
        Decode.oneOf [
            Decode.int
            Decode.string |> Decode.andThen (fun s ->
                match System.Int32.TryParse(s) with
                | true, v -> Decode.succeed v
                | _ -> Decode.fail (sprintf "Invalid appid string: %s" s))
        ]

    let private decodeAppSearchEntry: Decoder<SteamAppSearchEntry> =
        Decode.object (fun get -> {
            AppId = get.Required.Field "appid" decodeAppIdField
            Name = get.Optional.Field "name" Decode.string |> Option.defaultValue ""
            Icon = get.Optional.Field "icon" Decode.string
        })

    // Per-session cache of Store details (release_date / type) used for year
    // boost and type filtering during search. There is no cache for
    // `getSteamStoreDetails`/`getSteamStoreTrailer(s)` callers — those hit
    // the storefront on every call, paced (not cached) by the storefront
    // throttle above (integration-w7ktb). This cache exists purely to keep
    // one search's candidate re-scoring from re-fetching the same appId's
    // meta twice within that search.
    type private SteamStoreMeta = {
        Type: string
        ReleaseYear: int option
        HeaderImage: string option
    }
    let private storeMetaCache =
        System.Collections.Concurrent.ConcurrentDictionary<int, SteamStoreMeta>()

    let private editionSuffixPatterns = [
        @"\s+game\s+of\s+the\s+year\s+edition$"
        @"\s+goty\s+edition$"
        @"\s+definitive\s+edition$"
        @"\s+deluxe\s+edition$"
        @"\s+complete\s+edition$"
        @"\s+ultimate\s+edition$"
        @"\s+anniversary\s+edition$"
        @"\s+remastered\s+edition$"
        @"\s+enhanced\s+edition$"
        @"\s+collector'?s\s+edition$"
        @"\s+standard\s+edition$"
        @"\s+special\s+edition$"
        @"\s+director'?s\s+cut$"
        @"\s+remaster(ed)?$"
    ]

    let private normalizeName (name: string) : string =
        if System.String.IsNullOrWhiteSpace(name) then ""
        else
            let mutable n = name.ToLowerInvariant()
            // Strip trademark/registered/™/® symbols
            n <- n.Replace("™", "").Replace("®", "").Replace("©", "")
            // Replace common punctuation with spaces (keeps word boundaries)
            n <- System.Text.RegularExpressions.Regex.Replace(n, @"[\p{P}\p{S}]", " ")
            // Collapse whitespace
            n <- System.Text.RegularExpressions.Regex.Replace(n, @"\s+", " ")
            n <- n.Trim()
            // Drop edition suffixes (apply to trimmed form)
            for pat in editionSuffixPatterns do
                n <- System.Text.RegularExpressions.Regex.Replace(
                        n, pat, "",
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            n <- System.Text.RegularExpressions.Regex.Replace(n, @"\s+", " ")
            n.Trim()

    let private tokenize (s: string) : Set<string> =
        if System.String.IsNullOrWhiteSpace(s) then Set.empty
        else
            s.Split(' ', System.StringSplitOptions.RemoveEmptyEntries)
            |> Set.ofArray

    let private jaccard (a: Set<string>) (b: Set<string>) : float =
        if Set.isEmpty a && Set.isEmpty b then 0.0
        else
            let inter = Set.intersect a b |> Set.count |> float
            let union = Set.union a b |> Set.count |> float
            if union = 0.0 then 0.0 else inter / union

    let private searchApps (httpClient: HttpClient) (query: string) : Async<SteamAppSearchEntry list> =
        async {
            try
                let url =
                    sprintf "https://steamcommunity.com/actions/SearchApps/%s"
                        (System.Uri.EscapeDataString query)
                let! json = fetchJson httpClient url
                match Decode.fromString (Decode.list decodeAppSearchEntry) json with
                | Ok entries -> return entries |> List.filter (fun e -> not (System.String.IsNullOrWhiteSpace(e.Name)))
                | Error e ->
                    printfn "[SteamSearch] Failed to parse SearchApps response for '%s': %s" query e
                    return []
            with ex ->
                printfn "[SteamSearch] SearchApps request failed for '%s': %s" query ex.Message
                return []
        }

    let private tryParseReleaseYear (releaseDate: string) : int option =
        if System.String.IsNullOrWhiteSpace(releaseDate) then None
        else
            // Steam returns "25 Nov, 2016" or "Nov 25, 2016" etc. Extract 4-digit year.
            let m = System.Text.RegularExpressions.Regex.Match(releaseDate, @"\b(19|20)\d{2}\b")
            if m.Success then
                match System.Int32.TryParse(m.Value) with
                | true, y -> Some y
                | _ -> None
            else None

    // Minimal Store metadata decoder — just what the search needs for ranking.
    let private decodeStoreMetaEntry: Decoder<SteamStoreMeta option> =
        Decode.object (fun get ->
            let success = get.Required.Field "success" Decode.bool
            if not success then None
            else
                let data = get.Required.Field "data" (Decode.object (fun d -> {
                    Type = d.Optional.Field "type" Decode.string |> Option.defaultValue ""
                    ReleaseYear =
                        d.Optional.Field "release_date" (Decode.object (fun rd ->
                            rd.Optional.Field "date" Decode.string |> Option.defaultValue ""
                        )) |> Option.defaultValue "" |> tryParseReleaseYear
                    HeaderImage = d.Optional.Field "header_image" Decode.string
                }))
                Some data
        )

    let private fetchStoreMeta (httpClient: HttpClient) (appId: int) : Async<SteamStoreMeta option> =
        async {
            match storeMetaCache.TryGetValue(appId) with
            | true, meta -> return Some meta
            | _ ->
                // Only the actual network fetch is gated -- a cache hit above
                // never touches the storefront and shouldn't wait on it.
                return!
                    throttleStorefrontCall (fun () ->
                        async {
                            try
                                let url = sprintf "https://store.steampowered.com/api/appdetails?appids=%d&filters=basic,release_date&l=english" appId
                                let! json = fetchJson httpClient url
                                match Decode.fromString (Decode.dict decodeStoreMetaEntry) json with
                                | Ok dict ->
                                    match dict.TryGetValue(string appId) with
                                    | true, Some meta ->
                                        storeMetaCache.[appId] <- meta
                                        return Some meta
                                    | _ -> return None
                                | Error _ -> return None
                            with _ -> return None
                        })
        }

    // ── Steam Deck compatibility (games-b8xnw) ──
    //
    // The unofficial `ajaxgetdeckappcompatibilityreport` endpoint the task
    // originally named is DEAD — verified live 2026-08-04: every request
    // (GET, POST, with/without a session cookie jar obtained by visiting the
    // app page first, with/without a browser User-Agent) returns a bare
    // `302 Moved Temporarily` to the storefront root, never a JSON body.
    // Valve has evidently retired it in favor of embedding the verdict
    // directly in each store app page's HTML, in a
    // `data-hardwarecompatibility="{...}"` attribute (HTML-entity-encoded
    // JSON) — confirmed by fetching `https://store.steampowered.com/app/<id>/`
    // for Hades (1145360), Valheim (892970), Elden Ring (1245620), Beat
    // Saber (620980), Elite Dangerous (359320), and Counter-Strike 2 (730),
    // and finding the attribute present on every one. Mature-rated titles
    // (Elden Ring) 302 to `/agecheck/app/<id>/` instead of the real page
    // unless the request also carries Steam's age-gate cookies (see
    // `deckCompatAgeGateCookie` below) — harmless to send unconditionally,
    // verified against non-Mature titles too.
    //
    // The attribute's `resolved_category` field is the classic per-Deck
    // verdict (0 Unknown / 1 Unsupported / 2 Playable / 3 Verified),
    // live-verified against all six titles above: Hades/Valheim/Elden Ring
    // = 3 (Verified, matching their well-known real-world status), Elite
    // Dangerous/Counter-Strike 2 = 2 (Playable), Beat Saber = 1 (Unsupported
    // — correct, a VR-only title has no Deck-native input path). The same
    // attribute also carries `steamos_resolved_category`/
    // `machine_resolved_category`/`frame_resolved_category` — distinct
    // verdicts for Valve's newer SteamOS-general/Steam Machine/Steam Frame
    // hardware, unrelated to this task's Deck-specific scope and
    // deliberately not read here.

    /// Age-gate bypass — a Mature-rated title's store page 302s to
    /// `/agecheck/app/<id>/` (no `data-hardwarecompatibility` attribute at
    /// all) without these three cookies.
    let private deckCompatAgeGateCookie =
        "birthtime=157766400; lastagecheckage=1-January-1975; wants_mature_content=1"

    let private hardwareCompatibilityAttr =
        System.Text.RegularExpressions.Regex(
            "data-hardwarecompatibility=\"([^\"]*)\"",
            System.Text.RegularExpressions.RegexOptions.Compiled)

    type private HardwareCompatibility = { ResolvedCategory: int }

    let private decodeHardwareCompatibility: Decoder<HardwareCompatibility> =
        Decode.object (fun get -> {
            ResolvedCategory = get.Required.Field "resolved_category" Decode.int
        })

    /// Pure: extracts and decodes the `data-hardwarecompatibility` attribute
    /// from an already-fetched store app-page HTML document. No I/O — the
    /// live fetch lives in `getDeckCompatibility` below; this half is what
    /// unit tests exercise against captured HTML fixtures.
    let decodeDeckCompatFromHtml (html: string) : Result<int, string> =
        let m = hardwareCompatibilityAttr.Match(html)
        if not m.Success then
            Error "No data-hardwarecompatibility attribute found in the store page HTML"
        else
            let json = System.Net.WebUtility.HtmlDecode(m.Groups.[1].Value)
            match Decode.fromString decodeHardwareCompatibility json with
            | Ok result -> Ok result.ResolvedCategory
            | Error e -> Error (sprintf "Failed to parse data-hardwarecompatibility JSON: %s" e)

    /// Pure: maps Steam's `resolved_category` int (live-verified above) to
    /// the domain DU. Any value outside 0..3 (a future Valve addition, or an
    /// unanticipated response shape) degrades to `Unknown` rather than
    /// fabricating a guess (ADR-0048's honest-degradation stance).
    let mapDeckCompatCategory (category: int) : Mediatheca.Shared.DeckCompatibility =
        match category with
        | 1 -> Mediatheca.Shared.Unsupported
        | 2 -> Mediatheca.Shared.Playable
        | 3 -> Mediatheca.Shared.Verified
        | _ -> Mediatheca.Shared.DeckCompatibility.Unknown

    /// Fetches `appId`'s Steam Deck compatibility verdict from its store app
    /// page (the `ajaxgetdeckappcompatibilityreport` endpoint this task
    /// originally targeted is dead — see the module doc comment above).
    // Routed through the same storefront gate as `appdetails` (integration-w7ktb):
    // it's the same host, and a vendor's rate ceiling is safest treated as one
    // shared budget rather than assuming a page fetch is exempt from a JSON-API
    // ceiling neither of us has documentation for. See ADR-0066.
    let getDeckCompatibility (httpClient: HttpClient) (appId: int) : Async<Result<Mediatheca.Shared.DeckCompatibility, string>> =
        throttleStorefrontCall (fun () ->
            async {
                try
                    let url = sprintf "https://store.steampowered.com/app/%d/?l=english" appId
                    use request = new HttpRequestMessage(HttpMethod.Get, url)
                    request.Headers.Add("Cookie", deckCompatAgeGateCookie)
                    let! response = httpClient.SendAsync(request) |> Async.AwaitTask
                    response.EnsureSuccessStatusCode() |> ignore
                    let! html = response.Content.ReadAsStringAsync() |> Async.AwaitTask
                    match decodeDeckCompatFromHtml html with
                    | Ok category -> return Ok (mapDeckCompatCategory category)
                    | Error e -> return Error e
                with ex ->
                    return Error (sprintf "Failed to get Deck compatibility for appId %d: %s" appId ex.Message)
            })

    // ── Similar games / "More like this" (games-s7m2k) ──
    //
    // Two key-less requests per game: the undocumented `recommended/morelike`
    // HTML page (appIds only, from the `#released` container) and one batched
    // `IStoreBrowseService/GetItems` call for names/descriptions/covers.
    // Both are fail-soft by design -- the markup can change without notice.

    /// One similar game as Steam describes it (cache-tier data, ADR-0043).
    type SimilarSteamItem = {
        AppId: int
        Name: string
        ShortDescription: string option
        ReleaseYear: int option
        CoverUrl: string option
        FallbackCoverUrl: string option
    }

    let private releasedContainerStart =
        System.Text.RegularExpressions.Regex(
            "<div\\b[^>]*\\bid=\"released\"[^>]*>",
            System.Text.RegularExpressions.RegexOptions.Compiled)

    let private capsuleAnchor =
        System.Text.RegularExpressions.Regex(
            "<a\\b[^>]*similar_grid_capsule[^>]*>",
            System.Text.RegularExpressions.RegexOptions.Compiled)

    let private dsAppIdAttr =
        System.Text.RegularExpressions.Regex(
            "data-ds-appid=\"(\\d+)\"",
            System.Text.RegularExpressions.RegexOptions.Compiled)

    /// Pure: the ordered, de-duplicated appIds of the `id="released"`
    /// container of a morelike page. Everything after the next sibling
    /// container (`recommendation_area_ctn` / `morelike_section_divider`)
    /// is generic store filler and is never read. `Error` when the
    /// container is missing (markup changed, or not the page we expect).
    let decodeMoreLikeFromHtml (html: string) : Result<int list, string> =
        let m = releasedContainerStart.Match(html)
        if not m.Success then
            Error "No id=\"released\" container found in the morelike page HTML"
        else
            let start = m.Index + m.Length
            let rest = html.Substring(start)
            let cut =
                [ "recommendation_area_ctn"; "morelike_section_divider" ]
                |> List.choose (fun marker ->
                    let i = rest.IndexOf(marker, System.StringComparison.Ordinal)
                    if i >= 0 then Some i else None)
                |> function
                    | [] -> rest.Length
                    | xs -> List.min xs
            let section = rest.Substring(0, cut)
            capsuleAnchor.Matches(section)
            |> Seq.cast<System.Text.RegularExpressions.Match>
            |> Seq.choose (fun a ->
                let am = dsAppIdAttr.Match(a.Value)
                if am.Success then Some (int am.Groups.[1].Value) else None)
            |> Seq.distinct
            |> List.ofSeq
            |> Ok

    type private BrowseAssets = {
        UrlFormat: string option
        LibraryCapsule: string option
        Header: string option
    }

    type private BrowseItem = {
        Id: int
        Success: int
        Visible: bool
        ItemType: int
        Name: string option
        ShortDescription: string option
        ReleaseTimestamp: int64 option
        Assets: BrowseAssets option
    }

    let private decodeBrowseItem: Decoder<BrowseItem> =
        Decode.object (fun get -> {
            Id = get.Required.Field "id" Decode.int
            Success = get.Optional.Field "success" Decode.int |> Option.defaultValue 0
            Visible = get.Optional.Field "visible" Decode.bool |> Option.defaultValue true
            ItemType = get.Optional.Field "type" Decode.int |> Option.defaultValue -1
            Name = get.Optional.Field "name" Decode.string
            ShortDescription =
                get.Optional.At [ "basic_info"; "short_description" ] Decode.string
            ReleaseTimestamp =
                get.Optional.At [ "release"; "steam_release_date" ] Decode.int64
            Assets =
                get.Optional.Field "assets" (Decode.object (fun a -> {
                    UrlFormat = a.Optional.Field "asset_url_format" Decode.string
                    LibraryCapsule = a.Optional.Field "library_capsule" Decode.string
                    Header = a.Optional.Field "header" Decode.string
                }))
        })

    let private storeAssetBase = "https://shared.fastly.steampowered.com/store_item_assets/"

    /// Pure: decodes a `IStoreBrowseService/GetItems` response into the
    /// games it describes, in the order of `orderedAppIds`. Leaves out items
    /// Steam reports unsuccessful or not visible, items whose `type` is not
    /// 0 (game), and `excludeAppId` (the game the list is for).
    let decodeStoreBrowseItems (orderedAppIds: int list) (excludeAppId: int) (json: string) : Result<SimilarSteamItem list, string> =
        let decoder =
            Decode.field "response" (Decode.object (fun get ->
                get.Optional.Field "store_items" (Decode.list decodeBrowseItem)
                |> Option.defaultValue []))
        match Decode.fromString decoder json with
        | Error e -> Error (sprintf "Failed to parse GetItems response: %s" e)
        | Ok items ->
            let order = orderedAppIds |> List.mapi (fun i id -> id, i) |> dict
            let assetUrl (assets: BrowseAssets option) (pick: BrowseAssets -> string option) =
                assets
                |> Option.bind (fun a ->
                    match a.UrlFormat, pick a with
                    | Some fmt, Some file when file <> "" ->
                        Some (storeAssetBase + fmt.Replace("${FILENAME}", file))
                    | _ -> None)
            items
            |> List.filter (fun i ->
                i.Success = 1 && i.Visible && i.ItemType = 0 && i.Id <> excludeAppId
                && i.Name.IsSome && order.ContainsKey i.Id)
            |> List.sortBy (fun i -> order.[i.Id])
            |> List.map (fun i ->
                { AppId = i.Id
                  Name = i.Name.Value
                  ShortDescription =
                    i.ShortDescription |> Option.filter (fun d -> d.Trim() <> "")
                  ReleaseYear =
                    i.ReleaseTimestamp
                    |> Option.filter (fun t -> t > 0L)
                    |> Option.map (fun t -> System.DateTimeOffset.FromUnixTimeSeconds(t).Year)
                  CoverUrl = assetUrl i.Assets (fun a -> a.LibraryCapsule)
                  FallbackCoverUrl = assetUrl i.Assets (fun a -> a.Header) })
            |> Ok

    let private similarGamesUserAgent =
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36"

    /// Fetches the "More like this" list for `appId`: morelike page, then one
    /// batched `GetItems`. One retry on a connection-level failure of either
    /// request (the page was seen to drop one in three connections). Never
    /// throws; every failure is an `Error`.
    let getSimilarGames (httpClient: HttpClient) (appId: int) : Async<Result<SimilarSteamItem list, string>> =
        let getString (url: string) : Async<string> =
            let attempt () =
                throttleStorefrontCall (fun () ->
                    async {
                        use request = new HttpRequestMessage(HttpMethod.Get, url)
                        request.Headers.TryAddWithoutValidation("User-Agent", similarGamesUserAgent) |> ignore
                        let! response = httpClient.SendAsync(request) |> Async.AwaitTask
                        response.EnsureSuccessStatusCode() |> ignore
                        return! response.Content.ReadAsStringAsync() |> Async.AwaitTask
                    })
            async {
                try
                    return! attempt ()
                with ex ->
                    // connection-level (an HttpRequestException carrying no
                    // HTTP status, possibly wrapped by the task bridge): retry once
                    let inner = match ex with :? System.AggregateException as a -> a.GetBaseException() | e -> e
                    match inner with
                    | :? HttpRequestException as h when not h.StatusCode.HasValue -> return! attempt ()
                    | _ -> return raise ex
            }
        async {
            try
                let! html = getString (sprintf "https://store.steampowered.com/recommended/morelike/app/%d/?l=english" appId)
                match decodeMoreLikeFromHtml html with
                | Error e -> return Error e
                | Ok ids ->
                    let ids = ids |> List.filter (fun i -> i <> appId)
                    if ids.IsEmpty then return Ok []
                    else
                        let input =
                            Encode.object [
                                "ids", Encode.list (ids |> List.map (fun i -> Encode.object [ "appid", Encode.int i ]))
                                "context", Encode.object [ "language", Encode.string "english"; "country_code", Encode.string "US" ]
                                "data_request", Encode.object [
                                    "include_basic_info", Encode.bool true
                                    "include_assets", Encode.bool true
                                    "include_release", Encode.bool true ]
                            ]
                            |> Encode.toString 0
                        let url =
                            sprintf "https://api.steampowered.com/IStoreBrowseService/GetItems/v1/?input_json=%s"
                                (System.Uri.EscapeDataString input)
                        let! json = getString url
                        return decodeStoreBrowseItems ids appId json
            with ex ->
                return Error (sprintf "Failed to get similar games for appId %d: %s" appId ex.Message)
        }

    /// Searches Steam for candidates matching `query` (optionally boosted by
    /// `year`). Returns up to 5 candidates scored 0.0 .. 1.0. Callers interpret
    /// scores:
    ///   - `>= 0.95` high confidence (auto-attach)
    ///   - `0.7 .. 0.95` ambiguous (user picks)
    ///   - `< 0.7` filtered out
    let searchSteamByName (httpClient: HttpClient) (query: string) (year: int option) : Async<Mediatheca.Shared.SteamSearchResult list> =
        async {
            let qNorm = normalizeName query
            if qNorm = "" then return []
            else
                let! entries = searchApps httpClient query
                let qTokens = tokenize qNorm

                let scoreEntry (e: SteamAppSearchEntry) : float =
                    let k = normalizeName e.Name
                    if k = "" then 0.0
                    elif k = qNorm then 1.0
                    else
                        let substringScore =
                            if k.Contains(qNorm) then
                                let ratio = float qNorm.Length / float k.Length
                                0.75 + 0.15 * ratio  // 0.75 .. 0.9
                            elif qNorm.Contains(k) && k.Length >= 4 then
                                let ratio = float k.Length / float qNorm.Length
                                0.70 + 0.15 * ratio
                            else 0.0
                        let tokenScore =
                            if substringScore = 0.0 then
                                let kTokens = tokenize k
                                let j = jaccard qTokens kTokens
                                if j >= 0.5 then 0.6 + 0.3 * j  // up to 0.9
                                else 0.0
                            else 0.0
                        max substringScore tokenScore

                // Dedupe by appId, keeping best score.
                let byAppId = System.Collections.Generic.Dictionary<int, string * string option * float>()
                for e in entries do
                    let s = scoreEntry e
                    match byAppId.TryGetValue(e.AppId) with
                    | true, (_, _, existing) when existing >= s -> ()
                    | _ -> byAppId.[e.AppId] <- (e.Name, e.Icon, s)

                let preRanked =
                    byAppId
                    |> Seq.map (fun kv ->
                        let (name, icon, score) = kv.Value
                        kv.Key, name, icon, score)
                    |> Seq.sortByDescending (fun (_, _, _, s) -> s)
                    |> Seq.truncate 8
                    |> List.ofSeq

                // For the top 3, fetch Store meta for year boost + type filter.
                let! withMeta =
                    preRanked
                    |> List.mapi (fun i (appId, name, icon, score) ->
                        async {
                            if i < 3 then
                                let! meta = fetchStoreMeta httpClient appId
                                return appId, name, icon, score, meta
                            else
                                return appId, name, icon, score, None
                        })
                    |> Async.Parallel

                let adjusted =
                    withMeta
                    |> Array.toList
                    |> List.choose (fun (appId, name, icon, score, metaOpt) ->
                        match metaOpt with
                        | Some m when m.Type <> "" && m.Type <> "game" -> None
                        | _ ->
                            let yearFromMeta = metaOpt |> Option.bind (fun m -> m.ReleaseYear)
                            let headerImage =
                                metaOpt
                                |> Option.bind (fun m -> m.HeaderImage)
                                |> Option.orElse icon
                            let boostedScore =
                                match year, yearFromMeta with
                                | Some y, Some cy ->
                                    let diff = abs (y - cy)
                                    if diff <= 1 then min 1.0 (score + 0.05)
                                    elif diff <= 3 then score
                                    else max 0.0 (score - 0.15)
                                | _ -> score
                            Some ({
                                Mediatheca.Shared.SteamSearchResult.AppId = appId
                                Mediatheca.Shared.SteamSearchResult.Name = name
                                Mediatheca.Shared.SteamSearchResult.ReleaseYear = yearFromMeta
                                Mediatheca.Shared.SteamSearchResult.HeaderImageUrl = headerImage
                                Mediatheca.Shared.SteamSearchResult.Score = boostedScore
                            } : Mediatheca.Shared.SteamSearchResult))

                return
                    adjusted
                    |> List.filter (fun r -> r.Score >= 0.7)
                    |> List.sortByDescending (fun r -> r.Score)
                    |> List.truncate 5
        }
