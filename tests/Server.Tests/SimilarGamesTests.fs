module Mediatheca.Tests.SimilarGamesTests

/// games-s7m2k: a Steam-linked game's "More like this" list. Every HTTP call
/// goes through a stub handler (no live Steam traffic); fixtures are trimmed
/// but shaped like the live-verified markup/JSON (2026-12-04 research
/// addendum). The clock and the background-refresh runner are parameters, so
/// the 30-day rule is tested without sleeping.

open System
open System.Net
open System.Net.Http
open System.Threading
open System.Threading.Tasks
open Expecto
open Microsoft.Data.Sqlite
open Mediatheca.Server
open Mediatheca.Shared

let private capsule (appId: int) =
    sprintf """<a class="similar_grid_capsule" href="https://store.steampowered.com/app/%d/?snr=1_5" data-ds-appid="%d" data-ds-tagids="[1]"><img src="x.jpg"></a>""" appId appId

/// The `#released` container (similar games) followed by generic filler
/// sections that carry their own capsules and must never be read.
let private morelikeHtml (appIds: int list) =
    let similar = appIds |> List.map capsule |> String.concat "\n"
    sprintf
        """<html><body>
<div class="morelike_section_divider"><h2>Similar to Portal 2</h2></div>
<div class="recommendation_area_ctn similar_grid_ctn" id="released">
%s
</div>
<h2 class="morelike_section_divider">Free Games</h2>
<div class="recommendation_area_ctn similar_grid_ctn" id="newreleases">
%s
</div>
<div class="recommendation_area_ctn" id="topselling">%s</div>
</body></html>"""
        similar (capsule 999001) (capsule 999002)

let private browseItem (appId: int) (name: string) (itemType: int) (success: int) (visible: bool) =
    sprintf
        """{"item_type":0,"id":%d,"success":%d,"visible":%b,"name":"%s","type":%d,"appid":%d,"basic_info":{"short_description":"About %s"},"release":{"steam_release_date":1303430400},"assets":{"asset_url_format":"steam/apps/%d/${FILENAME}?t=1","library_capsule":"library_600x900.jpg","header":"header.jpg"}}"""
        appId success visible name itemType appId name appId

let private browseJson (items: string list) =
    sprintf """{"response":{"store_items":[%s]}}""" (String.concat "," items)

type private Handler(respond: HttpRequestMessage -> HttpResponseMessage) =
    inherit HttpMessageHandler()
    member val Requests = ResizeArray<string>() with get
    override this.SendAsync(request: HttpRequestMessage, _ct: CancellationToken) =
        lock this.Requests (fun () -> this.Requests.Add(request.RequestUri.ToString()))
        Task.FromResult<HttpResponseMessage>(respond request)

let private ok (body: string) =
    let r = new HttpResponseMessage(HttpStatusCode.OK)
    r.Content <- new StringContent(body)
    r

/// Routes morelike -> `html`, GetItems -> `json`.
let private route (html: string) (json: string) (request: HttpRequestMessage) =
    if request.RequestUri.Host = "store.steampowered.com" then ok html else ok json

let private client (h: Handler) = new HttpClient(h)
let private count (h: Handler) = lock h.Requests (fun () -> h.Requests.Count)

[<Tests>]
let parserTests =
    testList "Steam similar-games decoding (games-s7m2k)" [

        testCase "morelike parser reads only the #released container, in Steam's order" <| fun _ ->
            let r = Steam.decodeMoreLikeFromHtml (morelikeHtml [ 400; 2001120; 1426210 ])
            Expect.equal r (Ok [ 400; 2001120; 1426210 ]) "released-container appIds only; filler 999001/999002 absent"

        testCase "morelike parser: missing #released container is an Error" <| fun _ ->
            match Steam.decodeMoreLikeFromHtml "<html><body>nothing here</body></html>" with
            | Error _ -> ()
            | Ok _ -> failtest "expected Error"

        testCase "GetItems decoder keeps games in page order with cover urls and year; drops non-games, unsuccessful, invisible and the game itself" <| fun _ ->
            let json =
                browseJson [
                    browseItem 2001120 "Split Fiction" 0 1 true
                    browseItem 400 "Portal" 0 1 true
                    browseItem 500 "Some DLC" 4 1 true
                    browseItem 501 "Gone" 0 2 true
                    browseItem 502 "Hidden" 0 1 false
                    browseItem 620 "Portal 2" 0 1 true
                ]
            match Steam.decodeStoreBrowseItems [ 400; 2001120; 500; 501; 502; 620 ] 620 json with
            | Error e -> failtestf "unexpected error %s" e
            | Ok items ->
                Expect.equal (items |> List.map (fun i -> i.AppId)) [ 400; 2001120 ] "order of the page, filtered"
                let portal = items.Head
                Expect.equal portal.Name "Portal" "name"
                Expect.equal portal.ShortDescription (Some "About Portal") "description"
                Expect.equal portal.ReleaseYear (Some 2011) "year from unix timestamp"
                Expect.equal portal.CoverUrl (Some "https://shared.fastly.steampowered.com/store_item_assets/steam/apps/400/library_600x900.jpg?t=1") "portrait cover"
                Expect.equal portal.FallbackCoverUrl (Some "https://shared.fastly.steampowered.com/store_item_assets/steam/apps/400/header.jpg?t=1") "landscape fallback"
    ]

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

let private addGame (conn: SqliteConnection) (slug: string) (name: string) (steamAppId: int option) =
    let app = match steamAppId with Some a -> string a | None -> "NULL"
    exec conn (sprintf "INSERT INTO game_list (slug, name, year, cover_ref, steam_app_id, status) VALUES ('%s', '%s', 2011, 'posters/game-%s.jpg', %s, 'InFocus')" slug name slug app)
    exec conn (sprintf "INSERT INTO game_detail (slug, name, year, cover_ref, steam_app_id, status) VALUES ('%s', '%s', 2011, 'posters/game-%s.jpg', %s, 'InFocus')" slug name slug app)

let private t0 = DateTime(2026, 12, 4, 12, 0, 0, DateTimeKind.Utc)

let private standardHtml = morelikeHtml [ 400; 2001120 ]
let private standardJson =
    browseJson [ browseItem 400 "Portal" 0 1 true; browseItem 2001120 "Split Fiction" 0 1 true ]

let private run (db: TestDb.TempDb) (h: Handler) (now: DateTime) (bg: ResizeArray<Async<unit>>) slug =
    SimilarGames.getSimilarGamesWith bg.Add db.Factory (client h) (fun () -> now) slug
    |> Async.RunSynchronously

[<Tests>]
let fetchTests =
    testList "Steam.getSimilarGames (games-s7m2k)" [
        testCase "makes exactly two requests and retries once on a connection-level failure" <| fun _ ->
            let mutable first = true
            let h = Handler(fun req ->
                if first then
                    first <- false
                    raise (HttpRequestException("connection reset"))
                route standardHtml standardJson req)
            let r = Steam.getSimilarGames (client h) 620 |> Async.RunSynchronously
            match r with
            | Ok items -> Expect.equal (items |> List.map (fun i -> i.AppId)) [ 400; 2001120 ] "list"
            | Error e -> failtestf "unexpected %s" e
            Expect.equal (count h) 3 "failed attempt + retry of the page + one GetItems call"

        testCase "non-200 is an Error, not an exception" <| fun _ ->
            let h = Handler(fun _ -> new HttpResponseMessage(HttpStatusCode.ServiceUnavailable))
            match Steam.getSimilarGames (client h) 620 |> Async.RunSynchronously with
            | Error _ -> ()
            | Ok _ -> failtest "expected Error"
    ]

[<Tests>]
let serviceTests =
    testList "SimilarGames.getSimilarGamesWith (games-s7m2k)" [

        testCase "first call fetches and serves the list; second call within 30 days makes no HTTP request" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "portal-2" "Portal 2" (Some 620)
            let h = Handler(route standardHtml standardJson)
            let bg = ResizeArray()
            let first = run db h t0 bg "portal-2"
            Expect.equal (first |> List.map (fun s -> s.SteamAppId)) [ Some 400; Some 2001120 ] "Steam's order"
            Expect.equal first.Head.Name "Portal" "name"
            Expect.equal first.Head.Source SteamStore "source"
            Expect.equal (count h) 2 "two requests for the first view"
            let second = run db h (t0.AddDays 29.0) bg "portal-2"
            Expect.equal second first "same list from cache"
            Expect.equal (count h) 2 "no further HTTP"
            Expect.isEmpty bg "no background refresh within 30 days"

        testCase "in-library marking is computed at read time: adding a game flips it with no re-fetch" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "portal-2" "Portal 2" (Some 620)
            addGame db.Connection "portal" "Portal" (Some 400)
            let h = Handler(route standardHtml standardJson)
            let bg = ResizeArray()
            let l1 = run db h t0 bg "portal-2"
            match l1.[0].InLibrary with
            | Some e ->
                Expect.equal e.Slug "portal" "slug"
                Expect.equal e.Name "Portal" "name"
                Expect.equal e.CoverRef (Some "posters/game-portal.jpg") "cover ref"
                Expect.equal e.Status InFocus "status"
            | None -> failtest "Portal is in the library"
            Expect.isNone l1.[1].InLibrary "Split Fiction is not"
            addGame db.Connection "split-fiction" "Split Fiction" (Some 2001120)
            let l2 = run db h t0 bg "portal-2"
            Expect.equal (l2.[1].InLibrary |> Option.map (fun e -> e.Slug)) (Some "split-fiction") "flipped"
            exec db.Connection "DELETE FROM game_detail WHERE slug = 'portal'; DELETE FROM game_list WHERE slug = 'portal'"
            let l3 = run db h t0 bg "portal-2"
            Expect.isNone l3.[0].InLibrary "removing flips it back"
            Expect.equal (count h) 2 "never re-fetched"

        testCase "a copy older than 30 days is served immediately and refreshed; the next call returns the new list" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "portal-2" "Portal 2" (Some 620)
            let mutable html = standardHtml
            let mutable json = standardJson
            let h = Handler(fun req -> route html json req)
            let bg = ResizeArray()
            run db h t0 bg "portal-2" |> ignore
            html <- morelikeHtml [ 1426210 ]
            json <- browseJson [ browseItem 1426210 "It Takes Two" 0 1 true ]
            let later = t0.AddDays 31.0
            let stale = run db h later bg "portal-2"
            Expect.equal (stale |> List.map (fun s -> s.SteamAppId)) [ Some 400; Some 2001120 ] "stale copy served immediately"
            Expect.equal (count h) 2 "refresh not yet run"
            Expect.equal bg.Count 1 "refresh scheduled in the background"
            bg.[0] |> Async.RunSynchronously
            Expect.equal (count h) 4 "refresh made its two requests"
            bg.Clear()
            let fresh = run db h later bg "portal-2"
            Expect.equal (fresh |> List.map (fun s -> s.SteamAppId)) [ Some 1426210 ] "new list"
            Expect.isEmpty bg "and it is fresh again"

        testCase "a game without a Steam appId returns [] and makes no HTTP request" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "retro" "Retro" None
            let h = Handler(route standardHtml standardJson)
            Expect.isEmpty (run db h t0 (ResizeArray()) "retro") "empty"
            Expect.isEmpty (run db h t0 (ResizeArray()) "unknown-slug") "empty for unknown slug too"
            Expect.equal (count h) 0 "no HTTP"

        testCase "a failed fetch returns [] (no cache), does not stamp fetched_at, and the next call retries" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "portal-2" "Portal 2" (Some 620)
            let mutable html = "<html>layout changed</html>"
            let h = Handler(fun req -> route html standardJson req)
            let bg = ResizeArray()
            Expect.isEmpty (run db h t0 bg "portal-2") "container missing -> empty, no error"
            Expect.equal (scalar db.Connection "SELECT COUNT(*) FROM similar_game_fetch") 0L "no stamp"
            html <- standardHtml
            Expect.equal (run db h t0 bg "portal-2" |> List.length) 2 "next call tries again and succeeds"

        testCase "a failed refresh of a stale copy keeps the cached copy and leaves it stale" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "portal-2" "Portal 2" (Some 620)
            let mutable broken = false
            let h = Handler(fun req ->
                if broken then new HttpResponseMessage(HttpStatusCode.InternalServerError)
                else route standardHtml standardJson req)
            let bg = ResizeArray()
            run db h t0 bg "portal-2" |> ignore
            broken <- true
            let later = t0.AddDays 40.0
            Expect.equal (run db h later bg "portal-2" |> List.length) 2 "cached copy served"
            bg.[0] |> Async.RunSynchronously
            bg.Clear()
            Expect.equal (run db h later bg "portal-2" |> List.length) 2 "still cached after failed refresh"
            Expect.equal bg.Count 1 "still stale, so refresh is attempted again"

        testCase "no event is appended; a projection rebuild leaves the similar-games cache untouched" <| fun _ ->
            use db = new TestDb.TempDb(bootstrap)
            addGame db.Connection "portal-2" "Portal 2" (Some 620)
            let h = Handler(route standardHtml standardJson)
            run db h t0 (ResizeArray()) "portal-2" |> ignore
            Expect.equal (scalar db.Connection "SELECT COUNT(*) FROM events") 0L "no event appended"
            Expect.equal (scalar db.Connection "SELECT COUNT(*) FROM similar_game_cache") 2L "cached"
            Projection.rebuildProjection db.Connection GameProjection.handler
            Expect.equal (scalar db.Connection "SELECT COUNT(*) FROM similar_game_cache") 2L "cache survives rebuild"
            Expect.equal (scalar db.Connection "SELECT COUNT(*) FROM similar_game_fetch") 1L "stamp survives rebuild"
    ]
