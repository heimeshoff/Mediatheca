module Mediatheca.Tests.AddGameFromIgdbTests

/// games-ff2bb: `addGameFromIgdb` -- the third game creation path (IGDB data
/// alone, no RAWG, no Steam). `Add_game` (RawgId = None) then `Set_igdb_id`;
/// identity card written on the creation path (ADR-0043/ADR-0045).

open System.Net
open System.Net.Http
open System.Threading
open System.Threading.Tasks
open Expecto
open Microsoft.Data.Sqlite
open Mediatheca.Server
open Mediatheca.Shared

type private StubHandler(respond: HttpRequestMessage -> HttpResponseMessage) =
    inherit HttpMessageHandler()
    member val Calls = ResizeArray<string>()
    override this.SendAsync(request: HttpRequestMessage, _ct: CancellationToken) =
        this.Calls.Add(request.RequestUri.ToString())
        Task.FromResult<HttpResponseMessage>(respond request)

let private text (status: HttpStatusCode) (body: string) =
    let resp = new HttpResponseMessage(status)
    resp.Content <- new StringContent(body, System.Text.Encoding.UTF8, "application/json")
    resp

let private tokenJson = """{"access_token":"tok","expires_in":5000000}"""

let private fullGame =
    """[{"id":77,"name":"Chrono Trigger","first_release_date":803000000,"summary":"Plain <b>summary</b>.","genres":[{"id":12,"name":"Role-playing (RPG)"}],"cover":{"id":1,"image_id":"co1"},"artworks":[{"id":2,"image_id":"ar1"},{"id":3,"image_id":"ar2"}],"screenshots":[{"id":4,"image_id":"sc1"}],"websites":[{"url":"https://wiki.example/ct","type":3},{"url":"https://official.example/ct","type":1}]}]"""

let private bareGame = """[{"id":78,"name":"Obscure Thing"}]"""

let private screenshotOnlyGame =
    """[{"id":79,"name":"Shot Only","first_release_date":803000000,"screenshots":[{"id":4,"image_id":"sc9"}]}]"""

/// Stub world: token, `games` body, images 200 unless `imagesOk` false.
let private handlerFor (gamesBody: string) (imagesOk: bool) =
    new StubHandler(fun req ->
        let url = req.RequestUri.ToString()
        if url.Contains("oauth2/token") then text HttpStatusCode.OK tokenJson
        elif url.Contains("api.igdb.com") then text HttpStatusCode.OK gamesBody
        elif url.Contains("images.igdb.com") then
            if imagesOk then text HttpStatusCode.OK "IMG" else new HttpResponseMessage(HttpStatusCode.NotFound)
        else new HttpResponseMessage(HttpStatusCode.NotFound))

let private bootstrap (conn: SqliteConnection) =
    EventStore.initialize conn
    SettingsStore.initialize conn
    NotesProjection.handler.Init conn
    GameProjection.handler.Init conn
    PlaySessionProjection.handler.Init conn
    MetadataCache.initialize conn

let private allProjectionHandlers =
    [ GameProjection.handler; PlaySessionProjection.handler ]

let private createApi (factory: unit -> SqliteConnection) (httpClient: HttpClient) (imagesDir: string) : IMediathecaApi =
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
        imagesDir
        ""
        allProjectionHandlers

let private withCredential (db: TestDb.TempDb) =
    SettingsStore.setSetting db.Connection "igdb_client_id" "cid"
    SettingsStore.setSetting db.Connection "igdb_client_secret" "secret"

let private tempImages () =
    let dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "mediatheca-igdb-" + System.Guid.NewGuid().ToString("N"))
    System.IO.Directory.CreateDirectory dir |> ignore
    dir

let private request id skip : AddGameFromIgdbRequest = { IgdbId = id; SkipDuplicateCheck = skip }

let private created (r: Result<AddGameOutcome, string>) =
    match r with
    | Ok (Created slug) -> slug
    | other -> failtestf "Expected Created, got %A" other

[<Tests>]
let addGameFromIgdbTests =
    testList "IMediathecaApi.addGameFromIgdb (games-ff2bb)" [

        testCase "No IGDB credential: Error, nothing written, no IGDB call" <| fun _ ->
            use db = TestDb.withTempDbFactory bootstrap
            let h = handlerFor fullGame true
            let api = createApi db.Factory (new HttpClient(h)) (tempImages ())
            match api.addGameFromIgdb (request 77 false) |> Async.RunSynchronously with
            | Error _ -> ()
            | other -> failtestf "Expected Error, got %A" other
            Expect.equal h.Calls.Count 0 "no HTTP call"
            Expect.isEmpty (GameProjection.getAll db.Connection) "nothing written"

        testCase "Creates the game from IGDB data: RawgId None, IgdbId set, plain-text fields" <| fun _ ->
            use db = TestDb.withTempDbFactory bootstrap
            withCredential db
            let api = createApi db.Factory (new HttpClient(handlerFor fullGame true)) (tempImages ())
            let slug = api.addGameFromIgdb (request 77 false) |> Async.RunSynchronously |> created
            Expect.equal (GameProjection.findByIgdbId db.Connection 77) (Some slug) "Game_igdb_id_set recorded"
            let events = EventStore.readStream db.Connection (Games.streamId slug)
            let names = events |> List.map (fun e -> e.EventType)
            Expect.equal names [ "Game_added_to_library"; "Game_igdb_id_set" ] "Add_game then Set_igdb_id"
            Expect.stringContains (events.Head.Data) "\"Plain <b>summary</b>.\"" "event carries the raw summary string, verbatim"
            let game = GameProjection.getBySlug db.Connection slug |> Option.get
            Expect.equal game.Name "Chrono Trigger" "name"
            Expect.equal game.Year 1995 "year from first_release_date"
            Expect.equal game.Genres [ "Role-playing (RPG)" ] "genres"
            Expect.equal game.WebsiteUrl (Some "https://official.example/ct") "official website"
            Expect.equal game.RawgId None "no RAWG id"

        testCase "A response without first_release_date creates Year 0 with a valid slug" <| fun _ ->
            use db = TestDb.withTempDbFactory bootstrap
            withCredential db
            let api = createApi db.Factory (new HttpClient(handlerFor bareGame true)) (tempImages ())
            let slug = api.addGameFromIgdb (request 78 false) |> Async.RunSynchronously |> created
            Expect.isNotEmpty slug "slug"
            let game = GameProjection.getBySlug db.Connection slug |> Option.get
            Expect.equal game.Year 0 "unknown-year convention"

        testCase "Existing IgdbId -> Duplicate_found, nothing written; SkipDuplicateCheck adds anyway" <| fun _ ->
            use db = TestDb.withTempDbFactory bootstrap
            withCredential db
            let api = createApi db.Factory (new HttpClient(handlerFor fullGame true)) (tempImages ())
            let first = api.addGameFromIgdb (request 77 false) |> Async.RunSynchronously |> created
            match api.addGameFromIgdb (request 77 false) |> Async.RunSynchronously with
            | Ok (Duplicate_found (s, n)) ->
                Expect.equal s first "points at existing"
                Expect.equal n "Chrono Trigger" "name"
            | other -> failtestf "Expected Duplicate_found, got %A" other
            Expect.equal (List.length (GameProjection.getAll db.Connection)) 1 "nothing written"
            api.addGameFromIgdb (request 77 true) |> Async.RunSynchronously |> created |> ignore
            Expect.equal (List.length (GameProjection.getAll db.Connection)) 2 "forced duplicate added"

        testCase "Exact case-insensitive name match -> Duplicate_found; skip flag bypasses" <| fun _ ->
            use db = TestDb.withTempDbFactory bootstrap
            withCredential db
            let api = createApi db.Factory (new HttpClient(handlerFor fullGame true)) (tempImages ())
            // Pre-existing game with the same name but a different igdb id (none).
            let other = createApi db.Factory (new HttpClient(handlerFor """[{"id":500,"name":"chrono trigger"}]""" true)) (tempImages ())
            let existing = other.addGameFromIgdb (request 500 false) |> Async.RunSynchronously |> created
            match api.addGameFromIgdb (request 77 false) |> Async.RunSynchronously with
            | Ok (Duplicate_found (s, _)) -> Expect.equal s existing "name duplicate"
            | other -> failtestf "Expected Duplicate_found, got %A" other
            Expect.equal (List.length (GameProjection.getAll db.Connection)) 1 "nothing written"
            api.addGameFromIgdb (request 77 true) |> Async.RunSynchronously |> created |> ignore
            Expect.equal (List.length (GameProjection.getAll db.Connection)) 2 "skip adds"

        testCase "Cover from cover image_id and backdrop from the first artwork are downloaded locally" <| fun _ ->
            use db = TestDb.withTempDbFactory bootstrap
            withCredential db
            let dir = tempImages ()
            let h = handlerFor fullGame true
            let api = createApi db.Factory (new HttpClient(h)) dir
            let slug = api.addGameFromIgdb (request 77 false) |> Async.RunSynchronously |> created
            let game = GameProjection.getBySlug db.Connection slug |> Option.get
            Expect.equal game.CoverRef (Some $"posters/game-{slug}.jpg") "cover ref"
            Expect.equal game.BackdropRef (Some $"backdrops/game-{slug}.jpg") "backdrop ref"
            Expect.isTrue (System.IO.File.Exists(System.IO.Path.Combine(dir, $"posters/game-{slug}.jpg"))) "cover file"
            Expect.isTrue (System.IO.File.Exists(System.IO.Path.Combine(dir, $"backdrops/game-{slug}.jpg"))) "backdrop file"
            Expect.isTrue (h.Calls |> Seq.exists (fun u -> u.Contains "/co1.jpg")) "cover fetched from IGDB CDN"
            Expect.isTrue (h.Calls |> Seq.exists (fun u -> u.Contains "t_1080p/ar1.jpg")) "first artwork used"
            Expect.isFalse (h.Calls |> Seq.exists (fun u -> u.Contains "ar2.jpg" || u.Contains "sc1.jpg")) "no other backdrop candidates"

        testCase "Backdrop falls back to the first screenshot when there is no artwork" <| fun _ ->
            use db = TestDb.withTempDbFactory bootstrap
            withCredential db
            let h = handlerFor screenshotOnlyGame true
            let api = createApi db.Factory (new HttpClient(h)) (tempImages ())
            let slug = api.addGameFromIgdb (request 79 false) |> Async.RunSynchronously |> created
            let game = GameProjection.getBySlug db.Connection slug |> Option.get
            Expect.equal game.BackdropRef (Some $"backdrops/game-{slug}.jpg") "backdrop from screenshot"
            Expect.isNone game.CoverRef "no cover"
            Expect.isTrue (h.Calls |> Seq.exists (fun u -> u.Contains "t_1080p/sc9.jpg")) "screenshot fetched"

        testCase "No images (or failed downloads): refs are None and the add still succeeds" <| fun _ ->
            use db = TestDb.withTempDbFactory bootstrap
            withCredential db
            let api = createApi db.Factory (new HttpClient(handlerFor fullGame false)) (tempImages ())
            let slug = api.addGameFromIgdb (request 77 false) |> Async.RunSynchronously |> created
            let game = GameProjection.getBySlug db.Connection slug |> Option.get
            Expect.isNone game.CoverRef "no cover"
            Expect.isNone game.BackdropRef "no backdrop"

        testCase "The identity card is written with the IGDB summary" <| fun _ ->
            use db = TestDb.withTempDbFactory bootstrap
            withCredential db
            let api = createApi db.Factory (new HttpClient(handlerFor fullGame true)) (tempImages ())
            let slug = api.addGameFromIgdb (request 77 false) |> Async.RunSynchronously |> created
            let card = MetadataCache.tryGetGameIdentityCard db.Connection slug
            Expect.equal card.Description "Plain <b>summary</b>." "summary in game_metadata_cache"
            Expect.equal card.WebsiteUrl (Some "https://official.example/ct") "website"

        testCase "After the add, the entry is found by IgdbId (what getSimilarGames matches in-library on)" <| fun _ ->
            use db = TestDb.withTempDbFactory bootstrap
            withCredential db
            let api = createApi db.Factory (new HttpClient(handlerFor fullGame true)) (tempImages ())
            let slug = api.addGameFromIgdb (request 77 false) |> Async.RunSynchronously |> created
            Expect.equal (GameProjection.findByIgdbId db.Connection 77) (Some slug) "InLibrary via IgdbId"
    ]
