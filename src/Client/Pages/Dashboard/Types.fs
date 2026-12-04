module Mediatheca.Client.Pages.Dashboard.Types

open Mediatheca.Shared
open Feliz.Router
open Mediatheca.Client

type DashboardTab =
    | All
    | MoviesTab
    | SeriesTab
    | GamesTab
    | BooksTab

type AchievementsState =
    | AchievementsNotLoaded
    | AchievementsLoading
    | AchievementsReady of SteamAchievement list
    | AchievementsError of string

/// One expandable, query-backed card on the dashboard. Identity is per card,
/// not per query: the All tab's "Next episode" and the Series tab's "Next Up"
/// both read `SeriesNextUpQuery`, but each grows inside its own tab.
type DashboardCard =
    | AllNextEpisode
    | AllMoviesToWatch
    | AllGamesInFocus
    | MoviesRecentlyWatched
    | MoviesRecentlyAdded
    | MoviesToWatch
    | MoviesTopActors
    | MoviesTopDirectors
    | MoviesTopWatchedWith
    | SeriesNextUp
    | SeriesReturningSoon
    | SeriesRecentlyFinished
    | SeriesRecentlyAbandoned
    | SeriesTopWatchedWith
    | GamesRecentlyPlayed
    | GamesRecentlyAdded
    | GamesUpcoming
    | GamesRecentAchievements
    /// intelligence-dnv2y: the All-tab "Reading" card — In Focus books plus
    /// the 7-day finished linger (mirrors `AllMoviesToWatch`'s split from its
    /// tab's own strict card).
    | AllReading
    /// intelligence-dnv2y: the Books tab's three rails, each strict (no
    /// linger — the All tab's `AllReading` card above carries that).
    | BooksReading
    | BooksFinished
    | BooksAdded

module DashboardCard =
    /// The query an expanded card re-runs with its row limit lifted.
    let query (card: DashboardCard) : DashboardCardQuery =
        match card with
        | AllNextEpisode | SeriesNextUp -> SeriesNextUpQuery
        // intelligence-b1nz5: split from `MoviesToWatch`'s query — the
        // All-tab card also lingers on recently-watched movies; the Movies
        // tab's own card stays strictly unwatched-only.
        | AllMoviesToWatch -> AllMoviesToWatchQuery
        | MoviesToWatch -> MoviesToWatchQuery
        | AllGamesInFocus -> GamesInFocusQuery
        | MoviesRecentlyWatched -> MoviesRecentlyWatchedQuery
        | MoviesRecentlyAdded -> MoviesRecentlyAddedQuery
        | MoviesTopActors -> MoviesTopActorsQuery
        | MoviesTopDirectors -> MoviesTopDirectorsQuery
        | MoviesTopWatchedWith -> MoviesTopWatchedWithQuery
        | SeriesReturningSoon -> SeriesReturningSoonQuery
        | SeriesRecentlyFinished -> SeriesRecentlyFinishedQuery
        | SeriesRecentlyAbandoned -> SeriesRecentlyAbandonedQuery
        | SeriesTopWatchedWith -> SeriesTopWatchedWithQuery
        | GamesRecentlyPlayed -> GamesRecentlyPlayedQuery
        | GamesRecentlyAdded -> GamesRecentlyAddedQuery
        | GamesUpcoming -> GamesUpcomingQuery
        | GamesRecentAchievements -> SteamRecentAchievementsQuery
        | AllReading -> AllCurrentlyReading
        | BooksReading -> BooksCurrentlyReading
        | BooksFinished -> BooksRecentlyFinished
        | BooksAdded -> BooksRecentlyAdded

/// The unlimited items of the expanded card. While the fetch is in flight
/// (and after a failed one) the view keeps showing the tab's own limited
/// items, so expanding is instant and never blanks the card.
type ExpandedItems =
    | ExpandedLoading
    | ExpandedReady of DashboardCardItems
    | ExpandedFailed of string

type ExpandedCard = {
    Card: DashboardCard
    Items: ExpandedItems
}

type Model = {
    ActiveTab: DashboardTab
    AllTabData: DashboardAllTab option
    MoviesTabData: DashboardMoviesTab option
    SeriesTabData: DashboardSeriesTab option
    GamesTabData: DashboardGamesTab option
    BooksTabData: DashboardBooksTab option
    Achievements: AchievementsState
    IsLoading: bool
    IsSyncing: bool
    /// The one card currently grown over the active tab's area, if any.
    Expanded: ExpandedCard option
    /// series-rb4nx: view-only, per-series choice of which rewatch session a
    /// dashboard series card displays (series slug -> rewatch id). Absent =
    /// the default session. Never sent to the server; reset on page reload.
    SelectedSessions: Map<string, string>
}

type Msg =
    | SwitchTab of DashboardTab
    | AllTabLoaded of DashboardAllTab
    | MoviesTabLoaded of DashboardMoviesTab
    | SeriesTabLoaded of DashboardSeriesTab
    | GamesTabLoaded of DashboardGamesTab
    | BooksTabLoaded of DashboardBooksTab
    | TabLoadError of string
    | AchievementsLoaded of Result<SteamAchievement list, string>
    | TriggerPlaytimeSync
    | PlaytimeSyncCompleted of Result<PlaytimeSyncResult, string>
    | Open_search_modal
    | ExpandCard of DashboardCard
    | CollapseCard
    /// series-rb4nx: switch a series card to another rewatch session (client state only).
    | SelectSeriesSession of seriesSlug: string * rewatchId: string
    /// Tagged with the card it was fetched for, so a reply that lands after a
    /// collapse or after another card took over is dropped, not applied.
    | ExpandedItemsLoaded of DashboardCard * Result<DashboardCardItems, string>

module SessionSwitch =
    /// The session a card displays: the selected one if the series still has
    /// it, otherwise the default (or the first, for a payload without sessions).
    let displayed (selected: Map<string, string>) (item: DashboardSeriesNextUp) : DashboardSessionView option =
        let chosen =
            selected
            |> Map.tryFind item.Slug
            |> Option.bind (fun id -> item.Sessions |> List.tryFind (fun s -> s.RewatchId = id))
        match chosen with
        | Some s -> Some s
        | None -> item.Sessions |> List.tryFind (fun s -> s.IsDefault)

    /// The card item with the displayed session's values overlaid onto the
    /// top-level watch-state/Next Up/friends fields. Initial state (nothing
    /// selected) is the default session, whose values already fill those
    /// fields.
    let apply (selected: Map<string, string>) (item: DashboardSeriesNextUp) : DashboardSeriesNextUp =
        match displayed selected item with
        | None -> item
        | Some s ->
            { item with
                WatchWithFriends = s.Friends
                EpisodeStillRef = s.EpisodeStillRef
                EpisodeOverview = s.EpisodeOverview
                NextUpSeason = s.NextUpSeason
                NextUpEpisode = s.NextUpEpisode
                NextUpTitle = s.NextUpTitle
                JellyfinEpisodeId = s.JellyfinEpisodeId
                WatchedEpisodeCount = s.WatchedEpisodeCount
                CurrentSeasonNumber = s.CurrentSeasonNumber
                CurrentSeasonWatched = s.CurrentSeasonWatched
                SeasonsTouched = s.SeasonsTouched
                ActiveSeasonIndex = s.ActiveSeasonIndex
                CurrentSeasonNextUpIndex = s.CurrentSeasonNextUpIndex }

    /// Pure selection update: records the chosen session for this series. The
    /// default session is stored like any other (`displayed` resolves it).
    let select (seriesSlug: string) (rewatchId: string) (selected: Map<string, string>) : Map<string, string> =
        Map.add seriesSlug rewatchId selected

    /// series-rb4nx: friends -> hero-card avatars. A solo session (no friends)
    /// shows exactly one neutral "You" placeholder with no link; otherwise one
    /// avatar per friend linking to the friend's page.
    let avatarsOf (friends: FriendRef list) : DesignSystem.NextEpisodeHeroFriend list =
        if List.isEmpty friends then
            [ { DesignSystem.NextEpisodeHeroFriend.ImageRef = None; Name = "You"; Href = None; OnClick = ignore } ]
        else
            friends
            |> List.map (fun f ->
                { DesignSystem.NextEpisodeHeroFriend.ImageRef = f.ImageRef
                  Name = f.Name
                  Href = Some (Router.format ("friends", f.Slug))
                  OnClick = fun () -> Router.navigate ("friends", f.Slug) })
