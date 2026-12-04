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
/// appId, never cached, so adding or removing a game flips it everywhere.
module SimilarGames =

    let staleAfter = System.TimeSpan.FromDays 30.0

    let private libraryEntry (conn: SqliteConnection) (appId: int) : SimilarGameLibraryEntry option =
        GameProjection.findBySteamAppId conn appId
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

    let private toSimilarGame (conn: SqliteConnection) (item: Steam.SimilarSteamItem) : SimilarGame =
        { Source = SteamStore
          SteamAppId = item.AppId
          Name = item.Name
          ShortDescription = item.ShortDescription
          ReleaseYear = item.ReleaseYear
          CoverUrl = item.CoverUrl
          FallbackCoverUrl = item.FallbackCoverUrl
          InLibrary = libraryEntry conn item.AppId }

    let private steamAppIdOf (conn: SqliteConnection) (slug: string) : int option =
        conn
        |> Db.newCommand "SELECT steam_app_id FROM game_detail WHERE slug = @slug"
        |> Db.setParams [ "slug", SqlType.String slug ]
        |> Db.querySingle (fun (rd: IDataReader) ->
            if rd.IsDBNull(rd.GetOrdinal "steam_app_id") then None
            else Some (rd.ReadInt32 "steam_app_id"))
        |> Option.flatten

    /// Fetches from Steam and, on success only, replaces the cached copy and
    /// stamps it. Uses its own connection (it may run detached from the request).
    let private refresh
        (factory: unit -> SqliteConnection)
        (httpClient: HttpClient)
        (now: unit -> System.DateTime)
        (slug: string)
        (appId: int)
        : Async<Steam.SimilarSteamItem list option> =
        async {
            try
                let! result = Steam.getSimilarGames httpClient appId
                match result with
                | Ok items ->
                    use conn = factory ()
                    MetadataCache.replaceSimilarGames conn slug items (now ())
                    return Some items
                | Error e ->
                    printfn "[similar-games] fetch failed for '%s': %s" slug e
                    return None
            with ex ->
                printfn "[similar-games] refresh failed for '%s': %s" slug ex.Message
                return None
        }

    /// `startBackground` runs the stale-copy refresh detached (production:
    /// `Async.Start`; tests collect and run it deterministically); `now` is the
    /// clock, a parameter so the 30-day rule is tested without sleeping.
    let getSimilarGamesWith
        (startBackground: Async<unit> -> unit)
        (factory: unit -> SqliteConnection)
        (httpClient: HttpClient)
        (now: unit -> System.DateTime)
        (slug: string)
        : Async<SimilarGame list> =
        async {
            try
                use conn = factory ()
                match steamAppIdOf conn slug with
                | None -> return []
                | Some appId ->
                    let cached, fetchedAt = MetadataCache.readSimilarGames conn slug
                    let! items =
                        async {
                            match fetchedAt with
                            | Some t when now () - t <= staleAfter -> return cached
                            | Some _ ->
                                startBackground (async { do! refresh factory httpClient now slug appId |> Async.Ignore })
                                return cached
                            | None ->
                                let! fresh = refresh factory httpClient now slug appId
                                return fresh |> Option.defaultValue cached
                        }
                    return items |> List.map (toSimilarGame conn)
            with ex ->
                printfn "[similar-games] getSimilarGames failed for '%s': %s" slug ex.Message
                return []
        }

    let getSimilarGames
        (factory: unit -> SqliteConnection)
        (httpClient: HttpClient)
        (slug: string)
        : Async<SimilarGame list> =
        getSimilarGamesWith Async.Start factory httpClient (fun () -> System.DateTime.UtcNow) slug
