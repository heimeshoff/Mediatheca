module Mediatheca.Tests.IgdbSimilarGamesTests

/// integration-sk80c: the IGDB similar-games adapter for games without a
/// Steam appId. RomM, Twitch and IGDB are all stubbed on one HttpClient
/// (routed by host); credentials are obviously fake; nothing is live.

open System
open System.Net
open System.Net.Http
open System.Threading
open System.Threading.Tasks
open Expecto
open Microsoft.Data.Sqlite
open Mediatheca.Server
open Mediatheca.Shared

type private Handler(respond: HttpRequestMessage -> string -> HttpResponseMessage) =
    inherit HttpMessageHandler()
    /// host, path, request body
    member val Requests = ResizeArray<string * string * string>() with get
    override this.SendAsync(request: HttpRequestMessage, _ct: CancellationToken) =
        let body = if isNull request.Content then "" else request.Content.ReadAsStringAsync().Result
        lock this.Requests (fun () -> this.Requests.Add((request.RequestUri.Host, request.RequestUri.AbsolutePath, body)))
        Task.FromResult<HttpResponseMessage>(respond request body)

let private ok (body: string) =
    let r = new HttpResponseMessage(HttpStatusCode.OK)
    r.Content <- new StringContent(body, Text.Encoding.UTF8, "application/json")
    r

let private igdbCalls (h: Handler) =
    lock h.Requests (fun () -> h.Requests |> Seq.filter (fun (host, _, _) -> host = "api.igdb.com" || host = "id.twitch.tv") |> Seq.toList)
let private igdbApiBodies (h: Handler) =
    lock h.Requests (fun () -> h.Requests |> Seq.filter (fun (host, _, _) -> host = "api.igdb.com") |> Seq.map (fun (_, p, b) -> p, b) |> Seq.toList)
let private allCalls (h: Handler) = lock h.Requests (fun () -> h.Requests.Count)

type private World = {
    /// body of games/search request -> response
    Search: string
    Similar: string
    External: string
    RommIgdbId: int option
}

let private emptyWorld = { Search = "[]"; Similar = "[]"; External = "[]"; RommIgdbId = None }

let private handler (w: World) =
    Handler(fun req body ->
        match req.RequestUri.Host with
        | "id.twitch.tv" -> ok """{"access_token":"fake-token","expires_in":5000000,"token_type":"bearer"}"""
        | "api.igdb.com" ->
            if req.RequestUri.AbsolutePath.EndsWith "external_games" then ok w.External
            elif body.StartsWith "search" then ok w.Search
            else ok w.Similar
        | "romm.test" ->
            let igdb = match w.RommIgdbId with Some i -> sprintf ",\"igdb_id\":%d" i | None -> ""
            ok (sprintf """{"id":7,"name":"Rom","platform_id":1,"platform_slug":"snes"%s}""" igdb)
        | _ -> new HttpResponseMessage(HttpStatusCode.NotFound))

let private bootstrap (conn: SqliteConnection) =
    EventStore.initialize conn
    GameProjection.handler.Init conn
    MetadataCache.initialize conn

let private exec (conn: SqliteConnection) (sql: string) =
    use cmd = conn.CreateCommand()
    cmd.CommandText <- sql
    cmd.ExecuteNonQuery() |> ignore

let private scalar (conn: SqliteConnection) (sql: string) : int64 =
    use cmd = conn.CreateCommand()
    cmd.CommandText <- sql
    Convert.ToInt64(cmd.ExecuteScalar())

let private addGame (conn: SqliteConnection) (slug: string) (name: string) (year: int) (steam: int option) (romm: int option) (igdb: int option) =
    let sql (v: int option) = match v with Some x -> string x | None -> "NULL"
    for table in [ "game_list"; "game_detail" ] do
        exec conn (sprintf "INSERT INTO %s (slug, name, year, cover_ref, steam_app_id, status) VALUES ('%s', '%s', %d, 'posters/game-%s.jpg', %s, 'InFocus')" table slug (name.Replace("'", "''")) year slug (sql steam))
    exec conn (sprintf "UPDATE game_detail SET romm_rom_id = %s, igdb_id = %s WHERE slug = '%s'" (sql romm) (sql igdb) slug)

let private t0 = DateTime(2026, 12, 6, 12, 0, 0, DateTimeKind.Utc)

let private credentialed : Igdb.IgdbConfig = { ClientId = "fake-client-id"; ClientSecret = "fake-client-secret" }
let private blank : Igdb.IgdbConfig = { ClientId = ""; ClientSecret = "" }

let private deps (config: Igdb.IgdbConfig) (stored: ResizeArray<string * int>) : SimilarGames.IgdbDeps =
    { GetConfig = fun () -> config
      GetRomMConfig = fun () -> { BaseUrl = "http://romm.test"; ApiToken = "fake"; SelectedPlatformIds = [] }
      TokenCache = Igdb.createTokenCache ()
      Throttle = Igdb.Throttle(TimeSpan.Zero, 8)
      StoreIgdbId = fun conn slug id ->
        stored.Add((slug, id))
        exec conn (sprintf "UPDATE game_detail SET igdb_id = %d WHERE slug = '%s'" id slug) }

let private run (d: SimilarGames.IgdbDeps) (db: TestDb.TempDb) (h: Handler) (now: DateTime) slug =
    SimilarGames.getSimilarGamesFull d ignore db.Factory (new HttpClient(h)) (fun () -> now) slug
    |> Async.RunSynchronously

let private similarJson (entries: string list) =
    sprintf """[{"id":100,"similar_games":[%s]}]""" (String.concat "," entries)

let private entry (id: int) (name: string) (image: string option) =
    let cover = match image with Some i -> sprintf ",\"cover\":{\"id\":1,\"image_id\":\"%s\"}" i | None -> ""
    sprintf """{"id":%d,"name":"%s","first_release_date":1303430400%s}""" id name cover

let private twoEntries = similarJson [ entry 200 "Alpha" (Some "co1abc"); entry 201 "Beta" None ]

[<Tests>]
let adapterTests =
    testList "IGDB similar-games adapter (integration-sk80c)" [

        testCase "a Steam-linked game never calls IGDB" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "portal-2" "Portal 2" 2011 (Some 620) None None
            let h = handler { emptyWorld with Similar = twoEntries }
            let stored = ResizeArray()
            run (deps credentialed stored) db h t0 "portal-2" |> ignore
            Expect.isEmpty (igdbCalls h) "no Twitch/IGDB request for a Steam-linked game"
            Expect.isEmpty stored "nothing stored"

        testCase "with no IGDB credential a non-Steam game gets nothing and nothing is called" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "chrono" "Chrono Trigger" 1995 None (Some 7) None
            let h = handler { emptyWorld with RommIgdbId = Some 100; Similar = twoEntries }
            let r = run (deps blank (ResizeArray())) db h t0 "chrono"
            Expect.isEmpty r "no rail data"
            Expect.equal (allCalls h) 0 "no IGDB (and no RomM) call"

        testCase "a RomM-linked game resolves via RomM's igdb_id, gets a list and stores IgdbId" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "chrono" "Chrono Trigger" 1995 None (Some 7) None
            let h = handler { emptyWorld with RommIgdbId = Some 100; Similar = twoEntries }
            let stored = ResizeArray()
            let r = run (deps credentialed stored) db h t0 "chrono"
            Expect.equal (r |> List.map (fun g -> g.IgdbId)) [ Some 200; Some 201 ] "IGDB order"
            Expect.equal (r |> List.map (fun g -> g.Source)) [ Igdb; Igdb ] "source Igdb"
            Expect.equal (List.ofSeq stored) [ "chrono", 100 ] "IgdbId stored on the game"
            Expect.isFalse (igdbApiBodies h |> List.exists (fun (_, b) -> b.StartsWith "search")) "no search needed"

        testCase "a RAWG-only game with exactly one exact name + year hit resolves and stores IgdbId" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "celeste" "Celeste" 2018 None None None
            let search = """[{"id":100,"name":"Celeste","first_release_date":1516924800,"game_type":0},{"id":999,"name":"Celeste Mountain","game_type":0}]"""
            let h = handler { emptyWorld with Search = search; Similar = twoEntries }
            let stored = ResizeArray()
            let r = run (deps credentialed stored) db h t0 "celeste"
            Expect.equal r.Length 2 "list served"
            Expect.equal (List.ofSeq stored) [ "celeste", 100 ] "stored"
            let searchBody = igdbApiBodies h |> List.map snd |> List.find (fun b -> b.StartsWith "search")
            Expect.stringContains searchBody "game_type = 0" "main games only"
            Expect.stringContains searchBody "first_release_date >= 1514764800" "from Jan 1 2018"
            Expect.stringContains searchBody "first_release_date < 1546300800" "to Jan 1 2019"

        testCase "an ambiguous search (several exact-name hits) yields no list and stores nothing" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "celeste" "Celeste" 2018 None None None
            let search = """[{"id":100,"name":"Celeste"},{"id":101,"name":"CELESTE!"}]"""
            let h = handler { emptyWorld with Search = search; Similar = twoEntries }
            let stored = ResizeArray()
            Expect.isEmpty (run (deps credentialed stored) db h t0 "celeste") "no list"
            Expect.isEmpty stored "nothing stored"

        testCase "an empty search yields no list and stores nothing" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "celeste" "Celeste" 2018 None None None
            let h = handler { emptyWorld with Search = "[]"; Similar = twoEntries }
            let stored = ResizeArray()
            Expect.isEmpty (run (deps credentialed stored) db h t0 "celeste") "no list"
            Expect.isEmpty stored "nothing stored"

        testCase "entries equal to the source game by IGDB id or normalized name are removed" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "jungle" "Disney's The Jungle Book" 1994 None (Some 7) None
            let similar =
                similarJson [
                    entry 100 "Disney's The Jungle Book" None
                    entry 101 "Disney\u2019s The Jungle Book" None
                    entry 300 "Rockman" None
                    entry 301 "Other" None
                ]
            let h = handler { emptyWorld with RommIgdbId = Some 100; Similar = similar }
            let r = run (deps credentialed (ResizeArray())) db h t0 "jungle"
            Expect.equal (r |> List.map (fun g -> g.Name)) [ "Rockman"; "Other" ] "self and same-name duplicate dropped, order kept"

        testCase "Steam mapping is one batched external_games request with source 1; entries carry SteamAppId or None" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "chrono" "Chrono Trigger" 1995 None (Some 7) None
            let external = """[{"id":1,"game":200,"uid":"4242","external_game_source":1}]"""
            let h = handler { emptyWorld with RommIgdbId = Some 100; Similar = twoEntries; External = external }
            let r = run (deps credentialed (ResizeArray())) db h t0 "chrono"
            Expect.equal (r |> List.map (fun g -> g.SteamAppId)) [ Some 4242; None ] "mapped / unmapped"
            let ext = igdbApiBodies h |> List.filter (fun (p, _) -> p.EndsWith "external_games")
            Expect.equal ext.Length 1 "one batched request"
            let body = snd ext.Head
            Expect.stringContains body "external_game_source = 1" "Steam source filter"
            Expect.stringContains body "(200,201)" "both ids in one request"
            Expect.isFalse (body.Contains "category") "deprecated category filter not used"

        testCase "entries carry a CoverUrl built from cover.image_id" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "chrono" "Chrono Trigger" 1995 None (Some 7) None
            let h = handler { emptyWorld with RommIgdbId = Some 100; Similar = twoEntries }
            let r = run (deps credentialed (ResizeArray())) db h t0 "chrono"
            Expect.equal r.Head.CoverUrl (Some "https://images.igdb.com/igdb/image/upload/t_cover_big/co1abc.jpg") "cover"
            Expect.isNone r.[1].CoverUrl "no cover"

        testCase "the list is cached with source Igdb; a second request within 30 days makes no IGDB call" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "chrono" "Chrono Trigger" 1995 None (Some 7) None
            let h = handler { emptyWorld with RommIgdbId = Some 100; Similar = twoEntries }
            let d = deps credentialed (ResizeArray())
            run d db h t0 "chrono" |> ignore
            Expect.equal (scalar db.Connection "SELECT COUNT(*) FROM similar_game_cache WHERE source = 'Igdb'") 2L "cached as Igdb"
            let before = igdbCalls h |> List.length
            let again = run d db h (t0.AddDays 29.0) "chrono"
            Expect.equal again.Length 2 "served from cache"
            Expect.equal (igdbCalls h |> List.length) before "no further IGDB call"

        testCase "entries are marked in-library by IgdbId or SteamAppId, never by name" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "chrono" "Chrono Trigger" 1995 None (Some 7) None
            addGame db.Connection "alpha-owned" "Alpha" 1999 None None (Some 200)
            addGame db.Connection "beta-owned" "Something Else" 1999 (Some 4242) None None
            addGame db.Connection "gamma-same-name" "Gamma" 1999 None None None
            let similar = similarJson [ entry 200 "Alpha" None; entry 201 "Beta" None; entry 202 "Gamma" None ]
            let external = """[{"id":1,"game":201,"uid":"4242","external_game_source":1}]"""
            let h = handler { emptyWorld with RommIgdbId = Some 100; Similar = similar; External = external }
            let r = run (deps credentialed (ResizeArray())) db h t0 "chrono"
            Expect.equal (r |> List.map (fun g -> g.InLibrary |> Option.map (fun l -> l.Slug)))
                [ Some "alpha-owned"; Some "beta-owned"; None ] "by igdb id, by steam id, not by name"

        testCase "an unreadable IGDB answer never stamps fetched_at" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "chrono" "Chrono Trigger" 1995 None (Some 7) None
            let h = handler { emptyWorld with RommIgdbId = Some 100; Similar = "not json" }
            Expect.isEmpty (run (deps credentialed (ResizeArray())) db h t0 "chrono") "empty"
            Expect.equal (scalar db.Connection "SELECT COUNT(*) FROM similar_game_fetch") 0L "not stamped"
    ]

[<Tests>]
let z7qycTests =
    let zelda = "Legend of Zelda, The - A Link to the Past"
    let zeldaHit = """[{"id":100,"name":"The Legend of Zelda: A Link to the Past","game_type":0}]"""
    let fetchSource (db: TestDb.TempDb) =
        use cmd = db.Connection.CreateCommand()
        cmd.CommandText <- "SELECT source FROM similar_game_fetch WHERE game_slug = 'zelda'"
        match cmd.ExecuteScalar() with null -> "" | o -> string o
    testList "IGDB year-less / ROM-named resolution (integration-z7qyc)" [

        testCase "moveTrailingArticle" <| fun _ ->
            Expect.equal (Igdb.moveTrailingArticle zelda) "The Legend of Zelda - A Link to the Past" "dash segment"
            Expect.equal (Igdb.moveTrailingArticle "Legend of Zelda, The") "The Legend of Zelda" "end"
            Expect.equal (Igdb.moveTrailingArticle "Simpsons, the: Hit & Run") "the Simpsons: Hit & Run" "colon"
            Expect.equal (Igdb.moveTrailingArticle "The Legend of Zelda") "The Legend of Zelda" "unchanged"
            Expect.equal (Igdb.moveTrailingArticle "Theme Park") "Theme Park" "unchanged"

        testCase "pickUniqueHit handles ROM-style names, never guesses" <| fun _ ->
            let hit id : Igdb.IgdbSearchHit = { Id = id; Name = "The Legend of Zelda: A Link to the Past" }
            Expect.equal (Igdb.pickUniqueHit zelda [ hit 5 ]) (Some 5) "unique"
            Expect.isNone (Igdb.pickUniqueHit zelda [ hit 5; hit 6 ]) "ambiguous"

        testCase "searchBody: year-less has no window, with year keeps it" <| fun _ ->
            let b = Igdb.searchBody "X" None
            Expect.stringContains b "game_type = 0" "main games"
            Expect.stringContains b "limit 10" "limit"
            Expect.isFalse (b.Contains "first_release_date >=") "no window"
            Expect.stringContains (Igdb.searchBody "X" (Some 2018)) "first_release_date >= 1514764800" "window"

        testCase "year-less ROM-named game resolves, stores id and stamps Igdb" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "zelda" zelda 0 None (Some 7) None
            let h = handler { emptyWorld with Search = zeldaHit; Similar = twoEntries }
            let stored = ResizeArray()
            let r = run (deps credentialed stored) db h t0 "zelda"
            Expect.equal r.Length 2 "list"
            Expect.equal (List.ofSeq stored) [ "zelda", 100 ] "stored"
            Expect.equal (fetchSource db) "Igdb" "stamp"
            let searches = igdbApiBodies h |> List.filter (fun (_, b) -> b.StartsWith "search")
            Expect.equal searches.Length 1 "one search"
            Expect.isFalse ((snd searches.Head).Contains "first_release_date >=") "no window"
            Expect.stringContains (snd searches.Head) "The Legend of Zelda - A Link" "article fronted"

        testCase "unresolved: [] , IgdbUnresolved stamp, no rows, no store; 24h retry" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "zelda" zelda 0 None (Some 7) None
            let h = handler emptyWorld
            let stored = ResizeArray()
            let d = deps credentialed stored
            Expect.isEmpty (run d db h t0 "zelda") "empty"
            Expect.equal (fetchSource db) "IgdbUnresolved" "stamp"
            Expect.equal (scalar db.Connection "SELECT COUNT(*) FROM similar_game_cache") 0L "no rows"
            Expect.isEmpty stored "no store"
            let before = allCalls h
            Expect.isEmpty (run d db h (t0.AddHours 23.0) "zelda") "still empty"
            Expect.equal (allCalls h) before "no call within 24h"
            let h2 = handler { emptyWorld with Search = zeldaHit; Similar = twoEntries }
            let r = run d db h2 (t0.AddHours 25.0) "zelda"
            Expect.equal r.Length 2 "resolved after 24h"
            Expect.equal (fetchSource db) "Igdb" "stamp replaced"

        testCase "legacy Igdb stamp with zero rows and no igdb_id is retried; with igdb_id it is not" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "zelda" zelda 0 None (Some 7) None
            exec db.Connection (sprintf "INSERT INTO similar_game_fetch (game_slug, fetched_at, source) VALUES ('zelda', '%s', 'Igdb')" (t0.ToString "o"))
            let h = handler { emptyWorld with Search = zeldaHit; Similar = twoEntries }
            let d = deps credentialed (ResizeArray())
            Expect.equal (run d db h (t0.AddHours 25.0) "zelda").Length 2 "retried"
            use db2 = new TestDb.TempDb(bootstrap)
            addGame db2.Connection "zelda" zelda 0 None (Some 7) (Some 100)
            exec db2.Connection (sprintf "INSERT INTO similar_game_fetch (game_slug, fetched_at, source) VALUES ('zelda', '%s', 'Igdb')" (t0.ToString "o"))
            let h2 = handler { emptyWorld with Similar = twoEntries }
            Expect.isEmpty (run d db2 h2 (t0.AddDays 5.0) "zelda") "served from cache"
            Expect.equal (allCalls h2) 0 "no call"
    ]

[<Tests>]
let throttleTests =
    testList "IGDB throttle (integration-sk80c)" [

        testCase "never starts more than 4 requests in any second" <| fun _ ->
            let throttle = Igdb.createThrottle ()
            let clock = Diagnostics.Stopwatch.StartNew()
            let starts = ResizeArray<float>()
            [ 1 .. 6 ]
            |> List.map (fun _ -> throttle.Run(fun () -> async { lock starts (fun () -> starts.Add clock.Elapsed.TotalMilliseconds) }))
            |> Async.Parallel
            |> Async.RunSynchronously
            |> ignore
            let sorted = starts |> Seq.sort |> Seq.toArray
            Expect.equal sorted.Length 6 "all ran"
            for i in 0 .. sorted.Length - 5 do
                Expect.isGreaterThanOrEqual (sorted.[i + 4] - sorted.[i]) 1000.0 "5 starts span at least one second"

        testCase "never more than the configured number of requests open at once" <| fun _ ->
            let throttle = Igdb.Throttle(TimeSpan.Zero, 2)
            let mutable open' = 0
            let mutable peak = 0
            [ 1 .. 6 ]
            |> List.map (fun _ ->
                throttle.Run(fun () -> async {
                    let now = Interlocked.Increment(&open')
                    lock throttle (fun () -> peak <- max peak now)
                    do! Async.Sleep 30
                    Interlocked.Decrement(&open') |> ignore }))
            |> Async.Parallel
            |> Async.RunSynchronously
            |> ignore
            Expect.isLessThanOrEqual peak 2 "at most 2 open"

        testCase "normalizeName folds case, punctuation and whitespace" <| fun _ ->
            Expect.equal (Igdb.normalizeName "Disney\u2019s The  Jungle-Book!") "disneysthejunglebook" "folded"
    ]

[<Tests>]
let gameIgdbIdTests =
    testList "Game IgdbId external id (integration-sk80c)" [

        testCase "Set_igdb_id records the id once; repeating it is a no-op" <| fun _ ->
            let data : Games.GameAddedData =
                { Name = "X"; Year = 2000; Genres = []; Description = ""; ShortDescription = ""
                  WebsiteUrl = None; CoverRef = None; BackdropRef = None; RawgId = None; RawgRating = None }
            let state = Games.reconstitute [ Games.Game_added_to_library data ]
            match Games.decide state (Games.Set_igdb_id 5) with
            | Ok [ Games.Game_igdb_id_set 5 ] -> ()
            | other -> failtestf "unexpected %A" other
            let state2 = Games.reconstitute [ Games.Game_added_to_library data; Games.Game_igdb_id_set 5 ]
            Expect.equal (Games.decide state2 (Games.Set_igdb_id 5)) (Ok []) "idempotent"

        testCase "Game_igdb_id_set round-trips and is a handled event type" <| fun _ ->
            let event = Games.Game_igdb_id_set 5
            let eventType, data = Games.Serialization.serialize event
            Expect.equal (Games.Serialization.deserialize eventType data) (Some event) "round-trip"
            Expect.contains Games.Serialization.handledEventTypes "Game_igdb_id_set" "handled"

        testCase "projection stores igdb_id and findByIgdbId finds the game" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            let conn = db.Connection
            let data : Games.GameAddedData =
                { Name = "X"; Year = 2000; Genres = []; Description = ""; ShortDescription = ""
                  WebsiteUrl = None; CoverRef = None; BackdropRef = None; RawgId = None; RawgRating = None }
            let streamId = Games.streamId "x-2000"
            EventStore.appendToStream conn streamId -1L [ Games.Serialization.toEventData (Games.Game_added_to_library data) ] |> ignore
            EventStore.appendToStream conn streamId 0L [ Games.Serialization.toEventData (Games.Game_igdb_id_set 321) ] |> ignore
            Projection.runProjection conn GameProjection.handler
            Expect.equal (GameProjection.findByIgdbId conn 321) (Some "x-2000") "found"
            Expect.isNone (GameProjection.findByIgdbId conn 322) "other id not found"
    ]
