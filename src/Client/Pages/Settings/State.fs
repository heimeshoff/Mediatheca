module Mediatheca.Client.Pages.Settings.State

open Elmish
open Fable.Core
open Fable.Core.JsInterop
open Mediatheca.Shared
open Mediatheca.Client.Pages.Settings.Types

[<Emit("fetch($0)")>]
let private jsFetch (url: string) : JS.Promise<obj> = jsNative

[<Emit("new TextDecoder().decode($0)")>]
let private decodeBytes (value: obj) : string = jsNative

/// The `audible-cli` install command the Audible card's how-to shows for the
/// chosen Python tool installer. `pipx` and `uv tool` both put an isolated
/// `audible` executable on PATH; the rest of the instructions are identical.
let audibleInstallCommand (installer: AudibleInstaller) : string =
    match installer with
    | Pipx -> "pipx install audible-cli"
    | Uv -> "uv tool install audible-cli"

/// integration-v0xmv: `Steam.mapFamilyFetchError`'s rejected-token errors are
/// prefixed "family token rejected" (ADR-0070; distinct from ADR-0065's Web
/// API key rejection wording per its rule 3). Used to distinguish "paste a
/// fresh Steam Family token" from any other family-fetch failure, so the UI
/// can show a clear warning instead of a generic error banner.
let private isFamilyTokenRejected (message: string) : bool =
    not (System.String.IsNullOrEmpty(message))
    && message.ToLowerInvariant().Contains("family token rejected")

/// integration-n3vqa: shared SSE consumer for both family-import endpoints
/// (`/api/stream/import-steam-family` and `/api/stream/reenrich-steam-family`
/// — the default incremental click and the explicit "Re-enrich all family
/// games" action) — same envelope (`Sse.sseFrame`), same progress/complete/
/// error event shapes, differing only in which Msg constructors the caller
/// wants progress/completion dispatched through.
let private streamSteamFamilyImport
    (url: string)
    (onProgress: SteamFamilyImportProgress -> Msg)
    (onComplete: Result<SteamFamilyImportResult, string> -> Msg)
    : Cmd<Msg> =
    Cmd.ofEffect (fun dispatch ->
        async {
            try
                let! response = jsFetch url |> Async.AwaitPromise
                let reader: obj = response?body?getReader()
                let mutable buffer = ""
                let mutable reading = true
                while reading do
                    let! chunk = (reader?read() : JS.Promise<obj>) |> Async.AwaitPromise
                    let isDone: bool = chunk?``done``
                    if isDone then
                        reading <- false
                    else
                        let value: obj = chunk?value
                        let text = decodeBytes value
                        buffer <- buffer + text
                        let mutable idx = buffer.IndexOf("\n\n")
                        while idx >= 0 do
                            let message = buffer.[0..idx-1]
                            buffer <- buffer.[idx+2..]
                            let dataLine =
                                if message.StartsWith("data: ") then message.[6..]
                                else message
                            if dataLine <> "" then
                                let parsed: obj = JS.JSON.parse dataLine
                                let eventType: string = parsed?``type``
                                match eventType with
                                | "progress" ->
                                    let progress: SteamFamilyImportProgress = {
                                        Current = parsed?current |> int
                                        Total = parsed?total |> int
                                        GameName = parsed?gameName |> string
                                        Action = parsed?action |> string
                                    }
                                    dispatch (onProgress progress)
                                | "complete" ->
                                    let errors: string list =
                                        let arr: obj array = parsed?errors
                                        arr |> Array.map string |> Array.toList
                                    let arrivals: SteamFamilyArrival list =
                                        let arr: obj array = parsed?arrivals
                                        arr
                                        |> Array.map (fun a ->
                                            { SteamFamilyArrival.AppId = a?appId |> int
                                              Name = a?name |> string
                                              AcquiredDate = if isNull a?acquiredDate then None else Some (a?acquiredDate |> string)
                                              AddedBy = if isNull a?addedBy then None else Some (a?addedBy |> string) })
                                        |> Array.toList
                                    let sinceLastSync =
                                        if isNull parsed?sinceLastSync then None else Some (parsed?sinceLastSync |> string)
                                    let result: SteamFamilyImportResult = {
                                        FamilyMembers = parsed?familyMembers |> int
                                        GamesProcessed = parsed?gamesProcessed |> int
                                        GamesCreated = parsed?gamesCreated |> int
                                        FamilyOwnersSet = parsed?familyOwnersSet |> int
                                        Arrivals = arrivals
                                        SinceLastSync = sinceLastSync
                                        Errors = errors
                                    }
                                    dispatch (onComplete (Ok result))
                                | "error" ->
                                    let errorMsg: string = parsed?message |> string
                                    dispatch (onComplete (Error errorMsg))
                                | _ -> ()
                            idx <- buffer.IndexOf("\n\n")
            with ex ->
                dispatch (onComplete (Error ex.Message))
        } |> Async.StartImmediate
    )

/// DOM id of the Projections section's outer card — the dirty banner's
/// "Go to Projections" scroll target (administration-k3vmt).
let projectionsSectionElementId = "settings-admin-projections"

// Administration section load Cmds (administration-k3vmt): each mirrors the
// exact Cmd the corresponding child page's own `init` returns (see
// Pages/Admin/State.init, whose Cmd is discarded on construction below in
// favor of firing these lazily on first expand instead). Kept next to each
// other so the "one Cmd per section, matching that section's own init" shape
// stays obviously true at a glance.
let private loadEventsCmd : Cmd<Msg> =
    Cmd.batch [
        Cmd.ofMsg Mediatheca.Client.Pages.EventBrowser.Types.Load_filter_options
        Cmd.ofMsg (Mediatheca.Client.Pages.EventBrowser.Types.Load_page (None, []))
    ]
    |> Cmd.map Mediatheca.Client.Pages.Admin.Types.Event_browser_msg
    |> Cmd.map Admin_msg

let private loadHealthCmd : Cmd<Msg> =
    Cmd.ofMsg Mediatheca.Client.Pages.AdminHealth.Types.Load
    |> Cmd.map Mediatheca.Client.Pages.Admin.Types.Health_msg
    |> Cmd.map Admin_msg

/// Public: this is the one section whose load also fires eagerly, from root
/// `State.Url_changed`'s Settings branch rather than only on first expand —
/// see the Model doc comment for why.
let loadProjectionStatsCmd : Cmd<Msg> =
    Cmd.ofMsg Mediatheca.Client.Pages.AdminProjections.Types.Load
    |> Cmd.map Mediatheca.Client.Pages.Admin.Types.Projections_msg
    |> Cmd.map Admin_msg

let private loadImagesCmd : Cmd<Msg> =
    Cmd.ofMsg Mediatheca.Client.Pages.AdminImages.Types.Load
    |> Cmd.map Mediatheca.Client.Pages.Admin.Types.Images_msg
    |> Cmd.map Admin_msg

let private loadJobsCmd : Cmd<Msg> =
    Cmd.ofMsg Mediatheca.Client.Pages.AdminJobs.Types.Load
    |> Cmd.map Mediatheca.Client.Pages.Admin.Types.Jobs_msg
    |> Cmd.map Admin_msg

let private loadSurgeryCmd : Cmd<Msg> =
    Cmd.ofMsg Mediatheca.Client.Pages.AdminSurgery.Types.Load_backup_stats
    |> Cmd.map Mediatheca.Client.Pages.Admin.Types.Surgery_msg
    |> Cmd.map Admin_msg

/// Scrolls the Projections section's card into view once the DOM has had a
/// tick to reflect the just-set `ProjectionsSectionOpen = true` (the collapse
/// content needs to actually be laid out before `scrollIntoView` has
/// anything meaningful to measure).
let private scrollToProjectionsCmd : Cmd<Msg> =
    Cmd.ofEffect (fun _ ->
        Fable.Core.JS.setTimeout
            (fun () ->
                let el = Browser.Dom.document.getElementById projectionsSectionElementId
                if not (isNull el) then
                    el?scrollIntoView ({| behavior = "smooth"; block = "start" |})
            )
            50
        |> ignore)

/// DOM id of the danger gate's unlock box — the scroll/focus target the
/// dirty banner falls back to while the administration sections are locked.
let adminUnlockInputElementId = "settings-admin-unlock"

/// The word the operator has to type to reveal the administration sections.
/// Compared trimmed and case-insensitively (`danger`, `DANGER`, ` Danger `
/// all pass) — the gate exists to make the reveal *deliberate*, not to be a
/// spelling test, and it is emphatically not a secret.
let adminUnlockWord = "danger"

let private matchesUnlockWord (value: string) =
    value.Trim().ToLowerInvariant() = adminUnlockWord

/// Mirrors `scrollToProjectionsCmd` for the locked case: brings the unlock
/// box into view and focuses it, so the dirty banner's affordance still
/// leads somewhere useful without itself bypassing the gate.
let private focusUnlockInputCmd : Cmd<Msg> =
    Cmd.ofEffect (fun _ ->
        Fable.Core.JS.setTimeout
            (fun () ->
                let el = Browser.Dom.document.getElementById adminUnlockInputElementId
                if not (isNull el) then
                    el?scrollIntoView ({| behavior = "smooth"; block = "center" |})
                    el?focus ()
            )
            50
        |> ignore)

let init () : Model * Cmd<Msg> =
    let adminModel, _ = Mediatheca.Client.Pages.Admin.State.init ()
    { TmdbApiKey = ""
      TmdbKeyInput = ""
      IsTesting = false
      IsSaving = false
      TestResult = None
      SaveResult = None
      RawgApiKey = ""
      RawgKeyInput = ""
      IsTestingRawg = false
      IsSavingRawg = false
      RawgTestResult = None
      RawgSaveResult = None
      SteamApiKey = ""
      SteamKeyInput = ""
      IsTestingSteam = false
      IsSavingSteam = false
      SteamTestResult = None
      SteamSaveResult = None
      SteamApiKeyLastError = None
      SteamId = ""
      SteamIdInput = ""
      IsSavingSteamId = false
      SteamIdSaveResult = None
      IsResolvingVanity = false
      VanityInput = ""
      VanityResult = None
      IsImportingSteam = false
      SteamImportResult = None
      SteamFamilyToken = ""
      SteamFamilyTokenInput = ""
      IsSavingFamilyToken = false
      FamilyTokenSaveResult = None
      SteamFamilyTokenRejected = false
      SteamFamilyMembers = []
      Friends = []
      IsFetchingFamilyMembers = false
      FetchFamilyMembersResult = None
      IsImportingSteamFamily = false
      SteamFamilyImportResult = None
      ImportProgress = None
      ImportLog = []
      IsReenrichingSteamFamily = false
      SteamFamilyLastPersistedResult = None
      JellyfinServerUrl = ""
      JellyfinServerUrlInput = ""
      JellyfinUsername = ""
      JellyfinUsernameInput = ""
      JellyfinPasswordInput = ""
      IsTestingJellyfin = false
      IsSavingJellyfin = false
      JellyfinTestResult = None
      JellyfinSaveResult = None
      IsScanningJellyfin = false
      JellyfinScanResult = None
      IsImportingJellyfin = false
      JellyfinImportResult = None
      QbittorrentUrl = ""
      QbittorrentUrlInput = ""
      QbittorrentUsername = ""
      QbittorrentUsernameInput = ""
      QbittorrentPasswordInput = ""
      IsTestingQbittorrent = false
      IsSavingQbittorrent = false
      QbittorrentTestResult = None
      QbittorrentSaveResult = None
      AudibleConfigured = false
      AudibleCustomerName = None
      AudibleMarketplace = "de"
      AudibleLastError = None
      AudibleAuthFileInput = ""
      AudibleInstaller = Pipx
      IsSavingAudible = false
      IsTestingAudible = false
      IsClearingAudible = false
      AudibleSaveResult = None
      AudibleTestResult = None
      IsImportingAudibleLibrary = false
      AudibleImportResult = None
      IsSyncingAudibleProgress = false
      AudibleProgressSyncResult = None
      AudibleLastImportResult = None
      AudibleLastSync = None
      AudibleLastSyncResult = None
      AudibleLibraryImportedAt = None
      IgdbClientId = ""
      IgdbClientIdInput = ""
      IgdbSecretInput = ""
      IgdbSecretConfigured = false
      IsSavingIgdb = false
      IgdbSaveResult = None
      IsTestingIgdb = false
      IgdbTestResult = None
      RomMBaseUrl = ""
      RomMBaseUrlInput = ""
      RomMTokenInput = ""
      RomMTokenConfigured = false
      RomMSelectedPlatformIds = []
      RomMSyncHour = 9
      IsSavingRomM = false
      RomMSaveResult = None
      RomMPlatforms = []
      IsLoadingRomMPlatforms = false
      RomMPlatformsError = None
      RomMLastSync = None
      RomMLastError = None
      IsSyncingRomMNow = false
      RomMSyncResult = None
      PlaytimeSyncStatus = None
      JellyfinLastSyncTime = None
      JellyfinSyncStatus = None
      SteamFamilyLastSync = None
      AdminModel = adminModel
      AdminUnlockInput = ""
      AdminUnlocked = false
      EventsSectionOpen = false
      EventsSectionLoaded = false
      ProjectionsSectionOpen = false
      ProjectionsSectionLoaded = false
      HealthSectionOpen = false
      HealthSectionLoaded = false
      ImagesSectionOpen = false
      ImagesSectionLoaded = false
      JobsSectionOpen = false
      JobsSectionLoaded = false
      SurgerySectionOpen = false
      SurgerySectionLoaded = false },
    Cmd.batch [ Cmd.ofMsg Load_tmdb_key; Cmd.ofMsg Load_rawg_key; Cmd.ofMsg Load_steam_key; Cmd.ofMsg Load_steam_id; Cmd.ofMsg Load_steam_family_token; Cmd.ofMsg Load_steam_family_members; Cmd.ofMsg Load_friends; Cmd.ofMsg Load_jellyfin_settings; Cmd.ofMsg Load_qbittorrent_settings; Cmd.ofMsg Load_audible_status; Cmd.ofMsg Load_audible_sync_status; Cmd.ofMsg Load_romm_settings; Cmd.ofMsg Load_igdb_settings; Cmd.ofMsg Load_playtime_sync_status; Cmd.ofMsg Load_jellyfin_sync_status; Cmd.ofMsg Load_steam_family_last_sync; Cmd.ofMsg Load_steam_api_key_last_error; Cmd.ofMsg Load_steam_family_last_result ]

let update (api: IMediathecaApi) (adminApi: IAdminApi) (msg: Msg) (model: Model) : Model * Cmd<Msg> =
    match msg with
    | Load_tmdb_key ->
        model, Cmd.OfAsync.perform api.getTmdbApiKey () Tmdb_key_loaded

    | Tmdb_key_loaded key ->
        { model with TmdbApiKey = key }, Cmd.none

    | Tmdb_key_input_changed value ->
        { model with TmdbKeyInput = value; TestResult = None; SaveResult = None }, Cmd.none

    | Test_tmdb_key ->
        { model with IsTesting = true; TestResult = None },
        Cmd.OfAsync.either api.testTmdbApiKey model.TmdbKeyInput
            Test_result
            (fun ex -> Test_result (Error ex.Message))

    | Test_result result ->
        let testResult =
            match result with
            | Ok () -> Ok "Connection successful"
            | Error e -> Error e
        { model with IsTesting = false; TestResult = Some testResult }, Cmd.none

    | Save_tmdb_key ->
        { model with IsSaving = true; SaveResult = None },
        Cmd.OfAsync.either api.setTmdbApiKey model.TmdbKeyInput
            Save_result
            (fun ex -> Save_result (Error ex.Message))

    | Save_result result ->
        let saveResult =
            match result with
            | Ok () -> Ok "API key saved"
            | Error e -> Error e
        let cmd =
            match result with
            | Ok () -> Cmd.ofMsg Load_tmdb_key
            | Error _ -> Cmd.none
        { model with IsSaving = false; SaveResult = Some saveResult }, cmd

    | Load_rawg_key ->
        model, Cmd.OfAsync.perform api.getRawgApiKey () Rawg_key_loaded

    | Rawg_key_loaded key ->
        { model with RawgApiKey = key }, Cmd.none

    | Rawg_key_input_changed value ->
        { model with RawgKeyInput = value; RawgTestResult = None; RawgSaveResult = None }, Cmd.none

    | Test_rawg_key ->
        { model with IsTestingRawg = true; RawgTestResult = None },
        Cmd.OfAsync.either api.testRawgApiKey model.RawgKeyInput
            Rawg_test_result
            (fun ex -> Rawg_test_result (Error ex.Message))

    | Rawg_test_result result ->
        let testResult =
            match result with
            | Ok () -> Ok "Connection successful"
            | Error e -> Error e
        { model with IsTestingRawg = false; RawgTestResult = Some testResult }, Cmd.none

    | Save_rawg_key ->
        { model with IsSavingRawg = true; RawgSaveResult = None },
        Cmd.OfAsync.either api.setRawgApiKey model.RawgKeyInput
            Rawg_save_result
            (fun ex -> Rawg_save_result (Error ex.Message))

    | Rawg_save_result result ->
        let saveResult =
            match result with
            | Ok () -> Ok "API key saved"
            | Error e -> Error e
        let cmd =
            match result with
            | Ok () -> Cmd.ofMsg Load_rawg_key
            | Error _ -> Cmd.none
        { model with IsSavingRawg = false; RawgSaveResult = Some saveResult }, cmd

    // Steam Integration
    | Load_steam_key ->
        model, Cmd.OfAsync.perform api.getSteamApiKey () Steam_key_loaded

    | Steam_key_loaded key ->
        { model with SteamApiKey = key }, Cmd.none

    | Steam_key_input_changed value ->
        { model with SteamKeyInput = value; SteamTestResult = None; SteamSaveResult = None }, Cmd.none

    | Test_steam_key ->
        { model with IsTestingSteam = true; SteamTestResult = None },
        Cmd.OfAsync.either api.testSteamApiKey model.SteamKeyInput
            Steam_test_result
            (fun ex -> Steam_test_result (Error ex.Message))

    | Steam_test_result result ->
        let testResult =
            match result with
            | Ok () -> Ok "Connection successful"
            | Error e -> Error e
        let cmd =
            // integration-r8kwd: a successful test clears the server-side
            // "key rejected" notice too — reload it so the UI drops the
            // standing alert in the same round trip (acceptance criterion 4).
            match result with
            | Ok () -> Cmd.ofMsg Load_steam_api_key_last_error
            | Error _ -> Cmd.none
        { model with IsTestingSteam = false; SteamTestResult = Some testResult }, cmd

    | Save_steam_key ->
        { model with IsSavingSteam = true; SteamSaveResult = None },
        Cmd.OfAsync.either api.setSteamApiKey model.SteamKeyInput
            Steam_save_result
            (fun ex -> Steam_save_result (Error ex.Message))

    | Steam_save_result result ->
        let saveResult =
            match result with
            | Ok () -> Ok "API key saved"
            | Error e -> Error e
        let cmd =
            match result with
            | Ok () -> Cmd.batch [ Cmd.ofMsg Load_steam_key; Cmd.ofMsg Load_steam_api_key_last_error ]
            | Error _ -> Cmd.none
        { model with IsSavingSteam = false; SteamSaveResult = Some saveResult }, cmd

    | Load_steam_api_key_last_error ->
        model, Cmd.OfAsync.perform api.getSteamApiKeyLastError () Steam_api_key_last_error_loaded

    | Steam_api_key_last_error_loaded lastError ->
        { model with SteamApiKeyLastError = lastError }, Cmd.none

    | Load_steam_id ->
        model, Cmd.OfAsync.perform api.getSteamId () Steam_id_loaded

    | Steam_id_loaded steamId ->
        { model with SteamId = steamId; SteamIdInput = steamId }, Cmd.none

    | Steam_id_input_changed value ->
        { model with SteamIdInput = value; SteamIdSaveResult = None }, Cmd.none

    | Save_steam_id ->
        { model with IsSavingSteamId = true; SteamIdSaveResult = None },
        Cmd.OfAsync.either api.setSteamId model.SteamIdInput
            Steam_id_save_result
            (fun ex -> Steam_id_save_result (Error ex.Message))

    | Steam_id_save_result result ->
        let saveResult =
            match result with
            | Ok () -> Ok "Steam ID saved"
            | Error e -> Error e
        let cmd =
            match result with
            | Ok () -> Cmd.ofMsg Load_steam_id
            | Error _ -> Cmd.none
        { model with IsSavingSteamId = false; SteamIdSaveResult = Some saveResult }, cmd

    | Vanity_input_changed value ->
        { model with VanityInput = value; VanityResult = None }, Cmd.none

    | Resolve_vanity_url ->
        { model with IsResolvingVanity = true; VanityResult = None },
        Cmd.OfAsync.either api.resolveSteamVanityUrl model.VanityInput
            Vanity_resolved
            (fun ex -> Vanity_resolved (Error ex.Message))

    | Vanity_resolved result ->
        match result with
        | Ok steamId ->
            { model with IsResolvingVanity = false; VanityResult = Some (Ok steamId); SteamIdInput = steamId }, Cmd.none
        | Error e ->
            { model with IsResolvingVanity = false; VanityResult = Some (Error e) }, Cmd.none

    | Import_steam_library ->
        { model with IsImportingSteam = true; SteamImportResult = None },
        Cmd.OfAsync.either api.importSteamLibrary ()
            Steam_import_completed
            (fun ex -> Steam_import_completed (Error ex.Message))

    | Steam_import_completed result ->
        { model with IsImportingSteam = false; SteamImportResult = Some result }, Cmd.none

    // Steam Family
    | Load_steam_family_token ->
        model, Cmd.OfAsync.perform api.getSteamFamilyToken () Steam_family_token_loaded

    | Steam_family_token_loaded token ->
        { model with SteamFamilyToken = token }, Cmd.none

    | Steam_family_token_input_changed value ->
        { model with SteamFamilyTokenInput = value; FamilyTokenSaveResult = None }, Cmd.none

    | Save_steam_family_token ->
        { model with IsSavingFamilyToken = true; FamilyTokenSaveResult = None },
        Cmd.OfAsync.either api.setSteamFamilyToken model.SteamFamilyTokenInput
            Steam_family_token_save_result
            (fun ex -> Steam_family_token_save_result (Error ex.Message))

    | Steam_family_token_save_result result ->
        let saveResult =
            match result with
            | Ok () -> Ok "Family token saved"
            | Error e -> Error e
        let cmd =
            match result with
            | Ok () -> Cmd.ofMsg Load_steam_family_token
            | Error _ -> Cmd.none
        { model with
            IsSavingFamilyToken = false
            FamilyTokenSaveResult = Some saveResult
            SteamFamilyTokenRejected =
                match result with
                | Ok () -> false
                | Error _ -> model.SteamFamilyTokenRejected }, cmd

    | Load_steam_family_members ->
        model, Cmd.OfAsync.perform api.getSteamFamilyMembers () Steam_family_members_loaded

    | Steam_family_members_loaded members ->
        { model with SteamFamilyMembers = members }, Cmd.none

    | Fetch_steam_family_members ->
        { model with IsFetchingFamilyMembers = true; FetchFamilyMembersResult = None },
        Cmd.OfAsync.either api.fetchSteamFamilyMembers ()
            Steam_family_members_fetched
            (fun ex -> Steam_family_members_fetched (Error ex.Message))

    | Steam_family_members_fetched result ->
        match result with
        | Ok members ->
            { model with
                IsFetchingFamilyMembers = false
                FetchFamilyMembersResult = Some (Ok (sprintf "Found %d family members" members.Length))
                SteamFamilyMembers = members
                SteamFamilyTokenRejected = false }, Cmd.none
        | Error e ->
            { model with
                IsFetchingFamilyMembers = false
                FetchFamilyMembersResult = Some (Error e)
                SteamFamilyTokenRejected = isFamilyTokenRejected e }, Cmd.none

    | Load_friends ->
        model, Cmd.OfAsync.perform api.getFriends () Friends_loaded

    | Friends_loaded friends ->
        { model with Friends = friends }, Cmd.none

    | Update_family_member_friend (steamId, friendSlug) ->
        let updated =
            model.SteamFamilyMembers |> List.map (fun m ->
                if m.SteamId = steamId then { m with FriendSlug = friendSlug }
                else m)
        { model with SteamFamilyMembers = updated }, Cmd.none

    | Save_steam_family_members ->
        model, Cmd.OfAsync.either api.setSteamFamilyMembers model.SteamFamilyMembers
            Steam_family_members_save_result
            (fun ex -> Steam_family_members_save_result (Error ex.Message))

    | Steam_family_members_save_result _ ->
        model, Cmd.none

    | Import_steam_family ->
        { model with IsImportingSteamFamily = true; SteamFamilyImportResult = None; ImportProgress = None; ImportLog = [] },
        streamSteamFamilyImport "/api/stream/import-steam-family" Steam_family_import_progress Steam_family_import_completed

    | Steam_family_import_progress progress ->
        { model with
            ImportProgress = Some progress
            ImportLog = model.ImportLog @ [ (progress.GameName, progress.Action) ] }, Cmd.none

    | Steam_family_import_completed result ->
        let tokenRejected =
            match result with
            | Error e -> isFamilyTokenRejected e
            | Ok _ -> false
        { model with
            IsImportingSteamFamily = false
            SteamFamilyImportResult = Some result
            ImportProgress = None
            SteamFamilyTokenRejected = model.SteamFamilyTokenRejected || tokenRejected },
        // integration-r8kwd: an import may have just set or cleared the
        // Web-API-key-rejected notice (a different credential from the
        // family token `tokenRejected` above tracks) — reload it either way.
        Cmd.ofMsg Load_steam_api_key_last_error

    // integration-n3vqa: "Re-enrich all family games" — the explicit second
    // action, streamed identically to the default import but against the
    // full-reenrich endpoint, and tracked under its own in-progress flag so
    // the two actions' buttons/results never get confused for one another.
    | Reenrich_steam_family ->
        { model with IsReenrichingSteamFamily = true; SteamFamilyImportResult = None; ImportProgress = None; ImportLog = [] },
        streamSteamFamilyImport "/api/stream/reenrich-steam-family" Steam_family_import_progress Steam_family_reenrich_completed

    | Steam_family_reenrich_completed result ->
        let tokenRejected =
            match result with
            | Error e -> isFamilyTokenRejected e
            | Ok _ -> false
        { model with
            IsReenrichingSteamFamily = false
            SteamFamilyImportResult = Some result
            ImportProgress = None
            SteamFamilyTokenRejected = model.SteamFamilyTokenRejected || tokenRejected },
        Cmd.ofMsg Load_steam_api_key_last_error

    | Load_steam_family_last_result ->
        model, Cmd.OfAsync.perform api.getSteamFamilyLastResult () Steam_family_last_result_loaded

    | Steam_family_last_result_loaded lastResult ->
        { model with SteamFamilyLastPersistedResult = lastResult }, Cmd.none

    // Jellyfin Integration
    | Load_jellyfin_settings ->
        model,
        Cmd.batch [
            Cmd.OfAsync.perform api.getJellyfinServerUrl () (fun url -> Jellyfin_settings_loaded (url, ""))
            Cmd.OfAsync.perform api.getJellyfinUsername () (fun username -> Jellyfin_settings_loaded ("", username))
        ]

    | Jellyfin_settings_loaded (serverUrl, username) ->
        let m =
            if serverUrl <> "" then { model with JellyfinServerUrl = serverUrl; JellyfinServerUrlInput = serverUrl }
            elif username <> "" then { model with JellyfinUsername = username; JellyfinUsernameInput = username }
            else model
        m, Cmd.none

    | Jellyfin_server_url_input_changed value ->
        { model with JellyfinServerUrlInput = value; JellyfinTestResult = None; JellyfinSaveResult = None }, Cmd.none

    | Jellyfin_username_input_changed value ->
        { model with JellyfinUsernameInput = value; JellyfinTestResult = None; JellyfinSaveResult = None }, Cmd.none

    | Jellyfin_password_input_changed value ->
        { model with JellyfinPasswordInput = value; JellyfinTestResult = None; JellyfinSaveResult = None }, Cmd.none

    | Test_jellyfin_connection ->
        { model with IsTestingJellyfin = true; JellyfinTestResult = None },
        Cmd.OfAsync.either api.testJellyfinConnection (model.JellyfinServerUrlInput, model.JellyfinUsernameInput, model.JellyfinPasswordInput)
            Jellyfin_test_result
            (fun ex -> Jellyfin_test_result (Error ex.Message))

    | Jellyfin_test_result result ->
        let cmd =
            match result with
            | Ok _ -> Cmd.ofMsg Load_jellyfin_settings
            | Error _ -> Cmd.none
        { model with IsTestingJellyfin = false; JellyfinTestResult = Some result }, cmd

    | Save_jellyfin_settings ->
        { model with IsSavingJellyfin = true; JellyfinSaveResult = None },
        Cmd.OfAsync.either api.setJellyfinCredentials (model.JellyfinUsernameInput, model.JellyfinPasswordInput)
            Jellyfin_save_result
            (fun ex -> Jellyfin_save_result (Error ex.Message))

    | Jellyfin_save_result result ->
        let saveResult =
            match result with
            | Ok () -> Ok "Credentials saved"
            | Error e -> Error e
        let cmd =
            match result with
            | Ok () -> Cmd.ofMsg Load_jellyfin_settings
            | Error _ -> Cmd.none
        { model with IsSavingJellyfin = false; JellyfinSaveResult = Some saveResult }, cmd

    | Scan_jellyfin_library ->
        { model with IsScanningJellyfin = true; JellyfinScanResult = None; JellyfinImportResult = None },
        Cmd.OfAsync.either api.scanJellyfinLibrary ()
            Jellyfin_scan_completed
            (fun ex -> Jellyfin_scan_completed (Error ex.Message))

    | Jellyfin_scan_completed result ->
        { model with IsScanningJellyfin = false; JellyfinScanResult = Some result }, Cmd.none

    | Import_jellyfin_watch_history ->
        { model with IsImportingJellyfin = true; JellyfinImportResult = None },
        Cmd.OfAsync.either api.importJellyfinWatchHistory ()
            Jellyfin_import_completed
            (fun ex -> Jellyfin_import_completed (Error ex.Message))

    | Jellyfin_import_completed result ->
        { model with IsImportingJellyfin = false; JellyfinImportResult = Some result; JellyfinScanResult = None }, Cmd.none

    // qBittorrent Integration (integration-qb7tk)
    | Load_qbittorrent_settings ->
        model, Cmd.OfAsync.perform api.getQbittorrentSettings () Qbittorrent_settings_loaded

    | Qbittorrent_settings_loaded settings ->
        { model with
            QbittorrentUrl = settings.Url
            QbittorrentUrlInput = settings.Url
            QbittorrentUsername = settings.Username
            QbittorrentUsernameInput = settings.Username },
        Cmd.none

    | Qbittorrent_url_input_changed value ->
        { model with QbittorrentUrlInput = value; QbittorrentTestResult = None; QbittorrentSaveResult = None }, Cmd.none

    | Qbittorrent_username_input_changed value ->
        { model with QbittorrentUsernameInput = value; QbittorrentTestResult = None; QbittorrentSaveResult = None }, Cmd.none

    | Qbittorrent_password_input_changed value ->
        { model with QbittorrentPasswordInput = value; QbittorrentTestResult = None; QbittorrentSaveResult = None }, Cmd.none

    | Test_qbittorrent_connection ->
        { model with IsTestingQbittorrent = true; QbittorrentTestResult = None },
        Cmd.OfAsync.either api.testQbittorrentConnection (model.QbittorrentUrlInput, model.QbittorrentUsernameInput, model.QbittorrentPasswordInput)
            Qbittorrent_test_result
            (fun ex -> Qbittorrent_test_result (Error ex.Message))

    | Qbittorrent_test_result result ->
        { model with IsTestingQbittorrent = false; QbittorrentTestResult = Some result }, Cmd.none

    | Save_qbittorrent_settings ->
        { model with IsSavingQbittorrent = true; QbittorrentSaveResult = None },
        Cmd.OfAsync.either api.setQbittorrentCredentials (model.QbittorrentUrlInput, model.QbittorrentUsernameInput, model.QbittorrentPasswordInput)
            Qbittorrent_save_result
            (fun ex -> Qbittorrent_save_result (Error ex.Message))

    | Qbittorrent_save_result result ->
        let saveResult =
            match result with
            | Ok () -> Ok "Credentials saved"
            | Error e -> Error e
        let cmd =
            match result with
            | Ok () -> Cmd.ofMsg Load_qbittorrent_settings
            | Error _ -> Cmd.none
        { model with IsSavingQbittorrent = false; QbittorrentSaveResult = Some saveResult }, cmd

    // Audible Integration (integration-dhctm, ADR-0074)
    | Load_audible_status ->
        model, Cmd.OfAsync.perform api.getAudibleStatus () Audible_status_loaded

    | Audible_status_loaded status ->
        { model with
            AudibleConfigured = status.Configured
            AudibleCustomerName = status.CustomerName
            AudibleMarketplace = status.Marketplace
            AudibleLastError = status.LastError },
        Cmd.none

    | Audible_auth_file_input_changed value ->
        { model with AudibleAuthFileInput = value; AudibleSaveResult = None }, Cmd.none

    | Audible_installer_changed installer ->
        { model with AudibleInstaller = installer }, Cmd.none

    | Audible_marketplace_changed value ->
        { model with AudibleMarketplace = value },
        Cmd.OfAsync.either api.setAudibleMarketplace value
            (fun () -> Load_audible_status)
            (fun _ -> Load_audible_status)

    | Save_audible_auth_file ->
        { model with IsSavingAudible = true; AudibleSaveResult = None },
        Cmd.OfAsync.either api.setAudibleAuthFile model.AudibleAuthFileInput
            Audible_save_result
            (fun ex -> Audible_save_result (Error ex.Message))

    | Audible_save_result result ->
        let model =
            match result with
            | Ok status ->
                { model with
                    AudibleConfigured = status.Configured
                    AudibleCustomerName = status.CustomerName
                    AudibleMarketplace = status.Marketplace
                    AudibleLastError = status.LastError
                    AudibleAuthFileInput = "" }
            | Error _ -> model
        let saveResult =
            match result with
            | Ok status -> Ok (sprintf "Connected as %s (%s)" (status.CustomerName |> Option.defaultValue "?") status.Marketplace)
            | Error e -> Error e
        { model with IsSavingAudible = false; AudibleSaveResult = Some saveResult }, Cmd.none

    | Test_audible_connection ->
        { model with IsTestingAudible = true; AudibleTestResult = None },
        Cmd.OfAsync.either api.testAudibleConnection ()
            Audible_test_result
            (fun ex -> Audible_test_result (Error ex.Message))

    | Audible_test_result result ->
        let audibleLastError =
            match result with
            | Ok _ -> None
            | Error msg when msg.StartsWith("audible auth file rejected: ") -> Some msg
            | Error _ -> model.AudibleLastError
        { model with IsTestingAudible = false; AudibleTestResult = Some result; AudibleLastError = audibleLastError }, Cmd.none

    | Clear_audible_auth_file ->
        { model with IsClearingAudible = true },
        Cmd.OfAsync.perform api.clearAudibleAuthFile () (fun () -> Audible_cleared)

    | Audible_cleared ->
        { model with
            IsClearingAudible = false
            AudibleConfigured = false
            AudibleCustomerName = None
            AudibleLastError = None
            AudibleAuthFileInput = ""
            AudibleSaveResult = None
            AudibleTestResult = None },
        Cmd.none

    // Audible library import + daily progress sync (integration-jjvg2,
    // ADR-0074/ADR-0076/ADR-0026)
    | Load_audible_sync_status ->
        model, Cmd.OfAsync.perform api.getAudibleSyncStatus () Audible_sync_status_loaded

    | Audible_sync_status_loaded status ->
        { model with
            AudibleLastImportResult = status.LastImportResult
            AudibleLastSync = status.LastSync
            AudibleLastSyncResult = status.LastSyncResult
            AudibleLibraryImportedAt = status.LibraryImportedAt },
        Cmd.none

    | Import_audible_library ->
        { model with IsImportingAudibleLibrary = true; AudibleImportResult = None },
        Cmd.OfAsync.either api.importAudibleLibrary ()
            Audible_import_completed
            (fun ex -> Audible_import_completed (Error ex.Message))

    | Audible_import_completed result ->
        { model with IsImportingAudibleLibrary = false; AudibleImportResult = Some result },
        Cmd.ofMsg Load_audible_sync_status

    | Sync_audible_progress_now ->
        { model with IsSyncingAudibleProgress = true; AudibleProgressSyncResult = None },
        Cmd.OfAsync.either api.runAudibleProgressSync ()
            Audible_progress_sync_completed
            (fun ex -> Audible_progress_sync_completed (Error ex.Message))

    | Audible_progress_sync_completed result ->
        let audibleLastError =
            match result with
            | Error e when e.StartsWith("audible auth file rejected: ") -> Some e
            | _ -> model.AudibleLastError
        { model with
            IsSyncingAudibleProgress = false
            AudibleProgressSyncResult = Some result
            AudibleLastError = audibleLastError },
        Cmd.ofMsg Load_audible_sync_status

    // IGDB credential (integration-trwd7)
    | Load_igdb_settings ->
        model, Cmd.OfAsync.perform api.getIgdbSettings () Igdb_settings_loaded

    | Igdb_settings_loaded settings ->
        { model with
            IgdbClientId = settings.ClientId
            IgdbClientIdInput = settings.ClientId
            IgdbSecretConfigured = settings.SecretConfigured },
        Cmd.none

    | Igdb_client_id_input_changed value ->
        { model with IgdbClientIdInput = value; IgdbSaveResult = None }, Cmd.none

    | Igdb_secret_input_changed value ->
        { model with IgdbSecretInput = value; IgdbSaveResult = None }, Cmd.none

    | Save_igdb_settings ->
        let request: SetIgdbSettingsRequest =
            { ClientId = model.IgdbClientIdInput
              ClientSecret = if model.IgdbSecretInput = "" then None else Some model.IgdbSecretInput }
        { model with IsSavingIgdb = true; IgdbSaveResult = None },
        Cmd.OfAsync.either api.setIgdbSettings request
            Igdb_save_result
            (fun ex -> Igdb_save_result (Error ex.Message))

    | Igdb_save_result result ->
        let secretInput = match result with Ok () -> "" | Error _ -> model.IgdbSecretInput
        let cmd = match result with Ok () -> Cmd.ofMsg Load_igdb_settings | Error _ -> Cmd.none
        { model with IsSavingIgdb = false; IgdbSaveResult = Some result; IgdbSecretInput = secretInput }, cmd

    | Test_igdb_connection ->
        { model with IsTestingIgdb = true; IgdbTestResult = None },
        Cmd.OfAsync.either api.testIgdbConnection ()
            Igdb_test_result
            (fun ex -> Igdb_test_result (Error ex.Message))

    | Igdb_test_result result ->
        { model with IsTestingIgdb = false; IgdbTestResult = Some result }, Cmd.none

    // RomM Integration (integration-jkbm1, ADR-0088/ADR-0078)
    | Load_romm_settings ->
        model, Cmd.OfAsync.perform api.getRomMSettings () RomM_settings_loaded

    | RomM_settings_loaded settings ->
        let model =
            { model with
                RomMBaseUrl = settings.BaseUrl
                RomMBaseUrlInput = settings.BaseUrl
                RomMTokenConfigured = settings.TokenConfigured
                RomMSelectedPlatformIds = settings.SelectedPlatformIds
                RomMSyncHour = settings.SyncHour
                RomMLastSync = settings.LastSync
                RomMLastError = settings.LastError }
        // Nothing saved yet (never selected a platform) but connected
        // enough to fetch the live list -- pre-fetch so Nintendo can be
        // pre-checked (builder decision, 2026-09-25) without waiting for
        // the operator to expand the card first.
        let cmd =
            if List.isEmpty settings.SelectedPlatformIds && settings.BaseUrl <> "" && settings.TokenConfigured then
                Cmd.ofMsg Load_romm_platforms
            else
                Cmd.none
        model, cmd

    | RomM_base_url_input_changed value ->
        { model with RomMBaseUrlInput = value; RomMSaveResult = None }, Cmd.none

    | RomM_token_input_changed value ->
        { model with RomMTokenInput = value; RomMSaveResult = None }, Cmd.none

    | RomM_platform_toggled platformId ->
        let selected =
            if model.RomMSelectedPlatformIds |> List.contains platformId then
                model.RomMSelectedPlatformIds |> List.filter (fun id -> id <> platformId)
            else
                model.RomMSelectedPlatformIds @ [ platformId ]
        { model with RomMSelectedPlatformIds = selected }, Cmd.none

    | Load_romm_platforms ->
        { model with IsLoadingRomMPlatforms = true; RomMPlatformsError = None },
        Cmd.OfAsync.either api.fetchRomMPlatforms ()
            RomM_platforms_loaded
            (fun ex -> RomM_platforms_loaded (Error ex.Message))

    | RomM_platforms_loaded result ->
        match result with
        | Ok platforms ->
            // Nintendo pre-checked on first load (builder decision,
            // 2026-09-25) -- only when nothing has been selected yet, never
            // overriding a saved selection.
            let selected =
                if List.isEmpty model.RomMSelectedPlatformIds then
                    platforms
                    |> List.filter (fun p ->
                        p.Name.ToLowerInvariant().Contains("nintendo") || p.Slug.ToLowerInvariant().Contains("nintendo"))
                    |> List.map (fun p -> p.Id)
                else
                    model.RomMSelectedPlatformIds
            { model with
                RomMPlatforms = platforms
                IsLoadingRomMPlatforms = false
                RomMPlatformsError = None
                RomMSelectedPlatformIds = selected },
            Cmd.none
        | Error e ->
            { model with IsLoadingRomMPlatforms = false; RomMPlatformsError = Some e }, Cmd.none

    | Save_romm_settings ->
        let request: SetRomMSettingsRequest =
            { BaseUrl = model.RomMBaseUrlInput
              ApiToken = if model.RomMTokenInput = "" then None else Some model.RomMTokenInput
              SelectedPlatformIds = model.RomMSelectedPlatformIds
              SyncHour = model.RomMSyncHour }
        { model with IsSavingRomM = true; RomMSaveResult = None },
        Cmd.OfAsync.either api.setRomMSettings request
            RomM_save_result
            (fun ex -> RomM_save_result (Error ex.Message))

    | RomM_save_result result ->
        let tokenInput = match result with Ok () -> "" | Error _ -> model.RomMTokenInput
        let cmd = match result with Ok () -> Cmd.ofMsg Load_romm_settings | Error _ -> Cmd.none
        { model with IsSavingRomM = false; RomMSaveResult = Some result; RomMTokenInput = tokenInput }, cmd

    | Sync_romm_now ->
        { model with IsSyncingRomMNow = true; RomMSyncResult = None },
        Cmd.OfAsync.either api.runRomMSyncNow ()
            RomM_sync_completed
            (fun ex -> RomM_sync_completed (Error ex.Message))

    | RomM_sync_completed result ->
        { model with IsSyncingRomMNow = false; RomMSyncResult = Some result },
        Cmd.ofMsg Load_romm_settings

    // Sync Status
    | Load_playtime_sync_status ->
        model, Cmd.OfAsync.perform api.getPlaytimeSyncStatus () Playtime_sync_status_loaded

    | Playtime_sync_status_loaded status ->
        { model with PlaytimeSyncStatus = Some status }, Cmd.none

    | Load_jellyfin_sync_status ->
        model, Cmd.OfAsync.perform api.getJellyfinSyncStatus () Jellyfin_sync_status_loaded

    | Jellyfin_sync_status_loaded status ->
        let lastSync =
            match status with
            | SyncIdle lastTime -> lastTime
            | SyncCompleted (_, lastTime) -> Some lastTime
            | SyncFailed (_, lastTime) -> lastTime
            | SyncInProgress -> model.JellyfinLastSyncTime
        { model with JellyfinLastSyncTime = lastSync; JellyfinSyncStatus = Some status }, Cmd.none

    | Load_steam_family_last_sync ->
        model, Cmd.OfAsync.perform api.getSteamFamilyLastSync () Steam_family_last_sync_loaded

    | Steam_family_last_sync_loaded lastSync ->
        { model with SteamFamilyLastSync = lastSync }, Cmd.none

    // Administration (administration-k3vmt)
    | Admin_msg childMsg ->
        let childModel, childCmd = Mediatheca.Client.Pages.Admin.State.update adminApi childMsg model.AdminModel
        let model = { model with AdminModel = childModel }
        // Single source of truth for "this section has loaded once": flip
        // the matching flag whenever that section's own load message flows
        // through here, whether it was dispatched by a Toggle_*_section
        // handler below (first expand) or, for Projections only, by root
        // `Url_changed`'s eager `loadProjectionStatsCmd` on every /settings
        // visit. Every other admin child message is a no-op here.
        let model =
            match childMsg with
            | Mediatheca.Client.Pages.Admin.Types.Event_browser_msg Mediatheca.Client.Pages.EventBrowser.Types.Load_filter_options ->
                { model with EventsSectionLoaded = true }
            | Mediatheca.Client.Pages.Admin.Types.Health_msg Mediatheca.Client.Pages.AdminHealth.Types.Load ->
                { model with HealthSectionLoaded = true }
            | Mediatheca.Client.Pages.Admin.Types.Projections_msg Mediatheca.Client.Pages.AdminProjections.Types.Load ->
                { model with ProjectionsSectionLoaded = true }
            | Mediatheca.Client.Pages.Admin.Types.Images_msg Mediatheca.Client.Pages.AdminImages.Types.Load ->
                { model with ImagesSectionLoaded = true }
            | Mediatheca.Client.Pages.Admin.Types.Jobs_msg Mediatheca.Client.Pages.AdminJobs.Types.Load ->
                { model with JobsSectionLoaded = true }
            | Mediatheca.Client.Pages.Admin.Types.Surgery_msg Mediatheca.Client.Pages.AdminSurgery.Types.Load_backup_stats ->
                { model with SurgerySectionLoaded = true }
            | _ -> model
        model, Cmd.map Admin_msg childCmd

    | Admin_unlock_input_changed value ->
        // Unlocking is one-way for the life of this page visit: once the
        // word has been typed the box is replaced by the sections plus a
        // "Lock" button, so there is no "kept typing and it re-hid" state.
        { model with
            AdminUnlockInput = value
            AdminUnlocked = model.AdminUnlocked || matchesUnlockWord value },
        Cmd.none

    | Lock_admin_sections ->
        // Collapse everything on the way out so re-unlocking starts from the
        // same all-closed state a fresh visit gives, and stop the live-tail
        // poll via the same idempotent `stopFollowing` the collapse and
        // page-departure paths use (ADR-0023).
        { model with
            AdminUnlocked = false
            AdminUnlockInput = ""
            AdminModel = Mediatheca.Client.Pages.Admin.State.stopFollowing model.AdminModel
            EventsSectionOpen = false
            ProjectionsSectionOpen = false
            HealthSectionOpen = false
            ImagesSectionOpen = false
            JobsSectionOpen = false
            SurgerySectionOpen = false },
        Cmd.none

    | Toggle_events_section ->
        let opening = not model.EventsSectionOpen
        let model = { model with EventsSectionOpen = opening }
        if not opening then
            // Collapsing without navigating away stops the live-tail poll
            // via the same idempotent `stopFollowing` the Settings-departure
            // path (root State.Url_changed) uses — one function, two
            // triggers (ADR-0023, amended by administration-k3vmt).
            { model with
                AdminModel =
                    { model.AdminModel with
                        EventBrowserModel = Mediatheca.Client.Pages.EventBrowser.State.stopFollowing model.AdminModel.EventBrowserModel } },
            Cmd.none
        elif model.EventsSectionLoaded then
            model, Cmd.none
        else
            model, loadEventsCmd

    | Toggle_projections_section ->
        let opening = not model.ProjectionsSectionOpen
        let model = { model with ProjectionsSectionOpen = opening }
        if opening && not model.ProjectionsSectionLoaded then model, loadProjectionStatsCmd
        else model, Cmd.none

    | Toggle_health_section ->
        let opening = not model.HealthSectionOpen
        let model = { model with HealthSectionOpen = opening }
        if opening && not model.HealthSectionLoaded then model, loadHealthCmd
        else model, Cmd.none

    | Toggle_images_section ->
        let opening = not model.ImagesSectionOpen
        let model = { model with ImagesSectionOpen = opening }
        if opening && not model.ImagesSectionLoaded then model, loadImagesCmd
        else model, Cmd.none

    | Toggle_jobs_section ->
        let opening = not model.JobsSectionOpen
        let model = { model with JobsSectionOpen = opening }
        if opening && not model.JobsSectionLoaded then model, loadJobsCmd
        else model, Cmd.none

    | Toggle_surgery_section ->
        let opening = not model.SurgerySectionOpen
        let model = { model with SurgerySectionOpen = opening }
        if opening && not model.SurgerySectionLoaded then model, loadSurgeryCmd
        else model, Cmd.none

    | Go_to_projections_section ->
        // While the danger gate is locked the banner's affordance must not
        // be a way around it — a dirty projection is information, rebuilding
        // one is a destructive recovery action. So it leads to the unlock
        // box rather than to the (unrendered) Projections section.
        if not model.AdminUnlocked then
            model, focusUnlockInputCmd
        else
            { model with ProjectionsSectionOpen = true }, scrollToProjectionsCmd
