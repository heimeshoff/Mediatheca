namespace Mediatheca.Server

open System.Data
open Microsoft.Data.Sqlite
open Donald
open Thoth.Json.Net

module SeriesProjection =

    let private createTables (conn: SqliteConnection) : unit =
        conn
        |> Db.newCommand """
            CREATE TABLE IF NOT EXISTS series_list (
                slug TEXT PRIMARY KEY,
                name TEXT NOT NULL,
                year INTEGER NOT NULL,
                poster_ref TEXT,
                genres TEXT NOT NULL DEFAULT '[]',
                status TEXT NOT NULL DEFAULT 'Unknown',
                watched_episode_count INTEGER NOT NULL DEFAULT 0,
                abandoned INTEGER NOT NULL DEFAULT 0,
                in_focus INTEGER NOT NULL DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS series_detail (
                slug TEXT PRIMARY KEY,
                name TEXT NOT NULL,
                year INTEGER NOT NULL,
                genres TEXT NOT NULL DEFAULT '[]',
                poster_ref TEXT,
                backdrop_ref TEXT,
                tmdb_id INTEGER NOT NULL,
                status TEXT NOT NULL DEFAULT 'Unknown',
                personal_rating INTEGER,
                recommended_by TEXT NOT NULL DEFAULT '[]',
                want_to_watch_with TEXT NOT NULL DEFAULT '[]',
                abandoned INTEGER NOT NULL DEFAULT 0,
                in_focus INTEGER NOT NULL DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS series_season_cache (
                series_slug TEXT NOT NULL,
                season_number INTEGER NOT NULL,
                name TEXT NOT NULL DEFAULT '',
                overview TEXT NOT NULL DEFAULT '',
                poster_ref TEXT,
                air_date TEXT,
                episode_count INTEGER NOT NULL DEFAULT 0,
                source TEXT NOT NULL DEFAULT 'tmdb',
                PRIMARY KEY (series_slug, season_number)
            );

            CREATE TABLE IF NOT EXISTS series_episode_cache (
                series_slug TEXT NOT NULL,
                season_number INTEGER NOT NULL,
                episode_number INTEGER NOT NULL,
                name TEXT NOT NULL DEFAULT '',
                overview TEXT NOT NULL DEFAULT '',
                runtime INTEGER,
                air_date TEXT,
                still_ref TEXT,
                tmdb_rating REAL,
                source TEXT NOT NULL DEFAULT 'tmdb',
                PRIMARY KEY (series_slug, season_number, episode_number)
            );

            CREATE TABLE IF NOT EXISTS series_rewatch_sessions (
                rewatch_id TEXT NOT NULL,
                series_slug TEXT NOT NULL,
                name TEXT,
                is_default INTEGER NOT NULL DEFAULT 0,
                friends TEXT NOT NULL DEFAULT '[]',
                PRIMARY KEY (rewatch_id, series_slug)
            );

            CREATE TABLE IF NOT EXISTS series_episode_progress (
                series_slug TEXT NOT NULL,
                rewatch_id TEXT NOT NULL,
                season_number INTEGER NOT NULL,
                episode_number INTEGER NOT NULL,
                watched_date TEXT,
                PRIMARY KEY (series_slug, rewatch_id, season_number, episode_number)
            );
        """
        |> Db.exec

        // Migration: add in_focus column if not present (existing databases)
        try
            conn
            |> Db.newCommand "ALTER TABLE series_list ADD COLUMN in_focus INTEGER NOT NULL DEFAULT 0"
            |> Db.exec
        with _ -> () // Column already exists
        try
            conn
            |> Db.newCommand "ALTER TABLE series_detail ADD COLUMN in_focus INTEGER NOT NULL DEFAULT 0"
            |> Db.exec
        with _ -> () // Column already exists

        // Migration (integration-m4k7p): provenance column on season/episode rows.
        // TMDB writes leave the 'tmdb' default; the Jellyfin materialization pass
        // writes explicit 'jellyfin'. A later TMDB refresh's INSERT OR REPLACE omits
        // `source`, so SQLite resets it to the default — enrichment clears the
        // "metadata pending" flag for free, no second code path.
        try
            conn
            |> Db.newCommand "ALTER TABLE series_episode_cache ADD COLUMN source TEXT NOT NULL DEFAULT 'tmdb'"
            |> Db.exec
        with _ -> () // Column already exists
        try
            conn
            |> Db.newCommand "ALTER TABLE series_season_cache ADD COLUMN source TEXT NOT NULL DEFAULT 'tmdb'"
            |> Db.exec
        with _ -> () // Column already exists

        // Backstop for the duplicate-add race in Api.addSeriesToLibrary: enforce one row per
        // tmdb_id in the projection. Naturally partial — Series_removed_from_library deletes
        // the row, so removed series do not occupy the index. Wrapped in try because legacy
        // databases may still contain duplicates that pre-date this constraint.
        try
            conn
            |> Db.newCommand "CREATE UNIQUE INDEX IF NOT EXISTS idx_series_detail_tmdb_id ON series_detail(tmdb_id)"
            |> Db.exec
        with ex ->
            eprintfn "[SeriesProjection] Could not create UNIQUE index on series_detail.tmdb_id (likely duplicate rows present): %s" ex.Message

        // series-m7fdk: `series_next_up`'s (MetadataCache.fs) LEFT JOIN against
        // series_episode_progress can't use that table's PK — its PK is
        // (series_slug, rewatch_id, season_number, episode_number), but the
        // view joins on (series_slug, season_number, episode_number) only, to
        // find episodes unwatched across every rewatch session. Indexes are
        // invisible to `PRAGMA table_info`, so this doesn't show up in
        // ADR-0031's drift diff, and exists identically in the shadow
        // connection used there.
        conn
        |> Db.newCommand "CREATE INDEX IF NOT EXISTS idx_series_progress_slug_episode ON series_episode_progress (series_slug, season_number, episode_number)"
        |> Db.exec

    /// series-d5tpn: drops the externally-sourced projection columns now
    /// that nothing writes them (series-r2xhv) and nothing reads them
    /// (series-q8jwc) — drift reaches zero by removing the columns, never by
    /// an ignore-list on `Administration.diffTable` (ADR-0031's shadow-diff
    /// stays byte-for-byte). Each `ALTER TABLE ... DROP COLUMN` is its own
    /// `try/with`, idempotent the same way this file's `ADD COLUMN`
    /// migrations already are — a second run throws "no such column" and is
    /// swallowed.
    ///
    /// **Call-order is load-bearing**: must run strictly after
    /// `MetadataCache.seedFromProjections`, which reads these same columns
    /// (`overview`/`tmdb_rating`/`episode_runtime` off `series_detail`) to
    /// seed `series_metadata_cache` — see `Composition.buildApp`'s startup
    /// sequence, where this is called immediately after that seed. Dropping
    /// first would make the seed's `SELECT` fail outright on an existing
    /// database that hasn't been seeded yet.
    ///
    /// `status` and `backdrop_ref` are deliberately NOT dropped. `status`
    /// stays per the task's own text (the narrowed `Series_refreshed` still
    /// carries every real transition, ADR-0047). `backdrop_ref` is a
    /// deviation from the task's literal column list: ADR-0048 (`series-q8jwc`)
    /// already classified `BackdropRef` as an identity-card field driven by
    /// its own explicit event (`Series_backdrop_replaced`), never something a
    /// TMDB refresh keeps fresh — the same class as `PosterRef`, which the
    /// task never proposed dropping. Dropping it would break that event's
    /// handler and `getBySlug`'s direct read. See ADR-0051 for the full
    /// reasoning.
    let dropDeprecatedColumns (conn: SqliteConnection) : unit =
        for col in [ "tmdb_rating"; "season_count"; "episode_count"; "next_up_season"; "next_up_episode"; "next_up_title" ] do
            try
                conn |> Db.newCommand (sprintf "ALTER TABLE series_list DROP COLUMN %s" col) |> Db.exec
            with _ -> () // Column already dropped
        for col in [ "overview"; "tmdb_rating"; "episode_runtime"; "jellyfin_id" ] do
            try
                conn |> Db.newCommand (sprintf "ALTER TABLE series_detail DROP COLUMN %s" col) |> Db.exec
            with _ -> () // Column already dropped

    /// series-d5tpn: `series_season_cache`/`series_episode_cache` are NOT
    /// dropped here — series-m7fdk reclassified them `Cache` (owned by
    /// `MetadataCache.fs`, never checkpoint-tracked or drift-checked), so a
    /// `ProjectionHandler.Drop; Init; replay` cycle (`Projection.rebuildProjection`,
    /// the very mechanism the now-retired lossy-rebuild guard used to refuse
    /// to run for SeriesProjection) must never wipe them — that was
    /// precisely the data loss ADR-0049 existed to prevent. Dropping only the
    /// tables SeriesProjection actually owns (`tableRegistry`'s `Projected
    /// "SeriesProjection"` rows) is what makes a rebuild finally safe.
    let private dropTables (conn: SqliteConnection) : unit =
        conn
        |> Db.newCommand """
            DROP TABLE IF EXISTS series_list;
            DROP TABLE IF EXISTS series_detail;
            DROP TABLE IF EXISTS series_rewatch_sessions;
            DROP TABLE IF EXISTS series_episode_progress;
        """
        |> Db.exec

    /// series-q8jwc: only the watched-count half survives here — a pure
    /// aggregate over `series_episode_progress` (a Projected table), fully
    /// re-derivable from the event log. The next-up half moved to the
    /// `series_next_up` view (`MetadataCache.fs`, series-m7fdk): a
    /// `ProjectionHandler` may never read the cache tier (ADR-0045), and
    /// `series_episode_cache` is cache-classified now, so this function can no
    /// longer join against it to materialize `next_up_*` — the view computes
    /// the same answer at read time instead, structurally incapable of
    /// drifting from `recalculateProgress`'s own timing.
    let private recalculateProgress (conn: SqliteConnection) (slug: string) : unit =
        // Count distinct (season_number, episode_number) across ALL rewatch sessions
        let watchedCount =
            conn
            |> Db.newCommand """
                SELECT COUNT(*) as cnt FROM (
                    SELECT DISTINCT season_number, episode_number
                    FROM series_episode_progress
                    WHERE series_slug = @slug
                )
            """
            |> Db.setParams [ "slug", SqlType.String slug ]
            |> Db.querySingle (fun (rd: IDataReader) -> rd.ReadInt32 "cnt")
            |> Option.defaultValue 0

        conn
        |> Db.newCommand "UPDATE series_list SET watched_episode_count = @watched_count WHERE slug = @slug"
        |> Db.setParams [
            "slug", SqlType.String slug
            "watched_count", SqlType.Int32 watchedCount
        ]
        |> Db.exec

    let private handleEvent (conn: SqliteConnection) (event: EventStore.StoredEvent) : unit =
        if not (event.StreamId.StartsWith("Series-")) then ()
        else
            let slug = event.StreamId.Substring(7) // Remove "Series-" prefix
            match Series.Serialization.fromStoredEvent event with
            | None -> ()
            | Some seriesEvent ->
                match seriesEvent with
                | Series.Series_added_to_library data ->
                    // Backstop against the duplicate-add race: if some other slug already holds
                    // this tmdb_id in the read model, treat this event as a ghost and skip all
                    // table writes. The aggregate lookups in Api.addSeriesToLibrary should make
                    // this unreachable in practice.
                    let conflictingSlug =
                        conn
                        |> Db.newCommand "SELECT slug FROM series_detail WHERE tmdb_id = @tmdb_id AND slug <> @slug LIMIT 1"
                        |> Db.setParams [
                            "tmdb_id", SqlType.Int32 data.TmdbId
                            "slug", SqlType.String slug
                        ]
                        |> Db.querySingle (fun (rd: IDataReader) -> rd.ReadString "slug")
                    match conflictingSlug with
                    | Some other ->
                        eprintfn "[SeriesProjection] Skipping Series_added_to_library for '%s' — tmdb_id %d already held by '%s'" slug data.TmdbId other
                    | None ->
                        let genresJson = data.Genres |> List.map Encode.string |> Encode.list |> Encode.toString 0
                        // series-d5tpn: `data.TmdbRating`/`Overview`/`EpisodeRuntime`/
                        // season+episode counts are no longer written to the
                        // projection at all — they were the externally-sourced
                        // columns this task drops. `series-t3jkv` (backlog) is
                        // where a write path to `series_metadata_cache` gets wired;
                        // until then these fields of `data` simply go unused here.
                        conn
                        |> Db.newCommand """
                            INSERT OR REPLACE INTO series_list (slug, name, year, poster_ref, genres, status, watched_episode_count)
                            VALUES (@slug, @name, @year, @poster_ref, @genres, @status, 0)
                        """
                        |> Db.setParams [
                            "slug", SqlType.String slug
                            "name", SqlType.String data.Name
                            "year", SqlType.Int32 data.Year
                            "poster_ref", match data.PosterRef with Some r -> SqlType.String r | None -> SqlType.Null
                            "genres", SqlType.String genresJson
                            "status", SqlType.String data.Status
                        ]
                        |> Db.exec

                        conn
                        |> Db.newCommand """
                            INSERT OR REPLACE INTO series_detail (slug, name, year, genres, poster_ref, backdrop_ref, tmdb_id, status, recommended_by, want_to_watch_with)
                            VALUES (@slug, @name, @year, @genres, @poster_ref, @backdrop_ref, @tmdb_id, @status, '[]', '[]')
                        """
                        |> Db.setParams [
                            "slug", SqlType.String slug
                            "name", SqlType.String data.Name
                            "year", SqlType.Int32 data.Year
                            "genres", SqlType.String genresJson
                            "poster_ref", match data.PosterRef with Some r -> SqlType.String r | None -> SqlType.Null
                            "backdrop_ref", match data.BackdropRef with Some r -> SqlType.String r | None -> SqlType.Null
                            "tmdb_id", SqlType.Int32 data.TmdbId
                            "status", SqlType.String data.Status
                        ]
                        |> Db.exec

                        // Season/episode cache seeding moved to command time
                        // (series-r2xhv): `Api.addSeriesToLibraryImpl` calls
                        // `SeriesRefresh.upsertSeasonEpisodeCache` right after
                        // this event is appended, imperatively — never here.
                        // A cache write inside `handleEvent` would be a live
                        // write issued from a shadow replay (the ADR-0031
                        // drift detector reconstructs projections on a
                        // throwaway connection), which the cache-tier
                        // discipline (ADR-0043/ADR-0045) forbids.

                        // Create default rewatch session
                        conn
                        |> Db.newCommand """
                            INSERT OR REPLACE INTO series_rewatch_sessions (rewatch_id, series_slug, name, is_default, friends)
                            VALUES ('default', @series_slug, NULL, 1, '[]')
                        """
                        |> Db.setParams [ "series_slug", SqlType.String slug ]
                        |> Db.exec

                | Series.Series_removed_from_library ->
                    conn
                    |> Db.newCommand "DELETE FROM series_list WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.exec
                    conn
                    |> Db.newCommand "DELETE FROM series_detail WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.exec
                    // Season/episode cache cleanup moved to command time
                    // (series-r2xhv): `Api.removeSeries` deletes
                    // series_season_cache/series_episode_cache imperatively
                    // right after this event is appended, never here — see
                    // the matching note on the Series_added_to_library arm
                    // above for why a cache write/delete cannot live in
                    // `handleEvent`.
                    conn
                    |> Db.newCommand "DELETE FROM series_rewatch_sessions WHERE series_slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.exec
                    conn
                    |> Db.newCommand "DELETE FROM series_episode_progress WHERE series_slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.exec

                | Series.Series_categorized genres ->
                    let genresJson = genres |> List.map Encode.string |> Encode.list |> Encode.toString 0
                    conn
                    |> Db.newCommand "UPDATE series_list SET genres = @genres WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug; "genres", SqlType.String genresJson ]
                    |> Db.exec
                    conn
                    |> Db.newCommand "UPDATE series_detail SET genres = @genres WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug; "genres", SqlType.String genresJson ]
                    |> Db.exec

                | Series.Series_poster_replaced posterRef ->
                    conn
                    |> Db.newCommand "UPDATE series_list SET poster_ref = @poster_ref WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug; "poster_ref", SqlType.String posterRef ]
                    |> Db.exec
                    conn
                    |> Db.newCommand "UPDATE series_detail SET poster_ref = @poster_ref WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug; "poster_ref", SqlType.String posterRef ]
                    |> Db.exec

                | Series.Series_backdrop_replaced backdropRef ->
                    conn
                    |> Db.newCommand "UPDATE series_detail SET backdrop_ref = @backdrop_ref WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug; "backdrop_ref", SqlType.String backdropRef ]
                    |> Db.exec

                | Series.Series_recommended_by friendSlug ->
                    let currentJson =
                        conn
                        |> Db.newCommand "SELECT recommended_by FROM series_detail WHERE slug = @slug"
                        |> Db.setParams [ "slug", SqlType.String slug ]
                        |> Db.querySingle (fun (rd: IDataReader) -> rd.ReadString "recommended_by")
                        |> Option.defaultValue "[]"
                    let current =
                        Decode.fromString (Decode.list Decode.string) currentJson
                        |> Result.defaultValue []
                    let updated = current @ [ friendSlug ] |> List.distinct
                    let updatedJson = updated |> List.map Encode.string |> Encode.list |> Encode.toString 0
                    conn
                    |> Db.newCommand "UPDATE series_detail SET recommended_by = @recommended_by WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug; "recommended_by", SqlType.String updatedJson ]
                    |> Db.exec

                | Series.Series_recommendation_removed friendSlug ->
                    let currentJson =
                        conn
                        |> Db.newCommand "SELECT recommended_by FROM series_detail WHERE slug = @slug"
                        |> Db.setParams [ "slug", SqlType.String slug ]
                        |> Db.querySingle (fun (rd: IDataReader) -> rd.ReadString "recommended_by")
                        |> Option.defaultValue "[]"
                    let current =
                        Decode.fromString (Decode.list Decode.string) currentJson
                        |> Result.defaultValue []
                    let updated = current |> List.filter (fun s -> s <> friendSlug)
                    let updatedJson = updated |> List.map Encode.string |> Encode.list |> Encode.toString 0
                    conn
                    |> Db.newCommand "UPDATE series_detail SET recommended_by = @recommended_by WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug; "recommended_by", SqlType.String updatedJson ]
                    |> Db.exec

                | Series.Series_want_to_watch_with friendSlug ->
                    let currentJson =
                        conn
                        |> Db.newCommand "SELECT want_to_watch_with FROM series_detail WHERE slug = @slug"
                        |> Db.setParams [ "slug", SqlType.String slug ]
                        |> Db.querySingle (fun (rd: IDataReader) -> rd.ReadString "want_to_watch_with")
                        |> Option.defaultValue "[]"
                    let current =
                        Decode.fromString (Decode.list Decode.string) currentJson
                        |> Result.defaultValue []
                    let updated = current @ [ friendSlug ] |> List.distinct
                    let updatedJson = updated |> List.map Encode.string |> Encode.list |> Encode.toString 0
                    conn
                    |> Db.newCommand "UPDATE series_detail SET want_to_watch_with = @want_to_watch_with WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug; "want_to_watch_with", SqlType.String updatedJson ]
                    |> Db.exec

                | Series.Series_removed_want_to_watch_with friendSlug ->
                    let currentJson =
                        conn
                        |> Db.newCommand "SELECT want_to_watch_with FROM series_detail WHERE slug = @slug"
                        |> Db.setParams [ "slug", SqlType.String slug ]
                        |> Db.querySingle (fun (rd: IDataReader) -> rd.ReadString "want_to_watch_with")
                        |> Option.defaultValue "[]"
                    let current =
                        Decode.fromString (Decode.list Decode.string) currentJson
                        |> Result.defaultValue []
                    let updated = current |> List.filter (fun s -> s <> friendSlug)
                    let updatedJson = updated |> List.map Encode.string |> Encode.list |> Encode.toString 0
                    conn
                    |> Db.newCommand "UPDATE series_detail SET want_to_watch_with = @want_to_watch_with WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug; "want_to_watch_with", SqlType.String updatedJson ]
                    |> Db.exec

                | Series.Series_personal_rating_set rating ->
                    conn
                    |> Db.newCommand "UPDATE series_detail SET personal_rating = @personal_rating WHERE slug = @slug"
                    |> Db.setParams [
                        "slug", SqlType.String slug
                        "personal_rating", match rating with Some r -> SqlType.Int32 r | None -> SqlType.Null
                    ]
                    |> Db.exec

                | Series.Rewatch_session_created data ->
                    let friendsJson = data.FriendSlugs |> List.map Encode.string |> Encode.list |> Encode.toString 0
                    conn
                    |> Db.newCommand """
                        INSERT OR REPLACE INTO series_rewatch_sessions (rewatch_id, series_slug, name, is_default, friends)
                        VALUES (@rewatch_id, @series_slug, @name, 0, @friends)
                    """
                    |> Db.setParams [
                        "rewatch_id", SqlType.String data.RewatchId
                        "series_slug", SqlType.String slug
                        "name", match data.Name with Some n -> SqlType.String n | None -> SqlType.Null
                        "friends", SqlType.String friendsJson
                    ]
                    |> Db.exec

                | Series.Rewatch_session_removed rewatchId ->
                    conn
                    |> Db.newCommand "DELETE FROM series_rewatch_sessions WHERE rewatch_id = @rewatch_id AND series_slug = @slug"
                    |> Db.setParams [ "rewatch_id", SqlType.String rewatchId; "slug", SqlType.String slug ]
                    |> Db.exec
                    conn
                    |> Db.newCommand "DELETE FROM series_episode_progress WHERE rewatch_id = @rewatch_id AND series_slug = @slug"
                    |> Db.setParams [ "rewatch_id", SqlType.String rewatchId; "slug", SqlType.String slug ]
                    |> Db.exec

                | Series.Default_rewatch_session_changed newDefaultId ->
                    conn
                    |> Db.newCommand "UPDATE series_rewatch_sessions SET is_default = 0 WHERE series_slug = @slug AND is_default = 1"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.exec
                    conn
                    |> Db.newCommand "UPDATE series_rewatch_sessions SET is_default = 1 WHERE series_slug = @slug AND rewatch_id = @rewatch_id"
                    |> Db.setParams [ "slug", SqlType.String slug; "rewatch_id", SqlType.String newDefaultId ]
                    |> Db.exec

                | Series.Rewatch_session_friend_added data ->
                    let currentJson =
                        conn
                        |> Db.newCommand "SELECT friends FROM series_rewatch_sessions WHERE rewatch_id = @rewatch_id AND series_slug = @slug"
                        |> Db.setParams [ "rewatch_id", SqlType.String data.RewatchId; "slug", SqlType.String slug ]
                        |> Db.querySingle (fun (rd: IDataReader) -> rd.ReadString "friends")
                        |> Option.defaultValue "[]"
                    let current =
                        Decode.fromString (Decode.list Decode.string) currentJson
                        |> Result.defaultValue []
                    let updated = current @ [ data.FriendSlug ] |> List.distinct
                    let updatedJson = updated |> List.map Encode.string |> Encode.list |> Encode.toString 0
                    conn
                    |> Db.newCommand "UPDATE series_rewatch_sessions SET friends = @friends WHERE rewatch_id = @rewatch_id AND series_slug = @slug"
                    |> Db.setParams [
                        "rewatch_id", SqlType.String data.RewatchId
                        "slug", SqlType.String slug
                        "friends", SqlType.String updatedJson
                    ]
                    |> Db.exec

                | Series.Rewatch_session_friend_removed data ->
                    let currentJson =
                        conn
                        |> Db.newCommand "SELECT friends FROM series_rewatch_sessions WHERE rewatch_id = @rewatch_id AND series_slug = @slug"
                        |> Db.setParams [ "rewatch_id", SqlType.String data.RewatchId; "slug", SqlType.String slug ]
                        |> Db.querySingle (fun (rd: IDataReader) -> rd.ReadString "friends")
                        |> Option.defaultValue "[]"
                    let current =
                        Decode.fromString (Decode.list Decode.string) currentJson
                        |> Result.defaultValue []
                    let updated = current |> List.filter (fun s -> s <> data.FriendSlug)
                    let updatedJson = updated |> List.map Encode.string |> Encode.list |> Encode.toString 0
                    conn
                    |> Db.newCommand "UPDATE series_rewatch_sessions SET friends = @friends WHERE rewatch_id = @rewatch_id AND series_slug = @slug"
                    |> Db.setParams [
                        "rewatch_id", SqlType.String data.RewatchId
                        "slug", SqlType.String slug
                        "friends", SqlType.String updatedJson
                    ]
                    |> Db.exec

                | Series.Episode_watched data ->
                    conn
                    |> Db.newCommand """
                        INSERT OR REPLACE INTO series_episode_progress (series_slug, rewatch_id, season_number, episode_number, watched_date)
                        VALUES (@slug, @rewatch_id, @season_number, @episode_number, @watched_date)
                    """
                    |> Db.setParams [
                        "slug", SqlType.String slug
                        "rewatch_id", SqlType.String data.RewatchId
                        "season_number", SqlType.Int32 data.SeasonNumber
                        "episode_number", SqlType.Int32 data.EpisodeNumber
                        "watched_date", SqlType.String data.Date
                    ]
                    |> Db.exec
                    recalculateProgress conn slug

                | Series.Episode_unwatched data ->
                    conn
                    |> Db.newCommand """
                        DELETE FROM series_episode_progress
                        WHERE series_slug = @slug AND rewatch_id = @rewatch_id AND season_number = @season_number AND episode_number = @episode_number
                    """
                    |> Db.setParams [
                        "slug", SqlType.String slug
                        "rewatch_id", SqlType.String data.RewatchId
                        "season_number", SqlType.Int32 data.SeasonNumber
                        "episode_number", SqlType.Int32 data.EpisodeNumber
                    ]
                    |> Db.exec
                    recalculateProgress conn slug

                | Series.Season_marked_watched data ->
                    // Get all episodes in this season from series_episode_cache
                    let episodes =
                        conn
                        |> Db.newCommand "SELECT episode_number FROM series_episode_cache WHERE series_slug = @slug AND season_number = @season_number"
                        |> Db.setParams [ "slug", SqlType.String slug; "season_number", SqlType.Int32 data.SeasonNumber ]
                        |> Db.query (fun (rd: IDataReader) -> rd.ReadInt32 "episode_number")
                    for epNum in episodes do
                        conn
                        |> Db.newCommand """
                            INSERT OR REPLACE INTO series_episode_progress (series_slug, rewatch_id, season_number, episode_number, watched_date)
                            VALUES (@slug, @rewatch_id, @season_number, @episode_number, @watched_date)
                        """
                        |> Db.setParams [
                            "slug", SqlType.String slug
                            "rewatch_id", SqlType.String data.RewatchId
                            "season_number", SqlType.Int32 data.SeasonNumber
                            "episode_number", SqlType.Int32 epNum
                            "watched_date", SqlType.String data.Date
                        ]
                        |> Db.exec
                    recalculateProgress conn slug

                | Series.Episodes_watched_up_to data ->
                    for epNum in 1 .. data.EpisodeNumber do
                        conn
                        |> Db.newCommand """
                            INSERT OR REPLACE INTO series_episode_progress (series_slug, rewatch_id, season_number, episode_number, watched_date)
                            VALUES (@slug, @rewatch_id, @season_number, @episode_number, @watched_date)
                        """
                        |> Db.setParams [
                            "slug", SqlType.String slug
                            "rewatch_id", SqlType.String data.RewatchId
                            "season_number", SqlType.Int32 data.SeasonNumber
                            "episode_number", SqlType.Int32 epNum
                            "watched_date", SqlType.String data.Date
                        ]
                        |> Db.exec
                    recalculateProgress conn slug

                | Series.Season_marked_unwatched data ->
                    conn
                    |> Db.newCommand """
                        DELETE FROM series_episode_progress
                        WHERE series_slug = @slug AND rewatch_id = @rewatch_id AND season_number = @season_number
                    """
                    |> Db.setParams [
                        "slug", SqlType.String slug
                        "rewatch_id", SqlType.String data.RewatchId
                        "season_number", SqlType.Int32 data.SeasonNumber
                    ]
                    |> Db.exec
                    recalculateProgress conn slug

                | Series.Episode_watched_date_changed data ->
                    conn
                    |> Db.newCommand """
                        UPDATE series_episode_progress SET watched_date = @watched_date
                        WHERE series_slug = @slug AND rewatch_id = @rewatch_id
                          AND season_number = @season_number AND episode_number = @episode_number
                    """
                    |> Db.setParams [
                        "slug", SqlType.String slug
                        "rewatch_id", SqlType.String data.RewatchId
                        "season_number", SqlType.Int32 data.SeasonNumber
                        "episode_number", SqlType.Int32 data.EpisodeNumber
                        "watched_date", SqlType.String data.Date
                    ]
                    |> Db.exec

                | Series.Series_abandoned ->
                    conn
                    |> Db.newCommand "UPDATE series_detail SET abandoned = 1 WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.exec
                    conn
                    |> Db.newCommand "UPDATE series_list SET abandoned = 1 WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.exec

                | Series.Series_unabandoned ->
                    conn
                    |> Db.newCommand "UPDATE series_detail SET abandoned = 0 WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.exec
                    conn
                    |> Db.newCommand "UPDATE series_list SET abandoned = 0 WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.exec

                | Series.Series_in_focus_set ->
                    conn
                    |> Db.newCommand "UPDATE series_list SET in_focus = 1 WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.exec
                    conn
                    |> Db.newCommand "UPDATE series_detail SET in_focus = 1 WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.exec

                | Series.Series_in_focus_cleared ->
                    conn
                    |> Db.newCommand "UPDATE series_list SET in_focus = 0 WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.exec
                    conn
                    |> Db.newCommand "UPDATE series_detail SET in_focus = 0 WHERE slug = @slug"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.exec

                | Series.Series_refreshed data ->
                    // Narrowed (series-r2xhv): this event now only ever
                    // carries a real airing-status transition (both fields
                    // `Some`) or, for the 566 historical no-change refreshes,
                    // `None, None` — apply the transition to the two
                    // Projected columns that still hold status; a
                    // no-transition event applies nothing. Every other
                    // TMDB-fetched field (name/overview/episodes/...) is
                    // cache-only and never touches this handler.
                    match data.NewStatus with
                    | Some newStatus ->
                        conn
                        |> Db.newCommand "UPDATE series_list SET status = @status WHERE slug = @slug"
                        |> Db.setParams [ "slug", SqlType.String slug; "status", SqlType.String newStatus ]
                        |> Db.exec
                        conn
                        |> Db.newCommand "UPDATE series_detail SET status = @status WHERE slug = @slug"
                        |> Db.setParams [ "slug", SqlType.String slug; "status", SqlType.String newStatus ]
                        |> Db.exec
                    | None -> ()

    let handler: Projection.ProjectionHandler = {
        Name = "SeriesProjection"
        Handle = handleEvent
        Init = createTables
        Drop = dropTables
    }

    // Query functions

    /// Today's date as YYYY-MM-DD, used for comparing with TMDB air dates.
    /// TMDB air dates are date-only, no TZ — compute "today" in local time.
    let private todayLocal () : string =
        System.DateTime.Now.ToString("yyyy-MM-dd")

    /// Get the earliest future episode air_date for a series (YYYY-MM-DD),
    /// or None if no unaired episode is scheduled.
    let private getNextEpisodeAirDate (conn: SqliteConnection) (slug: string) : string option =
        let today = todayLocal()
        conn
        |> Db.newCommand """
            SELECT air_date FROM series_episode_cache
            WHERE series_slug = @slug AND air_date IS NOT NULL AND air_date >= @today
            ORDER BY air_date
            LIMIT 1
        """
        |> Db.setParams [ "slug", SqlType.String slug; "today", SqlType.String today ]
        |> Db.querySingle (fun (rd: IDataReader) -> rd.ReadString "air_date")

    /// Get the earliest future season air_date, excluding seasons that
    /// already have individual episode air dates (those are covered by
    /// getNextEpisodeAirDate).
    let private getNextSeasonAirDate (conn: SqliteConnection) (slug: string) : string option =
        let today = todayLocal()
        conn
        |> Db.newCommand """
            SELECT s.air_date
            FROM series_season_cache s
            WHERE s.series_slug = @slug
              AND s.air_date IS NOT NULL
              AND s.air_date >= @today
              AND NOT EXISTS (
                SELECT 1 FROM series_episode_cache e
                WHERE e.series_slug = s.series_slug
                  AND e.season_number = s.season_number
                  AND e.air_date IS NOT NULL
                  AND e.air_date >= @today
              )
            ORDER BY s.air_date
            LIMIT 1
        """
        |> Db.setParams [ "slug", SqlType.String slug; "today", SqlType.String today ]
        |> Db.querySingle (fun (rd: IDataReader) -> rd.ReadString "air_date")

    /// Combined earliest future air date (episode preferred, falls back to season).
    let private getNextAirDate (conn: SqliteConnection) (slug: string) : string option =
        match getNextEpisodeAirDate conn slug with
        | Some d -> Some d
        | None -> getNextSeasonAirDate conn slug

    let private parseStatus (s: string) : Mediatheca.Shared.SeriesStatus =
        match s with
        | "Returning" -> Mediatheca.Shared.Returning
        | "Ended" -> Mediatheca.Shared.Ended
        | "Canceled" -> Mediatheca.Shared.Canceled
        | "InProduction" -> Mediatheca.Shared.InProduction
        | "Planned" -> Mediatheca.Shared.Planned
        | _ -> Mediatheca.Shared.UnknownStatus

    let private resolveFriendRefs (conn: SqliteConnection) (slugs: string list) : Mediatheca.Shared.FriendRef list =
        if List.isEmpty slugs then []
        else
            let friendMap =
                conn
                |> Db.newCommand "SELECT slug, name, image_ref FROM friend_list"
                |> Db.query (fun (rd: IDataReader) ->
                    rd.ReadString "slug",
                    (rd.ReadString "name",
                     if rd.IsDBNull(rd.GetOrdinal("image_ref")) then None
                     else Some (rd.ReadString "image_ref")))
                |> Map.ofList
            slugs |> List.map (fun s ->
                let name, imageRef =
                    friendMap |> Map.tryFind s |> Option.defaultValue (s, None)
                { Mediatheca.Shared.FriendRef.Slug = s
                  Name = name
                  ImageRef = imageRef })

    /// series-q8jwc: reads the identity card (name/year/poster/genres/status)
    /// straight off `series_list`, and composes the TMDB-sourced rating and
    /// the derived season/episode/next-up figures via a `LEFT JOIN` against
    /// `series_metadata_cache` and the two `series_next_up`/
    /// `series_episode_counts` views (`MetadataCache.fs`) — one statement,
    /// same as before the cutover. A cache miss (no row in
    /// `series_metadata_cache`, or a series with nothing in
    /// `series_episode_cache` yet) degrades gracefully: `TmdbRating = None`,
    /// `SeasonCount`/`EpisodeCount = 0`, `NextUp = None` — never a synchronous
    /// fetch on the read path.
    let getAll (conn: SqliteConnection) : Mediatheca.Shared.SeriesListItem list =
        conn
        |> Db.newCommand """
            SELECT sl.slug, sl.name, sl.year, sl.poster_ref, sl.genres, sl.status, sl.watched_episode_count, sl.abandoned, sl.in_focus,
                   c.tmdb_rating AS c_tmdb_rating,
                   ec.season_count AS ec_season_count, ec.episode_count AS ec_episode_count,
                   nu.season_number AS nu_season, nu.episode_number AS nu_episode, nu.name AS nu_title
            FROM series_list sl
            LEFT JOIN series_metadata_cache c ON c.series_slug = sl.slug
            LEFT JOIN series_episode_counts ec ON ec.series_slug = sl.slug
            LEFT JOIN series_next_up nu ON nu.series_slug = sl.slug
            ORDER BY sl.name
        """
        |> Db.query (fun (rd: IDataReader) ->
            let genresJson = rd.ReadString "genres"
            let genres =
                Decode.fromString (Decode.list Decode.string) genresJson
                |> Result.defaultValue []
            let nextUp =
                if rd.IsDBNull(rd.GetOrdinal("nu_season")) then None
                else
                    Some {
                        Mediatheca.Shared.NextUpDto.SeasonNumber = rd.ReadInt32 "nu_season"
                        Mediatheca.Shared.NextUpDto.EpisodeNumber = rd.ReadInt32 "nu_episode"
                        Mediatheca.Shared.NextUpDto.EpisodeName = rd.ReadString "nu_title"
                    }
            let slug = rd.ReadString "slug"
            { Mediatheca.Shared.SeriesListItem.Slug = slug
              Name = rd.ReadString "name"
              Year = rd.ReadInt32 "year"
              PosterRef =
                if rd.IsDBNull(rd.GetOrdinal("poster_ref")) then None
                else Some (rd.ReadString "poster_ref")
              Genres = genres
              TmdbRating =
                if rd.IsDBNull(rd.GetOrdinal("c_tmdb_rating")) then None
                else Some (rd.ReadDouble "c_tmdb_rating")
              Status = parseStatus (rd.ReadString "status")
              SeasonCount =
                if rd.IsDBNull(rd.GetOrdinal("ec_season_count")) then 0
                else rd.ReadInt32 "ec_season_count"
              EpisodeCount =
                if rd.IsDBNull(rd.GetOrdinal("ec_episode_count")) then 0
                else rd.ReadInt32 "ec_episode_count"
              WatchedEpisodeCount = rd.ReadInt32 "watched_episode_count"
              NextUp = nextUp
              IsAbandoned = rd.ReadInt32 "abandoned" = 1
              InFocus = rd.ReadInt32 "in_focus" <> 0
              NextAirDate = getNextAirDate conn slug }
        )

    /// series-q8jwc: `Overview`/`TmdbRating`/`EpisodeRuntime` are TMDB-sourced
    /// fields that a refresh no longer keeps fresh on `series_detail`
    /// (series-r2xhv/ADR-0047) — reading them straight off that table would
    /// silently serve whatever was frozen there at add time. They're composed
    /// here via a `LEFT JOIN` against `series_metadata_cache`
    /// (`MetadataCache.fs`) instead; a cache miss degrades to `""`/`None`/
    /// `None` rather than a synchronous TMDB fetch. `Name`/`Year`/`PosterRef`/
    /// `BackdropRef`/`Genres` stay identity-card fields straight off
    /// `series_detail` — each is driven by its own explicit event
    /// (`Series_added_to_library`, `Series_poster_replaced`,
    /// `Series_backdrop_replaced`, `Series_categorized`), not a TMDB refresh.
    let getBySlug (conn: SqliteConnection) (slug: string) (rewatchId: string option) : Mediatheca.Shared.SeriesDetail option =
        conn
        |> Db.newCommand """
            SELECT sd.slug, sd.name, sd.year, sd.genres, sd.poster_ref, sd.backdrop_ref, sd.tmdb_id, sd.status,
                   sd.personal_rating, sd.recommended_by, sd.want_to_watch_with, sd.abandoned, sd.in_focus,
                   c.overview AS c_overview, c.tmdb_rating AS c_tmdb_rating, c.episode_runtime AS c_episode_runtime
            FROM series_detail sd
            LEFT JOIN series_metadata_cache c ON c.series_slug = sd.slug
            WHERE sd.slug = @slug
        """
        |> Db.setParams [ "slug", SqlType.String slug ]
        |> Db.querySingle (fun (rd: IDataReader) ->
            let genresJson = rd.ReadString "genres"
            let genres =
                Decode.fromString (Decode.list Decode.string) genresJson
                |> Result.defaultValue []
            let recommendedByJson = rd.ReadString "recommended_by"
            let recommendedBySlugs =
                Decode.fromString (Decode.list Decode.string) recommendedByJson
                |> Result.defaultValue []
            let wantToWatchWithJson = rd.ReadString "want_to_watch_with"
            let wantToWatchWithSlugs =
                Decode.fromString (Decode.list Decode.string) wantToWatchWithJson
                |> Result.defaultValue []

            // Determine which rewatch session to show progress for
            let activeRewatchId =
                match rewatchId with
                | Some id -> id
                | None ->
                    conn
                    |> Db.newCommand "SELECT rewatch_id FROM series_rewatch_sessions WHERE series_slug = @slug AND is_default = 1"
                    |> Db.setParams [ "slug", SqlType.String slug ]
                    |> Db.querySingle (fun (rd2: IDataReader) -> rd2.ReadString "rewatch_id")
                    |> Option.defaultValue "default"

            // Get all watched episodes across ALL sessions for overall counts
            let overallWatched =
                conn
                |> Db.newCommand """
                    SELECT DISTINCT season_number, episode_number
                    FROM series_episode_progress
                    WHERE series_slug = @slug
                """
                |> Db.setParams [ "slug", SqlType.String slug ]
                |> Db.query (fun (rd2: IDataReader) ->
                    rd2.ReadInt32 "season_number", rd2.ReadInt32 "episode_number"
                )
                |> Set.ofList

            // Get seasons
            let seasons =
                conn
                |> Db.newCommand "SELECT series_slug, season_number, name, overview, poster_ref, air_date, episode_count FROM series_season_cache WHERE series_slug = @slug ORDER BY season_number"
                |> Db.setParams [ "slug", SqlType.String slug ]
                |> Db.query (fun (rd2: IDataReader) ->
                    let seasonNumber = rd2.ReadInt32 "season_number"
                    // Get episodes for this season. `series-q8jwc`: watched
                    // state for the active rewatch session is composed via a
                    // direct `LEFT JOIN` against `series_episode_progress`
                    // (scoped to `@rewatch_id`) rather than a precomputed
                    // whole-series Map — same per-season query count as
                    // before (the existing per-season N+1 here is neither
                    // improved nor worsened by this task).
                    let episodes =
                        conn
                        |> Db.newCommand """
                            SELECT e.episode_number, e.name, e.overview, e.runtime, e.air_date, e.still_ref, e.tmdb_rating, e.source,
                                   p.season_number AS progress_marker, p.watched_date
                            FROM series_episode_cache e
                            LEFT JOIN series_episode_progress p
                                ON p.series_slug = e.series_slug AND p.rewatch_id = @rewatch_id
                               AND p.season_number = e.season_number AND p.episode_number = e.episode_number
                            WHERE e.series_slug = @slug AND e.season_number = @season_number
                            ORDER BY e.episode_number
                        """
                        |> Db.setParams [
                            "slug", SqlType.String slug
                            "season_number", SqlType.Int32 seasonNumber
                            "rewatch_id", SqlType.String activeRewatchId
                        ]
                        |> Db.query (fun (rd3: IDataReader) ->
                            let epNum = rd3.ReadInt32 "episode_number"
                            let isWatched = not (rd3.IsDBNull(rd3.GetOrdinal("progress_marker")))
                            let watchedDate =
                                if rd3.IsDBNull(rd3.GetOrdinal("watched_date")) then None
                                else Some (rd3.ReadString "watched_date")
                            { Mediatheca.Shared.EpisodeDto.EpisodeNumber = epNum
                              Mediatheca.Shared.EpisodeDto.Name = rd3.ReadString "name"
                              Mediatheca.Shared.EpisodeDto.Overview = rd3.ReadString "overview"
                              Mediatheca.Shared.EpisodeDto.Runtime =
                                if rd3.IsDBNull(rd3.GetOrdinal("runtime")) then None
                                else Some (rd3.ReadInt32 "runtime")
                              Mediatheca.Shared.EpisodeDto.AirDate =
                                if rd3.IsDBNull(rd3.GetOrdinal("air_date")) then None
                                else Some (rd3.ReadString "air_date")
                              Mediatheca.Shared.EpisodeDto.StillRef =
                                if rd3.IsDBNull(rd3.GetOrdinal("still_ref")) then None
                                else Some (rd3.ReadString "still_ref")
                              Mediatheca.Shared.EpisodeDto.TmdbRating =
                                if rd3.IsDBNull(rd3.GetOrdinal("tmdb_rating")) then None
                                else Some (rd3.ReadDouble "tmdb_rating")
                              Mediatheca.Shared.EpisodeDto.IsWatched = isWatched
                              Mediatheca.Shared.EpisodeDto.WatchedDate = watchedDate
                              Mediatheca.Shared.EpisodeDto.MetadataPending = (rd3.ReadString "source" = "jellyfin") }
                        )
                    let watchedCount =
                        episodes |> List.filter (fun e -> e.IsWatched) |> List.length
                    let overallWatchedCount =
                        episodes |> List.filter (fun e -> overallWatched |> Set.contains (seasonNumber, e.EpisodeNumber)) |> List.length
                    { Mediatheca.Shared.SeasonDto.SeasonNumber = seasonNumber
                      Mediatheca.Shared.SeasonDto.Name = rd2.ReadString "name"
                      Mediatheca.Shared.SeasonDto.Overview = rd2.ReadString "overview"
                      Mediatheca.Shared.SeasonDto.PosterRef =
                        if rd2.IsDBNull(rd2.GetOrdinal("poster_ref")) then None
                        else Some (rd2.ReadString "poster_ref")
                      Mediatheca.Shared.SeasonDto.AirDate =
                        if rd2.IsDBNull(rd2.GetOrdinal("air_date")) then None
                        else Some (rd2.ReadString "air_date")
                      Mediatheca.Shared.SeasonDto.Episodes = episodes
                      Mediatheca.Shared.SeasonDto.WatchedCount = watchedCount
                      Mediatheca.Shared.SeasonDto.OverallWatchedCount = overallWatchedCount }
                )

            let totalEpisodes = seasons |> List.sumBy (fun s -> s.Episodes.Length)

            // Ensure default rewatch session exists (repairs legacy data)
            let hasDefault =
                conn
                |> Db.newCommand "SELECT COUNT(*) as cnt FROM series_rewatch_sessions WHERE series_slug = @slug AND is_default = 1"
                |> Db.setParams [ "slug", SqlType.String slug ]
                |> Db.querySingle (fun (rd2: IDataReader) -> rd2.ReadInt32 "cnt")
                |> Option.defaultValue 0
            if hasDefault = 0 then
                conn
                |> Db.newCommand """
                    INSERT OR REPLACE INTO series_rewatch_sessions (rewatch_id, series_slug, name, is_default, friends)
                    VALUES ('default', @series_slug, NULL, 1, '[]')
                """
                |> Db.setParams [ "series_slug", SqlType.String slug ]
                |> Db.exec

            // Get rewatch sessions
            let rewatchSessions =
                conn
                |> Db.newCommand "SELECT rewatch_id, series_slug, name, is_default, friends FROM series_rewatch_sessions WHERE series_slug = @slug ORDER BY is_default DESC, rewatch_id"
                |> Db.setParams [ "slug", SqlType.String slug ]
                |> Db.query (fun (rd2: IDataReader) ->
                    let rewatchId = rd2.ReadString "rewatch_id"
                    let friendsJson = rd2.ReadString "friends"
                    let friendSlugs =
                        Decode.fromString (Decode.list Decode.string) friendsJson
                        |> Result.defaultValue []
                    let watchedCount =
                        conn
                        |> Db.newCommand "SELECT COUNT(*) as cnt FROM series_episode_progress WHERE series_slug = @slug AND rewatch_id = @rewatch_id"
                        |> Db.setParams [ "slug", SqlType.String slug; "rewatch_id", SqlType.String rewatchId ]
                        |> Db.querySingle (fun (rd3: IDataReader) -> rd3.ReadInt32 "cnt")
                        |> Option.defaultValue 0
                    let completionPct =
                        if totalEpisodes = 0 then 0.0
                        else float watchedCount / float totalEpisodes * 100.0
                    { Mediatheca.Shared.RewatchSessionDto.RewatchId = rewatchId
                      Mediatheca.Shared.RewatchSessionDto.Name =
                        if rd2.IsDBNull(rd2.GetOrdinal("name")) then None
                        else Some (rd2.ReadString "name")
                      Mediatheca.Shared.RewatchSessionDto.IsDefault = rd2.ReadInt32 "is_default" = 1
                      Mediatheca.Shared.RewatchSessionDto.Friends = resolveFriendRefs conn friendSlugs
                      Mediatheca.Shared.RewatchSessionDto.WatchedCount = watchedCount
                      Mediatheca.Shared.RewatchSessionDto.TotalEpisodes = totalEpisodes
                      Mediatheca.Shared.RewatchSessionDto.CompletionPercentage = completionPct }
                )

            let streamId = Series.streamId slug
            let cast = CastStore.getSeriesCast conn streamId
            { Mediatheca.Shared.SeriesDetail.Slug = rd.ReadString "slug"
              Name = rd.ReadString "name"
              Year = rd.ReadInt32 "year"
              Overview =
                if rd.IsDBNull(rd.GetOrdinal("c_overview")) then ""
                else rd.ReadString "c_overview"
              Genres = genres
              Status = parseStatus (rd.ReadString "status")
              PosterRef =
                if rd.IsDBNull(rd.GetOrdinal("poster_ref")) then None
                else Some (rd.ReadString "poster_ref")
              BackdropRef =
                if rd.IsDBNull(rd.GetOrdinal("backdrop_ref")) then None
                else Some (rd.ReadString "backdrop_ref")
              TmdbId = rd.ReadInt32 "tmdb_id"
              TmdbRating =
                if rd.IsDBNull(rd.GetOrdinal("c_tmdb_rating")) then None
                else Some (rd.ReadDouble "c_tmdb_rating")
              EpisodeRuntime =
                if rd.IsDBNull(rd.GetOrdinal("c_episode_runtime")) then None
                else Some (rd.ReadInt32 "c_episode_runtime")
              PersonalRating =
                if rd.IsDBNull(rd.GetOrdinal("personal_rating")) then None
                else Some (rd.ReadInt32 "personal_rating")
              IsAbandoned = rd.ReadInt32 "abandoned" = 1
              InFocus = rd.ReadInt32 "in_focus" <> 0
              Cast = cast
              RecommendedBy = resolveFriendRefs conn recommendedBySlugs
              WantToWatchWith = resolveFriendRefs conn wantToWatchWithSlugs
              Seasons = seasons
              RewatchSessions = rewatchSessions
              NextEpisodeAirDate = getNextEpisodeAirDate conn slug
              NextSeasonAirDate = getNextSeasonAirDate conn slug
              JellyfinId = JellyfinStore.getSeriesJellyfinId conn slug
              // curation-h98ve (ADR-0080): re-derived fresh from notes_blocks
              // on every read, never cached (ADR-0043).
              HasNotesContent = NotesProjection.getForOwner conn Mediatheca.Shared.MediaType.Series slug |> Mediatheca.Shared.JournalBlock.hasContent }
        )

    /// series-q8jwc: `EpisodeCount`/`NextUp` composed via the
    /// `series_episode_counts`/`series_next_up` views (`MetadataCache.fs`) —
    /// no `TmdbRating` field on this DTO, so no `series_metadata_cache` join
    /// is needed here.
    let getRecentSeries (conn: SqliteConnection) (count: int) : Mediatheca.Shared.RecentSeriesItem list =
        conn
        |> Db.newCommand """
            SELECT sl.slug, sl.name, sl.year, sl.poster_ref, sl.watched_episode_count,
                   ec.episode_count AS ec_episode_count,
                   nu.season_number AS nu_season, nu.episode_number AS nu_episode, nu.name AS nu_title
            FROM series_list sl
            LEFT JOIN series_episode_counts ec ON ec.series_slug = sl.slug
            LEFT JOIN series_next_up nu ON nu.series_slug = sl.slug
            ORDER BY sl.rowid DESC LIMIT @count
        """
        |> Db.setParams [ "count", SqlType.Int32 count ]
        |> Db.query (fun (rd: IDataReader) ->
            let nextUp =
                if rd.IsDBNull(rd.GetOrdinal("nu_season")) then None
                else
                    Some {
                        Mediatheca.Shared.NextUpDto.SeasonNumber = rd.ReadInt32 "nu_season"
                        Mediatheca.Shared.NextUpDto.EpisodeNumber = rd.ReadInt32 "nu_episode"
                        Mediatheca.Shared.NextUpDto.EpisodeName = rd.ReadString "nu_title"
                    }
            { Mediatheca.Shared.RecentSeriesItem.Slug = rd.ReadString "slug"
              Name = rd.ReadString "name"
              Year = rd.ReadInt32 "year"
              PosterRef =
                if rd.IsDBNull(rd.GetOrdinal("poster_ref")) then None
                else Some (rd.ReadString "poster_ref")
              NextUp = nextUp
              WatchedEpisodeCount = rd.ReadInt32 "watched_episode_count"
              EpisodeCount =
                if rd.IsDBNull(rd.GetOrdinal("ec_episode_count")) then 0
                else rd.ReadInt32 "ec_episode_count" }
        )

    let getSeriesRecommendedByFriend (conn: SqliteConnection) (friendSlug: string) : Mediatheca.Shared.FriendMediaItem list =
        let pattern = sprintf "%%\"%s\"%%" friendSlug
        conn
        |> Db.newCommand "SELECT slug, name, year, poster_ref FROM series_detail WHERE recommended_by LIKE @pattern ORDER BY name"
        |> Db.setParams [ "pattern", SqlType.String pattern ]
        |> Db.query (fun (rd: IDataReader) ->
            { Mediatheca.Shared.FriendMediaItem.Slug = rd.ReadString "slug"
              Name = rd.ReadString "name"
              Year = rd.ReadInt32 "year"
              PosterRef =
                if rd.IsDBNull(rd.GetOrdinal("poster_ref")) then None
                else Some (rd.ReadString "poster_ref")
              MediaType = Mediatheca.Shared.Series }
        )

    let getSeriesWantToWatchWithFriend (conn: SqliteConnection) (friendSlug: string) : Mediatheca.Shared.FriendMediaItem list =
        let pattern = sprintf "%%\"%s\"%%" friendSlug
        conn
        |> Db.newCommand "SELECT slug, name, year, poster_ref FROM series_detail WHERE want_to_watch_with LIKE @pattern ORDER BY name"
        |> Db.setParams [ "pattern", SqlType.String pattern ]
        |> Db.query (fun (rd: IDataReader) ->
            { Mediatheca.Shared.FriendMediaItem.Slug = rd.ReadString "slug"
              Name = rd.ReadString "name"
              Year = rd.ReadInt32 "year"
              PosterRef =
                if rd.IsDBNull(rd.GetOrdinal("poster_ref")) then None
                else Some (rd.ReadString "poster_ref")
              MediaType = Mediatheca.Shared.Series }
        )

    let getSeriesWatchedWithFriend (conn: SqliteConnection) (friendSlug: string) : Mediatheca.Shared.FriendWatchedItem list =
        let pattern = sprintf "%%\"%s\"%%" friendSlug
        conn
        |> Db.newCommand """
            SELECT d.slug, d.name, d.year, d.poster_ref, MAX(p.watched_date) as last_watched
            FROM series_rewatch_sessions rs
            JOIN series_episode_progress p ON p.series_slug = rs.series_slug AND p.rewatch_id = rs.rewatch_id
            JOIN series_detail d ON d.slug = rs.series_slug
            WHERE rs.friends LIKE @pattern
            GROUP BY d.slug
            ORDER BY d.name
        """
        |> Db.setParams [ "pattern", SqlType.String pattern ]
        |> Db.query (fun (rd: IDataReader) ->
            let lastWatched =
                if rd.IsDBNull(rd.GetOrdinal("last_watched")) then []
                else [ rd.ReadString "last_watched" ]
            { Mediatheca.Shared.FriendWatchedItem.Slug = rd.ReadString "slug"
              Name = rd.ReadString "name"
              Year = rd.ReadInt32 "year"
              PosterRef =
                if rd.IsDBNull(rd.GetOrdinal("poster_ref")) then None
                else Some (rd.ReadString "poster_ref")
              Dates = lastWatched
              MediaType = Mediatheca.Shared.Series }
        )

    let getWatchedEpisodesForSession (conn: SqliteConnection) (slug: string) (rewatchId: string) : Set<int * int> =
        conn
        |> Db.newCommand "SELECT season_number, episode_number FROM series_episode_progress WHERE series_slug = @slug AND rewatch_id = @rewatch_id"
        |> Db.setParams [ "slug", SqlType.String slug; "rewatch_id", SqlType.String rewatchId ]
        |> Db.query (fun (rd: IDataReader) ->
            rd.ReadInt32 "season_number", rd.ReadInt32 "episode_number"
        )
        |> Set.ofList

    let getDefaultRewatchId (conn: SqliteConnection) (slug: string) : string =
        conn
        |> Db.newCommand "SELECT rewatch_id FROM series_rewatch_sessions WHERE series_slug = @slug AND is_default = 1"
        |> Db.setParams [ "slug", SqlType.String slug ]
        |> Db.querySingle (fun (rd: IDataReader) -> rd.ReadString "rewatch_id")
        |> Option.defaultValue "default"

    // Jellyfin materialization (integration-m4k7p) -----------------------------
    // Projection-level supplement: when Jellyfin holds a season/episode TMDB has
    // not yet published, fill the gap from Jellyfin data and tag it source='jellyfin'.
    // TMDB stays authoritative — its INSERT OR REPLACE later resets `source` to the
    // 'tmdb' default and enriches in place (see SeriesRefresh.applyToProjection).

    /// (season, episode) keys currently in the projection for a series.
    let getExistingEpisodeKeys (conn: SqliteConnection) (slug: string) : Set<int * int> =
        conn
        |> Db.newCommand "SELECT season_number, episode_number FROM series_episode_cache WHERE series_slug = @slug"
        |> Db.setParams [ "slug", SqlType.String slug ]
        |> Db.query (fun (rd: IDataReader) -> rd.ReadInt32 "season_number", rd.ReadInt32 "episode_number")
        |> Set.ofList

    /// Season numbers currently in the projection for a series.
    let getExistingSeasonNumbers (conn: SqliteConnection) (slug: string) : Set<int> =
        conn
        |> Db.newCommand "SELECT season_number FROM series_season_cache WHERE series_slug = @slug"
        |> Db.setParams [ "slug", SqlType.String slug ]
        |> Db.query (fun (rd: IDataReader) -> rd.ReadInt32 "season_number")
        |> Set.ofList

    /// (season, episode) keys for Jellyfin-materialized rows still missing a still
    /// (integration-q7wv3, the backfill gap: `integration-007`'s materialize-time
    /// fetch never reaches a row that already existed before that fetch was wired
    /// up). Scoped to `source = 'jellyfin'` — a TMDB-sourced NULL still stays
    /// TMDB's own problem, not the Jellyfin adapter's.
    let getJellyfinEpisodesMissingStill (conn: SqliteConnection) (slug: string) : Set<int * int> =
        conn
        |> Db.newCommand
            "SELECT season_number, episode_number FROM series_episode_cache
             WHERE series_slug = @slug AND source = 'jellyfin' AND still_ref IS NULL"
        |> Db.setParams [ "slug", SqlType.String slug ]
        |> Db.query (fun (rd: IDataReader) -> rd.ReadInt32 "season_number", rd.ReadInt32 "episode_number")
        |> Set.ofList

    /// Insert a synthetic, number-only season row sourced from Jellyfin. INSERT OR
    /// IGNORE so a real TMDB season is never clobbered. Without this row the detail
    /// read (which iterates series_season_cache) would orphan the episode.
    let materializeSeason (conn: SqliteConnection) (slug: string) (seasonNumber: int) : unit =
        conn
        |> Db.newCommand """
            INSERT OR IGNORE INTO series_season_cache (series_slug, season_number, name, overview, poster_ref, air_date, episode_count, source)
            VALUES (@series_slug, @season_number, @name, '', NULL, NULL, 0, 'jellyfin')
        """
        |> Db.setParams [
            "series_slug", SqlType.String slug
            "season_number", SqlType.Int32 seasonNumber
            "name", SqlType.String (sprintf "Season %d" seasonNumber)
        ]
        |> Db.exec

    /// Insert an episode row sourced from Jellyfin. INSERT OR IGNORE so a TMDB row
    /// (the authoritative source) is never overwritten by Jellyfin data.
    let materializeEpisode (conn: SqliteConnection) (slug: string) (ep: JellyfinImport.MaterializedEpisode) : unit =
        conn
        |> Db.newCommand """
            INSERT OR IGNORE INTO series_episode_cache (series_slug, season_number, episode_number, name, overview, runtime, air_date, still_ref, tmdb_rating, source)
            VALUES (@series_slug, @season_number, @episode_number, @name, @overview, @runtime, @air_date, @still_ref, NULL, 'jellyfin')
        """
        |> Db.setParams [
            "series_slug", SqlType.String slug
            "season_number", SqlType.Int32 ep.SeasonNumber
            "episode_number", SqlType.Int32 ep.EpisodeNumber
            "name", SqlType.String ep.Name
            "overview", SqlType.String ep.Overview
            "runtime", (match ep.Runtime with Some r -> SqlType.Int32 r | None -> SqlType.Null)
            "air_date", (match ep.AirDate with Some d -> SqlType.String d | None -> SqlType.Null)
            "still_ref", (match ep.StillRef with Some r -> SqlType.String r | None -> SqlType.Null)
        ]
        |> Db.exec

    /// Fill in a still_ref that materialization left NULL on a Jellyfin-sourced row
    /// (integration-q7wv3). `INSERT OR IGNORE` cannot touch an already-existing row,
    /// so this is the missing UPDATE path a backfill needs. `source = 'jellyfin' AND
    /// still_ref IS NULL` is repeated in the WHERE clause, not only relied on at
    /// candidate-selection time (`getJellyfinEpisodesMissingStill`): a TMDB refresh
    /// landing between that SELECT and this UPDATE resets `source` to `'tmdb'` (via
    /// `SeriesRefresh`'s `INSERT OR REPLACE`, which omits the `source` column), so
    /// the WHERE clause re-check makes this UPDATE a no-op in that race instead of
    /// clobbering a row TMDB has since enriched.
    let backfillEpisodeStill (conn: SqliteConnection) (slug: string) (season: int) (episode: int) (stillRef: string) : unit =
        conn
        |> Db.newCommand
            "UPDATE series_episode_cache SET still_ref = @still_ref
             WHERE series_slug = @slug AND season_number = @season AND episode_number = @episode
               AND source = 'jellyfin' AND still_ref IS NULL"
        |> Db.setParams [
            "still_ref", SqlType.String stillRef
            "slug", SqlType.String slug
            "season", SqlType.Int32 season
            "episode", SqlType.Int32 episode
        ]
        |> Db.exec

    // Dashboard queries

    /// series-q8jwc: `next_up_season/episode/title` and `episode_count`
    /// retarget from `series_list`'s (soon-to-be-dropped, series-d5tpn)
    /// materialized columns to the `series_next_up`/`series_episode_counts`
    /// views (`MetadataCache.fs`). The existing `ep`/`jej` joins retarget
    /// their `ON` clause from `sl.next_up_season/episode` to
    /// `nu.season_number/episode_number` — still one statement, no extra
    /// round trip.
    ///
    /// series-ww1rb: `CurrentSeasonNumber`/`CurrentSeasonWatched`/
    /// `SeasonsTouched` compose from `series_episode_cache` (structure —
    /// both the season list and the current season's episode list are
    /// derived from its distinct season/episode numbers) against
    /// `series_episode_progress` (watch state, DISTINCT across ALL rewatch
    /// sessions — same rule `recalculateProgress` uses). Per ADR-0048 this
    /// stays inside this function, not `Api.fs`. The dashboard only ever
    /// fetches ~5-6 series, so this is TWO grouped queries over the whole
    /// slug set gathered from the main SELECT below — not a per-series round
    /// trip.
    let getDashboardSeriesNextUp (conn: SqliteConnection) (limit: int option) : Mediatheca.Shared.DashboardSeriesNextUp list =
        let limitClause =
            match limit with
            | Some n -> sprintf "LIMIT %d" n
            | None -> ""
        let rows : Mediatheca.Shared.DashboardSeriesNextUp list =
            conn
            |> Db.newCommand (sprintf """
                SELECT sl.slug, sl.name, sl.poster_ref,
                       nu.season_number AS nu_season, nu.episode_number AS nu_episode, nu.name AS nu_title,
                       sl.in_focus, sl.abandoned, sl.watched_episode_count,
                       ec.episode_count AS ec_episode_count,
                       rs.friends,
                       (SELECT MAX(watched_date) FROM series_episode_progress WHERE series_slug = sl.slug) as last_watched_date,
                       sd.backdrop_ref,
                       ep.still_ref as episode_still_ref,
                       ep.overview as episode_overview,
                       jej.jellyfin_id as jellyfin_episode_id
                FROM series_list sl
                LEFT JOIN series_episode_counts ec ON ec.series_slug = sl.slug
                LEFT JOIN series_next_up nu ON nu.series_slug = sl.slug
                LEFT JOIN series_rewatch_sessions rs ON rs.series_slug = sl.slug AND rs.is_default = 1
                LEFT JOIN series_detail sd ON sd.slug = sl.slug
                LEFT JOIN series_episode_cache ep ON ep.series_slug = sl.slug AND ep.season_number = nu.season_number AND ep.episode_number = nu.episode_number
                LEFT JOIN jellyfin_episode jej ON jej.series_slug = sl.slug AND jej.season_number = nu.season_number AND jej.episode_number = nu.episode_number
                WHERE sl.abandoned = 0
                  AND (nu.season_number IS NOT NULL
                   OR sl.in_focus = 1
                   OR (COALESCE(ec.episode_count, 0) > 0
                       AND sl.watched_episode_count >= COALESCE(ec.episode_count, 0)
                       AND (SELECT MAX(watched_date) FROM series_episode_progress
                            WHERE series_slug = sl.slug) >= date('now', '-7 days')))
                ORDER BY sl.in_focus DESC, last_watched_date DESC NULLS LAST
                %s
            """ limitClause)
            |> Db.query (fun (rd: IDataReader) ->
                let slug = rd.ReadString "slug"
                let episodeCount =
                    if rd.IsDBNull(rd.GetOrdinal("ec_episode_count")) then 0
                    else rd.ReadInt32 "ec_episode_count"
                let watchedCount = rd.ReadInt32 "watched_episode_count"
                let isFinished = episodeCount > 0 && watchedCount >= episodeCount
                { Mediatheca.Shared.DashboardSeriesNextUp.Slug = slug
                  Name = rd.ReadString "name"
                  PosterRef =
                    if rd.IsDBNull(rd.GetOrdinal("poster_ref")) then None
                    else Some (rd.ReadString "poster_ref")
                  BackdropRef =
                    if rd.IsDBNull(rd.GetOrdinal("backdrop_ref")) then None
                    else Some (rd.ReadString "backdrop_ref")
                  EpisodeStillRef =
                    if rd.IsDBNull(rd.GetOrdinal("episode_still_ref")) then None
                    else Some (rd.ReadString "episode_still_ref")
                  EpisodeOverview =
                    if rd.IsDBNull(rd.GetOrdinal("episode_overview")) then None
                    else
                        let ov = rd.ReadString "episode_overview"
                        if System.String.IsNullOrWhiteSpace(ov) then None else Some ov
                  NextUpSeason =
                    if rd.IsDBNull(rd.GetOrdinal("nu_season")) then 0
                    else rd.ReadInt32 "nu_season"
                  NextUpEpisode =
                    if rd.IsDBNull(rd.GetOrdinal("nu_episode")) then 0
                    else rd.ReadInt32 "nu_episode"
                  NextUpTitle =
                    if rd.IsDBNull(rd.GetOrdinal("nu_title")) then ""
                    else rd.ReadString "nu_title"
                  WatchWithFriends = []
                  InFocus = rd.ReadInt32 "in_focus" <> 0
                  IsFinished = isFinished
                  IsAbandoned = rd.ReadInt32 "abandoned" = 1
                  LastWatchedDate =
                    if rd.IsDBNull(rd.GetOrdinal("last_watched_date")) then None
                    else Some (rd.ReadString "last_watched_date")
                  JellyfinEpisodeId =
                    if rd.IsDBNull(rd.GetOrdinal("jellyfin_episode_id")) then None
                    else Some (rd.ReadString "jellyfin_episode_id")
                  EpisodeCount = episodeCount
                  WatchedEpisodeCount = watchedCount
                  AverageRuntimeMinutes =
                    let avgRt =
                        conn
                        |> Db.newCommand "SELECT AVG(runtime) as avg_rt FROM series_episode_cache WHERE series_slug = @slug AND runtime IS NOT NULL"
                        |> Db.setParams [ "slug", SqlType.String slug ]
                        |> Db.querySingle (fun rd2 ->
                            if rd2.IsDBNull(rd2.GetOrdinal("avg_rt")) then None
                            else Some (rd2.ReadInt32 "avg_rt"))
                    avgRt |> Option.flatten
                  // Placeholders — filled in below by the two grouped
                  // queries over the whole slug set (ADR-0048: composed
                  // here, not Api.fs; no per-series round trip).
                  CurrentSeasonNumber = 0
                  CurrentSeasonWatched = []
                  SeasonsTouched = []
                  ActiveSeasonIndex = None
                  CurrentSeasonNextUpIndex = None
                  Sessions = [] }
            )

        let slugs = rows |> List.map (fun r -> r.Slug) |> List.distinct

        if List.isEmpty slugs then rows else

        let slugParams = slugs |> List.mapi (fun i s -> sprintf "slug%d" i, SqlType.String s)
        let inClause = slugParams |> List.map (fun (name, _) -> "@" + name) |> String.concat ", "

        // Structure + Next Up payload: every cached episode for the series on
        // this page, with the fields the Next Up episode needs. One grouped
        // query over the whole slug set (no per-series round trip).
        let episodesBySlug =
            conn
            |> Db.newCommand (sprintf
                "SELECT series_slug, season_number, episode_number, name, overview, still_ref FROM series_episode_cache WHERE series_slug IN (%s) ORDER BY series_slug, season_number, episode_number"
                inClause)
            |> Db.setParams slugParams
            |> Db.query (fun (rd: IDataReader) ->
                let opt (col: string) =
                    if rd.IsDBNull(rd.GetOrdinal(col)) then None else Some (rd.ReadString col)
                rd.ReadString "series_slug",
                ((rd.ReadInt32 "season_number", rd.ReadInt32 "episode_number"),
                 ((match opt "name" with Some n -> n | None -> ""), opt "overview", opt "still_ref")))
            |> List.groupBy fst
            |> List.map (fun (slug, xs) -> slug, xs |> List.map snd)
            |> Map.ofList

        // Watch state per (slug, rewatch session) — series-rb4nx: scoped to
        // ONE session, no longer the union across sessions.
        let watchedBySession =
            conn
            |> Db.newCommand (sprintf
                "SELECT DISTINCT series_slug, rewatch_id, season_number, episode_number FROM series_episode_progress WHERE series_slug IN (%s)"
                inClause)
            |> Db.setParams slugParams
            |> Db.query (fun (rd: IDataReader) ->
                (rd.ReadString "series_slug", rd.ReadString "rewatch_id"),
                (rd.ReadInt32 "season_number", rd.ReadInt32 "episode_number"))
            |> List.groupBy fst
            |> List.map (fun (k, xs) -> k, xs |> List.map snd |> Set.ofList)
            |> Map.ofList

        // Every rewatch session of every series, default first.
        let sessionsBySlug =
            conn
            |> Db.newCommand (sprintf
                "SELECT series_slug, rewatch_id, name, is_default, friends FROM series_rewatch_sessions WHERE series_slug IN (%s) ORDER BY series_slug, is_default DESC, rewatch_id"
                inClause)
            |> Db.setParams slugParams
            |> Db.query (fun (rd: IDataReader) ->
                let friendSlugs =
                    Decode.fromString (Decode.list Decode.string) (rd.ReadString "friends")
                    |> Result.defaultValue []
                rd.ReadString "series_slug",
                (rd.ReadString "rewatch_id",
                 (if rd.IsDBNull(rd.GetOrdinal("name")) then None else Some (rd.ReadString "name")),
                 rd.ReadInt32 "is_default" <> 0,
                 friendSlugs))
            |> List.groupBy fst
            |> List.map (fun (slug, xs) -> slug, xs |> List.map snd)
            |> Map.ofList

        let jellyfinIds =
            conn
            |> Db.newCommand (sprintf
                "SELECT series_slug, season_number, episode_number, jellyfin_id FROM jellyfin_episode WHERE series_slug IN (%s)"
                inClause)
            |> Db.setParams slugParams
            |> Db.query (fun (rd: IDataReader) ->
                (rd.ReadString "series_slug", rd.ReadInt32 "season_number", rd.ReadInt32 "episode_number"),
                rd.ReadString "jellyfin_id")
            |> Map.ofList

        // One friend lookup for the whole page, resolved in memory.
        // Skipped entirely when no session has friends (every solo case),
        // as `resolveFriendRefs` always did.
        let anyFriends =
            sessionsBySlug |> Map.exists (fun _ xs -> xs |> List.exists (fun (_, _, _, fs) -> not (List.isEmpty fs)))
        let friendMap =
            if not anyFriends then Map.empty
            else
                conn
                |> Db.newCommand "SELECT slug, name, image_ref FROM friend_list"
                |> Db.query (fun (rd: IDataReader) ->
                    rd.ReadString "slug",
                    (rd.ReadString "name",
                     if rd.IsDBNull(rd.GetOrdinal("image_ref")) then None
                     else Some (rd.ReadString "image_ref")))
                |> Map.ofList
        let friendRefsOf (friendSlugs: string list) : Mediatheca.Shared.FriendRef list =
            friendSlugs
            |> List.map (fun s ->
                let name, imageRef = friendMap |> Map.tryFind s |> Option.defaultValue (s, None)
                { Mediatheca.Shared.FriendRef.Slug = s
                  Name = name
                  ImageRef = imageRef })

        rows
        |> List.map (fun dto ->
            let episodeRows = episodesBySlug |> Map.tryFind dto.Slug |> Option.defaultValue []
            let episodes = episodeRows |> List.map fst
            let seasonNumbers = episodes |> List.map fst |> List.distinct |> List.sort
            let sessionRows =
                match sessionsBySlug |> Map.tryFind dto.Slug with
                | Some (_ :: _ as xs) -> xs
                | _ -> [ "default", None, true, [] ]

            let viewOf (rewatchId: string, name: string option, isDefault: bool, friendSlugs: string list)
                : Mediatheca.Shared.DashboardSessionView =
                let watched =
                    watchedBySession |> Map.tryFind (dto.Slug, rewatchId) |> Option.defaultValue Set.empty
                // series-k4zpn frontier rule, limited to this session's records.
                let nextUp =
                    let frontier = if Set.isEmpty watched then None else Some (Set.maxElement watched)
                    episodeRows
                    |> List.tryFind (fun (key, _) ->
                        not (Set.contains key watched)
                        && (match frontier with
                            | None -> true
                            | Some f -> key > f))
                let nuSeason, nuEpisode, nuTitle, nuOverview, nuStill =
                    match nextUp with
                    | Some ((s, e), (title, overview, still)) ->
                        s, e, title,
                        (overview |> Option.filter (fun o -> not (System.String.IsNullOrWhiteSpace o))),
                        still
                    | None -> 0, 0, "", None, None
                let currentSeasonNumber =
                    if nuSeason <> 0 then nuSeason
                    elif List.isEmpty seasonNumbers then 0
                    else List.max seasonNumbers
                let currentSeasonEpisodes =
                    episodes
                    |> List.filter (fun (s, _) -> s = currentSeasonNumber)
                    |> List.map snd
                    |> List.sort
                { RewatchId = rewatchId
                  SessionName = name
                  IsDefault = isDefault
                  Friends = friendRefsOf friendSlugs
                  EpisodeStillRef = nuStill
                  EpisodeOverview = nuOverview
                  NextUpSeason = nuSeason
                  NextUpEpisode = nuEpisode
                  NextUpTitle = nuTitle
                  JellyfinEpisodeId =
                    if nuSeason = 0 then None
                    else jellyfinIds |> Map.tryFind (dto.Slug, nuSeason, nuEpisode)
                  WatchedEpisodeCount = Set.count watched
                  CurrentSeasonNumber = currentSeasonNumber
                  CurrentSeasonWatched =
                    currentSeasonEpisodes
                    |> List.map (fun ep -> Set.contains (currentSeasonNumber, ep) watched)
                  SeasonsTouched =
                    seasonNumbers
                    |> List.map (fun sn -> watched |> Set.exists (fun (s, _) -> s = sn))
                  // Position, not number: one rail line per cached season in
                  // sorted order; episode dots likewise (numbers may be gappy).
                  ActiveSeasonIndex =
                    if nuSeason <> 0 then seasonNumbers |> List.tryFindIndex (fun sn -> sn = currentSeasonNumber)
                    else None
                  CurrentSeasonNextUpIndex =
                    if nuSeason <> 0 && nuSeason = currentSeasonNumber then
                        currentSeasonEpisodes |> List.tryFindIndex (fun ep -> ep = nuEpisode)
                    else None }

            let sessions = sessionRows |> List.map viewOf
            let d = sessions |> List.find (fun v -> v.IsDefault)
            { dto with
                Sessions = sessions
                WatchWithFriends = d.Friends
                EpisodeStillRef = d.EpisodeStillRef
                EpisodeOverview = d.EpisodeOverview
                NextUpSeason = d.NextUpSeason
                NextUpEpisode = d.NextUpEpisode
                NextUpTitle = d.NextUpTitle
                JellyfinEpisodeId = d.JellyfinEpisodeId
                WatchedEpisodeCount = d.WatchedEpisodeCount
                CurrentSeasonNumber = d.CurrentSeasonNumber
                CurrentSeasonWatched = d.CurrentSeasonWatched
                SeasonsTouched = d.SeasonsTouched
                ActiveSeasonIndex = d.ActiveSeasonIndex
                CurrentSeasonNextUpIndex = d.CurrentSeasonNextUpIndex }
        )

    /// series-q8jwc: same composition as `getAll` (`TmdbRating` from
    /// `series_metadata_cache`, `SeasonCount`/`EpisodeCount`/`NextUp` from the
    /// two views), plus retargeting the "is this series finished" filter from
    /// `sl.episode_count` to the view's count so a series can still surface
    /// here once the materialized column stops being maintained.
    let getRecentlyFinished (conn: SqliteConnection) (limit: int option) : Mediatheca.Shared.SeriesListItem list =
        conn
        |> Db.newCommand """
            SELECT sl.slug, sl.name, sl.year, sl.poster_ref, sl.genres, sl.status,
                   sl.watched_episode_count, sl.abandoned, sl.in_focus,
                   c.tmdb_rating AS c_tmdb_rating,
                   ec.season_count AS ec_season_count, ec.episode_count AS ec_episode_count,
                   nu.season_number AS nu_season, nu.episode_number AS nu_episode, nu.name AS nu_title
            FROM series_list sl
            LEFT JOIN series_metadata_cache c ON c.series_slug = sl.slug
            LEFT JOIN series_episode_counts ec ON ec.series_slug = sl.slug
            LEFT JOIN series_next_up nu ON nu.series_slug = sl.slug
            LEFT JOIN (
                SELECT series_slug, MAX(watched_date) as last_watched_date
                FROM series_episode_progress
                GROUP BY series_slug
            ) lw ON lw.series_slug = sl.slug
            WHERE COALESCE(ec.episode_count, 0) > 0 AND sl.watched_episode_count >= COALESCE(ec.episode_count, 0) AND sl.abandoned = 0
            ORDER BY lw.last_watched_date DESC NULLS LAST
            LIMIT @limit
        """
        |> Db.setParams [ "limit", SqlType.Int32 (RowLimit.toSql limit) ]
        |> Db.query (fun (rd: IDataReader) ->
            let genresJson = rd.ReadString "genres"
            let genres =
                Decode.fromString (Decode.list Decode.string) genresJson
                |> Result.defaultValue []
            let nextUp =
                if rd.IsDBNull(rd.GetOrdinal("nu_season")) then None
                else
                    Some {
                        Mediatheca.Shared.NextUpDto.SeasonNumber = rd.ReadInt32 "nu_season"
                        Mediatheca.Shared.NextUpDto.EpisodeNumber = rd.ReadInt32 "nu_episode"
                        Mediatheca.Shared.NextUpDto.EpisodeName = rd.ReadString "nu_title"
                    }
            let slug = rd.ReadString "slug"
            { Mediatheca.Shared.SeriesListItem.Slug = slug
              Name = rd.ReadString "name"
              Year = rd.ReadInt32 "year"
              PosterRef =
                if rd.IsDBNull(rd.GetOrdinal("poster_ref")) then None
                else Some (rd.ReadString "poster_ref")
              Genres = genres
              TmdbRating =
                if rd.IsDBNull(rd.GetOrdinal("c_tmdb_rating")) then None
                else Some (rd.ReadDouble "c_tmdb_rating")
              Status = parseStatus (rd.ReadString "status")
              SeasonCount =
                if rd.IsDBNull(rd.GetOrdinal("ec_season_count")) then 0
                else rd.ReadInt32 "ec_season_count"
              EpisodeCount =
                if rd.IsDBNull(rd.GetOrdinal("ec_episode_count")) then 0
                else rd.ReadInt32 "ec_episode_count"
              WatchedEpisodeCount = rd.ReadInt32 "watched_episode_count"
              NextUp = nextUp
              IsAbandoned = rd.ReadInt32 "abandoned" = 1
              InFocus = rd.ReadInt32 "in_focus" <> 0
              NextAirDate = getNextAirDate conn slug }
        )

    /// series-d5tpn: same retargeting `series-q8jwc` gave `getRecentlyFinished`
    /// (ADR-0048's Consequences named this one as deliberately left
    /// unretargeted, `series-x9mfp`) — `TmdbRating` from `series_metadata_cache`,
    /// `SeasonCount`/`EpisodeCount`/`NextUp` from the two views, since
    /// `series_list`'s own materialized columns are gone.
    let getRecentlyAbandoned (conn: SqliteConnection) (limit: int option) : Mediatheca.Shared.SeriesListItem list =
        conn
        |> Db.newCommand """
            SELECT sl.slug, sl.name, sl.year, sl.poster_ref, sl.genres, sl.status,
                   sl.watched_episode_count, sl.abandoned, sl.in_focus,
                   c.tmdb_rating AS c_tmdb_rating,
                   ec.season_count AS ec_season_count, ec.episode_count AS ec_episode_count,
                   nu.season_number AS nu_season, nu.episode_number AS nu_episode, nu.name AS nu_title
            FROM series_list sl
            LEFT JOIN series_metadata_cache c ON c.series_slug = sl.slug
            LEFT JOIN series_episode_counts ec ON ec.series_slug = sl.slug
            LEFT JOIN series_next_up nu ON nu.series_slug = sl.slug
            LEFT JOIN (
                SELECT series_slug, MAX(watched_date) as last_watched_date
                FROM series_episode_progress
                GROUP BY series_slug
            ) lw ON lw.series_slug = sl.slug
            WHERE sl.abandoned = 1
            ORDER BY lw.last_watched_date DESC NULLS LAST
            LIMIT @limit
        """
        |> Db.setParams [ "limit", SqlType.Int32 (RowLimit.toSql limit) ]
        |> Db.query (fun (rd: IDataReader) ->
            let genresJson = rd.ReadString "genres"
            let genres =
                Decode.fromString (Decode.list Decode.string) genresJson
                |> Result.defaultValue []
            let nextUp =
                if rd.IsDBNull(rd.GetOrdinal("nu_season")) then None
                else
                    Some {
                        Mediatheca.Shared.NextUpDto.SeasonNumber = rd.ReadInt32 "nu_season"
                        Mediatheca.Shared.NextUpDto.EpisodeNumber = rd.ReadInt32 "nu_episode"
                        Mediatheca.Shared.NextUpDto.EpisodeName = rd.ReadString "nu_title"
                    }
            let slug = rd.ReadString "slug"
            { Mediatheca.Shared.SeriesListItem.Slug = slug
              Name = rd.ReadString "name"
              Year = rd.ReadInt32 "year"
              PosterRef =
                if rd.IsDBNull(rd.GetOrdinal("poster_ref")) then None
                else Some (rd.ReadString "poster_ref")
              Genres = genres
              TmdbRating =
                if rd.IsDBNull(rd.GetOrdinal("c_tmdb_rating")) then None
                else Some (rd.ReadDouble "c_tmdb_rating")
              Status = parseStatus (rd.ReadString "status")
              SeasonCount =
                if rd.IsDBNull(rd.GetOrdinal("ec_season_count")) then 0
                else rd.ReadInt32 "ec_season_count"
              EpisodeCount =
                if rd.IsDBNull(rd.GetOrdinal("ec_episode_count")) then 0
                else rd.ReadInt32 "ec_episode_count"
              WatchedEpisodeCount = rd.ReadInt32 "watched_episode_count"
              NextUp = nextUp
              IsAbandoned = rd.ReadInt32 "abandoned" = 1
              InFocus = rd.ReadInt32 "in_focus" <> 0
              NextAirDate = getNextAirDate conn slug }
        )

    /// Dashboard: Currently watching count (series with unwatched episodes,
    /// not abandoned). series-d5tpn: `episode_count` moved to the
    /// `series_episode_counts` view (`series_list` no longer has its own
    /// column) — same retarget `getCompletionRate` below needs.
    let getCurrentlyWatchingCount (conn: SqliteConnection) : int =
        conn
        |> Db.newCommand """
            SELECT COUNT(*) as cnt
            FROM series_list sl
            LEFT JOIN series_episode_counts ec ON ec.series_slug = sl.slug
            WHERE sl.watched_episode_count > 0
              AND sl.watched_episode_count < COALESCE(ec.episode_count, 0)
              AND sl.abandoned = 0
              AND COALESCE(ec.episode_count, 0) > 0
        """
        |> Db.querySingle (fun rd -> rd.ReadInt32 "cnt")
        |> Option.defaultValue 0

    // Dashboard: Average series rating
    let getAverageSeriesRating (conn: SqliteConnection) : float option =
        conn
        |> Db.newCommand """
            SELECT AVG(CAST(personal_rating AS REAL)) as avg_rating
            FROM series_detail
            WHERE personal_rating IS NOT NULL
        """
        |> Db.querySingle (fun rd ->
            if rd.IsDBNull(rd.GetOrdinal("avg_rating")) then None
            else Some (rd.ReadDouble "avg_rating"))
        |> Option.flatten

    // Dashboard: Completion rate (finished / (finished + in-progress), excluding abandoned)
    // series-d5tpn: `episode_count` retargeted to `series_episode_counts` (see
    // `getCurrentlyWatchingCount` above).
    let getCompletionRate (conn: SqliteConnection) : float option =
        let finished =
            conn
            |> Db.newCommand """
                SELECT COUNT(*) as cnt
                FROM series_list sl
                LEFT JOIN series_episode_counts ec ON ec.series_slug = sl.slug
                WHERE COALESCE(ec.episode_count, 0) > 0 AND sl.watched_episode_count >= COALESCE(ec.episode_count, 0) AND sl.abandoned = 0
            """
            |> Db.querySingle (fun rd -> rd.ReadInt32 "cnt")
            |> Option.defaultValue 0
        let started =
            conn
            |> Db.newCommand """
                SELECT COUNT(*) as cnt
                FROM series_list sl
                LEFT JOIN series_episode_counts ec ON ec.series_slug = sl.slug
                WHERE sl.watched_episode_count > 0 AND sl.abandoned = 0 AND COALESCE(ec.episode_count, 0) > 0
            """
            |> Db.querySingle (fun rd -> rd.ReadInt32 "cnt")
            |> Option.defaultValue 0
        if started = 0 then None
        else Some (float finished / float started * 100.0)

    // Dashboard: Series ratings distribution
    let getSeriesRatingDistribution (conn: SqliteConnection) : (int * int) list =
        conn
        |> Db.newCommand """
            SELECT personal_rating, COUNT(*) as count
            FROM series_detail
            WHERE personal_rating IS NOT NULL
            GROUP BY personal_rating
            ORDER BY personal_rating
        """
        |> Db.query (fun (rd: IDataReader) ->
            rd.ReadInt32 "personal_rating", rd.ReadInt32 "count")

    // Dashboard: Series genre distribution (top 10)
    let getSeriesGenreDistribution (conn: SqliteConnection) : (string * int) list =
        let allGenres =
            conn
            |> Db.newCommand "SELECT genres FROM series_detail"
            |> Db.query (fun (rd: IDataReader) ->
                let genresJson = rd.ReadString "genres"
                Decode.fromString (Decode.list Decode.string) genresJson
                |> Result.defaultValue [])
        allGenres
        |> List.concat
        |> List.countBy id
        |> List.sortByDescending snd
        |> List.truncate 10

    // Dashboard: Monthly episode activity (last 12 months)
    let getMonthlyEpisodeActivity (conn: SqliteConnection) : (string * int) list =
        conn
        |> Db.newCommand """
            SELECT strftime('%Y-%m', watched_date) as month, COUNT(*) as episodes
            FROM series_episode_progress
            WHERE watched_date >= date('now', '-12 months')
              AND watched_date IS NOT NULL
            GROUP BY month
            ORDER BY month
        """
        |> Db.query (fun (rd: IDataReader) ->
            rd.ReadString "month", rd.ReadInt32 "episodes")

    // Dashboard: Episode activity per day (last 14 days), grouped by series
    let getEpisodeActivity (conn: SqliteConnection) : Mediatheca.Shared.DashboardEpisodeActivity list =
        conn
        |> Db.newCommand """
            SELECT sep.watched_date, s.name, s.slug, COUNT(*) as episode_count
            FROM series_episode_progress sep
            JOIN series_list s ON sep.series_slug = s.slug
            WHERE sep.watched_date >= date('now', '-14 days')
              AND sep.watched_date IS NOT NULL
            GROUP BY sep.watched_date, s.slug
            ORDER BY sep.watched_date
        """
        |> Db.query (fun (rd: IDataReader) ->
            { Mediatheca.Shared.DashboardEpisodeActivity.Date = rd.ReadString "watched_date"
              SeriesName = rd.ReadString "name"
              SeriesSlug = rd.ReadString "slug"
              EpisodeCount = rd.ReadInt32 "episode_count" })

    // Dashboard: Most watched with (friends from rewatch sessions, by episode count)
    let getSeriesTopWatchedWith (conn: SqliteConnection) (limit: int option) : Mediatheca.Shared.DashboardSeriesWatchedWith list =
        // Get all rewatch sessions with friends
        let sessionsWithFriends =
            conn
            |> Db.newCommand """
                SELECT rs.rewatch_id, rs.series_slug, rs.friends,
                       (SELECT COUNT(*) FROM series_episode_progress WHERE series_slug = rs.series_slug AND rewatch_id = rs.rewatch_id) as ep_count
                FROM series_rewatch_sessions rs
                WHERE rs.friends != '[]' AND rs.friends IS NOT NULL
            """
            |> Db.query (fun (rd: IDataReader) ->
                let friendsJson = rd.ReadString "friends"
                let friendSlugs =
                    Decode.fromString (Decode.list Decode.string) friendsJson
                    |> Result.defaultValue []
                let epCount = rd.ReadInt32 "ep_count"
                friendSlugs |> List.map (fun slug -> slug, epCount))
        // Aggregate by friend slug
        let friendEpisodeCounts =
            sessionsWithFriends
            |> List.concat
            |> List.groupBy fst
            |> List.map (fun (slug, entries) -> slug, entries |> List.sumBy snd)
            |> List.sortByDescending snd
            |> RowLimit.truncate limit
        // Resolve friend details
        friendEpisodeCounts
        |> List.choose (fun (slug, epCount) ->
            let friendRef =
                conn
                |> Db.newCommand "SELECT slug, name, image_ref FROM friend_list WHERE slug = @slug"
                |> Db.setParams [ "slug", SqlType.String slug ]
                |> Db.querySingle (fun rd ->
                    { Slug = rd.ReadString "slug"
                      Name = rd.ReadString "name"
                      ImageRef =
                        if rd.IsDBNull(rd.GetOrdinal("image_ref")) then None
                        else Some (rd.ReadString "image_ref")
                      EpisodeCount = epCount } : Mediatheca.Shared.DashboardSeriesWatchedWith)
            friendRef)

    /// Dashboard: returning/in-production series with a known future air date
    /// (episode air_date preferred, falls back to season air_date). Ordered
    /// ascending by next air date. Limited to `limit` results.
    let getReturningSoon (conn: SqliteConnection) (limit: int option) : Mediatheca.Shared.ReturningSoonItem list =
        let today = todayLocal()
        // Collect all candidate series with their earliest future date.
        let candidates =
            conn
            |> Db.newCommand """
                SELECT sl.slug, sl.name, sl.poster_ref
                FROM series_list sl
                JOIN series_detail sd ON sd.slug = sl.slug
                WHERE sd.status IN ('Returning', 'InProduction') AND sl.abandoned = 0
            """
            |> Db.query (fun (rd: IDataReader) ->
                rd.ReadString "slug",
                rd.ReadString "name",
                (if rd.IsDBNull(rd.GetOrdinal("poster_ref")) then None
                 else Some (rd.ReadString "poster_ref")))

        candidates
        |> List.choose (fun (slug, name, posterRef) ->
            let epDate = getNextEpisodeAirDate conn slug
            let seasonDate = getNextSeasonAirDate conn slug
            match epDate, seasonDate with
            | Some d, _ ->
                Some ({
                    Slug = slug
                    Name = name
                    PosterRef = posterRef
                    NextAirDate = d
                    IsSeasonLevel = false
                } : Mediatheca.Shared.ReturningSoonItem)
            | None, Some d ->
                Some ({
                    Slug = slug
                    Name = name
                    PosterRef = posterRef
                    NextAirDate = d
                    IsSeasonLevel = true
                } : Mediatheca.Shared.ReturningSoonItem)
            | None, None -> None)
        |> List.sortBy (fun (item: Mediatheca.Shared.ReturningSoonItem) -> item.NextAirDate)
        |> RowLimit.truncate limit
