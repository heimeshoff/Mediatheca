namespace Mediatheca.Server

open System
open System.Net
open System.Net.Http
open System.Text
open Thoth.Json.Net

/// integration-trwd7: the IGDB credential foundation -- a Twitch app-token
/// provider (client-credentials flow, cached in memory with its expiry) and
/// one request helper that POSTs an Apicalypse body to an IGDB endpoint with
/// `Client-ID` + `Authorization: Bearer`, refreshing the token once and
/// retrying once on a 401. Pure adapter: no database access (the stored
/// client id/secret are read in `Api.fs`), injectable `HttpClient` and clock
/// so tests stub the wire. A Twitch token is a runtime cache, never an
/// event (ADR-0043). With no credential configured NOTHING is called --
/// IGDB stays fully optional. `integration-sk80c`'s similar-games adapter
/// builds on `post`.
module Igdb =

    type IgdbConfig = {
        ClientId: string
        ClientSecret: string
    }

    /// Named failure kinds so Test connection (and callers) can say which
    /// leg failed.
    type IgdbError =
        | NotConfigured
        | BadCredentials of string
        | NetworkError of string
        | IgdbHttpError of int * string

    let tokenUrl = "https://id.twitch.tv/oauth2/token"
    let apiBase = "https://api.igdb.com/v4"

    /// Refresh this long before the token's stated expiry.
    let private expiryMargin = TimeSpan.FromHours 12.0

    let isConfigured (config: IgdbConfig) =
        not (String.IsNullOrWhiteSpace config.ClientId)
        && not (String.IsNullOrWhiteSpace config.ClientSecret)

    let describeError (error: IgdbError) : string =
        match error with
        | NotConfigured -> "IGDB is not configured -- save a Twitch client id and secret in Settings"
        | BadCredentials msg -> $"Bad credentials: {msg}"
        | NetworkError msg -> $"Network error: {msg}"
        | IgdbHttpError (code, msg) -> $"IGDB error (HTTP {code}): {msg}"

    /// In-memory token cache. Keyed on the credential pair so saving new
    /// credentials never serves a token minted for the old ones.
    type TokenCache(now: unit -> DateTimeOffset) =
        let gate = obj ()
        let mutable cached : (string * string * DateTimeOffset) option = None // key, token, expiresAt
        member _.Now = now ()
        member _.TryGet(key: string) : string option =
            lock gate (fun () ->
                match cached with
                | Some (k, token, expiresAt) when k = key && expiresAt - expiryMargin > now () -> Some token
                | _ -> None)
        member _.Set(key: string, token: string, expiresAt: DateTimeOffset) =
            lock gate (fun () -> cached <- Some (key, token, expiresAt))
        member _.Invalidate() = lock gate (fun () -> cached <- None)

    let createTokenCache () = TokenCache(fun () -> DateTimeOffset.UtcNow)
    let createTokenCacheWithClock (now: unit -> DateTimeOffset) = TokenCache(now)

    let private cacheKey (config: IgdbConfig) = config.ClientId + "\n" + config.ClientSecret

    let private tokenDecoder : Decoder<string * int64> =
        Decode.object (fun get ->
            get.Required.Field "access_token" Decode.string,
            get.Optional.Field "expires_in" Decode.int64 |> Option.defaultValue 3600L)

    let private fetchToken (httpClient: HttpClient) (cache: TokenCache) (config: IgdbConfig) : Async<Result<string, IgdbError>> =
        async {
            try
                let url =
                    $"{tokenUrl}?client_id={Uri.EscapeDataString config.ClientId}"
                    + $"&client_secret={Uri.EscapeDataString config.ClientSecret}&grant_type=client_credentials"
                use request = new HttpRequestMessage(HttpMethod.Post, url)
                use! response = httpClient.SendAsync(request) |> Async.AwaitTask
                let! body = response.Content.ReadAsStringAsync() |> Async.AwaitTask
                if response.IsSuccessStatusCode then
                    match Decode.fromString tokenDecoder body with
                    | Ok (token, expiresIn) ->
                        cache.Set(cacheKey config, token, cache.Now.AddSeconds(float expiresIn))
                        return Ok token
                    | Error _ -> return Error (IgdbHttpError (int response.StatusCode, "Twitch returned an unreadable token response"))
                else
                    let code = int response.StatusCode
                    if code = 400 || code = 401 || code = 403 then
                        return Error (BadCredentials $"Twitch refused the client id/secret (HTTP {code})")
                    else
                        return Error (IgdbHttpError (code, "Twitch token request failed"))
            with ex ->
                return Error (NetworkError ex.Message)
        }

    /// The cached token while valid, else a freshly minted one.
    let getToken (httpClient: HttpClient) (cache: TokenCache) (config: IgdbConfig) : Async<Result<string, IgdbError>> =
        async {
            if not (isConfigured config) then
                return Error NotConfigured
            else
                match cache.TryGet(cacheKey config) with
                | Some token -> return Ok token
                | None -> return! fetchToken httpClient cache config
        }

    let private sendOnce (httpClient: HttpClient) (config: IgdbConfig) (token: string) (endpoint: string) (body: string)
        : Async<Result<string, IgdbError>> =
        async {
            try
                use request = new HttpRequestMessage(HttpMethod.Post, $"{apiBase}/{endpoint.TrimStart('/')}")
                request.Headers.Add("Client-ID", config.ClientId)
                request.Headers.Add("Authorization", $"Bearer {token}")
                request.Content <- new StringContent(body, Encoding.UTF8, "text/plain")
                use! response = httpClient.SendAsync(request) |> Async.AwaitTask
                let! text = response.Content.ReadAsStringAsync() |> Async.AwaitTask
                if response.IsSuccessStatusCode then return Ok text
                else return Error (IgdbHttpError (int response.StatusCode, (if response.StatusCode = HttpStatusCode.Unauthorized then "token rejected" else "request failed")))
            with ex ->
                return Error (NetworkError ex.Message)
        }

    /// POSTs an Apicalypse `body` to `endpoint` (e.g. "games"). On a 401 the
    /// token is refreshed ONCE and the request retried ONCE; a second 401
    /// surfaces as `IgdbHttpError (401, _)`. No credential => no HTTP call.
    let post (httpClient: HttpClient) (cache: TokenCache) (config: IgdbConfig) (endpoint: string) (body: string)
        : Async<Result<string, IgdbError>> =
        async {
            match! getToken httpClient cache config with
            | Error e -> return Error e
            | Ok token ->
                match! sendOnce httpClient config token endpoint body with
                | Error (IgdbHttpError (401, _)) ->
                    cache.Invalidate()
                    match! fetchToken httpClient cache config with
                    | Error e -> return Error e
                    | Ok fresh -> return! sendOnce httpClient config fresh endpoint body
                | other -> return other
        }

    /// Settings "Test connection": a FORCED token fetch (so changed
    /// credentials are really verified) plus one cheap IGDB call.
    let testConnection (httpClient: HttpClient) (cache: TokenCache) (config: IgdbConfig) : Async<Result<string, IgdbError>> =
        async {
            if not (isConfigured config) then
                return Error NotConfigured
            else
                cache.Invalidate()
                match! post httpClient cache config "games" "fields name; limit 1;" with
                | Ok _ -> return Ok "Connected to IGDB"
                | Error e -> return Error e
        }

    // ── integration-sk80c: similar-games adapter ──

    /// Adapter-owned throttle: at most `maxOpen` requests in flight and
    /// request STARTS at least `minInterval` apart (the default 260 ms keeps
    /// IGDB under its 4 requests/second ceiling). Injectable so tests can run
    /// it fast; a shared instance guards the whole process.
    type Throttle(minInterval: TimeSpan, maxOpen: int) =
        let openGate = new System.Threading.SemaphoreSlim(maxOpen, maxOpen)
        let startGate = new System.Threading.SemaphoreSlim(1, 1)
        let clock = System.Diagnostics.Stopwatch.StartNew()
        let mutable lastStart : TimeSpan option = None
        member _.Run(fetch: unit -> Async<'a>) : Async<'a> =
            async {
                do! openGate.WaitAsync() |> Async.AwaitTask
                try
                    do! startGate.WaitAsync() |> Async.AwaitTask
                    try
                        match lastStart with
                        | Some last ->
                            let remaining = minInterval - (clock.Elapsed - last)
                            if remaining > TimeSpan.Zero then do! Async.Sleep remaining
                        | None -> ()
                        lastStart <- Some clock.Elapsed
                    finally
                        startGate.Release() |> ignore
                    return! fetch ()
                finally
                    openGate.Release() |> ignore
            }

    let createThrottle () = Throttle(TimeSpan.FromMilliseconds 260.0, 8)

    /// Case, punctuation and whitespace folded: letters and digits only.
    let normalizeName (name: string) : string =
        name
        |> Seq.filter Char.IsLetterOrDigit
        |> Seq.map Char.ToLowerInvariant
        |> Seq.toArray
        |> String

    /// ROM-style trailing article back to the front of its segment (a segment
    /// ends at " - ", at ": " or at the end): "Legend of Zelda, The - A Link
    /// to the Past" -> "The Legend of Zelda - A Link to the Past".
    let moveTrailingArticle (name: string) : string =
        System.Text.RegularExpressions.Regex.Split(name, "( - |: )")
        |> Array.mapi (fun i part ->
            if i % 2 = 1 then part
            else
                let m = System.Text.RegularExpressions.Regex.Match(part, "^(.*), (the|an|a)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                if m.Success then $"{m.Groups.[2].Value} {m.Groups.[1].Value}" else part)
        |> String.concat ""

    let private yearOfUnix (seconds: int64) : int =
        DateTimeOffset.FromUnixTimeSeconds(seconds).UtcDateTime.Year

    let coverUrlOf (imageId: string) : string =
        $"https://images.igdb.com/igdb/image/upload/t_cover_big/{imageId}.jpg"

    type IgdbSearchHit = { Id: int; Name: string }

    /// One entry of a game's IGDB `similar_games`.
    type IgdbSimilarEntry = {
        Id: int
        Name: string
        ReleaseYear: int option
        CoverUrl: string option
    }

    let private escapeApicalypse (s: string) = s.Replace("\\", "\\\\").Replace("\"", "\\\"")

    /// The strict name + year search body (`game_type = 0`: main games only).
    /// `year = None` searches without the release-year window.
    let searchBody (name: string) (year: int option) : string =
        let searchText = escapeApicalypse (moveTrailingArticle name)
        match year with
        | Some year ->
            let fromTs = DateTimeOffset(year, 1, 1, 0, 0, 0, TimeSpan.Zero).ToUnixTimeSeconds()
            let toTs = DateTimeOffset(year + 1, 1, 1, 0, 0, 0, TimeSpan.Zero).ToUnixTimeSeconds()
            $"search \"{searchText}\"; fields name, first_release_date, game_type; where first_release_date >= {fromTs} & first_release_date < {toTs} & game_type = 0; limit 10;"
        | None ->
            $"search \"{searchText}\"; fields name, first_release_date, game_type; where game_type = 0; limit 10;"

    let similarBody (igdbId: int) : string =
        $"fields similar_games.name, similar_games.first_release_date, similar_games.cover.image_id; where id = {igdbId};"

    let externalGamesBody (ids: int list) : string =
        let list = ids |> List.map string |> String.concat ","
        $"fields game,uid,external_game_source; where game = ({list}) & external_game_source = 1; limit 500;"

    let decodeSearchHits (json: string) : Result<IgdbSearchHit list, string> =
        let decoder =
            Decode.list (Decode.object (fun get ->
                ({ Id = get.Required.Field "id" Decode.int
                   Name = get.Optional.Field "name" Decode.string |> Option.defaultValue "" } : IgdbSearchHit)))
        Decode.fromString decoder json

    let decodeSimilarEntries (json: string) : Result<IgdbSimilarEntry list, string> =
        let entry : Decoder<IgdbSimilarEntry> =
            Decode.object (fun get ->
                { Id = get.Required.Field "id" Decode.int
                  Name = get.Optional.Field "name" Decode.string |> Option.defaultValue ""
                  ReleaseYear = get.Optional.Field "first_release_date" Decode.int64 |> Option.map yearOfUnix
                  CoverUrl =
                    get.Optional.Field "cover" (Decode.field "image_id" Decode.string)
                    |> Option.map coverUrlOf })
        let game =
            Decode.object (fun get ->
                get.Optional.Field "similar_games" (Decode.list entry) |> Option.defaultValue [])
        Decode.fromString (Decode.list game) json
        |> Result.map List.concat

    /// IGDB game id -> Steam appId (the `uid`, a string on the wire).
    let decodeSteamMapping (json: string) : Result<Map<int, int>, string> =
        let row =
            Decode.object (fun get ->
                get.Required.Field "game" Decode.int,
                get.Required.Field "uid" Decode.string)
        Decode.fromString (Decode.list row) json
        |> Result.map (fun rows ->
            rows
            |> List.choose (fun (game, uid) ->
                match Int32.TryParse uid with
                | true, appId -> Some (game, appId)
                | _ -> None)
            |> Map.ofList)

    /// A library game's name + year -> a unique IGDB id, or `None` (zero or
    /// several exact-normalized-name hits: never guess).
    let pickUniqueHit (gameName: string) (hits: IgdbSearchHit list) : int option =
        let norm (n: string) = normalizeName (moveTrailingArticle n)
        let target = norm gameName
        match hits |> List.filter (fun h -> norm h.Name = target) with
        | [ one ] -> Some one.Id
        | _ -> None

    /// Resolution by search. `Ok None` = the search ran but had no unique
    /// exact hit.
    let resolveBySearch (httpClient: HttpClient) (cache: TokenCache) (throttle: Throttle) (config: IgdbConfig) (name: string) (year: int option)
        : Async<Result<int option, IgdbError>> =
        async {
            match! throttle.Run(fun () -> post httpClient cache config "games" (searchBody name year)) with
            | Error e -> return Error e
            | Ok json ->
                match decodeSearchHits json with
                | Error e -> return Error (IgdbHttpError (200, $"unreadable search response: {e}"))
                | Ok hits -> return Ok (pickUniqueHit name hits)
        }

    /// Fetches the live list for `igdbId`, drops the source game itself and
    /// same-named duplicates (IGDB's order kept) and maps entries to Steam
    /// appIds in ONE batched `external_games` request.
    let fetchSimilar (httpClient: HttpClient) (cache: TokenCache) (throttle: Throttle) (config: IgdbConfig) (igdbId: int) (sourceName: string)
        : Async<Result<(IgdbSimilarEntry * int option) list, IgdbError>> =
        async {
            match! throttle.Run(fun () -> post httpClient cache config "games" (similarBody igdbId)) with
            | Error e -> return Error e
            | Ok json ->
                match decodeSimilarEntries json with
                | Error e -> return Error (IgdbHttpError (200, $"unreadable similar-games response: {e}"))
                | Ok entries ->
                    let target = normalizeName sourceName
                    let kept =
                        entries
                        |> List.filter (fun e -> e.Id <> igdbId && normalizeName e.Name <> target)
                    if List.isEmpty kept then
                        return Ok []
                    else
                        match! throttle.Run(fun () -> post httpClient cache config "external_games" (externalGamesBody (kept |> List.map (fun e -> e.Id)))) with
                        | Error e -> return Error e
                        | Ok mappingJson ->
                            match decodeSteamMapping mappingJson with
                            | Error e -> return Error (IgdbHttpError (200, $"unreadable external_games response: {e}"))
                            | Ok mapping -> return Ok (kept |> List.map (fun e -> e, Map.tryFind e.Id mapping))
        }

    // ── games-ff2bb: add a game from IGDB ──

    /// The IGDB fields an IGDB-sourced game creation needs. Image fields are
    /// IGDB `image_id`s, never URLs: the server downloads them into the local
    /// image cache.
    type IgdbGameDetails = {
        Name: string
        ReleaseYear: int option
        Summary: string
        Genres: string list
        CoverImageId: string option
        ArtworkImageIds: string list
        ScreenshotImageIds: string list
        WebsiteUrl: string option
    }

    /// IGDB `website_type` id of the official site.
    let private officialWebsiteType = 1

    let gameDetailsBody (igdbId: int) : string =
        $"fields name, first_release_date, summary, genres.name, cover.image_id, artworks.image_id, screenshots.image_id, websites.url, websites.type; where id = {igdbId}; limit 1;"

    let decodeGameDetails (json: string) : Result<IgdbGameDetails option, string> =
        let imageId = Decode.field "image_id" Decode.string
        let website =
            Decode.object (fun get ->
                get.Optional.Field "url" Decode.string,
                get.Optional.Field "type" Decode.int)
        let game : Decoder<IgdbGameDetails> =
            Decode.object (fun get ->
                let websites = get.Optional.Field "websites" (Decode.list website) |> Option.defaultValue []
                { Name = get.Optional.Field "name" Decode.string |> Option.defaultValue ""
                  ReleaseYear = get.Optional.Field "first_release_date" Decode.int64 |> Option.map yearOfUnix
                  Summary = get.Optional.Field "summary" Decode.string |> Option.defaultValue ""
                  Genres =
                    get.Optional.Field "genres" (Decode.list (Decode.field "name" Decode.string))
                    |> Option.defaultValue []
                  CoverImageId = get.Optional.Field "cover" imageId
                  ArtworkImageIds = get.Optional.Field "artworks" (Decode.list imageId) |> Option.defaultValue []
                  ScreenshotImageIds = get.Optional.Field "screenshots" (Decode.list imageId) |> Option.defaultValue []
                  WebsiteUrl =
                    websites
                    |> List.tryPick (fun (url, t) ->
                        match url, t with
                        | Some u, Some ty when ty = officialWebsiteType -> Some u
                        | _ -> None) })
        Decode.fromString (Decode.list game) json
        |> Result.map List.tryHead

    let fetchGameDetails (httpClient: HttpClient) (cache: TokenCache) (throttle: Throttle) (config: IgdbConfig) (igdbId: int)
        : Async<Result<IgdbGameDetails option, IgdbError>> =
        async {
            match! throttle.Run(fun () -> post httpClient cache config "games" (gameDetailsBody igdbId)) with
            | Error e -> return Error e
            | Ok json ->
                match decodeGameDetails json with
                | Error e -> return Error (IgdbHttpError (200, $"unreadable game response: {e}"))
                | Ok details -> return Ok details
        }

    let coverDownloadUrl (imageId: string) : string =
        $"https://images.igdb.com/igdb/image/upload/t_cover_big_2x/{imageId}.jpg"

    let backdropDownloadUrl (imageId: string) : string =
        $"https://images.igdb.com/igdb/image/upload/t_1080p/{imageId}.jpg"

    let private downloadTo (httpClient: HttpClient) (url: string) (ref: string) (imageBasePath: string) : Async<string option> =
        async {
            try
                let! response = httpClient.GetAsync(url) |> Async.AwaitTask
                if response.IsSuccessStatusCode then
                    let! bytes = response.Content.ReadAsByteArrayAsync() |> Async.AwaitTask
                    let destPath = System.IO.Path.Combine(imageBasePath, ref)
                    let dir = System.IO.Path.GetDirectoryName(destPath)
                    if not (System.IO.Directory.Exists dir) then
                        System.IO.Directory.CreateDirectory dir |> ignore
                    System.IO.File.WriteAllBytes(destPath, bytes)
                    return Some ref
                else
                    return None
            with _ ->
                return None
        }

    /// Cover -> `posters/game-{slug}.jpg`; `None` when absent or failed.
    let downloadCover (httpClient: HttpClient) (details: IgdbGameDetails) (slug: string) (imageBasePath: string) : Async<string option> =
        match details.CoverImageId with
        | Some id -> downloadTo httpClient (coverDownloadUrl id) $"posters/game-{slug}.jpg" imageBasePath
        | None -> async { return None }

    /// First artwork, else first screenshot -> `backdrops/game-{slug}.jpg`.
    let downloadBackdrop (httpClient: HttpClient) (details: IgdbGameDetails) (slug: string) (imageBasePath: string) : Async<string option> =
        match List.tryHead details.ArtworkImageIds |> Option.orElse (List.tryHead details.ScreenshotImageIds) with
        | Some id -> downloadTo httpClient (backdropDownloadUrl id) $"backdrops/game-{slug}.jpg" imageBasePath
        | None -> async { return None }
