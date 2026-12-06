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
