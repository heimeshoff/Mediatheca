namespace Mediatheca.Server

open System.Data
open System.Net.Http
open Microsoft.Data.Sqlite
open Donald
open Mediatheca.Shared

/// games-s7m2k: a Steam-linked game's "More like this" list, served on demand.
///
/// Cache tier (ADR-0043): the list is a third party's description, re-derivable,
/// so it is never an event and no projection handler touches it (rebuilding
/// projections leaves `similar_game_cache` alone). It is fetched the first
/// time it is asked for and whenever the cached copy is older than 30 days —
/// a stale copy is returned immediately while the refresh runs in the
/// background. A failed fetch never stamps "fetched at" and never errors to the
/// client: it serves the cached copy (or an empty list) and the next call tries
/// again.
///
/// In-library marking is computed at read time against `game_detail` by Steam
/// appId or IGDB id (exact ids, never names), never cached, so adding or
/// removing a game flips it everywhere.
///
/// integration-sk80c: a game WITHOUT a Steam appId gets its list from IGDB
/// instead (only when an IGDB credential is stored; a Steam-linked game never
/// calls IGDB). The IGDB id is resolved from the stored `IgdbId`, else RomM's
/// `igdb_id`, else a strict name + year search, and the first successful
/// resolution is recorded on the Game (`Set_igdb_id`).
module SimilarGames =

    let staleAfter = System.TimeSpan.FromDays 30.0

    type private GameRow = {
        Name: string
        Year: int option
        SteamAppId: int option
        IgdbId: int option
        RommRomId: int option
    }

    /// Everything the IGDB path needs from the outside world, injectable so
    /// tests stub RomM + Twitch + IGDB on one `HttpClient`.
    type IgdbDeps = {
        GetConfig: unit -> Igdb.IgdbConfig
        GetRomMConfig: unit -> RomM.RomMConfig
        TokenCache: Igdb.TokenCache
        Throttle: Igdb.Throttle
        /// Records the resolved id on the Game (a `Set_igdb_id` command).
        StoreIgdbId: SqliteConnection -> string -> int -> unit
    }

    /// No IGDB credential, never any IGDB/RomM call: the pre-sk80c behaviour.
    let igdbDisabled : IgdbDeps =
        { GetConfig = fun () -> { ClientId = ""; ClientSecret = "" }
          GetRomMConfig = fun () -> { BaseUrl = ""; ApiToken = ""; SelectedPlatformIds = [] }
          TokenCache = Igdb.createTokenCache ()
          Throttle = Igdb.createThrottle ()
          StoreIgdbId = fun _ _ _ -> () }

    let private readGameRow (conn: SqliteConnection) (slug: string) : GameRow option =
        conn
        |> Db.newCommand "SELECT name, year, steam_app_id, igdb_id, romm_rom_id FROM game_detail WHERE slug = @slug"
        |> Db.setParams [ "slug", SqlType.String slug ]
        |> Db.querySingle (fun (rd: IDataReader) ->
            let optInt (col: string) =
                if rd.IsDBNull(rd.GetOrdinal col) then None else Some (rd.ReadInt32 col)
            { Name = rd.ReadString "name"
              Year = optInt "year" |> Option.filter (fun y -> y > 0)
              SteamAppId = optInt "steam_app_id"
              IgdbId = optInt "igdb_id"
              RommRomId = optInt "romm_rom_id" })

    let private libraryEntry (conn: SqliteConnection) (item: MetadataCache.SimilarCacheItem) : SimilarGameLibraryEntry option =
        let bySteam = item.SteamAppId |> Option.bind (GameProjection.findBySteamAppId conn)
        let byIgdb () = item.IgdbId |> Option.bind (GameProjection.findByIgdbId conn)
        bySteam
        |> Option.orElseWith byIgdb
        |> Option.bind (fun slug ->
            conn
            |> Db.newCommand "SELECT name, cover_ref FROM game_detail WHERE slug = @slug"
            |> Db.setParams [ "slug", SqlType.String slug ]
            |> Db.querySingle (fun (rd: IDataReader) ->
                let cover =
                    if rd.IsDBNull(rd.GetOrdinal "cover_ref") then None
                    else Some (rd.ReadString "cover_ref")
                rd.ReadString "name", cover)
            |> Option.map (fun (name, cover) ->
                { SimilarGameLibraryEntry.Slug = slug
                  Name = name
                  CoverRef = cover
                  Status = GameProjection.getGameStatus conn slug |> Option.defaultValue Backlog }))

    let private toSimilarGame (conn: SqliteConnection) (source: SimilarGameSource) (item: MetadataCache.SimilarCacheItem) : SimilarGame =
        { Source = source
          SteamAppId = item.SteamAppId
          IgdbId = item.IgdbId
          Name = item.Name
          ShortDescription = item.ShortDescription
          ReleaseYear = item.ReleaseYear
          CoverUrl = item.CoverUrl
          FallbackCoverUrl = item.FallbackCoverUrl
          InLibrary = libraryEntry conn item }

    let private ofSteamItem (item: Steam.SimilarSteamItem) : MetadataCache.SimilarCacheItem =
        { SteamAppId = Some item.AppId
          IgdbId = None
          Name = item.Name
          ShortDescription = item.ShortDescription
          ReleaseYear = item.ReleaseYear
          CoverUrl = item.CoverUrl
          FallbackCoverUrl = item.FallbackCoverUrl }

    let private ofIgdbEntry ((entry, steamAppId): Igdb.IgdbSimilarEntry * int option) : MetadataCache.SimilarCacheItem =
        { SteamAppId = steamAppId
          IgdbId = Some entry.Id
          Name = entry.Name
          ShortDescription = None
          ReleaseYear = entry.ReleaseYear
          CoverUrl = entry.CoverUrl
          FallbackCoverUrl = None }

    /// Which source serves a game's list, and with what fetch.
    /// `Unresolved` = no IGDB id could be found (stamped `IgdbUnresolved`,
    /// retried after 24h), as opposed to a resolved game with an empty list.
    type private FetchOutcome =
        | Fetched of MetadataCache.SimilarCacheItem list
        | Unresolved

    type private Plan =
        | NoList
        | Plan of source: string * fetch: Async<Result<FetchOutcome, string>> * idStored: bool

    let unresolvedSource = "IgdbUnresolved"
    let unresolvedRetryAfter = System.TimeSpan.FromHours 24.0

    /// Fetches and, on success only, replaces the cached copy and stamps it.
    /// Uses its own connection (it may run detached from the request).
    let private refresh
        (factory: unit -> SqliteConnection)
        (now: unit -> System.DateTime)
        (slug: string)
        (source: string)
        (fetch: Async<Result<FetchOutcome, string>>)
        : Async<MetadataCache.SimilarCacheItem list option> =
        async {
            try
                let! result = fetch
                match result with
                | Ok (Fetched items) ->
                    use conn = factory ()
                    MetadataCache.replaceSimilarGames conn slug source items (now ())
                    return Some items
                | Ok Unresolved ->
                    use conn = factory ()
                    MetadataCache.replaceSimilarGames conn slug unresolvedSource [] (now ())
                    return Some []
                | Error e ->
                    printfn "[similar-games] fetch failed for '%s': %s" slug e
                    return None
            with ex ->
                printfn "[similar-games] refresh failed for '%s': %s" slug ex.Message
                return None
        }

    /// Resolves the game's IGDB id (stored id, RomM's `igdb_id`, strict
    /// search) and records a newly resolved one. `Ok None` = unresolved.
    let private resolveIgdbId
        (factory: unit -> SqliteConnection)
        (deps: IgdbDeps)
        (httpClient: HttpClient)
        (config: Igdb.IgdbConfig)
        (slug: string)
        (row: GameRow)
        : Async<Result<int option, string>> =
        async {
            match row.IgdbId with
            | Some id -> return Ok (Some id)
            | None ->
                let! fromRomM =
                    async {
                        let rommConfig = deps.GetRomMConfig ()
                        match row.RommRomId with
                        | Some romId when not (System.String.IsNullOrWhiteSpace rommConfig.BaseUrl) ->
                            match! RomM.getRomDetail httpClient rommConfig romId with
                            | Ok rom -> return rom.IgdbId
                            | Error _ -> return None
                        | _ -> return None
                    }
                let! resolved =
                    async {
                        match fromRomM with
                        | Some id -> return Ok (Some id)
                        | None ->
                            match! Igdb.resolveBySearch httpClient deps.TokenCache deps.Throttle config row.Name row.Year with
                            | Ok id -> return Ok id
                            | Error e -> return Error (Igdb.describeError e)
                    }
                match resolved with
                | Ok (Some id) ->
                    use conn = factory ()
                    deps.StoreIgdbId conn slug id
                | _ -> ()
                return resolved
        }

    let private igdbFetch
        (factory: unit -> SqliteConnection)
        (deps: IgdbDeps)
        (httpClient: HttpClient)
        (config: Igdb.IgdbConfig)
        (slug: string)
        (row: GameRow)
        : Async<Result<FetchOutcome, string>> =
        async {
            match! resolveIgdbId factory deps httpClient config slug row with
            | Error e -> return Error e
            | Ok None -> return Ok Unresolved
            | Ok (Some igdbId) ->
                match! Igdb.fetchSimilar httpClient deps.TokenCache deps.Throttle config igdbId row.Name with
                | Error e -> return Error (Igdb.describeError e)
                | Ok entries -> return Ok (Fetched (entries |> List.map ofIgdbEntry))
        }

    /// `startBackground` runs the stale-copy refresh detached (production:
    /// `Async.Start`; tests collect and run it deterministically); `now` is the
    /// clock, a parameter so the 30-day rule is tested without sleeping.
    let getSimilarGamesFull
        (deps: IgdbDeps)
        (startBackground: Async<unit> -> unit)
        (factory: unit -> SqliteConnection)
        (httpClient: HttpClient)
        (now: unit -> System.DateTime)
        (slug: string)
        : Async<SimilarGame list> =
        async {
            try
                use conn = factory ()
                let plan =
                    match readGameRow conn slug with
                    | None -> NoList
                    | Some row ->
                        match row.SteamAppId with
                        | Some appId ->
                            Plan ("Steam", async {
                                let! r = Steam.getSimilarGames httpClient appId
                                return r |> Result.map (List.map ofSteamItem >> Fetched) },
                                  true)
                        | None ->
                            let config = deps.GetConfig ()
                            if Igdb.isConfigured config then
                                Plan ("Igdb", igdbFetch factory deps httpClient config slug row, row.IgdbId.IsSome)
                            else NoList
                match plan with
                | NoList -> return []
                | Plan (source, fetch, idStored) ->
                    let sourceKind = if source = "Igdb" then Igdb else SteamStore
                    let cached, fetched = MetadataCache.readSimilarGames conn slug
                    // A copy stamped by the other source (the game gained or
                    // lost a Steam appId) is not this source's copy: refetch.
                    let cached, fetchedAt, unresolvedStamp =
                        match fetched with
                        | Some (s, t) when s = source ->
                            // An `Igdb` stamp with no rows on a game with no stored
                            // IgdbId predates the unresolved stamp: heal it.
                            cached, Some t, (source = "Igdb" && List.isEmpty cached && not idStored)
                        | Some (s, t) when source = "Igdb" && s = unresolvedSource -> [], Some t, true
                        | _ -> [], None, false
                    let! items =
                        async {
                            match fetchedAt with
                            | Some t when unresolvedStamp ->
                                if now () - t <= unresolvedRetryAfter then return []
                                else
                                    let! fresh = refresh factory now slug source fetch
                                    return fresh |> Option.defaultValue []
                            | Some t when now () - t <= staleAfter -> return cached
                            | Some _ ->
                                startBackground (async { do! refresh factory now slug source fetch |> Async.Ignore })
                                return cached
                            | None ->
                                let! fresh = refresh factory now slug source fetch
                                return fresh |> Option.defaultValue cached
                        }
                    return items |> List.map (toSimilarGame conn sourceKind)
            with ex ->
                printfn "[similar-games] getSimilarGames failed for '%s': %s" slug ex.Message
                return []
        }

    /// The Steam-only entry point (IGDB disabled).
    let getSimilarGamesWith
        (startBackground: Async<unit> -> unit)
        (factory: unit -> SqliteConnection)
        (httpClient: HttpClient)
        (now: unit -> System.DateTime)
        (slug: string)
        : Async<SimilarGame list> =
        getSimilarGamesFull igdbDisabled startBackground factory httpClient now slug

    let getSimilarGames
        (deps: IgdbDeps)
        (factory: unit -> SqliteConnection)
        (httpClient: HttpClient)
        (slug: string)
        : Async<SimilarGame list> =
        getSimilarGamesFull deps Async.Start factory httpClient (fun () -> System.DateTime.UtcNow) slug
