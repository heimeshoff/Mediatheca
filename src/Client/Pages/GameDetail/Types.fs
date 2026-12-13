module Mediatheca.Client.Pages.GameDetail.Types

open Mediatheca.Shared

type GameTab = Overview | Journal

type FriendPickerKind =
    | Recommend_picker
    | Play_with_picker
    | Played_with_picker
    /// games-zex36: friends on one individual play session, keyed by the
    /// session's natural key (the gaming day) — mirrors MovieDetail's
    /// `Session_friend_picker of sessionId`.
    | Session_friend_picker of day: string

type ImagePickerKind = Cover_picker | Backdrop_picker

type ConnectSteamState =
    | Idle
    | Searching
    | ShowingCandidates of SteamSearchResult list
    | Attaching of int
    | Failed of string

type ConnectRawgState =
    | RawgIdle
    | RawgSearching
    | RawgShowingCandidates of RawgSearchResult list
    | RawgAttaching of int
    | RawgFailed of string

type PlaySessionDraft = {
    Date: string         // yyyy-MM-dd
    MinutesText: string  // raw input — parse on save
}

type PlaySessionEditState =
    | EditIdle
    | Adding of draft: PlaySessionDraft
    // games-p6vkz: session identity is the natural key (game slug, gaming
    // day) — no synthetic id — so editing in progress is keyed on the
    // session's original date, not an int64 id.
    | Editing of originalDate: string * draft: PlaySessionDraft
    | Saving
    | EditFailed of string

/// games-h4xqd: the Similar games list is requested separately from the
/// game detail, so it has its own load state.
type SimilarGamesState =
    | SimilarLoading
    | SimilarLoaded of SimilarGame list

/// games-h4xqd: the "not in library" preview overlay. `Duplicate` carries
/// the existing library entry (slug, name) once `addGameFromSteam` answered
/// `Duplicate_found`; `Error` is a failed add, shown inside the overlay.
type SimilarPreview = {
    Game: SimilarGame
    IsAdding: bool
    Duplicate: (string * string) option
    Error: string option
}

type Model = {
    Slug: string
    Game: GameDetail option
    AllFriends: FriendListItem list
    AllCatalogs: CatalogListItem list
    GameCatalogs: CatalogRef list
    ShowCatalogPicker: bool
    IsLoading: bool
    ShowFriendPicker: FriendPickerKind option
    IsRatingOpen: bool
    IsStatusOpen: bool
    IsDescriptionExpanded: bool
    IsFriendsMenuOpen: bool
    ConfirmingRemove: bool
    ShowImagePicker: ImagePickerKind option
    ImageCandidates: GameImageCandidate list
    IsLoadingImages: bool
    IsSelectingImage: bool
    ImageVersion: int
    // games-hm3sf: the "From URL" text field's current value, alongside the
    // candidate grid in the same picker.
    ImageUrlText: string
    ActiveTab: GameTab
    PlaySessions: PlaySessionDto list
    PlaySessionEditState: PlaySessionEditState
    PendingDelete: string option
    HltbFetching: bool
    HltbNoData: bool
    Trailers: GameTrailerInfo list
    IsLoadingTrailers: bool
    PlayingTrailerUrl: string option
    FailedTrailerUrls: Set<string>
    ShowEventHistory: bool
    ConnectSteamState: ConnectSteamState
    ConnectRawgState: ConnectRawgState
    SimilarGames: SimilarGamesState
    SimilarPreview: SimilarPreview option
    Error: string option
}

type Msg =
    | Set_tab of GameTab
    | Load_game of string
    | Game_loaded of GameDetail option
    | Friends_loaded of FriendListItem list
    | Recommend_friend of friendSlug: string
    | Remove_recommendation of friendSlug: string
    | Want_to_play_with of friendSlug: string
    | Remove_want_to_play_with of friendSlug: string
    | Add_played_with of friendSlug: string
    | Remove_played_with of friendSlug: string
    | Add_family_owner of friendSlug: string
    | Remove_family_owner of friendSlug: string
    | Toggle_ownership
    | Command_result of Result<unit, string>
    | Open_friend_picker of FriendPickerKind
    | Close_friend_picker
    | Set_game_status of GameStatus
    | Toggle_status_dropdown
    | Toggle_rating_dropdown
    | Set_personal_rating of int
    | Personal_rating_result of Result<unit, string>
    | Toggle_friends_menu
    | Close_friends_menu
    | Add_friend_and_recommend of name: string
    | Friend_and_recommend_result of Result<unit, string>
    | Add_friend_and_play_with of name: string
    | Friend_and_play_with_result of Result<unit, string>
    | Add_friend_and_played_with of name: string
    | Friend_and_played_with_result of Result<unit, string>
    | Catalogs_loaded of CatalogListItem list
    | Game_catalogs_loaded of CatalogRef list
    | Open_catalog_picker
    | Close_catalog_picker
    | Add_to_catalog of catalogSlug: string
    | Remove_from_catalog of catalogSlug: string * entryId: string
    | Create_catalog_and_add of name: string
    | Catalog_result of Result<unit, string>
    | Open_image_picker of ImagePickerKind
    | Close_image_picker
    | Image_candidates_loaded of GameImageCandidate list
    | Select_image of url: string
    | Image_selected of Result<unit, string>
    // games-hm3sf: manual cover/backdrop control, alongside the candidate grid.
    | Image_url_changed of string
    | Upload_image_file of bytes: byte array * filename: string
    | Toggle_description_expanded
    | Confirm_remove_game
    | Cancel_remove_game
    | Remove_game
    | Play_sessions_loaded of PlaySessionDto list
    | Add_session_clicked
    | Edit_session_clicked of PlaySessionDto
    | Session_draft_date_changed of string
    | Session_draft_minutes_changed of string
    | Session_draft_save
    | Session_draft_cancel
    | Session_save_completed of Result<PlaySessionDto, string>
    | Delete_session_requested of date: string
    | Delete_session_confirmed
    | Delete_session_cancelled
    | Delete_session_completed of Result<unit, string>
    // games-zex36: attach/detach a friend on an individual play session.
    | Add_friend_to_session of day: string * friendSlug: string
    | Remove_friend_from_session of day: string * friendSlug: string
    | Add_new_friend_to_session of day: string * name: string
    | New_friend_for_session_result of Result<unit, string>
    | Session_friend_command_result of Result<unit, string>
    | Fetch_hltb
    | Hltb_fetched of Result<float option, string>
    | Game_removed of Result<unit, string>
    | Load_trailers
    | Trailers_loaded of GameTrailerInfo list
    | Trailers_failed of exn
    | Play_trailer_inline of string
    | Stop_trailer_inline
    | Trailer_errored of string
    | Open_event_history
    | Close_event_history
    | Connect_steam_requested
    | Steam_search_completed of SteamSearchResult list
    | Steam_candidate_chosen of int
    | Steam_attach_completed of Result<unit, string>
    | Connect_steam_dismissed
    | Relink_rawg_requested
    | Rawg_search_completed of RawgSearchResult list
    | Rawg_candidate_chosen of int
    | Rawg_attach_completed of Result<unit, string>
    | Relink_rawg_dismissed
    // games-j6wkr (ADR-0053): per-facet Auto/On/Off segmented controls. Each
    // case carries the raw new override value for one facet; State.fs
    // applies it via `Shared.PlayFacetsOverride.withX` against
    // `GameDetail.PlayFacetsOverride` (never the merged `PlayFacets`) — the
    // correctness-trap guard.
    | Override_solo of bool option
    | Override_coop_couch of bool option
    | Override_coop_online of bool option
    | Override_versus_couch of bool option
    | Override_versus_online of bool option
    | Override_remote_play_together of bool option
    | Override_vr of VrSupport option
    | Facets_override_result of Result<unit, string>
    // games-h4xqd: Similar games rail. `Similar_loaded` carries the slug it
    // was requested for so a late response for a previous game is ignored.
    | Similar_loaded of slug: string * SimilarGame list
    | Open_similar_preview of steamAppId: int
    | Close_similar_preview
    | Add_similar_to_library of skipDuplicateCheck: bool
    | Similar_add_completed of steamAppId: int * Result<AddGameOutcome, string>
    /// games-wn573: "Find in RAWG" on an entry without a Steam appId. The
    /// page closes the preview; the root intercepts this message to open the
    /// game search modal with `name` as the query.
    | Find_similar_in_rawg of name: string
