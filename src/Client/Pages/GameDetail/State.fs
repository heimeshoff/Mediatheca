module Mediatheca.Client.Pages.GameDetail.State

open Elmish
open Mediatheca.Shared
open Mediatheca.Client.Pages.GameDetail.Types

let init (slug: string) : Model * Cmd<Msg> =
    { Slug = slug
      Game = None
      AllFriends = []
      AllCatalogs = []
      GameCatalogs = []
      ShowCatalogPicker = false
      IsLoading = true
      ShowFriendPicker = None
      IsRatingOpen = false
      IsStatusOpen = false
      IsDescriptionExpanded = false
      IsFriendsMenuOpen = false
      ConfirmingRemove = false
      ShowImagePicker = None
      ImageCandidates = []
      IsLoadingImages = false
      IsSelectingImage = false
      ImageVersion = 0
      ImageUrlText = ""
      ActiveTab = Overview
      PlaySessions = []
      PlaySessionEditState = EditIdle
      PendingDelete = None
      HltbFetching = false
      HltbNoData = false
      Trailers = []
      IsLoadingTrailers = false
      PlayingTrailerUrl = None
      FailedTrailerUrls = Set.empty
      ShowEventHistory = false
      ConnectSteamState = Idle
      ConnectRawgState = RawgIdle
      SimilarGames = SimilarLoading
      SimilarPreview = None
      Error = None },
    Cmd.batch [
        Cmd.ofMsg (Load_game slug)
    ]

/// games-j6wkr (ADR-0053): POSTs the caller-built override record — every
/// `Override_*` arm below constructs it via `PlayFacetsOverride.withX`
/// against the DTO's raw `PlayFacetsOverride`, never the merged `PlayFacets`.
let private overrideFacetCmd (api: IMediathecaApi) (slug: string) (newOverride: PlayFacetsOverride) : Cmd<Msg> =
    Cmd.OfAsync.either
        (fun () -> api.overrideGamePlayFacets slug newOverride)
        ()
        Facets_override_result
        (fun ex -> Facets_override_result (Error ex.Message))

/// games-h4xqd: what the Overview tab renders for the Similar games section.
type SimilarSection =
    | SectionHidden
    | SectionPlaceholder
    | SectionRail of SimilarGame list

/// Pure: the section lives on the Overview tab only; while loading it shows
/// a placeholder rail; an empty list removes the whole section.
let similarSection (tab: GameTab) (state: SimilarGamesState) : SimilarSection =
    match tab, state with
    | Journal, _ -> SectionHidden
    | Overview, SimilarLoading -> SectionPlaceholder
    | Overview, SimilarLoaded [] -> SectionHidden
    | Overview, SimilarLoaded games -> SectionRail games

/// Store page the preview's "View on Steam" link points at.
let steamStoreUrl (appId: int) : string =
    sprintf "https://store.steampowered.com/app/%d/" appId

/// integration-sk80c: the rail's identity for an entry. A Steam appId when
/// there is one, else the negated IGDB id (an IGDB-only entry has no Steam
/// appId, so the preview/duplicate flow cannot key on it).
let similarKey (game: SimilarGame) : int =
    match game.SteamAppId, game.IgdbId with
    | Some appId, _ -> appId
    | None, Some igdbId -> -igdbId
    | None, None -> 0

/// games-h4xqd: presentation of one rail card, computed purely so the view
/// only renders it. In-library cards link (`Href`) and carry a status badge;
/// not-owned cards carry the marker and open the preview (`ClickMsg`).
type SimilarCardVm = {
    AppId: int
    Title: string
    Cover: string option
    FallbackCover: string option
    Href: string option
    Slug: string option
    Status: GameStatus option
    ShowNotInLibraryMarker: bool
    ClickMsg: Msg option
}

let similarCardVm (game: SimilarGame) : SimilarCardVm =
    match game.InLibrary with
    | Some lib ->
        { AppId = similarKey game
          Title = lib.Name
          Cover = lib.CoverRef |> Option.map (fun r -> "/images/" + r) |> Option.orElse game.CoverUrl
          FallbackCover = game.FallbackCoverUrl
          Href = Some ("/games/" + lib.Slug)
          Slug = Some lib.Slug
          Status = Some lib.Status
          ShowNotInLibraryMarker = false
          ClickMsg = None }
    | None ->
        { AppId = similarKey game
          Title = game.Name
          Cover = game.CoverUrl
          FallbackCover = game.FallbackCoverUrl
          Href = None
          Slug = None
          Status = None
          ShowNotInLibraryMarker = true
          ClickMsg = Some (Open_similar_preview (similarKey game)) }

/// games-wn573: a Steam appId allows a direct add; otherwise the user finds
/// the game in RAWG through the search modal.
type PreviewAction =
    | AddToLibrary
    | FindInRawg

/// games-h4xqd: what the preview overlay shows.
type SimilarPreviewVm = {
    Name: string
    Cover: string option
    FallbackCover: string option
    YearText: string option
    Description: string option
    /// `None` for an IGDB entry with no Steam appId (no store link).
    SteamUrl: string option
    /// Which primary action the preview offers (games-wn573).
    Action: PreviewAction
    /// games-ff2bb: "Find in RAWG" stays as a secondary action for an IGDB-only entry.
    ShowFindInRawg: bool
    LinkTarget: string
}

let similarPreviewVm (game: SimilarGame) : SimilarPreviewVm =
    { Name = game.Name
      Cover = game.CoverUrl
      FallbackCover = game.FallbackCoverUrl
      YearText = game.ReleaseYear |> Option.map string
      Description = game.ShortDescription |> Option.filter (fun d -> not (System.String.IsNullOrWhiteSpace d))
      SteamUrl = game.SteamAppId |> Option.map steamStoreUrl
      Action = if game.SteamAppId.IsSome || game.IgdbId.IsSome then AddToLibrary else FindInRawg
      ShowFindInRawg = game.SteamAppId.IsNone && game.IgdbId.IsSome
      LinkTarget = "_blank" }

/// Pure: the entry as it renders once added (Backlog, in the library).
let markInLibrary (key: int) (slug: string) (name: string) (games: SimilarGame list) : SimilarGame list =
    games
    |> List.map (fun g ->
        if similarKey g = key then
            { g with InLibrary = Some { Slug = slug; Name = name; CoverRef = None; Status = GameStatus.Backlog } }
        else g)

let update (api: IMediathecaApi) (msg: Msg) (model: Model) : Model * Cmd<Msg> =
    match msg with
    | Set_tab tab ->
        { model with ActiveTab = tab }, Cmd.none

    | Load_game slug ->
        { model with IsLoading = true; Slug = slug; SimilarGames = SimilarLoading; SimilarPreview = None },
        Cmd.batch [
            Cmd.OfAsync.either api.getSimilarGames slug (fun l -> Similar_loaded (slug, l)) (fun _ -> Similar_loaded (slug, []))
            Cmd.OfAsync.perform api.getGameDetail slug Game_loaded
            Cmd.OfAsync.perform api.getFriends () Friends_loaded
            Cmd.OfAsync.perform api.getCatalogs () Catalogs_loaded
            Cmd.OfAsync.perform api.getCatalogsForGame slug Game_catalogs_loaded
            Cmd.OfAsync.perform api.getGamePlaySessions slug Play_sessions_loaded
        ]

    | Game_loaded game ->
        // games-t69rb: the journal-first default is applied only on the
        // page's first load for this game (`model.Game = None`, set fresh
        // by `init` on every navigation to a new slug) — never on the
        // refreshes every command triggers afterward, so a hand-picked tab
        // survives a status/rating/friend edit re-fetch.
        let isFirstLoad = model.Game.IsNone
        let nextTab =
            match isFirstLoad, game with
            | true, Some g -> if g.HasNotesContent then Journal else Overview
            | _ -> model.ActiveTab
        let cmds =
            match game with
            | Some g ->
                [ Cmd.ofMsg Load_trailers
                  if g.HltbHours.IsNone then Cmd.ofMsg Fetch_hltb ]
            | None -> []
        { model with Game = game; IsLoading = false; ActiveTab = nextTab }, Cmd.batch cmds

    | Similar_loaded (slug, games) ->
        if slug <> model.Slug then model, Cmd.none
        else { model with SimilarGames = SimilarLoaded games }, Cmd.none

    | Open_similar_preview appId ->
        match model.SimilarGames with
        | SimilarLoaded games ->
            match games |> List.tryFind (fun g -> similarKey g = appId && g.InLibrary.IsNone) with
            | Some g ->
                { model with SimilarPreview = Some { Game = g; IsAdding = false; Duplicate = None; Error = None } }, Cmd.none
            | None -> model, Cmd.none
        | SimilarLoading -> model, Cmd.none

    | Close_similar_preview ->
        { model with SimilarPreview = None }, Cmd.none

    | Add_similar_to_library skipDuplicateCheck ->
        match model.SimilarPreview with
        | Some preview when not preview.IsAdding && preview.Game.SteamAppId.IsSome ->
            let appId = preview.Game.SteamAppId.Value
            let request : AddGameFromSteamRequest = {
                AppId = appId
                Name = preview.Game.Name
                Year = preview.Game.ReleaseYear
                SkipDuplicateCheck = skipDuplicateCheck
            }
            { model with SimilarPreview = Some { preview with IsAdding = true; Duplicate = None; Error = None } },
            Cmd.OfAsync.either api.addGameFromSteam request
                (fun r -> Similar_add_completed (appId, r))
                (fun ex -> Similar_add_completed (appId, Error ex.Message))
        | Some preview when not preview.IsAdding && preview.Game.IgdbId.IsSome ->
            // games-ff2bb: an IGDB entry without a Steam appId is added from
            // IGDB data; keyed by the rail identity (negated IGDB id).
            let key = similarKey preview.Game
            let request : AddGameFromIgdbRequest = {
                IgdbId = preview.Game.IgdbId.Value
                SkipDuplicateCheck = skipDuplicateCheck
            }
            { model with SimilarPreview = Some { preview with IsAdding = true; Duplicate = None; Error = None } },
            Cmd.OfAsync.either api.addGameFromIgdb request
                (fun r -> Similar_add_completed (key, r))
                (fun ex -> Similar_add_completed (key, Error ex.Message))
        | _ -> model, Cmd.none

    | Similar_add_completed (appId, result) ->
        match model.SimilarPreview with
        | Some preview when similarKey preview.Game = appId ->
            match result with
            | Ok (AddGameOutcome.Created newSlug) ->
                let games =
                    match model.SimilarGames with
                    | SimilarLoaded games -> SimilarLoaded (markInLibrary appId newSlug preview.Game.Name games)
                    | other -> other
                { model with SimilarGames = games; SimilarPreview = None }, Cmd.none
            | Ok (AddGameOutcome.Duplicate_found (existingSlug, existingName)) ->
                { model with SimilarPreview = Some { preview with IsAdding = false; Duplicate = Some (existingSlug, existingName) } }, Cmd.none
            | Error e ->
                { model with SimilarPreview = Some { preview with IsAdding = false; Error = Some e } }, Cmd.none
        | _ -> model, Cmd.none

    | Find_similar_in_rawg _ ->
        // The root opens the search modal; here the preview just closes.
        { model with SimilarPreview = None }, Cmd.none

    | Friends_loaded friends ->
        { model with AllFriends = friends }, Cmd.none

    | Recommend_friend friendSlug ->
        model,
        Cmd.OfAsync.perform (fun () -> api.addGameRecommendation model.Slug friendSlug) () Command_result

    | Remove_recommendation friendSlug ->
        model,
        Cmd.OfAsync.perform (fun () -> api.removeGameRecommendation model.Slug friendSlug) () Command_result

    | Want_to_play_with friendSlug ->
        model,
        Cmd.OfAsync.perform (fun () -> api.addGameWantToPlayWith model.Slug friendSlug) () Command_result

    | Remove_want_to_play_with friendSlug ->
        model,
        Cmd.OfAsync.perform (fun () -> api.removeGameWantToPlayWith model.Slug friendSlug) () Command_result

    | Add_played_with friendSlug ->
        model,
        Cmd.OfAsync.perform (fun () -> api.addGamePlayedWith model.Slug friendSlug) () Command_result

    | Remove_played_with friendSlug ->
        model,
        Cmd.OfAsync.perform (fun () -> api.removeGamePlayedWith model.Slug friendSlug) () Command_result

    | Add_family_owner friendSlug ->
        model,
        Cmd.OfAsync.perform (fun () -> api.addGameFamilyOwner model.Slug friendSlug) () Command_result

    | Remove_family_owner friendSlug ->
        model,
        Cmd.OfAsync.perform (fun () -> api.removeGameFamilyOwner model.Slug friendSlug) () Command_result

    | Toggle_ownership ->
        match model.Game with
        | Some game ->
            if game.IsOwnedByMe then
                model,
                Cmd.OfAsync.perform (fun () -> api.removeGameOwnership model.Slug) () Command_result
            else
                model,
                Cmd.OfAsync.perform (fun () -> api.markGameAsOwned model.Slug) () Command_result
        | None -> model, Cmd.none

    | Command_result (Ok ()) ->
        model,
        Cmd.OfAsync.perform api.getGameDetail model.Slug Game_loaded

    | Command_result (Error err) ->
        { model with Error = Some err }, Cmd.none

    | Open_friend_picker kind ->
        { model with ShowFriendPicker = Some kind }, Cmd.none

    | Close_friend_picker ->
        { model with ShowFriendPicker = None }, Cmd.none

    | Set_game_status status ->
        { model with IsStatusOpen = false },
        Cmd.OfAsync.perform (fun () -> api.setGameStatus model.Slug status) () Command_result

    | Toggle_status_dropdown ->
        { model with IsStatusOpen = not model.IsStatusOpen }, Cmd.none

    | Toggle_rating_dropdown ->
        { model with IsRatingOpen = not model.IsRatingOpen }, Cmd.none

    | Set_personal_rating rating ->
        let ratingValue = if rating = 0 then None else Some rating
        { model with IsRatingOpen = false },
        Cmd.OfAsync.either
            (fun () -> api.setGamePersonalRating model.Slug ratingValue)
            ()
            Personal_rating_result
            (fun ex -> Personal_rating_result (Error ex.Message))

    | Personal_rating_result (Ok ()) ->
        model, Cmd.OfAsync.perform api.getGameDetail model.Slug Game_loaded

    | Personal_rating_result (Error err) ->
        { model with Error = Some err }, Cmd.none

    | Toggle_friends_menu ->
        { model with IsFriendsMenuOpen = not model.IsFriendsMenuOpen }, Cmd.none

    | Close_friends_menu ->
        { model with IsFriendsMenuOpen = false }, Cmd.none

    | Add_friend_and_recommend name ->
        model,
        Cmd.OfAsync.perform (fun () ->
            async {
                match! api.addFriend name with
                | Ok slug ->
                    match! api.addGameRecommendation model.Slug slug with
                    | Ok () -> return Ok ()
                    | Error e -> return Error e
                | Error e -> return Error e
            }) () Friend_and_recommend_result

    | Friend_and_recommend_result (Ok ()) ->
        model,
        Cmd.batch [
            Cmd.OfAsync.perform api.getGameDetail model.Slug Game_loaded
            Cmd.OfAsync.perform api.getFriends () Friends_loaded
        ]

    | Friend_and_recommend_result (Error err) ->
        { model with Error = Some err }, Cmd.none

    | Add_friend_and_play_with name ->
        model,
        Cmd.OfAsync.perform (fun () ->
            async {
                match! api.addFriend name with
                | Ok slug ->
                    match! api.addGameWantToPlayWith model.Slug slug with
                    | Ok () -> return Ok ()
                    | Error e -> return Error e
                | Error e -> return Error e
            }) () Friend_and_play_with_result

    | Friend_and_play_with_result (Ok ()) ->
        model,
        Cmd.batch [
            Cmd.OfAsync.perform api.getGameDetail model.Slug Game_loaded
            Cmd.OfAsync.perform api.getFriends () Friends_loaded
        ]

    | Friend_and_play_with_result (Error err) ->
        { model with Error = Some err }, Cmd.none

    | Add_friend_and_played_with name ->
        model,
        Cmd.OfAsync.perform (fun () ->
            async {
                match! api.addFriend name with
                | Ok slug ->
                    match! api.addGamePlayedWith model.Slug slug with
                    | Ok () -> return Ok ()
                    | Error e -> return Error e
                | Error e -> return Error e
            }) () Friend_and_played_with_result

    | Friend_and_played_with_result (Ok ()) ->
        model,
        Cmd.batch [
            Cmd.OfAsync.perform api.getGameDetail model.Slug Game_loaded
            Cmd.OfAsync.perform api.getFriends () Friends_loaded
        ]

    | Friend_and_played_with_result (Error err) ->
        { model with Error = Some err }, Cmd.none

    | Catalogs_loaded catalogs ->
        { model with AllCatalogs = catalogs }, Cmd.none

    | Game_catalogs_loaded catalogs ->
        { model with GameCatalogs = catalogs }, Cmd.none

    | Open_catalog_picker ->
        { model with ShowCatalogPicker = true }, Cmd.none

    | Close_catalog_picker ->
        { model with ShowCatalogPicker = false }, Cmd.none

    | Add_to_catalog catalogSlug ->
        let request: AddCatalogEntryRequest = {
            MediaSlug = model.Slug
            MediaType = MediaType.Game
            Note = None
        }
        model,
        Cmd.OfAsync.either
            (fun () -> async {
                match! api.addCatalogEntry catalogSlug request with
                | Ok _ -> return Ok ()
                | Error e -> return Error e
            }) () Catalog_result (fun ex -> Catalog_result (Error ex.Message))

    | Remove_from_catalog (catalogSlug, entryId) ->
        model,
        Cmd.OfAsync.either
            (fun () -> api.removeCatalogEntry catalogSlug entryId)
            () Catalog_result (fun ex -> Catalog_result (Error ex.Message))

    | Create_catalog_and_add name ->
        let request: CreateCatalogRequest = {
            Name = name
            Description = ""
            IsSorted = false
        }
        model,
        Cmd.OfAsync.either
            (fun () -> async {
                match! api.createCatalog request with
                | Ok slug ->
                    let entryReq: AddCatalogEntryRequest = {
                        MediaSlug = model.Slug
                        MediaType = MediaType.Game
                        Note = None
                    }
                    match! api.addCatalogEntry slug entryReq with
                    | Ok _ -> return Ok ()
                    | Error e -> return Error e
                | Error e -> return Error e
            }) () Catalog_result (fun ex -> Catalog_result (Error ex.Message))

    | Catalog_result (Ok ()) ->
        model,
        Cmd.batch [
            Cmd.OfAsync.perform api.getCatalogs () Catalogs_loaded
            Cmd.OfAsync.perform api.getCatalogsForGame model.Slug Game_catalogs_loaded
        ]

    | Catalog_result (Error err) ->
        { model with Error = Some err }, Cmd.none

    | Open_image_picker kind ->
        { model with ShowImagePicker = Some kind; IsLoadingImages = true; ImageCandidates = []; ImageUrlText = ""; Error = None },
        Cmd.OfAsync.either
            (fun () -> api.getGameImageCandidates model.Slug)
            ()
            Image_candidates_loaded
            (fun _ -> Image_candidates_loaded [])

    | Close_image_picker ->
        { model with ShowImagePicker = None; ImageCandidates = []; IsLoadingImages = false; IsSelectingImage = false; ImageUrlText = "" }, Cmd.none

    | Image_candidates_loaded candidates ->
        { model with ImageCandidates = candidates; IsLoadingImages = false }, Cmd.none

    | Select_image url ->
        let imageKind =
            match model.ShowImagePicker with
            | Some Cover_picker -> "cover"
            | _ -> "backdrop"
        { model with IsSelectingImage = true; Error = None },
        Cmd.OfAsync.either
            (fun () -> api.selectGameImage model.Slug url imageKind)
            ()
            Image_selected
            (fun ex -> Image_selected (Error ex.Message))

    // games-hm3sf: the upload counterpart to `Select_image` above — reuses
    // the same `Image_selected` result handling (ImageVersion bump, picker
    // close on success, error stays inline + picker open on failure) so the
    // hero/cover/picker "Current" tile refresh identically for both paths.
    | Upload_image_file (bytes, filename) ->
        let imageKind =
            match model.ShowImagePicker with
            | Some Cover_picker -> "cover"
            | _ -> "backdrop"
        { model with IsSelectingImage = true; Error = None },
        Cmd.OfAsync.either
            (fun () -> api.uploadGameImage model.Slug bytes filename imageKind)
            ()
            Image_selected
            (fun ex -> Image_selected (Error ex.Message))

    | Image_url_changed text ->
        { model with ImageUrlText = text }, Cmd.none

    | Image_selected (Ok ()) ->
        { model with ShowImagePicker = None; ImageCandidates = []; IsSelectingImage = false; ImageVersion = model.ImageVersion + 1; ImageUrlText = "" },
        Cmd.OfAsync.perform api.getGameDetail model.Slug Game_loaded

    | Image_selected (Error err) ->
        { model with IsSelectingImage = false; Error = Some err }, Cmd.none

    | Toggle_description_expanded ->
        { model with IsDescriptionExpanded = not model.IsDescriptionExpanded }, Cmd.none

    | Confirm_remove_game ->
        { model with ConfirmingRemove = true }, Cmd.none

    | Cancel_remove_game ->
        { model with ConfirmingRemove = false }, Cmd.none

    | Remove_game ->
        { model with ConfirmingRemove = false },
        Cmd.OfAsync.perform (fun () -> api.removeGame model.Slug) () Game_removed

    | Play_sessions_loaded sessions ->
        { model with PlaySessions = sessions }, Cmd.none

    | Add_session_clicked ->
        let today = System.DateTime.Now.ToString("yyyy-MM-dd")
        { model with
            PlaySessionEditState = Adding { Date = today; MinutesText = "" } },
        Cmd.none

    | Edit_session_clicked session ->
        { model with
            PlaySessionEditState =
                Editing (session.Date, { Date = session.Date; MinutesText = string session.MinutesPlayed }) },
        Cmd.none

    | Session_draft_date_changed newDate ->
        let newState =
            match model.PlaySessionEditState with
            | Adding draft -> Adding { draft with Date = newDate }
            | Editing (originalDate, draft) -> Editing (originalDate, { draft with Date = newDate })
            | other -> other
        { model with PlaySessionEditState = newState }, Cmd.none

    | Session_draft_minutes_changed newMinutes ->
        let newState =
            match model.PlaySessionEditState with
            | Adding draft -> Adding { draft with MinutesText = newMinutes }
            | Editing (originalDate, draft) -> Editing (originalDate, { draft with MinutesText = newMinutes })
            | other -> other
        { model with PlaySessionEditState = newState }, Cmd.none

    | Session_draft_save ->
        let validateDraft (draft: PlaySessionDraft) =
            if System.String.IsNullOrWhiteSpace(draft.Date) then
                Error "Date is required"
            else
                match System.Int32.TryParse(draft.MinutesText) with
                | true, m when m > 0 && m <= 24 * 60 -> Ok (draft.Date, m)
                | true, _ -> Error "Minutes must be between 1 and 1440"
                | _ -> Error "Minutes must be a number"

        match model.PlaySessionEditState with
        | Adding draft ->
            match validateDraft draft with
            | Error e ->
                { model with PlaySessionEditState = EditFailed e }, Cmd.none
            | Ok (date, minutes) ->
                { model with PlaySessionEditState = Saving },
                Cmd.OfAsync.either
                    (fun () -> api.addManualPlaySession (model.Slug, date, minutes))
                    ()
                    Session_save_completed
                    (fun ex -> Session_save_completed (Error ex.Message))
        | Editing (originalDate, draft) ->
            match validateDraft draft with
            | Error e ->
                { model with PlaySessionEditState = EditFailed e }, Cmd.none
            | Ok (date, minutes) ->
                let edit: PlaySessionEdit =
                    { GameSlug = model.Slug; Date = originalDate; NewDate = date; NewMinutes = minutes }
                { model with PlaySessionEditState = Saving },
                Cmd.OfAsync.either
                    (fun () -> api.updatePlaySession edit)
                    ()
                    Session_save_completed
                    (fun ex -> Session_save_completed (Error ex.Message))
        | _ -> model, Cmd.none

    | Session_draft_cancel ->
        { model with PlaySessionEditState = EditIdle }, Cmd.none

    | Session_save_completed (Ok _dto) ->
        // Re-load sessions and game to refresh totals.
        { model with PlaySessionEditState = EditIdle },
        Cmd.batch [
            Cmd.OfAsync.perform api.getGamePlaySessions model.Slug Play_sessions_loaded
            Cmd.OfAsync.perform api.getGameDetail model.Slug Game_loaded
        ]

    | Session_save_completed (Error err) ->
        { model with PlaySessionEditState = EditFailed err }, Cmd.none

    | Delete_session_requested date ->
        { model with PendingDelete = Some date }, Cmd.none

    | Delete_session_cancelled ->
        { model with PendingDelete = None }, Cmd.none

    | Delete_session_confirmed ->
        match model.PendingDelete with
        | Some date ->
            model,
            Cmd.OfAsync.either
                (fun () -> api.deletePlaySession (model.Slug, date))
                ()
                Delete_session_completed
                (fun ex -> Delete_session_completed (Error ex.Message))
        | None -> model, Cmd.none

    | Delete_session_completed (Ok ()) ->
        { model with PendingDelete = None },
        Cmd.batch [
            Cmd.OfAsync.perform api.getGamePlaySessions model.Slug Play_sessions_loaded
            Cmd.OfAsync.perform api.getGameDetail model.Slug Game_loaded
        ]

    | Delete_session_completed (Error err) ->
        { model with PendingDelete = None; Error = Some err }, Cmd.none

    | Add_friend_to_session (day, friendSlug) ->
        model,
        Cmd.OfAsync.perform (fun () -> api.addFriendToPlaySession model.Slug day friendSlug) () Session_friend_command_result

    | Remove_friend_from_session (day, friendSlug) ->
        model,
        Cmd.OfAsync.perform (fun () -> api.removeFriendFromPlaySession model.Slug day friendSlug) () Session_friend_command_result

    | Add_new_friend_to_session (day, name) ->
        model,
        Cmd.OfAsync.perform (fun () ->
            async {
                match! api.addFriend name with
                | Ok slug ->
                    match! api.addFriendToPlaySession model.Slug day slug with
                    | Ok () -> return Ok ()
                    | Error e -> return Error e
                | Error e -> return Error e
            }) () New_friend_for_session_result

    | New_friend_for_session_result (Ok ()) ->
        model,
        Cmd.batch [
            Cmd.OfAsync.perform api.getGamePlaySessions model.Slug Play_sessions_loaded
            Cmd.OfAsync.perform api.getGameDetail model.Slug Game_loaded
            Cmd.OfAsync.perform api.getFriends () Friends_loaded
        ]

    | New_friend_for_session_result (Error err) ->
        { model with Error = Some err }, Cmd.none

    | Session_friend_command_result (Ok ()) ->
        model,
        Cmd.batch [
            Cmd.OfAsync.perform api.getGamePlaySessions model.Slug Play_sessions_loaded
            Cmd.OfAsync.perform api.getGameDetail model.Slug Game_loaded
        ]

    | Session_friend_command_result (Error err) ->
        { model with Error = Some err }, Cmd.none

    | Fetch_hltb ->
        { model with HltbFetching = true; HltbNoData = false },
        Cmd.OfAsync.either
            (fun () -> api.fetchHltbData model.Slug)
            ()
            Hltb_fetched
            (fun ex -> Hltb_fetched (Error ex.Message))

    | Hltb_fetched (Ok (Some _hours)) ->
        { model with HltbFetching = false; HltbNoData = false },
        Cmd.OfAsync.perform api.getGameDetail model.Slug Game_loaded

    | Hltb_fetched (Ok None) ->
        // Only show "no data" when the game never had HLTB hours to begin with.
        // If a refresh on a previously-linked game returns None, keep the
        // existing bars on screen rather than wiping them.
        let hadHours =
            match model.Game with
            | Some g -> g.HltbHours.IsSome
            | None -> false
        { model with HltbFetching = false; HltbNoData = not hadHours }, Cmd.none

    | Hltb_fetched (Error err) ->
        { model with HltbFetching = false; Error = Some err }, Cmd.none

    | Game_removed (Ok ()) ->
        // design-system-fryq7: the Games list page is gone — see
        // MovieDetail.State's identical Movie_removed handler.
        model,
        Cmd.ofEffect (fun _ -> Feliz.Router.Router.navigate "")

    | Game_removed (Error err) ->
        { model with Error = Some err }, Cmd.none

    | Load_trailers ->
        { model with IsLoadingTrailers = true },
        Cmd.OfAsync.either
            (fun () -> api.getGameTrailers model.Slug)
            ()
            Trailers_loaded
            Trailers_failed

    | Trailers_loaded trailers ->
        let defaultSelected =
            trailers
            |> List.tryHead
            |> Option.map (fun t -> t.VideoUrl)
        { model with
            Trailers = trailers
            IsLoadingTrailers = false
            PlayingTrailerUrl = defaultSelected }, Cmd.none

    | Trailers_failed _ ->
        { model with Trailers = []; IsLoadingTrailers = false }, Cmd.none

    | Play_trailer_inline url ->
        { model with PlayingTrailerUrl = Some url }, Cmd.none

    | Stop_trailer_inline ->
        { model with PlayingTrailerUrl = None }, Cmd.none

    | Trailer_errored url ->
        let newFailed = Set.add url model.FailedTrailerUrls
        let newSelected =
            match model.PlayingTrailerUrl with
            | Some playing when playing = url ->
                model.Trailers
                |> List.tryFind (fun t -> not (Set.contains t.VideoUrl newFailed))
                |> Option.map (fun t -> t.VideoUrl)
            | other -> other
        { model with
            FailedTrailerUrls = newFailed
            PlayingTrailerUrl = newSelected }, Cmd.none

    | Open_event_history ->
        { model with ShowEventHistory = true }, Cmd.none

    | Close_event_history ->
        { model with ShowEventHistory = false }, Cmd.none

    | Connect_steam_requested ->
        { model with ConnectSteamState = Searching },
        Cmd.OfAsync.either
            (fun () -> api.searchSteamForGame model.Slug)
            ()
            Steam_search_completed
            (fun _ -> Steam_search_completed [])

    | Steam_search_completed candidates ->
        match candidates with
        | [] ->
            { model with ConnectSteamState = Failed "No Steam match found" }, Cmd.none
        | [ single ] when single.Score >= 0.95 ->
            { model with ConnectSteamState = Attaching single.AppId },
            Cmd.ofMsg (Steam_candidate_chosen single.AppId)
        | top :: next :: _ when top.Score >= 0.95 && (top.Score - next.Score) >= 0.05 ->
            { model with ConnectSteamState = Attaching top.AppId },
            Cmd.ofMsg (Steam_candidate_chosen top.AppId)
        | _ ->
            { model with ConnectSteamState = ShowingCandidates candidates }, Cmd.none

    | Steam_candidate_chosen appId ->
        { model with ConnectSteamState = Attaching appId },
        Cmd.OfAsync.either
            (fun () -> api.attachSteamToGame (model.Slug, appId))
            ()
            Steam_attach_completed
            (fun ex -> Steam_attach_completed (Error ex.Message))

    | Steam_attach_completed (Ok ()) ->
        { model with ConnectSteamState = Idle },
        Cmd.ofMsg (Load_game model.Slug)

    | Steam_attach_completed (Error msg) ->
        { model with ConnectSteamState = Failed msg }, Cmd.none

    | Connect_steam_dismissed ->
        { model with ConnectSteamState = Idle }, Cmd.none

    | Relink_rawg_requested ->
        { model with ConnectRawgState = RawgSearching },
        Cmd.OfAsync.either
            (fun () -> api.searchRawgForGame model.Slug)
            ()
            Rawg_search_completed
            (fun _ -> Rawg_search_completed [])

    | Rawg_search_completed candidates ->
        match candidates with
        | [] ->
            { model with ConnectRawgState = RawgFailed "No RAWG match found" }, Cmd.none
        | _ ->
            { model with ConnectRawgState = RawgShowingCandidates candidates }, Cmd.none

    | Rawg_candidate_chosen rawgId ->
        { model with ConnectRawgState = RawgAttaching rawgId },
        Cmd.OfAsync.either
            (fun () -> api.attachRawgToGame (model.Slug, rawgId))
            ()
            Rawg_attach_completed
            (fun ex -> Rawg_attach_completed (Error ex.Message))

    | Rawg_attach_completed (Ok ()) ->
        // Bump ImageVersion so any cached cover URLs refresh, and reload game.
        { model with
            ConnectRawgState = RawgIdle
            ImageVersion = model.ImageVersion + 1 },
        Cmd.ofMsg (Load_game model.Slug)

    | Rawg_attach_completed (Error msg) ->
        { model with ConnectRawgState = RawgFailed msg }, Cmd.none

    | Relink_rawg_dismissed ->
        { model with ConnectRawgState = RawgIdle }, Cmd.none

    // games-j6wkr (ADR-0053 trap guard): each arm applies exactly one
    // `PlayFacetsOverride.withX` against the DTO's raw override, then POSTs
    // that — never the merged `PlayFacets`.
    | Override_solo v ->
        match model.Game with
        | Some game -> model, overrideFacetCmd api model.Slug (PlayFacetsOverride.withSolo v game.PlayFacetsOverride)
        | None -> model, Cmd.none

    | Override_coop_couch v ->
        match model.Game with
        | Some game -> model, overrideFacetCmd api model.Slug (PlayFacetsOverride.withCoopCouch v game.PlayFacetsOverride)
        | None -> model, Cmd.none

    | Override_coop_online v ->
        match model.Game with
        | Some game -> model, overrideFacetCmd api model.Slug (PlayFacetsOverride.withCoopOnline v game.PlayFacetsOverride)
        | None -> model, Cmd.none

    | Override_versus_couch v ->
        match model.Game with
        | Some game -> model, overrideFacetCmd api model.Slug (PlayFacetsOverride.withVersusCouch v game.PlayFacetsOverride)
        | None -> model, Cmd.none

    | Override_versus_online v ->
        match model.Game with
        | Some game -> model, overrideFacetCmd api model.Slug (PlayFacetsOverride.withVersusOnline v game.PlayFacetsOverride)
        | None -> model, Cmd.none

    | Override_remote_play_together v ->
        match model.Game with
        | Some game -> model, overrideFacetCmd api model.Slug (PlayFacetsOverride.withRemotePlayTogether v game.PlayFacetsOverride)
        | None -> model, Cmd.none

    | Override_vr v ->
        match model.Game with
        | Some game -> model, overrideFacetCmd api model.Slug (PlayFacetsOverride.withVr v game.PlayFacetsOverride)
        | None -> model, Cmd.none

    | Facets_override_result (Ok ()) ->
        model, Cmd.OfAsync.perform api.getGameDetail model.Slug Game_loaded

    | Facets_override_result (Error err) ->
        { model with Error = Some err }, Cmd.none
