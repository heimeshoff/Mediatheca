module Mediatheca.Tests.IgdbApiTests

/// integration-trwd7: Settings -> IGDB persistence/secrecy and Test
/// connection through the settings API. Fake credentials only.

open System.Net
open System.Net.Http
open System.Threading
open System.Threading.Tasks
open Expecto
open Mediatheca.Server
open Mediatheca.Shared

type private StubHandler(respond: HttpRequestMessage -> HttpResponseMessage) =
    inherit HttpMessageHandler()
    member val Count = 0 with get, set
    override this.SendAsync(request: HttpRequestMessage, _ct: CancellationToken) =
        this.Count <- this.Count + 1
        Task.FromResult<HttpResponseMessage>(respond request)

let private json (status: HttpStatusCode) (body: string) =
    let r = new HttpResponseMessage(status)
    r.Content <- new StringContent(body, System.Text.Encoding.UTF8, "application/json")
    r

let private noImagesDir = "test-fixtures-do-not-exist/images"
let private bootstrap (conn: Microsoft.Data.Sqlite.SqliteConnection) =
    EventStore.initialize conn
    SettingsStore.initialize conn
    NotesProjection.handler.Init conn
    GameProjection.handler.Init conn
    PlaySessionProjection.handler.Init conn
    MetadataCache.initialize conn
let private allProjectionHandlers = [ GameProjection.handler; PlaySessionProjection.handler ]

let private createApi (factory: unit -> Microsoft.Data.Sqlite.SqliteConnection) (httpClient: HttpClient) : IMediathecaApi =
    Api.create
        factory
        httpClient
        (Qbittorrent.createHttpClient ())
        (fun () -> ({ ApiKey = ""; ImageBaseUrl = "" } : Tmdb.TmdbConfig))
        (fun () -> ({ ApiKey = "" } : Rawg.RawgConfig))
        (fun () -> ({ ApiKey = ""; SteamId = "" } : Steam.SteamConfig))
        (fun () -> ({ ServerUrl = ""; Username = ""; Password = ""; UserId = ""; AccessToken = "" } : Jellyfin.JellyfinConfig))
        (fun () -> ({ Url = ""; Username = ""; Password = "" } : Qbittorrent.QbittorrentConfig))
        (fun () -> ({ UserAgent = "Mediatheca/1.0 (+https://github.com/heimeshoff/mediatheca)" } : OpenLibrary.OpenLibraryConfig))
        (fun () -> ({ AuthFile = None; Marketplace = "de"; CachedAccessToken = None; CachedAccessTokenExpiresAt = None } : Audible.AudibleConfig))
        (fun () -> async { return Error "not wired in tests" })
        (fun () -> ({ BaseUrl = ""; ApiToken = ""; SelectedPlatformIds = [] } : RomM.RomMConfig))
        (fun () -> async { return Error "not wired in tests" })
        LocalCopyRemoval.defaultMountRoots
        noImagesDir
        "" // integration-t4q7k: pdfBasePath, unused in this test
        allProjectionHandlers

[<Tests>]
let igdbApiTests =
    testList "IGDB Settings card API (integration-trwd7)" [

        testCase "saved id round-trips, the secret never does" <| fun _ ->
            use db = TestDb.withTempDbFactory bootstrap
            let api = createApi db.Factory (new HttpClient(new StubHandler(fun _ -> json HttpStatusCode.OK "[]")))
            let before = api.getIgdbSettings () |> Async.RunSynchronously
            Expect.equal before { ClientId = ""; SecretConfigured = false } "empty initially"
            api.setIgdbSettings { ClientId = "test-client-id"; ClientSecret = Some "test-secret-value-xyz" } |> Async.RunSynchronously |> ignore
            let after = api.getIgdbSettings () |> Async.RunSynchronously
            Expect.equal after { ClientId = "test-client-id"; SecretConfigured = true } "id shown, secret masked"
            let encoded = Thoth.Json.Net.Encode.Auto.toString (0, after)
            Expect.isFalse (encoded.Contains "test-secret-value-xyz") "secret absent from the encoded response"
            // None keeps the stored secret
            api.setIgdbSettings { ClientId = "other-id"; ClientSecret = None } |> Async.RunSynchronously |> ignore
            let kept = api.getIgdbSettings () |> Async.RunSynchronously
            Expect.equal kept { ClientId = "other-id"; SecretConfigured = true } "secret kept"

        testCase "test connection with nothing saved makes no HTTP call" <| fun _ ->
            use db = TestDb.withTempDbFactory bootstrap
            let handler = new StubHandler(fun _ -> json HttpStatusCode.OK "[]")
            let api = createApi db.Factory (new HttpClient(handler))
            let r = api.testIgdbConnection () |> Async.RunSynchronously
            Expect.isError r "not configured"
            Expect.equal handler.Count 0 "no request"

        testCase "test connection succeeds for a working credential and names bad credentials" <| fun _ ->
            use db = TestDb.withTempDbFactory bootstrap
            let ok = new StubHandler(fun r -> if r.RequestUri.Host = "id.twitch.tv" then json HttpStatusCode.OK """{"access_token":"t","expires_in":5000000,"token_type":"bearer"}""" else json HttpStatusCode.OK "[]")
            let api = createApi db.Factory (new HttpClient(ok))
            api.setIgdbSettings { ClientId = "test-client-id"; ClientSecret = Some "test-secret" } |> Async.RunSynchronously |> ignore
            Expect.isOk (api.testIgdbConnection () |> Async.RunSynchronously) "success"
            use db2 = TestDb.withTempDbFactory bootstrap
            let bad = new StubHandler(fun _ -> json HttpStatusCode.Forbidden "{}")
            let api2 = createApi db2.Factory (new HttpClient(bad))
            api2.setIgdbSettings { ClientId = "test-client-id"; ClientSecret = Some "test-secret" } |> Async.RunSynchronously |> ignore
            match api2.testIgdbConnection () |> Async.RunSynchronously with
            | Error msg -> Expect.stringStarts msg "Bad credentials" "named failure"
            | Ok _ -> failtest "expected failure"
    ]
