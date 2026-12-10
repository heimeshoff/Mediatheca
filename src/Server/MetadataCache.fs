namespace Mediatheca.Server

open System.Data
open Microsoft.Data.Sqlite
open Donald
open Thoth.Json.Net
open Mediatheca.Shared

/// The metadata cache tier (administration-c3nvp; doctrine: ADR-0043
/// event-worthiness, registry: ADR-0044). The durable home for a third
/// party's description of a work — RAWG/HowLongToBeat/TMDB-sourced fields
/// that fail ADR-0043's re-derivability test and so must never live only in
/// a `ProjectionHandler`'s own tables, where a rebuild would silently lose
/// them (the exact 2437-discrepancy defect ADR-0043 documents). Same shape
/// as `ImageStore`/`JellyfinStore`: durable, non-projection, slug-addressed,
/// seeded once from the current projection snapshot, joined back at read
/// time by whichever BC eventually cuts over to it (`series-m7fdk`,
/// `movies-v2gkh`, `games-a7dqx` — none of which this task performs).
///
/// HARD CONSTRAINT (load-bearing): a `ProjectionHandler` must never read this
/// module. Injecting a cache-reader seam into a handler would degrade
/// ADR-0031's "read-only against live holds by construction" to a
/// code-review property, and would let a nightly refresh race the drift
/// check into false positives (this tier has no checkpoint, so
/// `Administration.isAnyProjectionDirty` cannot detect it). `initialize`/
/// `seedFromProjections` are called once from `Composition.buildApp`'s
/// startup path, never from any `ProjectionHandler.Init`/`Drop` — and both
/// tables are registered `Cache` in `Administration.tableRegistry`, never
/// `Projected`, so `checkProjectionDrift`/`Projection.rebuildProjection`
/// never touch them.
module MetadataCache =

    /// One-time schema creation, called from `Composition.buildApp` beside
    /// `JellyfinStore.initialize` (never from any `ProjectionHandler.Init` —
    /// see the module doc comment). `fetched_at` is nullable on every table:
    /// it cannot be `NOT NULL` given the `ALTER TABLE ... ADD COLUMN`
    /// migration idiom used to grow these tables over time (the same idiom
    /// `GameProjection.fs`/`SeriesProjection.fs` already use), and NULL
    /// carries real meaning here — "seeded from the projection, never
    /// actually fetched" — exactly the cohort a first genuine refresh should
    /// prioritize.
    ///
    /// `movie_metadata_cache` ships with only its primary key and
    /// `fetched_at` — four lines of DDL that make the taxonomy honest ahead
    /// of schedule. Movies have no out-of-band metadata writer today
    /// (`movies-v2gkh` is the backlog cutover, gated on a movie-refresh
    /// feature actually existing), so there is nothing yet to give this
    /// table a real column for; it ships empty and unread.
    ///
    /// `game_metadata_cache` gets real typed columns now because
    /// `game_detail` already carries genuinely third-party-sourced fields
    /// today (RAWG/HowLongToBeat descriptions, ratings, hours, artwork) —
    /// the seeding half below (`seedFromProjections`) copies their current
    /// values in, ready for `games-a7dqx`'s cutover.
    ///
    /// `series_episode_cache`/`series_season_cache` (series-m7fdk) are a
    /// different shape of cutover than the other two: they are not a fresh
    /// empty table waiting for a future writer, but the **renamed** former
    /// `series_episodes`/`series_seasons` projection tables — ~4600 rows
    /// (structural episode/season data, `source` provenance, `still_ref`/
    /// `poster_ref`) moved here with zero data movement via `ALTER TABLE
    /// RENAME`, below, before this function's `CREATE TABLE IF NOT EXISTS`
    /// statements run. **Statement order is load-bearing**: the rename must
    /// run first. `SeriesProjection.createTables` still declares `CREATE
    /// TABLE IF NOT EXISTS series_episode_cache`/`series_season_cache` under
    /// their new names (unchanged shape, just renamed) as a fresh-install
    /// fallback, and `Composition.buildApp` calls this `initialize` before
    /// `Projection.startAllProjections` (which reaches that `createTables`) —
    /// so on an existing database the rename claims the new name first and
    /// that `CREATE TABLE IF NOT EXISTS` becomes a no-op; on a fresh database
    /// neither table exists yet, the rename attempt below throws "no such
    /// table" (swallowed), and `createTables` creates them empty under the
    /// new name, same as any other fresh install.
    ///
    /// Reversing this order — letting `createTables` claim the new name as
    /// an empty table *first* — is exactly the hazard this comment used to
    /// only warn about, and (`series-d5tpn`, iteration-1 verifier note) was
    /// realized once for real against the live database: an out-of-band run
    /// did exactly that, the rename below then failed ("target already
    /// exists") and was silently swallowed, and ~4600 real rows were
    /// stranded under the old names. Removing `createTables`'s independent
    /// declaration entirely was considered and reverted (iteration 2): a
    /// large share of the test suite calls `SeriesProjection.handler.Init`
    /// directly, without going through `MetadataCache.initialize` first, and
    /// depends on that fallback existing on its own. Instead, `recoverStranded`
    /// below makes the hazard survivable regardless of which of the two
    /// independent `CREATE TABLE` statements wins the race: it detects the
    /// exact stranded shape (old name non-empty, new name empty) on every
    /// call to this function and repairs it, the same repair the conductor
    /// applied by hand to the live database after iteration 1 — view-safely
    /// (the `series_next_up`/`series_episode_counts` views are dropped and
    /// later recreated around the repair, iteration 2), atomically (one
    /// transaction), and non-fatally (an unexpected failure is logged and
    /// leaves the pre-repair state intact rather than aborting startup).
    let private tableExists (conn: SqliteConnection) (tableName: string) : bool =
        use cmd = conn.CreateCommand()
        cmd.CommandText <- "SELECT name FROM sqlite_master WHERE type = 'table' AND name = @name"
        cmd.Parameters.AddWithValue("@name", tableName) |> ignore
        use reader = cmd.ExecuteReader()
        reader.Read()

    let private tableRowCount (conn: SqliteConnection) (tableName: string) : int64 =
        use cmd = conn.CreateCommand()
        cmd.CommandText <- $"SELECT COUNT(*) FROM {tableName}"
        cmd.ExecuteScalar() :?> int64

    /// Stranded-row recovery — the ordering hazard the module doc comment
    /// above warns about, realized once against the real database
    /// (series-d5tpn, iteration-1 verifier note): an out-of-band run let
    /// `SeriesProjection.createTables`'s `CREATE TABLE IF NOT EXISTS` claim
    /// `newTable` as an empty table *before* the rename attempt above got a
    /// chance to run, so that rename failed ("target already exists") and
    /// was silently swallowed, leaving the real rows sitting under
    /// `oldTable` forever with nothing left in the codebase that reads that
    /// name. Detect exactly that shape — `oldTable` exists and is
    /// non-empty, `newTable` exists and is empty — and repair it the same
    /// way the conductor repaired the live database by hand: discard the
    /// empty impostor and rename the real data into its place. A plain
    /// rename (not a row-by-row `INSERT ... SELECT`) sidesteps any risk of
    /// the two tables' column sets having drifted apart, and is idempotent
    /// — once `newTable` has rows, the row-count check below is false and
    /// this is a no-op on every subsequent boot.
    ///
    /// **View-safety (series-d5tpn, iteration-2 verifier note).** The views
    /// `series_next_up`/`series_episode_counts` (created by `initialize`,
    /// below, and present on any live database that has booted once) select
    /// FROM `series_episode_cache`. SQLite revalidates every view in the
    /// schema during `ALTER TABLE ... RENAME` — with the view still in
    /// place, `DROP TABLE newTable` followed by the rename throws `error in
    /// view series_next_up: no such table: main.series_episode_cache`
    /// *after* the drop has already committed, stranding the row-count
    /// check's own repair worse than the original hazard. Both views are
    /// therefore dropped (`IF EXISTS`, so a fresh install or a
    /// `series_season_cache` repair with no episode view yet is unaffected)
    /// before the drop/rename pair; `initialize`'s own `CREATE VIEW IF NOT
    /// EXISTS` block later in this same function recreates them
    /// unconditionally, so they always exist again by the time `initialize`
    /// returns.
    ///
    /// **Atomicity and non-fatality.** All four statements run inside one
    /// transaction, so a mid-repair failure can never leave `newTable`
    /// dropped without `oldTable` successfully renamed into its place — the
    /// transaction rolls back and the pre-repair state (data still sitting
    /// safely under `oldTable`) is exactly what remains. An unexpected
    /// failure is logged to stderr and swallowed rather than propagated:
    /// this repair pass must never be the reason `Composition.buildApp`
    /// fails to boot, since a boot crash after `DROP TABLE` has already run
    /// (the pre-view-safety-fix behavior) is strictly worse than leaving the
    /// stranded rows exactly where they were found.
    let private recoverStranded (conn: SqliteConnection) (oldTable: string) (newTable: string) : unit =
        if tableExists conn oldTable && tableExists conn newTable
           && tableRowCount conn oldTable > 0L && tableRowCount conn newTable = 0L then
            use tx = conn.BeginTransaction()
            let exec (sql: string) =
                use cmd = conn.CreateCommand()
                cmd.Transaction <- tx
                cmd.CommandText <- sql
                cmd.ExecuteNonQuery() |> ignore
            try
                exec "DROP VIEW IF EXISTS series_next_up"
                exec "DROP VIEW IF EXISTS series_episode_counts"
                exec (sprintf "DROP TABLE %s" newTable)
                exec (sprintf "ALTER TABLE %s RENAME TO %s" oldTable newTable)
                tx.Commit()
            with ex ->
                (try tx.Rollback() with _ -> ())
                eprintfn
                    "MetadataCache.recoverStranded: repair of %s -> %s failed (%s) — pre-repair state left intact"
                    oldTable newTable ex.Message

    let initialize (conn: SqliteConnection) : unit =
        try
            conn |> Db.newCommand "ALTER TABLE series_episodes RENAME TO series_episode_cache" |> Db.exec
        with _ -> () // Already renamed (or never existed — fresh install)
        try
            conn |> Db.newCommand "ALTER TABLE series_seasons RENAME TO series_season_cache" |> Db.exec
        with _ -> () // Already renamed (or never existed — fresh install)

        // Recovery pass — see `recoverStranded`'s doc comment. Cheap no-op
        // on every boot where the rename above already succeeded, where
        // neither table has ever existed (fresh install — `recoverStranded`
        // requires both tables to exist, so it is a no-op there too), or
        // where the rename above succeeded and `SeriesProjection.createTables`'s
        // `CREATE TABLE IF NOT EXISTS` fallback for the same two tables
        // (unchanged, still the fresh-install path) correctly became a
        // no-op because the rename already claimed the name.
        recoverStranded conn "series_episodes" "series_episode_cache"
        recoverStranded conn "series_seasons" "series_season_cache"

        conn
        |> Db.newCommand
            """
            CREATE TABLE IF NOT EXISTS game_metadata_cache (
                game_slug                TEXT PRIMARY KEY,
                description              TEXT,
                short_description        TEXT,
                website_url              TEXT,
                cover_ref                TEXT,
                backdrop_ref             TEXT,
                rawg_id                  INTEGER,
                rawg_rating              REAL,
                hltb_hours               REAL,
                hltb_main_plus_hours     REAL,
                hltb_completionist_hours REAL,
                fetched_at               TEXT
            );

            CREATE TABLE IF NOT EXISTS movie_metadata_cache (
                movie_slug TEXT PRIMARY KEY,
                fetched_at TEXT
            );

            CREATE TABLE IF NOT EXISTS series_metadata_cache (
                series_slug     TEXT PRIMARY KEY,
                overview        TEXT,
                backdrop_ref    TEXT,
                tmdb_rating     REAL,
                episode_runtime INTEGER,
                fetched_at      TEXT
            );

            CREATE TABLE IF NOT EXISTS book_metadata_cache (
                book_slug       TEXT PRIMARY KEY,
                description     TEXT,
                page_count      INTEGER,
                runtime_minutes INTEGER,
                narrators       TEXT,
                series_name     TEXT,
                series_position INTEGER,
                publisher       TEXT,
                published_date  TEXT,
                average_rating  REAL,
                language        TEXT,
                source          TEXT,
                fetched_at      TEXT
            );
            """
        |> Db.exec

        // integration-qqpq9 (ADR-0043/ADR-0089): the companion-PDF's
        // RELATIVE path (e.g. "B0XXXX.pdf", matching `PdfStore.relativePath`)
        // once downloaded -- an idempotent `ALTER TABLE ... ADD COLUMN`, the
        // same migration idiom every other cache-tier addition in this
        // function uses. Written by `setBookCompanionPdfPath` below, a
        // narrow `UPDATE` deliberately separate from `upsertBookMetadata`'s
        // full-row `INSERT ... ON CONFLICT` -- the games-b8xnw/games-ev65k
        // "independent writer, independent column, never clobber the other"
        // lesson, now applied to Books' one cache table (its first
        // independently-scheduled writer besides the OpenLibrary/Audnexus
        // enrichment upsert).
        try
            conn |> Db.newCommand "ALTER TABLE book_metadata_cache ADD COLUMN companion_pdf_path TEXT" |> Db.exec
        with _ -> () // Column already exists

        // games-a7dqx (ADR-0053): additive facet/genre/category-id columns on
        // `game_metadata_cache` — idempotent `ALTER TABLE ... ADD COLUMN`,
        // same try/with idiom as every migration in this function and in
        // `GameProjection.createTables`. The six facet booleans store
        // as INTEGER (0/1/NULL); `facet_vr` stores the `VrSupport` DU as
        // text ("NoVr"/"VrSupported"/"VrOnly"); `steam_category_ids` stores
        // the raw fetched ids as a JSON int array, kept alongside the
        // derived facets so a future re-derivation (e.g. after a
        // `deriveFacets` table fix) never needs a second Steam fetch.
        //
        // `genres` was added here (unpopulated) anticipating a games-v4nqe
        // cache cutover for Game genres — ADR-0055 (amending ADR-0043)
        // reverted that plan: no refresh path in this codebase ever
        // re-derives Game genres (RAWG genre search only ever runs at
        // creation time), so genres fails ADR-0043's re-derivability test
        // and stays the `game_list`/`game_detail` identity-card projection
        // column it always was. This column is kept (dropping it needs its
        // own migration and buys nothing) but is permanently unused —
        // nothing reads or writes it.
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN genres TEXT" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN facet_solo INTEGER" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN facet_coop_couch INTEGER" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN facet_coop_online INTEGER" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN facet_versus_couch INTEGER" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN facet_versus_online INTEGER" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN facet_remote_play_together INTEGER" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN facet_vr TEXT" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN steam_category_ids TEXT" |> Db.exec
        with _ -> () // Column already exists

        // games-b8xnw: Steam's own Deck-compatibility verdict — cache-tier
        // only (ADR-0043/ADR-0045), no event, no override. `deck_compat`
        // stores the encoded `DeckCompatibility` DU ("Verified"/"Playable"/
        // "Unsupported"/"Unknown"); NULL means "never fetched yet" (the seed/
        // fresh-row default). `deck_compat_fetched_at` is its OWN resume
        // cursor, deliberately separate from the play-facets `fetched_at`
        // column above: the two backfills run on independent schedules
        // against a different endpoint each, and sharing one `fetched_at`
        // column would let one job's stamp silently drop the other game off
        // its own cursor (a game whose facets were fetched would never be a
        // Deck-compat candidate, and vice versa).
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN deck_compat TEXT" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN deck_compat_fetched_at TEXT" |> Db.exec
        with _ -> () // Column already exists

        // games-wkyf0: retry backoff for a Deck-compat fetch that comes back
        // `Error` (store page without `data-hardwarecompatibility` —
        // delisted apps, age-gate redirects, tools/DLC) or throws. Cache-tier
        // bookkeeping only (ADR-0043/ADR-0045) — no event, no `Projected`
        // table; `deck_compat`/`deck_compat_fetched_at` above stay the only
        // columns a success ever writes. `deck_compat_failed_attempts` is
        // NULL/0 for "never failed"; `deck_compat_last_attempt_at` is its OWN
        // stamp, deliberately never conflated with `deck_compat_fetched_at`
        // (that column means "a verdict was written", this one means "an
        // attempt, successful or not, happened") — same independent-cursor
        // lesson as every other column pair in this table. A successful
        // fetch resets both columns via `upsertGameDeckCompat`.
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN deck_compat_failed_attempts INTEGER" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN deck_compat_last_attempt_at TEXT" |> Db.exec
        with _ -> () // Column already exists

        // games-ev65k (ADR-0043): Steam's own release-date facts —
        // cache-tier only, no event, no override (a third party's
        // re-fetchable description, exactly like facets/deck_compat).
        // `release_date_raw` is Steam's exact display string, kept
        // verbatim for the UI; `release_date_parsed` is a best-effort
        // sortable ISO (`yyyy-MM-dd`) date (`ReleaseDateParsing.tryParseSortable`),
        // NULL when the raw string is unparseable (TBA/empty/an
        // unrecognized shape — normal, not an error, per the task's own
        // framing); `coming_soon` is Steam's own `release_date.coming_soon`
        // flag. `release_date_fetched_at` is its OWN resume cursor,
        // deliberately separate from `fetched_at`/`deck_compat_fetched_at`
        // — same games-b8xnw lesson: independently-scheduled backfills
        // against different re-fetch semantics must never share a cursor
        // column, or one job's stamp silently exempts another's work.
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN release_date_raw TEXT" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN release_date_parsed TEXT" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN coming_soon INTEGER" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN release_date_fetched_at TEXT" |> Db.exec
        with _ -> () // Column already exists

        // games-fffvm (ADR-0043/ADR-0045): the re-sanitization backfill's OWN
        // resume cursor for `description` -- deliberately separate from
        // `fetched_at`/`deck_compat_fetched_at`/`release_date_fetched_at`,
        // same reasoning as those (an independent job against a different
        // stamping rule must never share a cursor column with another job).
        // NULL means "never written from sanitizer output" -- true both for
        // a legacy flattened description already on the row and for a
        // missing row entirely (the RAWG-only legacy population). Stamped
        // only by `stampDescriptionFetched`, called by `Api.fs`'s
        // `updateGameIdentityCache` (iff a description is actually passed)
        // and by every creation-path `upsertGameIdentityCard` call site --
        // never by `upsertGameIdentityCard` itself, which stays shared with
        // description-less refreshes.
        try
            conn |> Db.newCommand "ALTER TABLE game_metadata_cache ADD COLUMN description_fetched_at TEXT" |> Db.exec
        with _ -> () // Column already exists

        // games-s7m2k (ADR-0043): a Steam-linked game's "More like this" list.
        // Third-party, re-derivable, never an event; fetched on demand and
        // refreshed when older than 30 days (`SimilarGames`), never by a
        // backfill. `source` exists so a second source can be added
        // (integration-g9wtb). Covers are hotlinked, not stored. The fetch
        // stamp lives in its own one-row-per-game table so an empty-but-
        // successful list still counts as fetched.
        // integration-sk80c: the IGDB source needs a nullable steam_app_id, an
        // igdb_id and a per-game source stamp. SQLite cannot relax NOT NULL in
        // place, and this tier is re-derivable cache (ADR-0043), so a table
        // from before this change is simply dropped and refetched on demand.
        let hasIgdbColumn =
            conn
            |> Db.newCommand "SELECT COUNT(*) AS n FROM pragma_table_info('similar_game_cache') WHERE name = 'igdb_id'"
            |> Db.querySingle (fun (rd: IDataReader) -> rd.ReadInt32 "n")
            |> Option.defaultValue 0 > 0
        if not hasIgdbColumn then
            conn
            |> Db.newCommand "DROP TABLE IF EXISTS similar_game_cache; DROP TABLE IF EXISTS similar_game_fetch;"
            |> Db.exec
        conn
        |> Db.newCommand
            """
            CREATE TABLE IF NOT EXISTS similar_game_cache (
                game_slug          TEXT NOT NULL,
                position           INTEGER NOT NULL,
                source             TEXT NOT NULL,
                steam_app_id       INTEGER,
                igdb_id            INTEGER,
                name               TEXT NOT NULL,
                short_description  TEXT,
                release_year       INTEGER,
                cover_url          TEXT,
                fallback_cover_url TEXT,
                PRIMARY KEY (game_slug, position)
            );
            CREATE TABLE IF NOT EXISTS similar_game_fetch (
                game_slug  TEXT PRIMARY KEY,
                fetched_at TEXT NOT NULL,
                source     TEXT NOT NULL
            );
            """
        |> Db.exec

        // `fetched_at` on the renamed tables themselves — they predate this
        // cache tier and never had this column. Same `ALTER TABLE ... ADD
        // COLUMN` idiom as `SeriesProjection.createTables`'s migrations.
        try
            conn |> Db.newCommand "ALTER TABLE series_episode_cache ADD COLUMN fetched_at TEXT" |> Db.exec
        with _ -> () // Column already exists
        try
            conn |> Db.newCommand "ALTER TABLE series_season_cache ADD COLUMN fetched_at TEXT" |> Db.exec
        with _ -> () // Column already exists

        // Views replacing the materialized next-up/count columns that a
        // `ProjectionHandler` could maintain only while it owned these
        // tables directly — it must never read this cache tier now (see the
        // module doc comment). Computed on read: structurally incapable of
        // drifting, and invisible to `PRAGMA table_info` (ADR-0031's shadow
        // diff never sees a view, only base tables).
        //
        // series-k4zpn: `series_next_up`'s SELECT body changed (frontier
        // rule below) but `CREATE VIEW IF NOT EXISTS` is a no-op against a
        // database that already has the view from a prior boot — an
        // unconditional `DROP VIEW IF EXISTS` first is required for a
        // redefinition to actually take effect on every subsequent deploy,
        // not just fresh installs. Cheap: both views are computed on read
        // (no data to lose) and this same drop/recreate idiom already
        // exists for the stranded-repair path (`recoverStranded`, above).
        conn |> Db.newCommand "DROP VIEW IF EXISTS series_next_up" |> Db.exec
        conn |> Db.newCommand "DROP VIEW IF EXISTS series_episode_counts" |> Db.exec

        conn
        |> Db.newCommand
            """
            CREATE VIEW IF NOT EXISTS series_next_up AS
            SELECT series_slug, season_number, episode_number, name, overview, still_ref, tmdb_rating
            FROM (
                SELECT
                    e.series_slug, e.season_number, e.episode_number, e.name, e.overview, e.still_ref, e.tmdb_rating,
                    ROW_NUMBER() OVER (PARTITION BY e.series_slug ORDER BY e.season_number, e.episode_number) AS rn
                FROM series_episode_cache e
                LEFT JOIN series_episode_progress p
                    ON p.series_slug = e.series_slug
                   AND p.season_number = e.season_number
                   AND p.episode_number = e.episode_number
                -- series-k4zpn: Next Up must follow the furthest-watched
                -- episode, not just any unwatched one — a skipped episode
                -- must not pin Next Up forever. `f` is the frontier: the
                -- max (season_number, episode_number) tuple (lexicographic,
                -- via ORDER BY ... DESC / rn = 1, since SQLite has no tuple
                -- comparison) with a watch record for that series, across
                -- every rewatch session (same union-of-rewatches scope as
                -- the `p` join above — see SeriesProjection.fs:126). A
                -- series with no watch records has no frontier row (`f`
                -- LEFT JOIN misses) and the rule degenerates to today's
                -- "first unwatched" behaviour. Candidates at or behind the
                -- frontier are excluded even if unwatched — gaps behind the
                -- frontier are history, not a queue.
                LEFT JOIN (
                    SELECT series_slug, season_number, episode_number
                    FROM (
                        SELECT series_slug, season_number, episode_number,
                               ROW_NUMBER() OVER (
                                   PARTITION BY series_slug
                                   ORDER BY season_number DESC, episode_number DESC
                               ) AS rn
                        FROM series_episode_progress
                    )
                    WHERE rn = 1
                ) f ON f.series_slug = e.series_slug
                WHERE p.series_slug IS NULL
                  AND (
                        f.series_slug IS NULL
                     OR e.season_number > f.season_number
                     OR (e.season_number = f.season_number AND e.episode_number > f.episode_number)
                  )
            )
            WHERE rn = 1;

            CREATE VIEW IF NOT EXISTS series_episode_counts AS
            SELECT
                series_slug,
                COUNT(DISTINCT season_number) AS season_count,
                COUNT(*) AS episode_count
            FROM series_episode_cache
            GROUP BY series_slug;
            """
        |> Db.exec

    /// `SettingsStore` marker key gating `seedFromProjections` — a plain,
    /// greppable "has this already run" fact rather than a permanently-
    /// swallowed `try/with` (contrast `JellyfinStore.migrateFromProjections`,
    /// whose defensive `try/with` tolerates being called before its source
    /// tables exist at all). This marker is what makes retirement of the
    /// seed step explicit: once every reader has cut over to the cache and
    /// nothing needs a fresh-projection seed anymore, deleting the call site
    /// and this key is a two-line diff, not an archaeology exercise.
    let private seededMarkerKey = "metadata_cache_seeded"

    /// One-time seed of `game_metadata_cache` from the current `game_detail`
    /// projection snapshot — the `JellyfinStore.migrateFromProjections`
    /// template, gated on the `metadata_cache_seeded` marker instead of a
    /// swallowed exception. Must be called after `game_detail` exists (i.e.
    /// after `Projection.startAllProjections` has run `GameProjection.handler.Init`),
    /// not immediately after `initialize`.
    ///
    /// `movie_metadata_cache` is deliberately never seeded here — it ships
    /// empty and unread until `movies-v2gkh` cuts over.
    ///
    /// `series_metadata_cache` (series-m7fdk) seeded the same way, from
    /// `series_detail`'s four third-party-sourced flat fields (`overview`,
    /// `backdrop_ref`, `tmdb_rating`, `episode_runtime`) — until `series-d5tpn`
    /// dropped three of those four columns (`overview`/`tmdb_rating`/
    /// `episode_runtime`; `backdrop_ref` stayed, ADR-0051) from
    /// `series_detail` entirely, once `series-q8jwc` proved no reader needed
    /// this seed's series half kept fresh. `game_metadata_cache`'s seed lost
    /// its own three source columns the same way (games-v4nqe drops
    /// `description`/`short_description`/`website_url` from `game_detail`;
    /// `genres` stays — ADR-0055 amends ADR-0043 to keep it event-carried).
    /// On any database that already ran this seed (the
    /// marker below is set), this whole function is a no-op and neither
    /// column drop ever matters. On a database upgrading through a seeding
    /// task and its column-drop task in the same release (the common case —
    /// series-m7fdk/series-d5tpn, games-a7dqx/games-v4nqe), `Composition.buildApp`
    /// calls this BEFORE the drop, so the columns still exist the one time
    /// this genuinely runs and needs them. Both the game and series `INSERT`s
    /// are therefore wrapped in their own `try/with` (same "defensive,
    /// tolerates a missing source column" idiom `JellyfinStore.migrateFromProjections`
    /// already uses), each in its own `Db.newCommand` call rather than one
    /// shared batch: a fresh install's `game_detail`/`series_detail` never
    /// have these columns at all (gone from `GameProjection.createTables`'s/
    /// `SeriesProjection.createTables`'s DDL too), and a failing statement
    /// for one media type must not also fail the other's unrelated seed.
    let seedFromProjections (conn: SqliteConnection) : unit =
        match SettingsStore.getSetting conn seededMarkerKey with
        | Some _ -> ()
        | None ->
            // Step 1: columns games-v4nqe does NOT drop from game_detail
            // (cover_ref/backdrop_ref/rawg_id/rawg_rating) — always safe,
            // fresh install or legacy upgrade alike, so this creates the row
            // unconditionally (never wrapped in try/with).
            conn
            |> Db.newCommand
                """
                INSERT OR IGNORE INTO game_metadata_cache
                    (game_slug, cover_ref, backdrop_ref, rawg_id, rawg_rating, fetched_at)
                SELECT slug, cover_ref, backdrop_ref, rawg_id, rawg_rating, NULL
                FROM game_detail
                """
            |> Db.exec

            // Step 2: description/short_description/website_url/hltb_* —
            // games-v4nqe drops these from game_detail. On a database
            // upgrading through both games-a7dqx (this cache tier) and
            // games-v4nqe (the drop) in the same release, Composition.buildApp
            // calls this BEFORE the drop, so the columns still exist here and
            // this UPDATE genuinely seeds them. On a fresh install (this
            // task's own new schema, or any test fixture), game_detail never
            // has these columns at all — the UPDATE fails to prepare and is
            // swallowed, same "defensive, tolerates a missing source column"
            // idiom the series half below already uses. Row-scoped UPDATE
            // (not a second INSERT — the row already exists from step 1).
            try
                conn
                |> Db.newCommand
                    """
                    UPDATE game_metadata_cache
                    SET
                        description = (SELECT gd.description FROM game_detail gd WHERE gd.slug = game_metadata_cache.game_slug),
                        short_description = (SELECT gd.short_description FROM game_detail gd WHERE gd.slug = game_metadata_cache.game_slug),
                        website_url = (SELECT gd.website_url FROM game_detail gd WHERE gd.slug = game_metadata_cache.game_slug),
                        hltb_hours = (SELECT gd.hltb_hours FROM game_detail gd WHERE gd.slug = game_metadata_cache.game_slug),
                        hltb_main_plus_hours = (SELECT gd.hltb_main_plus_hours FROM game_detail gd WHERE gd.slug = game_metadata_cache.game_slug),
                        hltb_completionist_hours = (SELECT gd.hltb_completionist_hours FROM game_detail gd WHERE gd.slug = game_metadata_cache.game_slug)
                    WHERE EXISTS (SELECT 1 FROM game_detail gd WHERE gd.slug = game_metadata_cache.game_slug)
                    """
                |> Db.exec
            with _ -> () // game_detail no longer has description/short_description/website_url/hltb_* (games-v4nqe) — nothing to seed

            try
                conn
                |> Db.newCommand
                    """
                    INSERT OR IGNORE INTO series_metadata_cache
                        (series_slug, overview, backdrop_ref, tmdb_rating, episode_runtime, fetched_at)
                    SELECT slug, overview, backdrop_ref, tmdb_rating, episode_runtime, NULL
                    FROM series_detail
                    """
                |> Db.exec
            with _ -> () // series_detail no longer has overview/tmdb_rating/episode_runtime (series-d5tpn) — nothing to seed

            SettingsStore.setSetting conn seededMarkerKey "true"

    /// The ongoing write path for `series_metadata_cache` (series-t3jkv) —
    /// without it, the one-time seed above is the only writer, and every
    /// series added or refreshed after the seed ran would show
    /// `TmdbRating = None`/`Overview = ""`/`EpisodeRuntime = None` forever.
    /// Called imperatively at command time (`Api.addSeriesToLibraryImpl`) and
    /// on every TMDB refresh (`SeriesRefresh.applyToProjection`) — never from
    /// any `ProjectionHandler` (the module doc comment's hard constraint).
    /// `fetched_at` is stamped with the current UTC instant on every genuine
    /// write, distinguishing a real fetch from the seed step's deliberate
    /// NULL ("seeded from the projection, never actually fetched").
    let upsertSeriesMetadata
        (conn: SqliteConnection)
        (slug: string)
        (overview: string)
        (backdropRef: string option)
        (tmdbRating: float option)
        (episodeRuntime: int option)
        : unit =
        conn
        |> Db.newCommand
            """
            INSERT OR REPLACE INTO series_metadata_cache
                (series_slug, overview, backdrop_ref, tmdb_rating, episode_runtime, fetched_at)
            VALUES (@series_slug, @overview, @backdrop_ref, @tmdb_rating, @episode_runtime, @fetched_at)
            """
        |> Db.setParams [
            "series_slug", SqlType.String slug
            "overview", SqlType.String overview
            "backdrop_ref", (match backdropRef with Some r -> SqlType.String r | None -> SqlType.Null)
            "tmdb_rating", (match tmdbRating with Some r -> SqlType.Double r | None -> SqlType.Null)
            "episode_runtime", (match episodeRuntime with Some r -> SqlType.Int32 r | None -> SqlType.Null)
            "fetched_at", SqlType.String (System.DateTime.UtcNow.ToString("o"))
        ]
        |> Db.exec

    let private encodeVrSupport (vr: VrSupport) =
        match vr with
        | NoVr -> "NoVr"
        | VrSupported -> "VrSupported"
        | VrOnly -> "VrOnly"

    /// games-a7dqx (ADR-0053): the ongoing write path for
    /// `game_metadata_cache`'s facet columns — the resumable backfill job's
    /// only writer, stamping `fetched_at` on every genuine fetch (the same
    /// "seed vs. real fetch" distinction `upsertSeriesMetadata` uses).
    ///
    /// Deliberately `INSERT ... ON CONFLICT DO UPDATE`, never `INSERT OR
    /// REPLACE`: `game_metadata_cache` also carries description/hltb/rawg
    /// columns this task's read-composition switches now depend on, and a
    /// `REPLACE` would silently null out every column not named here.
    /// `upsertSeriesMetadata` gets away with `INSERT OR REPLACE` because
    /// every one of `series_metadata_cache`'s columns is named on every
    /// call; this function only ever owns the facet + category-id + fetched_at
    /// slice of a row that may already carry unrelated, already-seeded
    /// values in its other columns.
    ///
    /// `genres` is deliberately not a parameter here — ADR-0055 (amending
    /// ADR-0043) decided that write will never exist: genres stays
    /// event-carried on `game_list`/`game_detail`, never cache-sourced, and
    /// the cache's `genres` column is kept but permanently unused.
    let upsertGameFacets
        (conn: SqliteConnection)
        (slug: string)
        (facets: PlayFacets)
        (categoryIds: int list)
        : unit =
        let categoryIdsJson = categoryIds |> List.map Encode.int |> Encode.list |> Encode.toString 0
        conn
        |> Db.newCommand
            """
            INSERT INTO game_metadata_cache
                (game_slug, facet_solo, facet_coop_couch, facet_coop_online, facet_versus_couch, facet_versus_online, facet_remote_play_together, facet_vr, steam_category_ids, fetched_at)
            VALUES (@game_slug, @facet_solo, @facet_coop_couch, @facet_coop_online, @facet_versus_couch, @facet_versus_online, @facet_remote_play_together, @facet_vr, @steam_category_ids, @fetched_at)
            ON CONFLICT(game_slug) DO UPDATE SET
                facet_solo = excluded.facet_solo,
                facet_coop_couch = excluded.facet_coop_couch,
                facet_coop_online = excluded.facet_coop_online,
                facet_versus_couch = excluded.facet_versus_couch,
                facet_versus_online = excluded.facet_versus_online,
                facet_remote_play_together = excluded.facet_remote_play_together,
                facet_vr = excluded.facet_vr,
                steam_category_ids = excluded.steam_category_ids,
                fetched_at = excluded.fetched_at
            """
        |> Db.setParams [
            "game_slug", SqlType.String slug
            "facet_solo", SqlType.Int32 (if facets.Solo then 1 else 0)
            "facet_coop_couch", SqlType.Int32 (if facets.CoopCouch then 1 else 0)
            "facet_coop_online", SqlType.Int32 (if facets.CoopOnline then 1 else 0)
            "facet_versus_couch", SqlType.Int32 (if facets.VersusCouch then 1 else 0)
            "facet_versus_online", SqlType.Int32 (if facets.VersusOnline then 1 else 0)
            "facet_remote_play_together", SqlType.Int32 (if facets.RemotePlayTogether then 1 else 0)
            "facet_vr", SqlType.String (encodeVrSupport facets.Vr)
            "steam_category_ids", SqlType.String categoryIdsJson
            "fetched_at", SqlType.String (System.DateTime.UtcNow.ToString("o"))
        ]
        |> Db.exec

    /// games-v4nqe: the identity-card slice of `game_metadata_cache` —
    /// description/short_description/website_url, the three columns
    /// `game_detail`'s dropped `description`/`short_description`/
    /// `website_url` columns are replaced by. `genres` is deliberately NOT a
    /// field here (ADR-0055, amending ADR-0043): it stays event-carried on
    /// `game_list`/`game_detail`, never cache-sourced — see
    /// `GameProjection.dropDeprecatedColumns`'s doc comment. Kept as its own
    /// record (not reusing `PlayFacets`/DTO types) so `tryGetGameIdentityCard`/
    /// `upsertGameIdentityCard` stay a self-contained read-modify-write pair
    /// callers use to echo untouched fields back unchanged (see
    /// `upsertGameIdentityCard`'s doc comment for why that matters).
    type GameIdentityCard = {
        Description: string
        ShortDescription: string
        WebsiteUrl: string option
    }

    let private emptyIdentityCard : GameIdentityCard =
        { Description = ""; ShortDescription = ""; WebsiteUrl = None }

    /// games-v4nqe: reads the current identity-card slice, defaulting to
    /// "empty" (never a fabricated value) when no cache row exists yet for
    /// this slug — the same honest-degradation stance every other cache read
    /// in this codebase takes (ADR-0048). Callers that only want to change
    /// ONE of the three fields read this first, `{ current with Field = ... }`
    /// the field(s) they actually want to change, and write the whole slice
    /// back via `upsertGameIdentityCard` — never constructing a partial
    /// record from scratch, which would silently blank the fields they
    /// didn't mean to touch.
    let tryGetGameIdentityCard (conn: SqliteConnection) (slug: string) : GameIdentityCard =
        conn
        |> Db.newCommand
            "SELECT description, short_description, website_url FROM game_metadata_cache WHERE game_slug = @slug"
        |> Db.setParams [ "slug", SqlType.String slug ]
        |> Db.querySingle (fun (rd: IDataReader) ->
            { Description = if rd.IsDBNull(rd.GetOrdinal("description")) then "" else rd.ReadString "description"
              ShortDescription = if rd.IsDBNull(rd.GetOrdinal("short_description")) then "" else rd.ReadString "short_description"
              WebsiteUrl = if rd.IsDBNull(rd.GetOrdinal("website_url")) then None else Some (rd.ReadString "website_url") })
        |> Option.defaultValue emptyIdentityCard

    /// games-v4nqe: the identity-card writer the task's "What" section calls
    /// for — the counterpart to `upsertGameFacets` for the
    /// description/short_description/website_url slice a7dqx deliberately
    /// left unwritten. Same `INSERT ... ON CONFLICT DO UPDATE` slice
    /// discipline as `upsertGameFacets`: never `INSERT OR REPLACE`, which
    /// would silently null the facet/category-id/`fetched_at` columns of an
    /// existing row. Deliberately does NOT touch `fetched_at` at all — that
    /// column is the facet-backfill job's own resume cursor
    /// (`findGamesNeedingFacetBackfill`'s `WHERE fetched_at IS NULL`); an
    /// identity-card write must never be mistaken for "facets were fetched
    /// for this game."
    let upsertGameIdentityCard (conn: SqliteConnection) (slug: string) (card: GameIdentityCard) : unit =
        conn
        |> Db.newCommand
            """
            INSERT INTO game_metadata_cache (game_slug, description, short_description, website_url)
            VALUES (@game_slug, @description, @short_description, @website_url)
            ON CONFLICT(game_slug) DO UPDATE SET
                description = excluded.description,
                short_description = excluded.short_description,
                website_url = excluded.website_url
            """
        |> Db.setParams [
            "game_slug", SqlType.String slug
            "description", SqlType.String card.Description
            "short_description", SqlType.String card.ShortDescription
            "website_url", (match card.WebsiteUrl with Some u -> SqlType.String u | None -> SqlType.Null)
        ]
        |> Db.exec

    /// games-v4nqe: the HLTB-hours writer for `fetchHltbData` (Api.fs) — the
    /// counterpart to `upsertGameFacets`/`upsertGameIdentityCard` for the
    /// three `hltb_*` columns. Same slice discipline: `ON CONFLICT DO
    /// UPDATE` names only these three columns, never touching `fetched_at`
    /// (the facet-backfill cursor) or any other column on the row.
    let upsertGameHltbHours
        (conn: SqliteConnection)
        (slug: string)
        (hours: float option)
        (mainPlusHours: float option)
        (completionistHours: float option)
        : unit =
        conn
        |> Db.newCommand
            """
            INSERT INTO game_metadata_cache (game_slug, hltb_hours, hltb_main_plus_hours, hltb_completionist_hours)
            VALUES (@game_slug, @hltb_hours, @hltb_main_plus_hours, @hltb_completionist_hours)
            ON CONFLICT(game_slug) DO UPDATE SET
                hltb_hours = excluded.hltb_hours,
                hltb_main_plus_hours = excluded.hltb_main_plus_hours,
                hltb_completionist_hours = excluded.hltb_completionist_hours
            """
        |> Db.setParams [
            "game_slug", SqlType.String slug
            "hltb_hours", (match hours with Some h -> SqlType.Double h | None -> SqlType.Null)
            "hltb_main_plus_hours", (match mainPlusHours with Some h -> SqlType.Double h | None -> SqlType.Null)
            "hltb_completionist_hours", (match completionistHours with Some h -> SqlType.Double h | None -> SqlType.Null)
        ]
        |> Db.exec

    let private encodeDeckCompat (compat: DeckCompatibility) =
        match compat with
        | Verified -> "Verified"
        | Playable -> "Playable"
        | Unsupported -> "Unsupported"
        | Unknown -> "Unknown"

    /// games-kfpqp: the re-check cohort's own decode of the stored verdict —
    /// deliberately local to this module rather than reusing
    /// `GameProjection.fs`'s private `decodeDeckCompat` (ADR-0045's
    /// by-construction invariant runs one way only: no `*Projection.fs` file
    /// may reference `MetadataCache`, not the reverse). A NULL or otherwise
    /// unrecognised stored string decodes to `Unknown`, matching the badge's
    /// own honest-degradation default and giving the re-check cursor the
    /// shortest, most eager age limit for a row whose stored value can't be
    /// trusted at all.
    let private decodeDeckCompat (s: string option) : DeckCompatibility =
        match s with
        | Some "Verified" -> Verified
        | Some "Playable" -> Playable
        | Some "Unsupported" -> Unsupported
        | _ -> Unknown

    /// integration-sk80c: one cached similar-games entry, source-neutral
    /// (Steam entries carry only `SteamAppId`; IGDB entries carry `IgdbId` and
    /// an optional `SteamAppId`).
    type SimilarCacheItem = {
        SteamAppId: int option
        IgdbId: int option
        Name: string
        ShortDescription: string option
        ReleaseYear: int option
        CoverUrl: string option
        FallbackCoverUrl: string option
    }

    /// games-s7m2k / integration-sk80c: the cached similar-games list for
    /// `slug` in the source's order, with the source that produced it and the
    /// time it was last successfully fetched (None = never).
    let readSimilarGames (conn: SqliteConnection) (slug: string) : SimilarCacheItem list * (string * System.DateTime) option =
        let items =
            conn
            |> Db.newCommand
                """
                SELECT steam_app_id, igdb_id, name, short_description, release_year, cover_url, fallback_cover_url
                FROM similar_game_cache WHERE game_slug = @slug ORDER BY position
                """
            |> Db.setParams [ "slug", SqlType.String slug ]
            |> Db.query (fun (rd: IDataReader) ->
                let optStr (col: string) =
                    if rd.IsDBNull(rd.GetOrdinal col) then None else Some (rd.ReadString col)
                let optInt (col: string) =
                    if rd.IsDBNull(rd.GetOrdinal col) then None else Some (rd.ReadInt32 col)
                { SteamAppId = optInt "steam_app_id"
                  IgdbId = optInt "igdb_id"
                  Name = rd.ReadString "name"
                  ShortDescription = optStr "short_description"
                  ReleaseYear = optInt "release_year"
                  CoverUrl = optStr "cover_url"
                  FallbackCoverUrl = optStr "fallback_cover_url" })
        let fetched =
            conn
            |> Db.newCommand "SELECT fetched_at, source FROM similar_game_fetch WHERE game_slug = @slug"
            |> Db.setParams [ "slug", SqlType.String slug ]
            |> Db.querySingle (fun (rd: IDataReader) -> rd.ReadString "source", rd.ReadString "fetched_at")
            |> Option.map (fun (source, s) ->
                source, System.DateTime.Parse(s, null, System.Globalization.DateTimeStyles.RoundtripKind))
        items, fetched

    /// games-s7m2k / integration-sk80c: replaces `slug`'s cached list
    /// wholesale and stamps `fetched_at` + `source` (one transaction). Called
    /// only on a successful fetch.
    let replaceSimilarGames (conn: SqliteConnection) (slug: string) (source: string) (items: SimilarCacheItem list) (now: System.DateTime) : unit =
        use tx = conn.BeginTransaction()
        conn
        |> Db.newCommand "DELETE FROM similar_game_cache WHERE game_slug = @slug"
        |> Db.setParams [ "slug", SqlType.String slug ]
        |> Db.exec
        let optStr (v: string option) =
            match v with Some x -> SqlType.String x | None -> SqlType.Null
        let optInt (v: int option) =
            match v with Some x -> SqlType.Int32 x | None -> SqlType.Null
        items
        |> List.iteri (fun pos item ->
            conn
            |> Db.newCommand
                """
                INSERT INTO similar_game_cache
                    (game_slug, position, source, steam_app_id, igdb_id, name, short_description, release_year, cover_url, fallback_cover_url)
                VALUES (@slug, @position, @source, @app_id, @igdb_id, @name, @short_description, @release_year, @cover_url, @fallback_cover_url)
                """
            |> Db.setParams [
                "slug", SqlType.String slug
                "position", SqlType.Int32 pos
                "source", SqlType.String source
                "app_id", optInt item.SteamAppId
                "igdb_id", optInt item.IgdbId
                "name", SqlType.String item.Name
                "short_description", optStr item.ShortDescription
                "release_year", optInt item.ReleaseYear
                "cover_url", optStr item.CoverUrl
                "fallback_cover_url", optStr item.FallbackCoverUrl
            ]
            |> Db.exec)
        conn
        |> Db.newCommand
            """
            INSERT INTO similar_game_fetch (game_slug, fetched_at, source) VALUES (@slug, @fetched_at, @source)
            ON CONFLICT(game_slug) DO UPDATE SET fetched_at = excluded.fetched_at, source = excluded.source
            """
        |> Db.setParams [ "slug", SqlType.String slug; "fetched_at", SqlType.String (now.ToString("o")); "source", SqlType.String source ]
        |> Db.exec
        tx.Commit()

    /// games-b8xnw: the ongoing write path for `game_metadata_cache.deck_compat`
    /// — the resumable Deck-compat backfill job's only writer, stamping its
    /// OWN `deck_compat_fetched_at` cursor column (never the play-facets
    /// `fetched_at` column — see `initialize`'s doc comment for why they must
    /// stay separate). Same `INSERT ... ON CONFLICT DO UPDATE` slice
    /// discipline as `upsertGameFacets`/`upsertGameIdentityCard`: only these
    /// two columns are named, so an existing row's facet/identity-card/hltb
    /// columns are never touched.
    ///
    /// games-wkyf0: a genuine success also clears
    /// `deck_compat_failed_attempts`/`deck_compat_last_attempt_at` — a game
    /// that failed N times and then succeeds is no longer "in backoff" for
    /// anything, since `findGamesNeedingDeckCompatBackfill` drops it from its
    /// cursor entirely once `deck_compat_fetched_at` is stamped.
    ///
    /// games-kfpqp: `now` is the caller's injected clock instead of this
    /// function stamping `DateTime.UtcNow` itself — a re-check's success
    /// re-stamps `deck_compat_fetched_at`, and that stamp must share the
    /// exact same clock the cursor's own age-limit comparison uses, or an
    /// injected-clock test would see a just-re-checked game as still due.
    let upsertGameDeckCompat (conn: SqliteConnection) (slug: string) (compat: DeckCompatibility) (now: System.DateTime) : unit =
        conn
        |> Db.newCommand
            """
            INSERT INTO game_metadata_cache
                (game_slug, deck_compat, deck_compat_fetched_at, deck_compat_failed_attempts, deck_compat_last_attempt_at)
            VALUES (@game_slug, @deck_compat, @deck_compat_fetched_at, 0, NULL)
            ON CONFLICT(game_slug) DO UPDATE SET
                deck_compat = excluded.deck_compat,
                deck_compat_fetched_at = excluded.deck_compat_fetched_at,
                deck_compat_failed_attempts = NULL,
                deck_compat_last_attempt_at = NULL
            """
        |> Db.setParams [
            "game_slug", SqlType.String slug
            "deck_compat", SqlType.String (encodeDeckCompat compat)
            "deck_compat_fetched_at", SqlType.String (now.ToString("o"))
        ]
        |> Db.exec

    /// games-wkyf0: the Deck-compat backfill job's failed-attempt bookkeeping
    /// — called on both a `Steam.getDeckCompatibility` `Error` result and an
    /// unhandled exception (`GameDeckCompatBackfill.runBackfill`'s two
    /// failure branches). Increments the row's own attempt counter and
    /// stamps the attempt time; never touches `deck_compat`/
    /// `deck_compat_fetched_at`, so a game that has never had a successful
    /// fetch keeps rendering the "Unknown" badge exactly as before this task.
    /// `now` is an injected clock (the caller's own parameter, ultimately
    /// `Composition.fs`'s `DateTime.UtcNow` in production) so backoff is
    /// testable without sleeping.
    let recordDeckCompatFailedAttempt (conn: SqliteConnection) (slug: string) (now: System.DateTime) : unit =
        conn
        |> Db.newCommand
            """
            UPDATE game_metadata_cache
            SET deck_compat_failed_attempts = COALESCE(deck_compat_failed_attempts, 0) + 1,
                deck_compat_last_attempt_at = @deck_compat_last_attempt_at
            WHERE game_slug = @game_slug
            """
        |> Db.setParams [
            "game_slug", SqlType.String slug
            "deck_compat_last_attempt_at", SqlType.String (now.ToString("o"))
        ]
        |> Db.exec

    /// games-b8xnw (verifier iteration 1 fix): the cache-tier read of
    /// `deck_compat` for badge-rendering purposes was dropped from here —
    /// `GameProjection.fs` keeps its own private `readDeckCompat`/
    /// `decodeDeckCompat` duplicate (same precedent as `decodeVrSupport`)
    /// rather than calling into this module, so `*Projection.fs` files never
    /// reference `MetadataCache` in code (ADR-0045's by-construction
    /// invariant, which runs one way only — nothing bars this module from
    /// decoding its own column for its own cursor's purposes, which
    /// games-kfpqp's `decodeDeckCompat` above does).

    /// games-wkyf0: the backoff delay for a game with `failedAttempts` prior
    /// failed fetches — `min(2^attempts, 30)` days (2, 4, 8, 16, then a flat
    /// 30-day ceiling). All failure kinds (a `Steam.getDeckCompatibility`
    /// `Error` result and an unhandled exception alike) back off the same
    /// way on purpose — see the task's Notes: a transient network error
    /// costs at most two extra days, which does not matter for a
    /// never-time-critical badge, and one rule is easier to pin than a
    /// transient/permanent classifier.
    let private deckCompatBackoffDays (failedAttempts: int) : float =
        min (2.0 ** float failedAttempts) 30.0

    /// games-kfpqp (ADR-0087): how long a recorded verdict is trusted before
    /// the re-check cohort re-fetches it, per verdict on record. `Unknown`
    /// gets the shortest window since it is the verdict most likely still in
    /// flux as Valve tests more of the catalogue; `Verified` the longest
    /// since a confirmed-working game is the least likely to regress.
    /// `Playable`/`Unsupported` share the middle value — both can move either
    /// direction (a patch, an anti-cheat change) with no evidence either one
    /// is more volatile than the other. A stored verdict that fails to decode
    /// (NULL or unrecognised — see `decodeDeckCompat` above) is `Unknown` for
    /// this purpose too, the shortest, most eager window.
    let private deckCompatRecheckAgeLimitDays (verdict: DeckCompatibility) : float =
        match verdict with
        | Unknown -> 30.0
        | Playable | Unsupported -> 90.0
        | Verified -> 180.0

    /// games-kfpqp (ADR-0087): the re-check cohort is capped at this many
    /// games per run. Without a cap, every game stamped during the initial
    /// never-fetched pass comes due on the same night once its age limit
    /// elapses, producing one large burst against the storefront; with it,
    /// the initial hump drains over a few weeks and the steady state is a
    /// small, steady trickle. The never-fetched cohort below is NOT subject
    /// to this cap — a newly added game must still be picked up the very
    /// next morning regardless of how many re-checks are already due.
    let private deckCompatRecheckCap = 25

    /// games-b8xnw (games-wkyf0: now clock-injected and backoff-aware;
    /// games-kfpqp/ADR-0087: gained the re-check cohort below): the resumable
    /// Deck-compat backfill job's cursor — same shape as
    /// `findGamesNeedingFacetBackfill`, but walking its own
    /// `deck_compat_fetched_at` column so the two backfills' resume cursors
    /// never interfere with each other. A never-attempted game
    /// (`deck_compat_last_attempt_at IS NULL`) is always eligible; a game
    /// with prior failed attempts is skipped until `deckCompatBackoffDays`
    /// have passed since its last attempt. `now` is the caller's injected
    /// clock, so both the backoff and the re-check age limits are testable
    /// without sleeping.
    ///
    /// Returns each candidate's recorded verdict: `None` for the
    /// never-fetched cohort, `Some verdict` for the re-check cohort — the
    /// only way the caller (`GameDeckCompatBackfill.runBackfill`) can count
    /// the two cohorts separately and detect a re-check whose fresh verdict
    /// differs from the one on record.
    let findGamesNeedingDeckCompatBackfill (conn: SqliteConnection) (now: System.DateTime) : (string * int * DeckCompatibility option) list =
        let notInBackoff (failedAttempts: int) (lastAttemptAt: System.DateTime option) =
            match lastAttemptAt with
            | None -> true // never attempted — always eligible
            | Some lastAttempt -> now >= lastAttempt.AddDays(deckCompatBackoffDays failedAttempts)

        // The never-fetched cohort: unchanged in shape from before
        // games-kfpqp, and NOT subject to `deckCompatRecheckCap` — see that
        // constant's doc comment for why.
        let neverFetched =
            conn
            |> Db.newCommand
                """
                SELECT mc.game_slug, gd.steam_app_id, mc.deck_compat_failed_attempts, mc.deck_compat_last_attempt_at
                FROM game_metadata_cache mc
                JOIN game_detail gd ON gd.slug = mc.game_slug
                WHERE mc.deck_compat_fetched_at IS NULL AND gd.steam_app_id IS NOT NULL
                """
            |> Db.query (fun (rd: IDataReader) ->
                let slug = rd.ReadString "game_slug"
                let steamAppId = rd.ReadInt32 "steam_app_id"
                let failedAttempts =
                    if rd.IsDBNull(rd.GetOrdinal("deck_compat_failed_attempts")) then 0
                    else rd.ReadInt32 "deck_compat_failed_attempts"
                let lastAttemptAt =
                    if rd.IsDBNull(rd.GetOrdinal("deck_compat_last_attempt_at")) then None
                    else Some (System.DateTime.Parse(rd.ReadString "deck_compat_last_attempt_at", null, System.Globalization.DateTimeStyles.RoundtripKind))
                (slug, steamAppId, failedAttempts, lastAttemptAt))
            |> List.filter (fun (_, _, failedAttempts, lastAttemptAt) -> notInBackoff failedAttempts lastAttemptAt)
            |> List.map (fun (slug, steamAppId, _, _) -> (slug, steamAppId, None))

        // games-kfpqp/ADR-0087: the re-check cohort — a game whose verdict is
        // already recorded but old enough, per `deckCompatRecheckAgeLimitDays`,
        // that it is worth re-fetching. The failed-attempt backoff filter
        // (`notInBackoff`) runs BEFORE the cap below, per this task's
        // explicit ordering: age limit -> backoff -> oldest-first -> take 25.
        // Capping in SQL first (e.g. `LIMIT 25`) would let 25 re-checks
        // sitting in backoff occupy every slot and starve the cohort of
        // actually-eligible candidates.
        let dueRechecks =
            conn
            |> Db.newCommand
                """
                SELECT mc.game_slug, gd.steam_app_id, mc.deck_compat, mc.deck_compat_fetched_at,
                       mc.deck_compat_failed_attempts, mc.deck_compat_last_attempt_at
                FROM game_metadata_cache mc
                JOIN game_detail gd ON gd.slug = mc.game_slug
                WHERE mc.deck_compat_fetched_at IS NOT NULL AND gd.steam_app_id IS NOT NULL
                """
            |> Db.query (fun (rd: IDataReader) ->
                let slug = rd.ReadString "game_slug"
                let steamAppId = rd.ReadInt32 "steam_app_id"
                let verdict =
                    decodeDeckCompat (
                        if rd.IsDBNull(rd.GetOrdinal("deck_compat")) then None
                        else Some (rd.ReadString "deck_compat"))
                let fetchedAt = System.DateTime.Parse(rd.ReadString "deck_compat_fetched_at", null, System.Globalization.DateTimeStyles.RoundtripKind)
                let failedAttempts =
                    if rd.IsDBNull(rd.GetOrdinal("deck_compat_failed_attempts")) then 0
                    else rd.ReadInt32 "deck_compat_failed_attempts"
                let lastAttemptAt =
                    if rd.IsDBNull(rd.GetOrdinal("deck_compat_last_attempt_at")) then None
                    else Some (System.DateTime.Parse(rd.ReadString "deck_compat_last_attempt_at", null, System.Globalization.DateTimeStyles.RoundtripKind))
                (slug, steamAppId, verdict, fetchedAt, failedAttempts, lastAttemptAt))
            |> List.filter (fun (_, _, verdict, fetchedAt, _, _) ->
                now >= fetchedAt.AddDays(deckCompatRecheckAgeLimitDays verdict))
            |> List.filter (fun (_, _, _, _, failedAttempts, lastAttemptAt) -> notInBackoff failedAttempts lastAttemptAt)
            |> List.sortBy (fun (_, _, _, fetchedAt, _, _) -> fetchedAt) // oldest deck_compat_fetched_at first
            |> List.truncate deckCompatRecheckCap
            |> List.map (fun (slug, steamAppId, verdict, _, _, _) -> (slug, steamAppId, Some verdict))

        neverFetched @ dueRechecks

    /// games-a7dqx: the resumable backfill job's cursor — every game whose
    /// cache row is still seed-only (`fetched_at IS NULL`, ADR-0045's
    /// "seeded from the projection, never actually fetched" cohort) and has
    /// a Steam app id to fetch facets for. The `WHERE` clause IS the resume
    /// cursor: a row the job successfully processes gets `fetched_at`
    /// stamped by `upsertGameFacets`, so it drops out of this query on the
    /// next run — no separate cursor table needed. Games created after this
    /// task's deploy with no `game_metadata_cache` row at all (the
    /// creation-path cache-write is games-v4nqe's job) are out of scope for
    /// this cursor by construction — an `INNER JOIN`, not a `LEFT JOIN`.
    let findGamesNeedingFacetBackfill (conn: SqliteConnection) : (string * int) list =
        conn
        |> Db.newCommand
            """
            SELECT mc.game_slug, gd.steam_app_id
            FROM game_metadata_cache mc
            JOIN game_detail gd ON gd.slug = mc.game_slug
            WHERE mc.fetched_at IS NULL AND gd.steam_app_id IS NOT NULL
            """
        |> Db.query (fun (rd: IDataReader) ->
            rd.ReadString "game_slug", rd.ReadInt32 "steam_app_id")

    /// games-ev65k: the release-date backfill/ongoing-write path — the same
    /// slice discipline as `upsertGameFacets`/`upsertGameDeckCompat` (`INSERT
    /// ... ON CONFLICT DO UPDATE` naming only these four columns, never
    /// touching any other column on the row), stamping its OWN
    /// `release_date_fetched_at` cursor on every genuine write. Called both
    /// by the resumable backfill job and by every creation-path/Steam-fetch
    /// call site in `Api.fs` (mirroring how those same sites already call
    /// `upsertGameFacets`) — a fresh Steam fetch keeps both slices current in
    /// one place, and a freshly-created game's row is immediately excluded
    /// from the backfill's own "never fetched" cohort, exactly like facets.
    let upsertGameReleaseDate
        (conn: SqliteConnection)
        (slug: string)
        (releaseDateRaw: string)
        (releaseDateParsed: string option)
        (comingSoon: bool)
        : unit =
        conn
        |> Db.newCommand
            """
            INSERT INTO game_metadata_cache (game_slug, release_date_raw, release_date_parsed, coming_soon, release_date_fetched_at)
            VALUES (@game_slug, @release_date_raw, @release_date_parsed, @coming_soon, @release_date_fetched_at)
            ON CONFLICT(game_slug) DO UPDATE SET
                release_date_raw = excluded.release_date_raw,
                release_date_parsed = excluded.release_date_parsed,
                coming_soon = excluded.coming_soon,
                release_date_fetched_at = excluded.release_date_fetched_at
            """
        |> Db.setParams [
            "game_slug", SqlType.String slug
            "release_date_raw", SqlType.String releaseDateRaw
            "release_date_parsed", (match releaseDateParsed with Some d -> SqlType.String d | None -> SqlType.Null)
            "coming_soon", SqlType.Int32 (if comingSoon then 1 else 0)
            "release_date_fetched_at", SqlType.String (System.DateTime.UtcNow.ToString("o"))
        ]
        |> Db.exec

    /// games-ev65k: the resumable release-date backfill's own cursor —
    /// deliberately NOT a plain `fetched_at IS NULL` cohort like
    /// `findGamesNeedingFacetBackfill`/`findGamesNeedingDeckCompatBackfill`,
    /// because a release date is expected to *change* while a game remains
    /// unreleased (delays are common — the whole point of this task). Three
    /// conditions make a game a candidate: (1) never fetched at all — the
    /// initial-pass cohort, identical in shape to the other two backfills;
    /// (2) Steam's own `coming_soon` flag is still set; (3) the parsed date
    /// is NULL (unparseable/TBA — worth retrying in case a later Steam
    /// update supplies a cleaner string) or still in the future. A game that
    /// has been fetched at least once, is not `coming_soon`, and has a
    /// parsed date at or before today drops out of this query permanently —
    /// the self-draining property the task calls for. `date('now')` is
    /// UTC, matching `release_date_parsed`'s lexical ISO comparison.
    let findGamesNeedingReleaseDateBackfill (conn: SqliteConnection) : (string * int) list =
        conn
        |> Db.newCommand
            """
            SELECT mc.game_slug, gd.steam_app_id
            FROM game_metadata_cache mc
            JOIN game_detail gd ON gd.slug = mc.game_slug
            WHERE gd.steam_app_id IS NOT NULL
              AND (
                mc.release_date_fetched_at IS NULL
                OR mc.coming_soon = 1
                OR mc.release_date_parsed IS NULL
                OR mc.release_date_parsed > date('now')
              )
            """
        |> Db.query (fun (rd: IDataReader) ->
            rd.ReadString "game_slug", rd.ReadInt32 "steam_app_id")

    /// games-fffvm: the resumable description backfill's own stamp write —
    /// deliberately NOT folded into `upsertGameIdentityCard` (that helper is
    /// shared with `Api.fs`'s description-LESS refresh calls via
    /// `updateGameIdentityCache`, so stamping inside it would wrongly mark a
    /// short_description/website_url-only refresh as "description fetched",
    /// per this task's stamping rule). `INSERT ... ON CONFLICT DO UPDATE`
    /// names only this one column, so the stamp survives a row that doesn't
    /// exist yet at all — the RAWG-only legacy population games-v4nqe's seed
    /// never created a row for — without touching any other column.
    let stampDescriptionFetched (conn: SqliteConnection) (slug: string) : unit =
        conn
        |> Db.newCommand
            """
            INSERT INTO game_metadata_cache (game_slug, description_fetched_at)
            VALUES (@game_slug, @description_fetched_at)
            ON CONFLICT(game_slug) DO UPDATE SET
                description_fetched_at = excluded.description_fetched_at
            """
        |> Db.setParams [
            "game_slug", SqlType.String slug
            "description_fetched_at", SqlType.String (System.DateTime.UtcNow.ToString("o"))
        ]
        |> Db.exec

    /// games-fffvm: which third party a description candidate's fetch
    /// should come from — Steam's storefront (already-sanitized at decode
    /// time, `Steam.storeDescription`) or RAWG's game-details endpoint
    /// (sanitized by the caller, `DescriptionSanitizer.sanitize`).
    type DescriptionSource =
        | SteamApp of int
        | RawgGame of int

    /// games-fffvm (ADR-0043/ADR-0045): the re-sanitization backfill's own
    /// cursor. Unlike `findGamesNeedingFacetBackfill`/
    /// `findGamesNeedingDeckCompatBackfill` (an INNER JOIN — a game with no
    /// cache row yet is out of scope by construction), this is a LEFT JOIN,
    /// mirroring `GameProjection.findGamesWithEmptyDescriptionAndSteamAppId`:
    /// the RAWG-only legacy population (games-v4nqe's seed only created rows
    /// for games that existed at seed time) can have NO cache row at all,
    /// and `mc.description_fetched_at IS NULL` is still true for a missing
    /// joined row. Both ids come from `game_detail` — `game_metadata_cache`'s
    /// own `rawg_id` column is a one-time seed copy, never updated after
    /// (`Game_rawg_id_set` only writes `game_detail`), so reading it here
    /// would silently miss every game whose RAWG link was set after the
    /// seed ran. Steam wins when both ids are present (returned once, as a
    /// Steam candidate) — no same-run fallback to RAWG on a Steam failure;
    /// the row simply stays unstamped and is retried next run.
    let findGamesNeedingDescriptionBackfill (conn: SqliteConnection) : (string * DescriptionSource) list =
        conn
        |> Db.newCommand
            """
            SELECT gd.slug, gd.steam_app_id, gd.rawg_id
            FROM game_detail gd
            LEFT JOIN game_metadata_cache mc ON mc.game_slug = gd.slug
            WHERE mc.description_fetched_at IS NULL
              AND (gd.steam_app_id IS NOT NULL OR gd.rawg_id IS NOT NULL)
            """
        |> Db.query (fun (rd: IDataReader) ->
            let slug = rd.ReadString "slug"
            let source =
                if not (rd.IsDBNull(rd.GetOrdinal("steam_app_id"))) then
                    SteamApp (rd.ReadInt32 "steam_app_id")
                else
                    RawgGame (rd.ReadInt32 "rawg_id")
            slug, source)

    /// books-y9kxy (ADR-0076 §3 / ADR-0045): the description/length/series
    /// metadata cache slice — `page_count`, `runtime_minutes`, `description`,
    /// `narrators`, `series_name`/`series_position`, `publisher`,
    /// `published_date`, `average_rating`, `language`. Written by
    /// Integration's Open Library/Audible/Audnexus adapters (later tasks),
    /// read at query time by `BookProjection.getBySlug`'s join — a
    /// `ProjectionHandler` never touches this table.
    type BookMetadata = {
        Description: string option
        PageCount: int option
        RuntimeMinutes: int option
        Narrators: string list
        SeriesName: string option
        SeriesPosition: int option
        Publisher: string option
        PublishedDate: string option
        AverageRating: float option
        Language: string option
        Source: string option
    }

    let private emptyBookMetadata : BookMetadata = {
        Description = None
        PageCount = None
        RuntimeMinutes = None
        Narrators = []
        SeriesName = None
        SeriesPosition = None
        Publisher = None
        PublishedDate = None
        AverageRating = None
        Language = None
        Source = None
    }

    /// `INSERT ... ON CONFLICT DO UPDATE` naming every column this slice
    /// owns — the whole table, since `book_metadata_cache` has no other
    /// writer/slice to preserve (unlike `game_metadata_cache`'s several
    /// independently-scheduled slices). Stamps `fetched_at` on every genuine
    /// write, the same "seed vs. real fetch" distinction every other cache
    /// upsert in this module uses (there is no seed step for books — this is
    /// always a genuine fetch).
    let upsertBookMetadata (conn: SqliteConnection) (slug: string) (metadata: BookMetadata) : unit =
        let narratorsJson = metadata.Narrators |> List.map Encode.string |> Encode.list |> Encode.toString 0
        conn
        |> Db.newCommand
            """
            INSERT INTO book_metadata_cache
                (book_slug, description, page_count, runtime_minutes, narrators, series_name, series_position,
                 publisher, published_date, average_rating, language, source, fetched_at)
            VALUES
                (@book_slug, @description, @page_count, @runtime_minutes, @narrators, @series_name, @series_position,
                 @publisher, @published_date, @average_rating, @language, @source, @fetched_at)
            ON CONFLICT(book_slug) DO UPDATE SET
                description = excluded.description,
                page_count = excluded.page_count,
                runtime_minutes = excluded.runtime_minutes,
                narrators = excluded.narrators,
                series_name = excluded.series_name,
                series_position = excluded.series_position,
                publisher = excluded.publisher,
                published_date = excluded.published_date,
                average_rating = excluded.average_rating,
                language = excluded.language,
                source = excluded.source,
                fetched_at = excluded.fetched_at
            """
        |> Db.setParams [
            "book_slug", SqlType.String slug
            "description", (match metadata.Description with Some d -> SqlType.String d | None -> SqlType.Null)
            "page_count", (match metadata.PageCount with Some p -> SqlType.Int32 p | None -> SqlType.Null)
            "runtime_minutes", (match metadata.RuntimeMinutes with Some r -> SqlType.Int32 r | None -> SqlType.Null)
            "narrators", SqlType.String narratorsJson
            "series_name", (match metadata.SeriesName with Some s -> SqlType.String s | None -> SqlType.Null)
            "series_position", (match metadata.SeriesPosition with Some p -> SqlType.Int32 p | None -> SqlType.Null)
            "publisher", (match metadata.Publisher with Some p -> SqlType.String p | None -> SqlType.Null)
            "published_date", (match metadata.PublishedDate with Some d -> SqlType.String d | None -> SqlType.Null)
            "average_rating", (match metadata.AverageRating with Some r -> SqlType.Double r | None -> SqlType.Null)
            "language", (match metadata.Language with Some l -> SqlType.String l | None -> SqlType.Null)
            "source", (match metadata.Source with Some s -> SqlType.String s | None -> SqlType.Null)
            "fetched_at", SqlType.String (System.DateTime.UtcNow.ToString("o"))
        ]
        |> Db.exec

    /// Honest-degradation read (ADR-0048) — an empty `BookMetadata` when no
    /// cache row exists yet, never a fabricated value.
    let tryGetBookMetadata (conn: SqliteConnection) (slug: string) : BookMetadata =
        conn
        |> Db.newCommand
            "SELECT description, page_count, runtime_minutes, narrators, series_name, series_position, publisher, published_date, average_rating, language, source FROM book_metadata_cache WHERE book_slug = @slug"
        |> Db.setParams [ "slug", SqlType.String slug ]
        |> Db.querySingle (fun (rd: IDataReader) ->
            { Description = if rd.IsDBNull(rd.GetOrdinal("description")) then None else Some (rd.ReadString "description")
              PageCount = if rd.IsDBNull(rd.GetOrdinal("page_count")) then None else Some (rd.ReadInt32 "page_count")
              RuntimeMinutes = if rd.IsDBNull(rd.GetOrdinal("runtime_minutes")) then None else Some (rd.ReadInt32 "runtime_minutes")
              Narrators =
                if rd.IsDBNull(rd.GetOrdinal("narrators")) then []
                else Decode.fromString (Decode.list Decode.string) (rd.ReadString "narrators") |> Result.defaultValue []
              SeriesName = if rd.IsDBNull(rd.GetOrdinal("series_name")) then None else Some (rd.ReadString "series_name")
              SeriesPosition = if rd.IsDBNull(rd.GetOrdinal("series_position")) then None else Some (rd.ReadInt32 "series_position")
              Publisher = if rd.IsDBNull(rd.GetOrdinal("publisher")) then None else Some (rd.ReadString "publisher")
              PublishedDate = if rd.IsDBNull(rd.GetOrdinal("published_date")) then None else Some (rd.ReadString "published_date")
              AverageRating = if rd.IsDBNull(rd.GetOrdinal("average_rating")) then None else Some (rd.ReadDouble "average_rating")
              Language = if rd.IsDBNull(rd.GetOrdinal("language")) then None else Some (rd.ReadString "language")
              Source = if rd.IsDBNull(rd.GetOrdinal("source")) then None else Some (rd.ReadString "source") })
        |> Option.defaultValue emptyBookMetadata

    /// integration-qqpq9 (ADR-0043/ADR-0089): records a downloaded
    /// companion-PDF's RELATIVE path (`PdfStore.relativePath asin`) — a
    /// narrow `UPDATE`, never the full `upsertBookMetadata` row-replace, so
    /// the Audible sync's PDF write can never clobber whatever the
    /// OpenLibrary/Audnexus enrichment upsert wrote last, and vice versa.
    /// `INSERT OR IGNORE` first guarantees a row exists even for a book
    /// whose enrichment upsert hasn't run yet (e.g. one the nightly sync
    /// just created).
    let setBookCompanionPdfPath (conn: SqliteConnection) (slug: string) (relativePath: string) : unit =
        conn
        |> Db.newCommand "INSERT OR IGNORE INTO book_metadata_cache (book_slug) VALUES (@slug)"
        |> Db.setParams [ "slug", SqlType.String slug ]
        |> Db.exec
        conn
        |> Db.newCommand "UPDATE book_metadata_cache SET companion_pdf_path = @path WHERE book_slug = @slug"
        |> Db.setParams [ "slug", SqlType.String slug; "path", SqlType.String relativePath ]
        |> Db.exec

    /// Honest-degradation read — `None` when no companion PDF has been
    /// downloaded (or recorded) for this book yet.
    let tryGetBookCompanionPdfPath (conn: SqliteConnection) (slug: string) : string option =
        conn
        |> Db.newCommand "SELECT companion_pdf_path FROM book_metadata_cache WHERE book_slug = @slug"
        |> Db.setParams [ "slug", SqlType.String slug ]
        |> Db.querySingle (fun (rd: IDataReader) ->
            if rd.IsDBNull(rd.GetOrdinal("companion_pdf_path")) then None else Some (rd.ReadString "companion_pdf_path"))
        |> Option.flatten
