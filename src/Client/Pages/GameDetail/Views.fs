module Mediatheca.Client.Pages.GameDetail.Views

open Fable.Core.JsInterop
open Feliz
open Feliz.DaisyUI
open Feliz.Router
open Mediatheca.Shared
open Mediatheca.Client.Pages.GameDetail.Types
open Mediatheca.Client
open Mediatheca.Client.Components

// games-hm3sf: same `FileReader` -> `Uint8Array` pattern as
// `Components/NotesEditor.fs`'s `readFileAsBytes` and
// `Pages/FriendDetail/Views.fs`'s private copy of the same helper.
let private readFileAsBytes (file: Browser.Types.File) (onDone: byte array * string -> unit) =
    let reader = Browser.Dom.FileReader.Create()
    reader.onload <- fun _ ->
        let result: obj = unbox reader.result
        let uint8Array: byte array = emitJsExpr result "new Uint8Array($0)"
        onDone (uint8Array, file.name)
    reader.readAsArrayBuffer(file)

let private sectionHeader (title: string) =
    Html.h2 [
        prop.className "text-2xl font-bold font-display mb-6 flex items-center gap-2"
        prop.children [
            Html.span [ prop.className "w-1 h-6 bg-primary rounded-full inline-block" ]
            Html.text title
        ]
    ]

let private starRating (rating: float) =
    let stars = rating / 2.0
    let fullStars = int stars
    let hasHalf = stars - float fullStars >= 0.5
    Html.div [
        prop.className "flex items-center gap-1 text-warning"
        prop.children [
            for _ in 1 .. fullStars do
                Html.span [ prop.className "text-sm"; prop.text "\u2605" ]
            if hasHalf then
                Html.span [ prop.className "text-sm opacity-50"; prop.text "\u2605" ]
            for _ in 1 .. (5 - fullStars - (if hasHalf then 1 else 0)) do
                Html.span [ prop.className "text-sm text-base-content/20"; prop.text "\u2605" ]
            Html.span [
                prop.className "ml-1 text-base-content font-semibold text-sm"
                prop.text $"%.1f{rating}"
            ]
        ]
    ]

let private panelCard (children: ReactElement list) =
    Html.div [
        prop.className (DesignSystem.velvetCard + " p-6")
        prop.children children
    ]

let private friendAvatar (size: string) (fr: FriendRef) (extraClass: string) =
    Html.div [
        prop.className $"{size} rounded-full overflow-hidden flex items-center justify-center {extraClass}"
        prop.children [
            match fr.ImageRef with
            | Some ref ->
                Html.img [
                    prop.src $"/images/{ref}"
                    prop.alt fr.Name
                    prop.className "w-full h-full object-cover"
                ]
            | None ->
                Html.span [
                    prop.className "w-full h-full flex items-center justify-center"
                    prop.text (fr.Name.[0..0].ToUpper())
                ]
        ]
    ]

/// GameStatus unifies 1:1 with DesignSystem.LifecycleStatus (games-status-vocabulary-reconcile).
let private toLifecycleStatus (status: GameStatus) : DesignSystem.LifecycleStatus =
    match status with
    | Backlog -> DesignSystem.Backlog
    | InFocus -> DesignSystem.InFocus
    | Retired -> DesignSystem.Retired
    | Abandoned -> DesignSystem.Abandoned
    | Dismissed -> DesignSystem.Dismissed

let private formatPlayTime (minutes: int) =
    if minutes = 0 then "No sessions"
    elif minutes < 60 then $"{minutes}m"
    else
        let h = minutes / 60
        let m = minutes % 60
        if m = 0 then $"{h}h"
        else $"{h}h {m}m"

type private RatingOption = {
    Value: int
    Name: string
    Description: string
    Icon: unit -> ReactElement
    ColorClass: string
}

let private ratingOptions : RatingOption list = [
    { Value = 0; Name = "Unrated"; Description = "No rating yet"; Icon = Icons.questionCircle; ColorClass = "text-base-content/50" }
    { Value = 1; Name = "Waste"; Description = "Waste of time"; Icon = Icons.thumbsDown; ColorClass = "text-red-400" }
    { Value = 2; Name = "Meh"; Description = "Didn't click, uninspiring"; Icon = Icons.minusCircle; ColorClass = "text-orange-400" }
    { Value = 3; Name = "Decent"; Description = "Enjoyable, even if not life-changing"; Icon = Icons.handOkay; ColorClass = "text-yellow-400" }
    { Value = 4; Name = "Entertaining"; Description = "Strong craft, enjoyable"; Icon = Icons.thumbsUp; ColorClass = "text-lime-400" }
    { Value = 5; Name = "Outstanding"; Description = "Absolutely brilliant, stays with you"; Icon = Icons.trophy; ColorClass = "text-amber-400" }
]

let private getRatingOption (rating: int option) =
    let r = rating |> Option.defaultValue 0
    ratingOptions |> List.find (fun opt -> opt.Value = r)

let private personalRatingCard (rating: int option) (isOpen: bool) (dispatch: Msg -> unit) =
    let currentOption = getRatingOption rating
    Html.div [
        prop.className "relative"
        prop.children [
            panelCard [
                Html.div [
                    prop.className "flex items-center justify-between mb-4"
                    prop.children [
                        Html.h3 [ prop.className "text-lg font-bold"; prop.text "My Rating" ]
                    ]
                ]
                Html.button [
                    prop.className $"flex items-center gap-3 font-semibold text-lg cursor-pointer {currentOption.ColorClass} hover:opacity-80 transition-opacity"
                    prop.onClick (fun _ -> dispatch Toggle_rating_dropdown)
                    prop.children [
                        Html.span [
                            prop.className "w-6 h-6"
                            prop.children [ currentOption.Icon () ]
                        ]
                        Html.span [ prop.text currentOption.Name ]
                    ]
                ]
            ]
            if isOpen then
                Html.div [
                    prop.className "absolute top-full left-0 mt-2 z-50 rating-dropdown"
                    prop.children [
                        for opt in ratingOptions do
                            if opt.Value > 0 then
                                let isActive = rating = Some opt.Value
                                let itemClass =
                                    if isActive then "rating-dropdown-item rating-dropdown-item-active"
                                    else "rating-dropdown-item"
                                Html.button [
                                    prop.className itemClass
                                    prop.onClick (fun _ -> dispatch (Set_personal_rating opt.Value))
                                    prop.children [
                                        Html.span [
                                            prop.className $"w-5 h-5 {opt.ColorClass}"
                                            prop.children [ opt.Icon () ]
                                        ]
                                        Html.div [
                                            prop.className "flex flex-col items-start"
                                            prop.children [
                                                Html.span [ prop.className "font-medium"; prop.text opt.Name ]
                                                Html.span [ prop.className "text-xs text-base-content/50"; prop.text opt.Description ]
                                            ]
                                        ]
                                    ]
                                ]
                        if rating.IsSome && rating.Value > 0 then
                            Html.button [
                                prop.className "rating-dropdown-item rating-dropdown-item-clear"
                                prop.onClick (fun _ -> dispatch (Set_personal_rating 0))
                                prop.children [
                                    Html.span [
                                        prop.className "w-5 h-5 text-base-content/40"
                                        prop.children [ Icons.questionCircle () ]
                                    ]
                                    Html.span [ prop.className "font-medium text-base-content/60"; prop.text "Clear rating" ]
                                ]
                            ]
                    ]
                ]
        ]
    ]

[<ReactComponent>]
let private HeroRating (rawgRating: float option, personalRating: int option, isOpen: bool, dispatch: Msg -> unit) =
    let triggerRef = React.useElementRef()
    let pos, setPos = React.useState {| top = 0.0; left = 0.0 |}
    let currentOption = getRatingOption personalRating
    let hasPersonalRating = personalRating.IsSome && personalRating.Value > 0

    React.useEffect ((fun () ->
        if isOpen then
            match triggerRef.current with
            | Some el ->
                let rect = el.getBoundingClientRect()
                setPos {| top = rect.bottom + 8.0; left = rect.left |}
            | None -> ()
    ), [| box isOpen |])

    Html.div [
        prop.className "relative"
        prop.children [
            Html.div [
                prop.ref triggerRef
                prop.children [
                    if hasPersonalRating then
                        Html.button [
                            prop.className $"flex items-center gap-1.5 cursor-pointer hover:opacity-80 transition-opacity {currentOption.ColorClass}"
                            prop.onClick (fun _ -> dispatch Toggle_rating_dropdown)
                            prop.children [
                                Html.span [
                                    prop.className "w-5 h-5"
                                    prop.children [ currentOption.Icon () ]
                                ]
                                Html.span [
                                    prop.className "text-sm font-semibold"
                                    prop.text currentOption.Name
                                ]
                            ]
                        ]
                    else
                        Html.button [
                            prop.className "cursor-pointer hover:opacity-80 transition-opacity"
                            prop.onClick (fun _ -> dispatch Toggle_rating_dropdown)
                            prop.children [
                                match rawgRating with
                                | Some r -> starRating r
                                | None ->
                                    Html.span [
                                        prop.className "text-sm text-base-content/50 hover:text-primary transition-colors"
                                        prop.text "Rate"
                                    ]
                            ]
                        ]
                ]
            ]
            if isOpen then
                Html.div [
                    prop.className "fixed inset-0 z-[200]"
                    prop.onClick (fun _ -> dispatch Toggle_rating_dropdown)
                ]
                Html.div [
                    prop.className "fixed z-[201] rating-dropdown"
                    prop.style [ style.top (int pos.top); style.left (int pos.left) ]
                    prop.children [
                        for opt in ratingOptions do
                            if opt.Value > 0 then
                                let isActive = personalRating = Some opt.Value
                                let itemClass =
                                    if isActive then "rating-dropdown-item rating-dropdown-item-active"
                                    else "rating-dropdown-item"
                                Html.button [
                                    prop.className itemClass
                                    prop.onClick (fun _ -> dispatch (Set_personal_rating opt.Value))
                                    prop.children [
                                        Html.span [
                                            prop.className $"w-5 h-5 {opt.ColorClass}"
                                            prop.children [ opt.Icon () ]
                                        ]
                                        Html.div [
                                            prop.className "flex flex-col items-start"
                                            prop.children [
                                                Html.span [ prop.className "font-medium"; prop.text opt.Name ]
                                                Html.span [ prop.className "text-xs text-base-content/50"; prop.text opt.Description ]
                                            ]
                                        ]
                                    ]
                                ]
                        if personalRating.IsSome && personalRating.Value > 0 then
                            Html.button [
                                prop.className "rating-dropdown-item rating-dropdown-item-clear"
                                prop.onClick (fun _ -> dispatch (Set_personal_rating 0))
                                prop.children [
                                    Html.span [
                                        prop.className "w-5 h-5 text-base-content/40"
                                        prop.children [ Icons.questionCircle () ]
                                    ]
                                    Html.span [ prop.className "font-medium text-base-content/60"; prop.text "Clear rating" ]
                                ]
                            ]
                    ]
                ]
        ]
    ]

[<ReactComponent>]
let private HeroStatus (currentStatus: GameStatus, isOpen: bool, dispatch: Msg -> unit) =
    let triggerRef = React.useElementRef()
    let pos, setPos = React.useState {| top = 0.0; left = 0.0 |}
    let allStatuses = [ Backlog; InFocus; Retired; Abandoned; Dismissed ]

    React.useEffect ((fun () ->
        if isOpen then
            match triggerRef.current with
            | Some el ->
                let rect = el.getBoundingClientRect()
                setPos {| top = rect.bottom + 8.0; left = rect.left |}
            | None -> ()
    ), [| box isOpen |])

    Html.div [
        prop.className "relative"
        prop.children [
            Html.div [
                prop.ref triggerRef
                prop.children [
                    Html.button [
                        prop.className "cursor-pointer hover:opacity-80 transition-opacity"
                        prop.onClick (fun _ -> dispatch Toggle_status_dropdown)
                        prop.children [
                            DesignSystem.statusBadge (toLifecycleStatus currentStatus)
                        ]
                    ]
                ]
            ]
            if isOpen then
                Html.div [
                    prop.className "fixed inset-0 z-[200]"
                    prop.onClick (fun _ -> dispatch Toggle_status_dropdown)
                ]
                Html.div [
                    prop.className "fixed z-[201] rating-dropdown"
                    prop.style [ style.top (int pos.top); style.left (int pos.left) ]
                    prop.children [
                        for status in allStatuses do
                            let isActive = status = currentStatus
                            let itemClass =
                                if isActive then "rating-dropdown-item rating-dropdown-item-active"
                                else "rating-dropdown-item"
                            Html.button [
                                prop.className itemClass
                                prop.onClick (fun _ -> dispatch (Set_game_status status))
                                prop.children [
                                    DesignSystem.statusBadge (toLifecycleStatus status)
                                ]
                            ]
                    ]
                ]
        ]
    ]

// games-v4nqe: PlayModePicker deleted \u2014 ADR-0053 supersedes play modes with
// play facets. Forced mechanical compile-fix deletion (this task's scope),
// not the new facet UI (badges, Auto/On/Off controls, filters) \u2014 that is
// games-j6wkr's distinct, positive-value work. Between this task and
// games-j6wkr landing, the detail page shows no play-mode/facet information.

[<ReactComponent>]
let private FriendManager
    (title: string)
    (allFriends: FriendListItem list)
    (selectedFriends: FriendRef list)
    (onAdd: string -> unit)
    (onRemove: string -> unit)
    (onAddNew: string -> unit)
    (onClose: unit -> unit) =
    let searchText, setSearchText = React.useState("")
    let highlightedIndex, setHighlightedIndex = React.useState(0)
    let selectedSlugs = selectedFriends |> List.map (fun f -> f.Slug) |> Set.ofList
    let available =
        allFriends
        |> List.filter (fun f ->
            not (Set.contains f.Slug selectedSlugs) &&
            (searchText = "" || f.Name.ToLowerInvariant().Contains(searchText.ToLowerInvariant())))
    let availableArr = available |> List.toArray
    let trimmedSearch = searchText.Trim()
    let hasExactMatch = allFriends |> List.exists (fun f -> f.Name.ToLowerInvariant() = trimmedSearch.ToLowerInvariant())
    let showAddContact = trimmedSearch <> "" && not hasExactMatch
    let totalItems = availableArr.Length + (if showAddContact then 1 else 0)

    let headerExtra = [
        if not (List.isEmpty selectedFriends) then
            Html.div [
                prop.className "flex flex-wrap gap-2 mb-4"
                prop.children [
                    for fr in selectedFriends do
                        FriendPill.viewWithRemove fr onRemove
                ]
            ]
        Daisy.input [
            prop.className "w-full mb-4"
            prop.type' "text"
            prop.placeholder "Search friends..."
            prop.autoFocus true
            prop.value searchText
            prop.onChange (fun (v: string) ->
                setSearchText v
                setHighlightedIndex 0)
            prop.onKeyDown (fun e ->
                match e.key with
                | "ArrowDown" ->
                    e.preventDefault()
                    if totalItems > 0 then
                        setHighlightedIndex (min (highlightedIndex + 1) (totalItems - 1))
                | "ArrowUp" ->
                    e.preventDefault()
                    setHighlightedIndex (max (highlightedIndex - 1) 0)
                | "Enter" ->
                    e.preventDefault()
                    if highlightedIndex >= 0 && highlightedIndex < availableArr.Length then
                        onAdd availableArr.[highlightedIndex].Slug
                        setSearchText ""
                        setHighlightedIndex 0
                    elif showAddContact && highlightedIndex = availableArr.Length then
                        onAddNew trimmedSearch
                        setSearchText ""
                        setHighlightedIndex 0
                | "Escape" -> onClose ()
                | _ -> ())
        ]
    ]

    let content = [
        if totalItems = 0 && not showAddContact then
            Html.p [
                prop.className "text-base-content/60 py-2 text-sm"
                prop.text (
                    if List.isEmpty allFriends && trimmedSearch = "" then "No friends available. Add friends first."
                    elif trimmedSearch = "" then "All friends already added."
                    else "No matches found."
                )
            ]
        else
            Html.div [
                prop.className "space-y-1"
                prop.children [
                    for i in 0 .. availableArr.Length - 1 do
                        let friend = availableArr.[i]
                        let isHighlighted = (i = highlightedIndex)
                        Html.div [
                            prop.className (
                                "flex items-center gap-3 p-2 rounded-lg cursor-pointer " +
                                (if isHighlighted then "bg-primary/20" else "hover:bg-base-200"))
                            prop.onClick (fun _ -> onAdd friend.Slug)
                            prop.children [
                                Daisy.avatar [
                                    prop.children [
                                        Html.div [
                                            prop.className "w-10 rounded-full bg-base-300"
                                            prop.children [
                                                match friend.ImageRef with
                                                | Some ref ->
                                                    Html.img [
                                                        prop.src $"/images/{ref}"
                                                        prop.alt friend.Name
                                                    ]
                                                | None ->
                                                    Html.div [
                                                        prop.className "flex items-center justify-center w-full h-full text-base-content/30"
                                                        prop.children [ Icons.friends () ]
                                                    ]
                                            ]
                                        ]
                                    ]
                                ]
                                Html.span [ prop.className "font-semibold"; prop.text friend.Name ]
                            ]
                        ]
                    if showAddContact then
                        let isHighlighted = (highlightedIndex = availableArr.Length)
                        Html.div [
                            prop.className (
                                "flex items-center gap-3 p-2 rounded-lg cursor-pointer " +
                                (if isHighlighted then "bg-primary/20" else "hover:bg-base-200"))
                            prop.onClick (fun _ ->
                                onAddNew trimmedSearch
                                setSearchText ""
                                setHighlightedIndex 0)
                            prop.children [
                                Html.div [
                                    prop.className "w-10 h-10 rounded-full bg-base-300 flex items-center justify-center text-base-content/40 text-lg"
                                    prop.text "+"
                                ]
                                Html.span [
                                    prop.className "font-semibold"
                                    prop.text $"Add contact \"{trimmedSearch}\""
                                ]
                            ]
                        ]
                ]
            ]
    ]

    ModalPanel.viewCustom title onClose headerExtra content []

/// Centered modal listing Steam candidates so the user can pick the matching
/// title. Triggered from the Maintenance menu (see kebab in hero).
let private ConnectSteamPicker (candidates: SteamSearchResult list, dispatch: Msg -> unit) =
    let content = [
        Html.div [
            prop.className "space-y-2"
            prop.children [
                for c in candidates do
                    Html.div [
                        prop.className "flex items-center gap-3 p-2 rounded-lg hover:bg-base-content/5 transition-colors"
                        prop.children [
                            match c.HeaderImageUrl with
                            | Some url ->
                                Html.img [
                                    prop.src url
                                    prop.alt c.Name
                                    prop.className "w-20 h-10 object-cover rounded flex-shrink-0 bg-base-300"
                                ]
                            | None ->
                                Html.div [
                                    prop.className "w-20 h-10 rounded flex-shrink-0 bg-base-300 flex items-center justify-center text-base-content/30"
                                    prop.children [ Icons.gamepad () ]
                                ]
                            Html.div [
                                prop.className "flex-1 min-w-0"
                                prop.children [
                                    Html.div [ prop.className "text-sm font-medium truncate"; prop.text c.Name ]
                                    Html.div [
                                        prop.className "text-xs text-base-content/50"
                                        prop.text (
                                            match c.ReleaseYear with
                                            | Some y -> sprintf "%d" y
                                            | None -> "Unknown year")
                                    ]
                                ]
                            ]
                            Html.button [
                                prop.className "btn btn-xs btn-primary"
                                prop.onClick (fun _ -> dispatch (Steam_candidate_chosen c.AppId))
                                prop.text "Choose"
                            ]
                        ]
                    ]
            ]
        ]
    ]
    ModalPanel.view "Choose the matching Steam title" (fun () -> dispatch Connect_steam_dismissed) content

/// Centered modal listing RAWG candidates for re-linking when the wrong RAWG
/// entry was picked at import time.
let private ConnectRawgPicker (candidates: RawgSearchResult list, dispatch: Msg -> unit) =
    let content = [
        Html.div [
            prop.className "space-y-2"
            prop.children [
                for c in candidates do
                    Html.div [
                        prop.className "flex items-center gap-3 p-2 rounded-lg hover:bg-base-content/5 transition-colors"
                        prop.children [
                            match c.BackgroundImage with
                            | Some url ->
                                Html.img [
                                    prop.src url
                                    prop.alt c.Name
                                    prop.className "w-20 h-10 object-cover rounded flex-shrink-0 bg-base-300"
                                ]
                            | None ->
                                Html.div [
                                    prop.className "w-20 h-10 rounded flex-shrink-0 bg-base-300 flex items-center justify-center text-base-content/30"
                                    prop.children [ Icons.gamepad () ]
                                ]
                            Html.div [
                                prop.className "flex-1 min-w-0"
                                prop.children [
                                    Html.div [ prop.className "text-sm font-medium truncate"; prop.text c.Name ]
                                    Html.div [
                                        prop.className "text-xs text-base-content/50"
                                        prop.text (
                                            match c.Year with
                                            | Some y -> sprintf "%d" y
                                            | None -> "Unknown year")
                                    ]
                                ]
                            ]
                            Html.button [
                                prop.className "btn btn-xs btn-primary"
                                prop.onClick (fun _ -> dispatch (Rawg_candidate_chosen c.RawgId))
                                prop.text "Choose"
                            ]
                        ]
                    ]
            ]
        ]
    ]
    ModalPanel.view "Choose the matching RAWG entry" (fun () -> dispatch Relink_rawg_dismissed) content

/// games-h4xqd: image src with a landscape fallback when the portrait art 404s.
let private similarCoverImg (alt: string) (primary: string option) (fallback: string option) (extraClass: string) =
    match primary |> Option.orElse fallback with
    | Some src ->
        Html.img [
            prop.src src
            prop.alt alt
            prop.className (DesignSystem.posterImage + extraClass)
            prop.custom ("loading", "lazy")
            prop.onLoad Mediatheca.Client.Components.PosterFit.onImageLoad
            prop.onError (fun (e: Browser.Types.Event) ->
                let img : Browser.Types.HTMLImageElement = unbox e.target
                match fallback with
                | Some fb when img.src <> fb -> img.src <- fb
                | _ -> ())
        ]
    | None ->
        Html.div [
            prop.className "flex items-center justify-center w-full h-full text-xs text-base-content/40 px-2 text-center"
            prop.text alt
        ]

let private similarCard (game: SimilarGame) (dispatch: Msg -> unit) =
    let vm = Mediatheca.Client.Pages.GameDetail.State.similarCardVm game
    let notOwned = vm.ShowNotInLibraryMarker
    let body = [
        Html.div [
            prop.className (DesignSystem.posterCard + " group relative cursor-pointer")
            prop.children [
                Html.div [
                    prop.className (DesignSystem.posterImageContainer + (if notOwned then " " + DesignSystem.posterFrameNotOwned else ""))
                    prop.children [
                        similarCoverImg vm.Title vm.Cover vm.FallbackCover (if notOwned then " " + DesignSystem.posterImageNotOwned else "")
                        match vm.Status with
                        | Some st ->
                            Html.div [
                                prop.className "absolute left-1.5 bottom-1.5 z-[2]"
                                prop.children [ DesignSystem.statusBadge (toLifecycleStatus st) ]
                            ]
                        | None -> ()
                        if vm.ShowNotInLibraryMarker then DesignSystem.notInLibraryMarker
                        Html.div [ prop.className DesignSystem.posterShine ]
                    ]
                ]
            ]
        ]
        Html.p [
            prop.className (if notOwned then DesignSystem.posterCaptionMuted else DesignSystem.posterCaption)
            prop.text vm.Title
        ]
    ]
    match vm.Href, vm.Slug, vm.ClickMsg with
    | Some href, Some slug, _ ->
        Html.a [
            prop.key (string vm.AppId)
            prop.className "flex-none w-32 block"
            prop.href href
            prop.onClick (fun e ->
                e.preventDefault()
                Feliz.Router.Router.navigate ("games", slug))
            prop.children body
        ]
    | _, _, msg ->
        Html.button [
            prop.key (string vm.AppId)
            prop.className "flex-none w-32 block text-left"
            match msg with
            | Some m -> prop.onClick (fun _ -> dispatch m)
            | None -> ()
            prop.children body
        ]

let private similarGamesSection (model: Model) (dispatch: Msg -> unit) =
    match Mediatheca.Client.Pages.GameDetail.State.similarSection model.ActiveTab model.SimilarGames with
    | Mediatheca.Client.Pages.GameDetail.State.SectionHidden -> Html.none
    | section ->
        Html.section [
            prop.children [
                sectionHeader "Similar games"
                Html.div [
                    prop.className "flex gap-4 overflow-x-auto p-1.5 pb-3 -m-1.5"
                    prop.children [
                        match section with
                        | Mediatheca.Client.Pages.GameDetail.State.SectionRail games ->
                            for g in games do similarCard g dispatch
                        | _ ->
                            for i in 1 .. 6 do
                                Html.div [
                                    prop.key (string i)
                                    prop.className "flex-none w-32"
                                    prop.children [
                                        Html.div [ prop.className (DesignSystem.posterImageContainer + " animate-pulse") ]
                                    ]
                                ]
                    ]
                ]
            ]
        ]

let private similarPreviewModal (preview: SimilarPreview) (dispatch: Msg -> unit) =
    let g = preview.Game
    let vm = Mediatheca.Client.Pages.GameDetail.State.similarPreviewVm g
    let close () = dispatch Close_similar_preview
    let content = [
        Html.div [
            prop.className "flex gap-4"
            prop.children [
                Html.div [
                    prop.className "flex-none w-32"
                    prop.children [
                        Html.div [
                            prop.className DesignSystem.posterImageContainer
                            prop.children [ similarCoverImg vm.Name vm.Cover vm.FallbackCover "" ]
                        ]
                    ]
                ]
                Html.div [
                    prop.className "flex-1 min-w-0 space-y-2"
                    prop.children [
                        match vm.YearText with
                        | Some y -> Html.p [ prop.className DesignSystem.dataText; prop.text y ]
                        | None -> ()
                        match vm.Description with
                        | Some d -> Html.p [ prop.className DesignSystem.secondaryText; prop.text d ]
                        | None -> ()
                        match vm.SteamUrl with
                        | Some steamUrl ->
                            Html.a [
                                prop.className "text-primary text-sm font-medium hover:underline"
                                prop.href steamUrl
                                prop.target vm.LinkTarget
                                prop.rel "noopener noreferrer"
                                prop.text "View on Steam"
                            ]
                        | None -> ()
                    ]
                ]
            ]
        ]
        match preview.Error with
        | Some err -> Daisy.alert [ alert.error; prop.className "mt-4 text-sm"; prop.text err ]
        | None -> ()
        match preview.Duplicate with
        | Some (existingSlug, existingName) ->
            DesignSystem.duplicatePrompt
                existingName
                (fun () -> Feliz.Router.Router.navigate ("games", existingSlug))
                (fun () -> dispatch (Add_similar_to_library true))
                close
        | None -> ()
    ]
    let footer =
        if preview.Duplicate.IsSome then []
        else [
            Daisy.button.button [
                button.ghost
                prop.onClick (fun _ -> close ())
                prop.text "Close"
            ]
            match vm.Action with
            | Mediatheca.Client.Pages.GameDetail.State.AddToLibrary ->
                Daisy.button.button [
                    button.primary
                    prop.disabled preview.IsAdding
                    prop.onClick (fun _ -> dispatch (Add_similar_to_library false))
                    prop.text (if preview.IsAdding then "Adding…" else "Add to library")
                ]
                if vm.ShowFindInRawg then
                    Daisy.button.button [
                        button.ghost
                        prop.disabled preview.IsAdding
                        prop.onClick (fun _ -> dispatch (Find_similar_in_rawg vm.Name))
                        prop.text "Find in RAWG"
                    ]
            | Mediatheca.Client.Pages.GameDetail.State.FindInRawg ->
                Daisy.button.button [
                    button.primary
                    prop.onClick (fun _ -> dispatch (Find_similar_in_rawg vm.Name))
                    prop.text "Find in RAWG"
                ]
        ]
    Mediatheca.Client.Components.ModalPanel.viewCustom vm.Name close [] content footer

let view (model: Model) (dispatch: Msg -> unit) (onBack: unit -> unit) =
    match model.IsLoading, model.Game with
    | true, _ ->
        Html.div [
            prop.className "flex justify-center py-12"
            prop.children [
                Daisy.loading [ loading.spinner; loading.lg ]
            ]
        ]
    | false, None ->
        PageContainer.view "Game Not Found" [
            Html.p [
                prop.className "text-base-content/70"
                prop.text "The game you're looking for doesn't exist."
            ]
            Html.a [
                prop.className "link link-primary mt-4 inline-block"
                prop.href (Router.format "")
                prop.onClick (fun e ->
                    e.preventDefault()
                    Router.navigate ""
                )
                prop.text "Back to Dashboard"
            ]
        ]
    | false, Some game ->
        Html.div [
            prop.children [
                // Hero Section
                Html.div [
                    prop.className "relative h-72 lg:h-[500px] w-full overflow-hidden group/hero"
                    prop.children [
                        // Backdrop image
                        Html.div [
                            prop.className "absolute inset-0"
                            prop.children [
                                match game.BackdropRef with
                                | Some ref ->
                                    Html.img [
                                        prop.src $"/images/{ref}?v={model.ImageVersion}"
                                        prop.alt game.Name
                                        prop.className "w-full h-full object-cover"
                                    ]
                                | None ->
                                    match game.CoverRef with
                                    | Some ref ->
                                        Html.img [
                                            prop.src $"/images/{ref}?v={model.ImageVersion}"
                                            prop.alt game.Name
                                            prop.className "w-full h-full object-cover blur-xl scale-125"
                                        ]
                                    | None -> ()
                                // Gradient overlay
                                Html.div [
                                    prop.className "absolute inset-0 bg-gradient-to-t from-base-300 via-base-300/40 to-base-300/80"
                                ]
                            ]
                        ]
                        // Back button
                        Html.div [
                            prop.className "absolute top-4 left-4 z-10"
                            prop.children [
                                Daisy.button.button [
                                    button.ghost
                                    button.sm
                                    prop.className "text-base-content bg-base-300/30"
                                    prop.onClick (fun _ -> onBack ())
                                    prop.text "\u2190 Back"
                                ]
                            ]
                        ]
                        // Top-right action buttons (hover-reveal)
                        Html.div [
                            prop.className "absolute top-4 right-4 z-10 opacity-0 group-hover/hero:opacity-100 transition-opacity flex items-center gap-2"
                            prop.children [
                                Daisy.button.button [
                                    button.ghost
                                    button.sm
                                    prop.className "text-base-content bg-base-300/30"
                                    prop.onClick (fun _ -> dispatch (Open_image_picker Backdrop_picker))
                                    prop.text "Change backdrop"
                                ]
                                let rawgBusy =
                                    match model.ConnectRawgState with
                                    | RawgSearching | RawgAttaching _ -> true
                                    | _ -> false
                                let steamBusy =
                                    match model.ConnectSteamState with
                                    | Searching | Attaching _ -> true
                                    | _ -> false
                                ActionMenu.heroViewSections [
                                    { Label = None
                                      Items =
                                        [ { Label = "Event Log"
                                            Icon = Some Icons.events
                                            OnClick = fun () -> dispatch Open_event_history
                                            IsDestructive = false } ] }
                                    { Label = Some "Maintenance"
                                      Items =
                                        [ { Label =
                                              if rawgBusy then "Searching RAWG…"
                                              else "Re-link RAWG"
                                            Icon = Some Icons.arrowPathSm
                                            OnClick =
                                              if rawgBusy then (fun () -> ())
                                              else (fun () -> dispatch Relink_rawg_requested)
                                            IsDestructive = false }
                                          { Label =
                                              if steamBusy then "Searching Steam…"
                                              elif game.SteamAppId.IsSome then "Re-link Steam"
                                              else "Connect with Steam"
                                            Icon = Some Icons.gamepad
                                            OnClick =
                                              if steamBusy then (fun () -> ())
                                              else (fun () -> dispatch Connect_steam_requested)
                                            IsDestructive = false }
                                          { Label = "Remove Game"
                                            Icon = Some Icons.trash
                                            OnClick = fun () -> dispatch Confirm_remove_game
                                            IsDestructive = true } ] }
                                ]
                            ]
                        ]
                        // Remove-game confirmation popover (anchored under the action menu)
                        if model.ConfirmingRemove then
                            Html.div [
                                prop.className "absolute top-16 right-4 z-[250] rating-dropdown p-4"
                                prop.style [ style.minWidth 260 ]
                                prop.children [
                                    Html.p [
                                        prop.className "text-sm font-semibold text-error mb-3"
                                        prop.text "Remove this game?"
                                    ]
                                    Html.div [
                                        prop.className "flex gap-2"
                                        prop.children [
                                            Daisy.button.button [
                                                button.error
                                                button.sm
                                                prop.className "flex-1"
                                                prop.onClick (fun _ -> dispatch Remove_game)
                                                prop.text "Yes, remove"
                                            ]
                                            Daisy.button.button [
                                                button.ghost
                                                button.sm
                                                prop.className "flex-1"
                                                prop.onClick (fun _ -> dispatch Cancel_remove_game)
                                                prop.text "Cancel"
                                            ]
                                        ]
                                    ]
                                ]
                            ]
                        // Hero content at bottom
                        Html.div [
                            prop.className "relative h-full flex items-end pb-6 lg:pb-8 px-4 lg:px-8"
                            prop.children [
                                Html.div [
                                    prop.className "flex gap-6 lg:gap-10 items-end w-full max-w-6xl mx-auto"
                                    prop.children [
                                        // Cover image (desktop)
                                        Html.div [
                                            prop.className "hidden lg:block w-52 h-80 flex-shrink-0 rounded-xl overflow-hidden shadow-2xl border border-base-content/10 cursor-pointer group/cover relative"
                                            prop.onClick (fun _ -> dispatch (Open_image_picker Cover_picker))
                                            prop.children [
                                                match game.CoverRef with
                                                | Some ref ->
                                                    Html.img [
                                                        prop.src $"/images/{ref}?v={model.ImageVersion}"
                                                        prop.alt game.Name
                                                        prop.className "w-full h-full object-cover"
                                                    ]
                                                | None ->
                                                    Html.div [
                                                        prop.className "flex items-center justify-center w-full h-full bg-base-200 text-base-content/30"
                                                        prop.children [ Icons.gamepad () ]
                                                    ]
                                                Html.div [
                                                    prop.className "absolute inset-0 bg-black/50 opacity-0 group-hover/cover:opacity-100 transition-opacity flex items-center justify-center"
                                                    prop.children [
                                                        Html.span [ prop.className "text-white text-sm font-semibold"; prop.text "Change cover" ]
                                                    ]
                                                ]
                                            ]
                                        ]
                                        // Cover image (mobile)
                                        Html.div [
                                            prop.className "lg:hidden w-28 h-44 flex-shrink-0 rounded-lg overflow-hidden shadow-xl border border-base-content/10 cursor-pointer group/cover relative"
                                            prop.onClick (fun _ -> dispatch (Open_image_picker Cover_picker))
                                            prop.children [
                                                match game.CoverRef with
                                                | Some ref ->
                                                    Html.img [
                                                        prop.src $"/images/{ref}?v={model.ImageVersion}"
                                                        prop.alt game.Name
                                                        prop.className "w-full h-full object-cover"
                                                    ]
                                                | None ->
                                                    Html.div [
                                                        prop.className "flex items-center justify-center w-full h-full bg-base-200 text-base-content/30"
                                                        prop.children [ Icons.gamepad () ]
                                                    ]
                                                Html.div [
                                                    prop.className "absolute inset-0 bg-black/50 opacity-0 group-hover/cover:opacity-100 transition-opacity flex items-center justify-center"
                                                    prop.children [
                                                        Html.span [ prop.className "text-white text-xs font-semibold"; prop.text "Change" ]
                                                    ]
                                                ]
                                            ]
                                        ]
                                        // Title & Meta
                                        Html.div [
                                            prop.className "flex-grow pb-2"
                                            prop.children [
                                                // Genre badges + Rating
                                                Html.div [
                                                    prop.className "flex flex-wrap items-center gap-3 mb-3"
                                                    prop.children [
                                                        for genre in game.Genres |> List.truncate 3 do
                                                            Html.span [
                                                                prop.className "bg-primary/80 px-3 py-1 rounded text-xs font-bold tracking-wider uppercase text-primary-content"
                                                                prop.text genre
                                                            ]
                                                        HeroStatus (game.Status, model.IsStatusOpen, dispatch)
                                                        HeroRating (game.RawgRating, game.PersonalRating, model.IsRatingOpen, dispatch)
                                                    ]
                                                ]
                                                // Play facet badges (games-j6wkr, ADR-0053) — up to 4,
                                                // from the already-merged GameDetail.PlayFacets — plus the
                                                // Steam Deck compatibility badge (games-b8xnw), cache-only,
                                                // no override.
                                                Html.div [
                                                    prop.className "mb-3 flex flex-wrap gap-1 items-center"
                                                    prop.children [
                                                        PlayFacetsDisplay.badgeRow game.PlayFacets
                                                        PlayFacetsDisplay.deckCompatBadge game.DeckCompat
                                                    ]
                                                ]
                                                // Title
                                                Html.h1 [
                                                    prop.className "text-3xl lg:text-5xl font-bold font-display tracking-tight mb-2"
                                                    prop.text game.Name
                                                ]
                                                // Year & Play time
                                                Html.div [
                                                    prop.className "flex items-center gap-3 text-base-content/60 mb-4"
                                                    prop.children [
                                                        Html.span [ prop.text (string game.Year) ]
                                                        // games-ev65k: unreleased treatment near the year —
                                                        // renders nothing for a released game.
                                                        PlayFacetsDisplay.releaseDateHero game.ReleaseDate
                                                        // games-p6vkz: prior (pre-tracking) playtime is a
                                                        // distinct, dateless fact — surfaced as a breakdown
                                                        // so the total stays honest about what Mediatheca
                                                        // actually observed. Single number when there's no
                                                        // prior playtime to break out.
                                                        if game.TotalPlayTimeMinutes > 0 then
                                                            Html.span [ prop.text "·" ]
                                                            Html.span [
                                                                prop.text (
                                                                    if game.PriorPlayTimeMinutes > 0 then
                                                                        let trackedMinutes = game.TotalPlayTimeMinutes - game.PriorPlayTimeMinutes
                                                                        $"{formatPlayTime game.PriorPlayTimeMinutes} before tracking + {formatPlayTime trackedMinutes} tracked"
                                                                    else
                                                                        formatPlayTime game.TotalPlayTimeMinutes
                                                                )
                                                            ]
                                                    ]
                                                ]
                                                // integration-q748k (ADR-0088 concept extended): the hero's
                                                // primary action, server-gated (`GameDetail.RommPlayUrl`) --
                                                // the client never assembles RomM URLs or knows the platform
                                                // rules, it only renders this when the server says the rom is
                                                // linked, configured, and playable in RomM's own web player.
                                                // Reuses `DesignSystem.heroCard`'s "▶ Watch" button tokens
                                                // verbatim (bg-gold + primary-content pill) rather than adding
                                                // a new composition, since this is the same "hero primary
                                                // action" shape, just an external `target="_blank"` link
                                                // instead of an in-app dispatch.
                                                match game.RommPlayUrl with
                                                | Some url ->
                                                    Html.a [
                                                        prop.href url
                                                        prop.target "_blank"
                                                        prop.rel "noopener noreferrer"
                                                        prop.className "inline-flex items-center gap-2 bg-gold text-primary-content rounded-full px-4 py-2 text-sm font-sans font-semibold w-fit"
                                                        prop.children [
                                                            Html.span [ prop.className "[&>svg]:w-4 [&>svg]:h-4"; prop.children [ Icons.play () ] ]
                                                            Html.span [ prop.text "Play" ]
                                                        ]
                                                    ]
                                                | None -> ()
                                            ]
                                        ]
                                    ]
                                ]
                            ]
                        ]
                    ]
                ]
                // Tab Bar + Content
                Html.div [
                    prop.className "max-w-6xl mx-auto px-4 lg:px-8 pt-4 lg:pt-6 pb-8 lg:pb-12"
                    prop.children [
                        // Tab bar
                        Html.div [
                            prop.className "flex gap-1 border-b border-base-content/10 mb-8"
                            prop.children [
                                for (tab, label) in [ (Overview, "Overview"); (Journal, "Notes") ] do
                                    Html.button [
                                        prop.className (
                                            "px-5 py-3 text-sm font-semibold transition-all cursor-pointer " +
                                            (if tab = model.ActiveTab then
                                                "text-primary border-b-2 border-primary"
                                             else
                                                "text-base-content/50 hover:text-base-content"))
                                        prop.onClick (fun _ -> dispatch (Set_tab tab))
                                        prop.text label
                                    ]
                            ]
                        ]
                        // Tab content: content column swaps per tab; the persistent
                        // card column (right) stays mounted across Overview/Journal
                        // (games-t69rb) so switching tabs never unmounts or moves it.
                        Html.div [
                            prop.className "grid grid-cols-1 lg:grid-cols-12 gap-8 lg:gap-10"
                            prop.children [
                                // Content Column
                                Html.div [
                                    prop.className "lg:col-span-8 space-y-10"
                                    prop.children [
                                        match model.ActiveTab with
                                        | Overview ->
                                            let visibleTrailers =
                                                model.Trailers
                                                |> List.filter (fun t -> not (Set.contains t.VideoUrl model.FailedTrailerUrls))
                                            let selectedTrailer =
                                                match model.PlayingTrailerUrl with
                                                | Some url ->
                                                    visibleTrailers |> List.tryFind (fun t -> t.VideoUrl = url)
                                                | None -> None
                                            React.fragment [
                                            // Trailers: video port on top, thumbnail strip below (only if >1 trailer)
                                            if not (List.isEmpty visibleTrailers) then
                                                Html.section [
                                                    prop.children [
                                                        sectionHeader "Trailers"
                                                        // Main video port
                                                        Html.div [
                                                            prop.className (
                                                                if List.length visibleTrailers > 1 then
                                                                    "relative w-full aspect-video rounded-xl overflow-hidden velvet-card mb-4"
                                                                else
                                                                    "relative w-full aspect-video rounded-xl overflow-hidden velvet-card")
                                                            prop.children [
                                                                match selectedTrailer with
                                                                | Some trailer ->
                                                                    Mediatheca.Client.Components.HlsVideo.view
                                                                        trailer.VideoUrl
                                                                        "absolute inset-0 w-full h-full object-contain bg-black"
                                                                        (trailer.ThumbnailUrl |> Option.defaultValue "")
                                                                        (fun () -> dispatch (Trailer_errored trailer.VideoUrl))
                                                                | None -> ()
                                                            ]
                                                        ]
                                                        // Thumbnail strip — only when there are multiple trailers
                                                        if List.length visibleTrailers > 1 then
                                                            Html.div [
                                                                prop.className "flex gap-3 overflow-x-auto p-1.5 pb-3 -m-1.5"
                                                                prop.children [
                                                                    for trailer in visibleTrailers do
                                                                        let isSelected =
                                                                            model.PlayingTrailerUrl = Some trailer.VideoUrl
                                                                        Html.button [
                                                                            prop.key trailer.VideoUrl
                                                                            prop.className (
                                                                                "relative flex-none w-40 aspect-video rounded-lg overflow-hidden cursor-pointer transition-all group/thumb "
                                                                                + (if isSelected then "ring-2 ring-primary ring-offset-2 ring-offset-base-300"
                                                                                   else "opacity-70 hover:opacity-100"))
                                                                            prop.title (trailer.Title |> Option.defaultValue "Trailer")
                                                                            prop.onClick (fun _ ->
                                                                                dispatch (Play_trailer_inline trailer.VideoUrl))
                                                                            prop.children [
                                                                                match trailer.ThumbnailUrl with
                                                                                | Some thumb ->
                                                                                    Html.img [
                                                                                        prop.className "absolute inset-0 w-full h-full object-cover"
                                                                                        prop.src thumb
                                                                                        prop.alt (trailer.Title |> Option.defaultValue "Trailer")
                                                                                        prop.custom ("loading", "lazy")
                                                                                    ]
                                                                                | None ->
                                                                                    Html.div [
                                                                                        prop.className "absolute inset-0 bg-base-300"
                                                                                    ]
                                                                                if not isSelected then
                                                                                    Html.div [
                                                                                        prop.className "absolute inset-0 bg-gradient-to-t from-black/60 to-black/10 group-hover/thumb:from-black/40"
                                                                                    ]
                                                                                    Html.div [
                                                                                        prop.className "absolute inset-0 flex items-center justify-center"
                                                                                        prop.children [
                                                                                            Html.span [
                                                                                                prop.className "w-9 h-9 rounded-full bg-white/85 group-hover/thumb:bg-white text-black flex items-center justify-center shadow [&>svg]:w-4 [&>svg]:h-4 [&>svg]:ml-0.5"
                                                                                                prop.children [ Icons.play () ]
                                                                                            ]
                                                                                        ]
                                                                                    ]
                                                                            ]
                                                                        ]
                                                                ]
                                                            ]
                                                    ]
                                                ]
                                            // Catalogs
                                            Html.div [
                                                prop.className "flex flex-wrap items-center gap-2"
                                                prop.children [
                                                    Html.button [
                                                        prop.className "w-9 h-9 rounded-full bg-base-100/50 border border-base-content/15 hover:bg-base-100/70 text-base-content/50 hover:text-base-content flex items-center justify-center transition-colors cursor-pointer"
                                                        prop.onClick (fun _ -> dispatch Open_catalog_picker)
                                                        prop.children [
                                                            Html.span [ prop.className "[&>svg]:w-5 [&>svg]:h-5"; prop.children [ Icons.catalog () ] ]
                                                        ]
                                                    ]
                                                    for cat in model.GameCatalogs do
                                                        Html.span [
                                                            prop.className "inline-flex items-center gap-1.5 bg-transparent border border-base-content/20 text-base-content/70 px-3 py-1.5 rounded-full text-sm font-semibold transition-colors hover:border-base-content/40 group/pill"
                                                            prop.children [
                                                                Html.a [
                                                                    prop.className "cursor-pointer hover:text-primary transition-colors"
                                                                    prop.href (Feliz.Router.Router.format ("catalogs", cat.Slug))
                                                                    prop.onClick (fun e ->
                                                                        e.preventDefault()
                                                                        Feliz.Router.Router.navigate ("catalogs", cat.Slug))
                                                                    prop.text cat.Name
                                                                ]
                                                                Html.button [
                                                                    prop.className "text-base-content/30 hover:text-error transition-colors cursor-pointer opacity-0 group-hover/pill:opacity-100"
                                                                    prop.onClick (fun e ->
                                                                        e.stopPropagation()
                                                                        dispatch (Remove_from_catalog (cat.Slug, cat.EntryId)))
                                                                    prop.text "\u00D7"
                                                                ]
                                                            ]
                                                        ]
                                                ]
                                            ]
                                            // Description (expandable)
                                            if not (System.String.IsNullOrWhiteSpace game.Description) || not (System.String.IsNullOrWhiteSpace game.ShortDescription) then
                                                Html.section [
                                                    prop.children [
                                                        sectionHeader "Description"
                                                        let hasShort = not (System.String.IsNullOrWhiteSpace game.ShortDescription)
                                                        let hasFull = not (System.String.IsNullOrWhiteSpace game.Description)
                                                        let showShort = hasShort && hasFull && not model.IsDescriptionExpanded
                                                        if showShort then
                                                            Html.div [
                                                                prop.children [
                                                                    Html.div [ prop.className "text-lg"; prop.children [ RichText.render game.ShortDescription ] ]
                                                                    Html.button [
                                                                        prop.className "text-primary text-sm font-medium mt-2 cursor-pointer hover:underline"
                                                                        prop.onClick (fun _ -> dispatch Toggle_description_expanded)
                                                                        prop.text "Read more\u2026"
                                                                    ]
                                                                ]
                                                            ]
                                                        elif hasFull then
                                                            Html.div [
                                                                prop.children [
                                                                    Html.div [ prop.className "text-lg"; prop.children [ RichText.render game.Description ] ]
                                                                    if hasShort then
                                                                        Html.button [
                                                                            prop.className "text-primary text-sm font-medium mt-2 cursor-pointer hover:underline"
                                                                            prop.onClick (fun _ -> dispatch Toggle_description_expanded)
                                                                            prop.text "Show less"
                                                                        ]
                                                                ]
                                                            ]
                                                        else
                                                            Html.div [ prop.className "text-lg"; prop.children [ RichText.render game.ShortDescription ] ]
                                                    ]
                                                ]
                                            similarGamesSection model dispatch
                                            ]
                                        | Journal ->
                                            // Notion-style block editor — self-contained
                                            // (loads and debounce-saves its own document)
                                            NotesEditor.view Game model.Slug
                                    ]
                                ]
                                // Right Column: Social & Activity — persistent across
                                // tabs (games-t69rb): mounted unconditionally so it
                                // neither unmounts nor moves when the tab changes.
                                Html.div [
                                    prop.className "lg:col-span-4 space-y-6"
                                    prop.children [
                                            // External Links
                                            panelCard [
                                                Html.h3 [ prop.className "text-lg font-bold mb-4"; prop.text "Links" ]
                                                Html.div [
                                                    prop.className "space-y-3"
                                                    prop.children [
                                                        match game.SteamAppId with
                                                        | Some appId ->
                                                            Html.a [
                                                                prop.className "flex items-center gap-3 p-2 rounded-lg hover:bg-base-content/5 transition-colors text-sm font-medium text-base-content/70 hover:text-primary"
                                                                prop.href $"https://store.steampowered.com/app/{appId}/"
                                                                prop.target "_blank"
                                                                prop.rel "noopener noreferrer"
                                                                prop.children [
                                                                    Icons.gamepad ()
                                                                    Html.span [ prop.text "Steam Store" ]
                                                                    Html.span [ prop.className "ml-auto text-base-content/30"; prop.children [ Icons.externalLink () ] ]
                                                                ]
                                                            ]
                                                        | None -> ()
                                                        match game.WebsiteUrl with
                                                        | Some url ->
                                                            Html.a [
                                                                prop.className "flex items-center gap-3 p-2 rounded-lg hover:bg-base-content/5 transition-colors text-sm font-medium text-base-content/70 hover:text-primary"
                                                                prop.href url
                                                                prop.target "_blank"
                                                                prop.rel "noopener noreferrer"
                                                                prop.children [
                                                                    Icons.globe ()
                                                                    Html.span [ prop.text "Official Website" ]
                                                                    Html.span [ prop.className "ml-auto text-base-content/30"; prop.children [ Icons.externalLink () ] ]
                                                                ]
                                                            ]
                                                        | None -> ()
                                                        Html.a [
                                                            prop.className "flex items-center gap-3 p-2 rounded-lg hover:bg-base-content/5 transition-colors text-sm font-medium text-base-content/70 hover:text-primary"
                                                            prop.href $"https://howlongtobeat.com/?q={System.Uri.EscapeDataString(game.Name)}"
                                                            prop.target "_blank"
                                                            prop.rel "noopener noreferrer"
                                                            prop.children [
                                                                Icons.hourglass ()
                                                                Html.span [ prop.text "HowLongToBeat" ]
                                                                Html.span [ prop.className "ml-auto text-base-content/30"; prop.children [ Icons.externalLink () ] ]
                                                            ]
                                                        ]
                                                    ]
                                                ]
                                            ]
                                            // Play Facets (games-j6wkr, ADR-0053): per-facet Auto/On/Off
                                            // segmented controls. Auto displays the Steam-derived cached
                                            // value (game.PlayFacets); the control's selected segment comes
                                            // from the raw override (game.PlayFacetsOverride). Each onChange
                                            // dispatches a single-facet Override_* message — State.fs applies
                                            // it via PlayFacetsOverride.withX, the ADR-0053 trap guard.
                                            panelCard [
                                                Html.h3 [ prop.className "text-lg font-bold mb-4"; prop.text "Play Facets" ]
                                                Html.div [
                                                    prop.className "space-y-1"
                                                    prop.children [
                                                        PlayFacetsDisplay.boolFacetControl "Solo" game.PlayFacets.Solo game.PlayFacetsOverride.Solo (fun v -> dispatch (Override_solo v))
                                                        PlayFacetsDisplay.boolFacetControl "Co-op (couch)" game.PlayFacets.CoopCouch game.PlayFacetsOverride.CoopCouch (fun v -> dispatch (Override_coop_couch v))
                                                        PlayFacetsDisplay.boolFacetControl "Co-op (online)" game.PlayFacets.CoopOnline game.PlayFacetsOverride.CoopOnline (fun v -> dispatch (Override_coop_online v))
                                                        PlayFacetsDisplay.boolFacetControl "Versus (couch)" game.PlayFacets.VersusCouch game.PlayFacetsOverride.VersusCouch (fun v -> dispatch (Override_versus_couch v))
                                                        PlayFacetsDisplay.boolFacetControl "Versus (online)" game.PlayFacets.VersusOnline game.PlayFacetsOverride.VersusOnline (fun v -> dispatch (Override_versus_online v))
                                                        PlayFacetsDisplay.boolFacetControl "Remote Play Together" game.PlayFacets.RemotePlayTogether game.PlayFacetsOverride.RemotePlayTogether (fun v -> dispatch (Override_remote_play_together v))
                                                        PlayFacetsDisplay.vrFacetControl "VR" game.PlayFacets.Vr game.PlayFacetsOverride.Vr (fun v -> dispatch (Override_vr v))
                                                    ]
                                                ]
                                            ]
                                            // HowLongToBeat
                                            panelCard [
                                                Html.div [
                                                    prop.className "flex items-center justify-between mb-4"
                                                    prop.children [
                                                        Html.h3 [
                                                            prop.className "text-lg font-bold flex items-center gap-2"
                                                            prop.children [
                                                                Icons.hourglass ()
                                                                Html.text "HowLongToBeat"
                                                            ]
                                                        ]
                                                        Html.button [
                                                            prop.className (
                                                                "btn btn-ghost btn-xs btn-circle text-base-content/50 hover:text-primary transition-colors"
                                                                + (if model.HltbFetching then " animate-spin" else "")
                                                            )
                                                            prop.disabled model.HltbFetching
                                                            prop.title "Refresh HowLongToBeat data"
                                                            prop.onClick (fun _ -> dispatch Fetch_hltb)
                                                            prop.children [ Icons.arrowPathSm () ]
                                                        ]
                                                    ]
                                                ]
                                                match game.HltbHours with
                                                | Some mainHours ->
                                                    let totalPlayHours = float game.TotalPlayTimeMinutes / 60.0
                                                    let mainPlusHours = game.HltbMainPlusHours
                                                    let completionistHours = game.HltbCompletionistHours
                                                    // Find the max value for scaling bars
                                                    let allValues =
                                                        [ yield mainHours
                                                          yield totalPlayHours
                                                          match mainPlusHours with Some h -> yield h | None -> ()
                                                          match completionistHours with Some h -> yield h | None -> () ]
                                                    let maxHours = allValues |> List.max |> max 1.0
                                                    let barPercent (h: float) = min 100.0 (h / maxHours * 100.0)
                                                    // Build list of bars: (label, hours, colorClass, valueColorClass)
                                                    let bars =
                                                        [ yield ("Main Story", mainHours, "bg-blue-500", "text-blue-400")
                                                          match mainPlusHours with Some h -> yield ("Main + Extra", h, "bg-blue-500", "text-blue-400") | None -> ()
                                                          match completionistHours with Some h -> yield ("Completionist", h, "bg-blue-500", "text-blue-400") | None -> ()
                                                          if totalPlayHours > 0.0 then yield ("Your Time", totalPlayHours, "bg-emerald-500", "text-emerald-400") ]
                                                        |> List.sortBy (fun (_, h, _, _) -> h)
                                                    Html.div [
                                                        prop.className "space-y-3"
                                                        prop.children [
                                                            for (label, hours, barColor, valueColor) in bars do
                                                                Html.div [
                                                                    prop.className "space-y-1"
                                                                    prop.children [
                                                                        Html.div [
                                                                            prop.className "flex justify-between text-xs text-base-content/60"
                                                                            prop.children [
                                                                                Html.span [ prop.text label ]
                                                                                Html.span [ prop.className $"font-semibold {valueColor}"; prop.text $"%.1f{hours}h" ]
                                                                            ]
                                                                        ]
                                                                        Html.div [
                                                                            prop.className "w-full bg-base-content/10 rounded-full h-2.5 overflow-hidden"
                                                                            prop.children [
                                                                                Html.div [
                                                                                    prop.className $"h-full rounded-full {barColor} transition-all duration-500"
                                                                                    prop.style [ style.width (length.percent (barPercent hours)) ]
                                                                                ]
                                                                            ]
                                                                        ]
                                                                    ]
                                                                ]
                                                        ]
                                                    ]
                                                | None ->
                                                    if model.HltbFetching then
                                                        Html.div [
                                                            prop.className "flex items-center gap-2"
                                                            prop.children [
                                                                Html.span [ prop.className "loading loading-spinner loading-sm text-primary" ]
                                                                Html.span [
                                                                    prop.className "text-sm text-base-content/60"
                                                                    prop.text "Fetching from HowLongToBeat..."
                                                                ]
                                                            ]
                                                        ]
                                                    elif model.HltbNoData then
                                                        Html.p [
                                                            prop.className "text-sm text-base-content/40 italic"
                                                            prop.text "No HLTB data available for this game"
                                                        ]
                                                    else
                                                        Html.p [
                                                            prop.className "text-sm text-base-content/40 italic"
                                                            prop.text "Click refresh to fetch from HowLongToBeat"
                                                        ]
                                            ]
                                            // Play History
                                            let editState = model.PlaySessionEditState
                                            let isCardVisible =
                                                not (List.isEmpty model.PlaySessions) || editState <> EditIdle
                                            if isCardVisible then
                                                let editingId =
                                                    match editState with
                                                    | Editing (originalDate, _) -> Some originalDate
                                                    | _ -> None
                                                let isSaving = editState = Saving
                                                let validateDraft (draft: PlaySessionDraft) =
                                                    if System.String.IsNullOrWhiteSpace(draft.Date) then false
                                                    else
                                                        match System.Int32.TryParse(draft.MinutesText) with
                                                        | true, m -> m > 0 && m <= 24 * 60
                                                        | _ -> false
                                                let renderDraftEditor (draft: PlaySessionDraft) =
                                                    let saveDisabled = isSaving || not (validateDraft draft)
                                                    Html.div [
                                                        prop.className "py-2 border-b border-base-content/5 last:border-0"
                                                        prop.children [
                                                            Html.div [
                                                                prop.className "flex items-center gap-2 flex-wrap"
                                                                prop.children [
                                                                    Html.input [
                                                                        prop.type' "date"
                                                                        prop.className "input input-xs bg-base-100/50"
                                                                        prop.value draft.Date
                                                                        prop.onChange (fun (v: string) -> dispatch (Session_draft_date_changed v))
                                                                    ]
                                                                    Html.input [
                                                                        prop.type' "number"
                                                                        prop.placeholder "min"
                                                                        prop.className "input input-xs bg-base-100/50 w-20"
                                                                        prop.value draft.MinutesText
                                                                        prop.min 1
                                                                        prop.max (24 * 60)
                                                                        prop.onChange (fun (v: string) -> dispatch (Session_draft_minutes_changed v))
                                                                    ]
                                                                    Daisy.button.button [
                                                                        button.primary
                                                                        button.xs
                                                                        prop.disabled saveDisabled
                                                                        prop.onClick (fun _ -> dispatch Session_draft_save)
                                                                        prop.text "Save"
                                                                    ]
                                                                    Daisy.button.button [
                                                                        button.ghost
                                                                        button.xs
                                                                        prop.disabled isSaving
                                                                        prop.onClick (fun _ -> dispatch Session_draft_cancel)
                                                                        prop.text "Cancel"
                                                                    ]
                                                                ]
                                                            ]
                                                            match editState with
                                                            | EditFailed err ->
                                                                Html.p [
                                                                    prop.className "text-xs text-error mt-1"
                                                                    prop.text err
                                                                ]
                                                            | _ -> ()
                                                        ]
                                                    ]
                                                panelCard [
                                                    Html.div [
                                                        prop.className "flex items-center justify-between mb-4"
                                                        prop.children [
                                                            Html.h3 [ prop.className "text-lg font-bold"; prop.text "Play History" ]
                                                            match editState with
                                                            | EditIdle | EditFailed _ ->
                                                                Html.button [
                                                                    prop.className "w-8 h-8 rounded-full bg-primary flex items-center justify-center text-primary-content hover:scale-110 transition-transform text-sm font-bold cursor-pointer"
                                                                    prop.title "Add play session"
                                                                    prop.onClick (fun _ -> dispatch Add_session_clicked)
                                                                    prop.text "+"
                                                                ]
                                                            | _ -> ()
                                                        ]
                                                    ]
                                                    Html.div [
                                                        prop.className "space-y-2"
                                                        prop.children [
                                                            // Inline editor for "Adding" appears at the top
                                                            match editState with
                                                            | Adding draft -> renderDraftEditor draft
                                                            | _ -> ()
                                                            for session in model.PlaySessions do
                                                                if Some session.Date = editingId then
                                                                    match editState with
                                                                    | Editing (_, draft) -> renderDraftEditor draft
                                                                    | _ -> ()
                                                                else
                                                                    Html.div [
                                                                        prop.key session.Date
                                                                        prop.className "flex items-center justify-between py-1.5 border-b border-base-content/5 last:border-0 group"
                                                                        prop.children [
                                                                            Html.div [
                                                                                prop.className "flex flex-col gap-1"
                                                                                prop.children [
                                                                                    Html.div [
                                                                                        prop.className "flex items-center gap-2"
                                                                                        prop.children [
                                                                                            Html.span [
                                                                                                prop.className "text-sm text-base-content/60"
                                                                                                prop.text session.Date
                                                                                            ]
                                                                                            if session.Source = Manual then
                                                                                                Html.span [
                                                                                                    prop.className "text-[10px] uppercase tracking-wider text-base-content/40 border border-base-content/15 rounded px-1.5 py-0.5"
                                                                                                    prop.text "manual"
                                                                                                ]
                                                                                        ]
                                                                                    ]
                                                                                    // games-zex36: friends attached to this session, plus an
                                                                                    // add picker — mirrors MovieDetail's watch-session friend pills.
                                                                                    Html.div [
                                                                                        prop.className "flex flex-wrap gap-1.5 items-center"
                                                                                        prop.children [
                                                                                            for fr in session.Friends do
                                                                                                FriendPill.view fr
                                                                                            Html.button [
                                                                                                prop.className "w-5 h-5 rounded-full bg-base-content/10 flex items-center justify-center text-[10px] text-base-content/40 hover:bg-primary/30 hover:text-primary transition-colors"
                                                                                                prop.title "Add friend to session"
                                                                                                prop.onClick (fun _ -> dispatch (Open_friend_picker (Session_friend_picker session.Date)))
                                                                                                prop.text "+"
                                                                                            ]
                                                                                        ]
                                                                                    ]
                                                                                ]
                                                                            ]
                                                                            Html.div [
                                                                                prop.className "flex items-center gap-2"
                                                                                prop.children [
                                                                                    Html.span [
                                                                                        prop.className "text-sm font-semibold text-primary"
                                                                                        prop.text (formatPlayTime session.MinutesPlayed)
                                                                                    ]
                                                                                    Html.div [
                                                                                        prop.className "flex items-center gap-1 opacity-0 group-hover:opacity-100 transition-opacity"
                                                                                        prop.children [
                                                                                            Html.button [
                                                                                                prop.className "p-1 rounded hover:bg-base-content/10 text-base-content/60 hover:text-base-content cursor-pointer"
                                                                                                prop.title "Edit session"
                                                                                                prop.onClick (fun _ -> dispatch (Edit_session_clicked session))
                                                                                                prop.children [ Icons.edit () ]
                                                                                            ]
                                                                                            Html.button [
                                                                                                prop.className "p-1 rounded hover:bg-error/15 text-base-content/60 hover:text-error cursor-pointer"
                                                                                                prop.title "Delete session"
                                                                                                prop.onClick (fun _ -> dispatch (Delete_session_requested session.Date))
                                                                                                prop.children [
                                                                                                    Svg.svg [
                                                                                                        svg.className "w-4 h-4"
                                                                                                        svg.fill "none"
                                                                                                        svg.viewBox (0, 0, 24, 24)
                                                                                                        svg.stroke "currentColor"
                                                                                                        svg.custom ("strokeWidth", 1.5)
                                                                                                        svg.children [
                                                                                                            Svg.path [
                                                                                                                svg.custom ("strokeLinecap", "round")
                                                                                                                svg.custom ("strokeLinejoin", "round")
                                                                                                                svg.d "m14.74 9-.346 9m-4.788 0L9.26 9m9.968-3.21c.342.052.682.107 1.022.166m-1.022-.165L18.16 19.673a2.25 2.25 0 0 1-2.244 2.077H8.084a2.25 2.25 0 0 1-2.244-2.077L4.772 5.79m14.456 0a48.108 48.108 0 0 0-3.478-.397m-12 .562c.34-.059.68-.114 1.022-.165m0 0a48.11 48.11 0 0 1 3.478-.397m7.5 0v-.916c0-1.18-.91-2.164-2.09-2.201a51.964 51.964 0 0 0-3.32 0c-1.18.037-2.09 1.022-2.09 2.201v.916m7.5 0a48.667 48.667 0 0 0-7.5 0"
                                                                                                            ]
                                                                                                        ]
                                                                                                    ]
                                                                                                ]
                                                                                            ]
                                                                                        ]
                                                                                    ]
                                                                                ]
                                                                            ]
                                                                        ]
                                                                    ]
                                                        ]
                                                    ]
                                                    // Inline error from EditFailed when not currently in a draft
                                                    match editState with
                                                    | EditFailed err when editingId.IsNone ->
                                                        Html.p [
                                                            prop.className "text-xs text-error mt-2"
                                                            prop.text err
                                                        ]
                                                    | _ -> ()
                                                ]

                                            // Delete confirmation modal (paper overlay)
                                            match model.PendingDelete with
                                            | Some pendingId ->
                                                let pendingSession =
                                                    model.PlaySessions
                                                    |> List.tryFind (fun s -> s.Date = pendingId)
                                                Html.div [
                                                    prop.className "fixed inset-0 z-[300] flex items-center justify-center p-4"
                                                    prop.onClick (fun _ -> dispatch Delete_session_cancelled)
                                                    prop.onKeyDown (fun e ->
                                                        if e.key = "Escape" then dispatch Delete_session_cancelled)
                                                    prop.children [
                                                        // Dim backdrop
                                                        Html.div [
                                                            prop.className "absolute inset-0 bg-base-300/40"
                                                        ]
                                                        // Paper overlay dialog
                                                        Html.div [
                                                            prop.className "relative rating-dropdown p-6 max-w-sm w-full"
                                                            prop.onClick (fun e -> e.stopPropagation())
                                                            prop.children [
                                                                Html.h3 [
                                                                    prop.className "text-lg font-bold text-error mb-2"
                                                                    prop.text "Delete this play session?"
                                                                ]
                                                                match pendingSession with
                                                                | Some s ->
                                                                    Html.p [
                                                                        prop.className "text-sm text-base-content/70 mb-4"
                                                                        prop.text $"{s.Date} · {formatPlayTime s.MinutesPlayed}"
                                                                    ]
                                                                | None -> ()
                                                                Html.div [
                                                                    prop.className "flex gap-2"
                                                                    prop.children [
                                                                        Daisy.button.button [
                                                                            button.error
                                                                            button.sm
                                                                            prop.className "flex-1"
                                                                            prop.onClick (fun _ -> dispatch Delete_session_confirmed)
                                                                            prop.text "Delete"
                                                                        ]
                                                                        Daisy.button.button [
                                                                            button.ghost
                                                                            button.sm
                                                                            prop.className "flex-1"
                                                                            prop.onClick (fun _ -> dispatch Delete_session_cancelled)
                                                                            prop.text "Cancel"
                                                                        ]
                                                                    ]
                                                                ]
                                                            ]
                                                        ]
                                                    ]
                                                ]
                                            | None -> ()

                                            // Friends (consolidated)
                                            let hasOwnership = game.IsOwnedByMe || not (List.isEmpty game.FamilyOwners)
                                            let hasRecommended = not (List.isEmpty game.RecommendedBy)
                                            let hasPending = not (List.isEmpty game.WantToPlayWith)
                                            let hasPlayedWith = not (List.isEmpty game.PlayedWith)
                                            let isEmpty = not hasOwnership && not hasRecommended && not hasPending && not hasPlayedWith
                                            Html.div [
                                                prop.className "relative"
                                                prop.children [
                                                    panelCard [
                                                        // Header
                                                        Html.div [
                                                            prop.className "flex items-center justify-between mb-4"
                                                            prop.children [
                                                                Html.h3 [ prop.className "text-lg font-bold"; prop.text "Friends" ]
                                                                Html.button [
                                                                    prop.className "w-8 h-8 rounded-full bg-primary flex items-center justify-center text-primary-content hover:scale-110 transition-transform text-sm font-bold cursor-pointer"
                                                                    prop.onClick (fun _ -> dispatch Toggle_friends_menu)
                                                                    prop.text "+"
                                                                ]
                                                            ]
                                                        ]
                                                        // Owned By sub-section
                                                        if hasOwnership then
                                                            Html.div [
                                                                prop.className "mb-4"
                                                                prop.children [
                                                                    Html.div [
                                                                        prop.className "flex items-baseline gap-2 mb-2"
                                                                        prop.children [
                                                                            Html.p [
                                                                                prop.className "text-xs font-bold text-base-content/40 uppercase tracking-wider"
                                                                                prop.text "Owned By"
                                                                            ]
                                                                            match game.SteamLibraryDate with
                                                                            | Some date ->
                                                                                Html.span [
                                                                                    prop.className "text-xs text-base-content/30"
                                                                                    prop.text $"since {date}"
                                                                                ]
                                                                            | None -> ()
                                                                        ]
                                                                    ]
                                                                    Html.div [
                                                                        prop.className "flex flex-wrap gap-2"
                                                                        prop.children [
                                                                            if game.IsOwnedByMe then
                                                                                Daisy.badge [ badge.lg; badge.primary; prop.className "font-semibold"; prop.text "Me" ]
                                                                            for fr in game.FamilyOwners do
                                                                                FriendPill.view fr
                                                                        ]
                                                                    ]
                                                                ]
                                                            ]
                                                        // Recommended By sub-section
                                                        if hasRecommended then
                                                            Html.div [
                                                                prop.className "mb-4"
                                                                prop.children [
                                                                    Html.p [
                                                                        prop.className "text-xs font-bold text-base-content/40 uppercase tracking-wider mb-2"
                                                                        prop.text "Recommended By"
                                                                    ]
                                                                    Html.div [
                                                                        prop.className "flex flex-wrap gap-2"
                                                                        prop.children [
                                                                            for fr in game.RecommendedBy do
                                                                                FriendPill.view fr
                                                                        ]
                                                                    ]
                                                                ]
                                                            ]
                                                        // Pending sub-section
                                                        if hasPending then
                                                            Html.div [
                                                                prop.className "mb-4"
                                                                prop.children [
                                                                    Html.p [
                                                                        prop.className "text-xs font-bold text-base-content/40 uppercase tracking-wider mb-2"
                                                                        prop.text "Pending"
                                                                    ]
                                                                    Html.div [
                                                                        prop.className "flex flex-wrap gap-2"
                                                                        prop.children [
                                                                            for fr in game.WantToPlayWith do
                                                                                FriendPill.view fr
                                                                        ]
                                                                    ]
                                                                ]
                                                            ]
                                                        // Played With sub-section
                                                        if hasPlayedWith then
                                                            Html.div [
                                                                prop.children [
                                                                    Html.p [
                                                                        prop.className "text-xs font-bold text-base-content/40 uppercase tracking-wider mb-2"
                                                                        prop.text "Played With"
                                                                    ]
                                                                    Html.div [
                                                                        prop.className "flex flex-wrap gap-2"
                                                                        prop.children [
                                                                            for fr in game.PlayedWith do
                                                                                FriendPill.view fr
                                                                        ]
                                                                    ]
                                                                ]
                                                            ]
                                                        // Empty state
                                                        if isEmpty then
                                                            Html.p [
                                                                prop.className "text-base-content/30 text-sm italic"
                                                                prop.text "No friend activity yet"
                                                            ]
                                                    ]
                                                    // Context menu dropdown
                                                    if model.IsFriendsMenuOpen then
                                                        Html.div [
                                                            prop.className "fixed inset-0 z-40"
                                                            prop.onClick (fun _ -> dispatch Close_friends_menu)
                                                        ]
                                                        Html.div [
                                                            prop.className "absolute top-12 right-6 z-50 rating-dropdown py-1 min-w-[200px]"
                                                            prop.children [
                                                                Html.button [
                                                                    prop.className "w-full flex items-center gap-3 px-3 py-2.5 text-sm text-left hover:bg-base-content/10 transition-colors cursor-pointer"
                                                                    prop.onClick (fun _ ->
                                                                        dispatch Close_friends_menu
                                                                        dispatch Toggle_ownership)
                                                                    prop.children [
                                                                        Html.span [
                                                                            prop.className "text-base-content/60"
                                                                            prop.text (if game.IsOwnedByMe then "Remove Ownership" else "Mark as Owned")
                                                                        ]
                                                                    ]
                                                                ]
                                                                Html.div [ prop.className "border-t border-base-content/10 my-1" ]
                                                                Html.button [
                                                                    prop.className "w-full flex items-center gap-3 px-3 py-2.5 text-sm text-left hover:bg-base-content/10 transition-colors cursor-pointer"
                                                                    prop.onClick (fun _ ->
                                                                        dispatch Close_friends_menu
                                                                        dispatch (Open_friend_picker Recommend_picker))
                                                                    prop.children [
                                                                        Html.span [ prop.className "text-base-content/60"; prop.text "Recommended By" ]
                                                                    ]
                                                                ]
                                                                Html.button [
                                                                    prop.className "w-full flex items-center gap-3 px-3 py-2.5 text-sm text-left hover:bg-base-content/10 transition-colors cursor-pointer"
                                                                    prop.onClick (fun _ ->
                                                                        dispatch Close_friends_menu
                                                                        dispatch (Open_friend_picker Play_with_picker))
                                                                    prop.children [
                                                                        Html.span [ prop.className "text-base-content/60"; prop.text "Pending" ]
                                                                    ]
                                                                ]
                                                                Html.button [
                                                                    prop.className "w-full flex items-center gap-3 px-3 py-2.5 text-sm text-left hover:bg-base-content/10 transition-colors cursor-pointer"
                                                                    prop.onClick (fun _ ->
                                                                        dispatch Close_friends_menu
                                                                        dispatch (Open_friend_picker Played_with_picker))
                                                                    prop.children [
                                                                        Html.span [ prop.className "text-base-content/60"; prop.text "Played With" ]
                                                                    ]
                                                                ]
                                                            ]
                                                        ]
                                                ]
                                            ]
                                            // games-v4nqe: the "Play Modes" panel card is deleted
                                            // \u2014 ADR-0053 supersedes it with play facets; no
                                            // replacement badge/control is built here (games-j6wkr's
                                            // scope). No play-mode/facet information shows on this
                                            // page for the duration between this task and that one.
                                            // Error display — games-hm3sf: suppressed while the image
                                            // picker is open, since a Select_image/Upload_image_file
                                            // failure now shows inline inside that modal instead.
                                            match model.Error with
                                            | Some err when model.ShowImagePicker.IsNone ->
                                                Daisy.alert [
                                                    alert.error
                                                    prop.text err
                                                ]
                                            | Some _ | None -> ()
                                    ]
                                ]
                            ]
                        ]
                    ]
                ]
                // Friend picker modals
                match model.ShowFriendPicker with
                | Some Recommend_picker ->
                    FriendManager
                        "Recommended By"
                        model.AllFriends
                        game.RecommendedBy
                        (fun slug -> dispatch (Recommend_friend slug))
                        (fun slug -> dispatch (Remove_recommendation slug))
                        (fun name -> dispatch (Add_friend_and_recommend name))
                        (fun () -> dispatch Close_friend_picker)
                | Some Play_with_picker ->
                    FriendManager
                        "Pending"
                        model.AllFriends
                        game.WantToPlayWith
                        (fun slug -> dispatch (Want_to_play_with slug))
                        (fun slug -> dispatch (Remove_want_to_play_with slug))
                        (fun name -> dispatch (Add_friend_and_play_with name))
                        (fun () -> dispatch Close_friend_picker)
                | Some Played_with_picker ->
                    FriendManager
                        "Played With"
                        model.AllFriends
                        game.PlayedWith
                        (fun slug -> dispatch (Add_played_with slug))
                        (fun slug -> dispatch (Remove_played_with slug))
                        (fun name -> dispatch (Add_friend_and_played_with name))
                        (fun () -> dispatch Close_friend_picker)
                | Some (Session_friend_picker day) ->
                    let sessionFriends =
                        model.PlaySessions
                        |> List.tryFind (fun s -> s.Date = day)
                        |> Option.map (fun s -> s.Friends)
                        |> Option.defaultValue []
                    FriendManager
                        "Played With (this session)"
                        model.AllFriends
                        sessionFriends
                        (fun slug -> dispatch (Add_friend_to_session (day, slug)))
                        (fun slug -> dispatch (Remove_friend_from_session (day, slug)))
                        (fun name -> dispatch (Add_new_friend_to_session (day, name)))
                        (fun () -> dispatch Close_friend_picker)
                | None -> ()
                // Catalog picker modal
                if model.ShowCatalogPicker then
                    CatalogManager.CatalogManager
                        model.AllCatalogs
                        model.GameCatalogs
                        "Game"
                        (fun slug -> dispatch (Add_to_catalog slug))
                        (fun slug entryId -> dispatch (Remove_from_catalog (slug, entryId)))
                        (fun name -> dispatch (Create_catalog_and_add name))
                        (fun () -> dispatch Close_catalog_picker)
                // games-v4nqe: play mode picker modal deleted alongside PlayModePicker.
                // Image picker modal
                match model.ShowImagePicker with
                | Some pickerKind ->
                    let title = match pickerKind with Cover_picker -> "Choose Cover Image" | Backdrop_picker -> "Choose Backdrop Image"
                    let isCoverPicker = match pickerKind with Cover_picker -> true | Backdrop_picker -> false
                    // games-hm3sf: manual entry points, alongside the candidate grid below —
                    // never replacing it. Both converge server-side on Select_image /
                    // Upload_image_file -> the shared Image_selected handling.
                    let uploadInputId = "game-image-upload-input"
                    let trimmedUrl = model.ImageUrlText.Trim()
                    let manualControls =
                        Html.div [
                            prop.className "flex flex-col gap-3 mb-4"
                            prop.children [
                                Html.div [
                                    prop.className "flex items-center gap-3"
                                    prop.children [
                                        Html.label [
                                            prop.htmlFor uploadInputId
                                            prop.className ("btn btn-outline btn-sm" + (if model.IsSelectingImage then " btn-disabled" else ""))
                                            prop.text "Upload image"
                                        ]
                                        Html.input [
                                            prop.id uploadInputId
                                            prop.type' "file"
                                            prop.accept "image/*"
                                            prop.className "hidden"
                                            prop.disabled model.IsSelectingImage
                                            prop.onChange (fun (e: Browser.Types.Event) ->
                                                let input: Browser.Types.HTMLInputElement = unbox e.target
                                                let files = input.files
                                                if files.length > 0 then
                                                    let file = files.[0]
                                                    readFileAsBytes file (fun (bytes, filename) ->
                                                        dispatch (Upload_image_file (bytes, filename)))
                                                    input.value <- "")
                                        ]
                                        Html.span [ prop.className "text-xs text-base-content/40"; prop.text "or" ]
                                    ]
                                ]
                                Html.div [
                                    prop.className "flex items-center gap-2"
                                    prop.children [
                                        Daisy.input [
                                            prop.className "flex-1"
                                            prop.type' "text"
                                            prop.placeholder "Paste an image URL..."
                                            prop.value model.ImageUrlText
                                            prop.disabled model.IsSelectingImage
                                            prop.onChange (Image_url_changed >> dispatch)
                                            prop.onKeyDown (fun e ->
                                                if e.key = "Enter" && trimmedUrl <> "" then
                                                    dispatch (Select_image trimmedUrl))
                                        ]
                                        Daisy.button.button [
                                            button.outline
                                            button.sm
                                            prop.disabled (model.IsSelectingImage || trimmedUrl = "")
                                            prop.onClick (fun _ -> dispatch (Select_image trimmedUrl))
                                            prop.text "Use this image"
                                        ]
                                    ]
                                ]
                                match model.Error with
                                | Some err ->
                                    Daisy.alert [
                                        alert.error
                                        prop.className "text-sm py-2"
                                        prop.text err
                                    ]
                                | None -> ()
                            ]
                        ]
                    let filtered =
                        if isCoverPicker then
                            model.ImageCandidates
                            |> List.filter (fun c -> not c.IsCurrent || c.IsCover)
                            |> List.sortByDescending (fun c -> c.IsCurrent, c.IsCover)
                        else
                            model.ImageCandidates
                            |> List.filter (fun c -> not c.IsCover)
                            |> List.sortByDescending (fun c -> c.IsCurrent)
                    let content = [
                        if model.IsSelectingImage then
                            Html.div [
                                prop.className "flex flex-col items-center justify-center py-12 gap-3"
                                prop.children [
                                    Daisy.loading [ loading.spinner; loading.lg ]
                                    Html.p [ prop.className "text-base-content/60"; prop.text "Downloading image..." ]
                                ]
                            ]
                        elif model.IsLoadingImages then
                            Html.div [
                                prop.className "flex justify-center py-12"
                                prop.children [ Daisy.loading [ loading.spinner; loading.lg ] ]
                            ]
                        elif List.isEmpty model.ImageCandidates then
                            Html.p [
                                prop.className "text-base-content/60 py-8 text-center"
                                prop.text "No image sources available. Add a Steam App ID or RAWG ID to this game first."
                            ]
                        elif List.isEmpty filtered then
                            Html.p [
                                prop.className "text-base-content/60 py-8 text-center"
                                prop.text "No matching images found."
                            ]
                        else
                            Html.div [
                                prop.className $"grid grid-cols-2 sm:grid-cols-3 gap-3"
                                prop.children [
                                    for candidate in filtered do
                                        let imgUrl =
                                            if candidate.IsCurrent then $"{candidate.Url}?v={model.ImageVersion}"
                                            else candidate.Url
                                        Html.button [
                                            prop.className (
                                                if candidate.IsCurrent then
                                                    "group/thumb rounded-lg overflow-hidden border-2 border-primary ring-1 ring-primary/30 bg-base-200 cursor-default opacity-80"
                                                else
                                                    "group/thumb rounded-lg overflow-hidden border border-base-content/10 hover:border-primary/50 transition-colors cursor-pointer bg-base-200"
                                            )
                                            if not candidate.IsCurrent then
                                                prop.onClick (fun _ -> dispatch (Select_image candidate.Url))
                                            prop.children [
                                                Html.div [
                                                    prop.className (
                                                        "relative " + (if isCoverPicker then "aspect-[2/3]" else "aspect-video")
                                                    )
                                                    prop.children [
                                                        Html.img [
                                                            prop.src imgUrl
                                                            prop.alt candidate.Label
                                                            prop.className "w-full h-full object-cover"
                                                        ]
                                                        if candidate.IsCurrent then
                                                            Html.span [
                                                                prop.className "absolute top-1.5 left-1.5 px-1.5 py-0.5 text-[10px] font-bold uppercase tracking-wider bg-primary text-primary-content rounded"
                                                                prop.text "Current"
                                                            ]
                                                    ]
                                                ]
                                                Html.div [
                                                    prop.className "p-2"
                                                    prop.children [
                                                        Html.p [ prop.className "text-xs font-medium truncate"; prop.text candidate.Label ]
                                                        Html.p [ prop.className "text-xs text-base-content/50"; prop.text candidate.Source ]
                                                    ]
                                                ]
                                            ]
                                        ]
                                ]
                            ]
                    ]
                    ModalPanel.viewCustom title (fun () -> dispatch Close_image_picker) [ manualControls ] content []
                | None -> ()
                match model.SimilarPreview with
                | Some preview -> similarPreviewModal preview dispatch
                | None -> ()
                // Event History Modal
                if model.ShowEventHistory then
                    EventHistoryModal.view $"Game-{model.Slug}" (fun () -> dispatch Close_event_history)
                // Connect-with-Steam candidate picker — rendered at view root
                // so its rating-dropdown stacks above the Links panel card.
                match model.ConnectSteamState with
                | ShowingCandidates candidates ->
                    ConnectSteamPicker (candidates, dispatch)
                | _ -> ()
                match model.ConnectRawgState with
                | RawgShowingCandidates candidates ->
                    ConnectRawgPicker (candidates, dispatch)
                | _ -> ()
                // Toast for Steam/RAWG re-link errors (the inline error display
                // in the Links section was removed when the buttons moved to
                // the Maintenance menu, so surface failures here instead).
                let maintenanceError =
                    match model.ConnectSteamState, model.ConnectRawgState with
                    | Failed err, _ -> Some ("Steam", err, fun () -> dispatch Connect_steam_dismissed)
                    | _, RawgFailed err -> Some ("RAWG", err, fun () -> dispatch Relink_rawg_dismissed)
                    | _ -> None
                match maintenanceError with
                | Some (source, err, dismiss) ->
                    Html.div [
                        prop.className "fixed bottom-6 right-6 z-[300] rating-dropdown p-4 max-w-sm"
                        prop.children [
                            Html.div [
                                prop.className "flex items-start gap-3"
                                prop.children [
                                    Html.div [
                                        prop.className "flex-1"
                                        prop.children [
                                            Html.div [
                                                prop.className "text-xs uppercase tracking-wider text-error/80 font-semibold mb-1"
                                                prop.text (sprintf "%s re-link failed" source)
                                            ]
                                            Html.div [
                                                prop.className "text-sm text-base-content/80"
                                                prop.text err
                                            ]
                                        ]
                                    ]
                                    Html.button [
                                        prop.className "text-base-content/50 hover:text-base-content text-sm"
                                        prop.onClick (fun _ -> dismiss ())
                                        prop.text "Dismiss"
                                    ]
                                ]
                            ]
                        ]
                    ]
                | None -> ()
            ]
        ]
