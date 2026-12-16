/// games-h4xqd: MVU coverage for the Similar games rail on the game detail
/// page -- list loaded, preview opened/closed, add succeeded/failed/duplicate,
/// slug changed, and the section-visibility rule.
module Mediatheca.Client.Pages.GameDetail.SimilarGamesTests

open Elmish
open Fable.Core.JsInterop
open Fable.Mocha
open Mediatheca.Shared
open Mediatheca.Client.Pages.GameDetail.Types
open Mediatheca.Client.Pages.GameDetail.State

let private runCmd (cmd: Cmd<Msg>) : Async<Msg list> = async {
    let dispatched = ResizeArray<Msg>()
    for effect in cmd do
        effect dispatched.Add
    do! Async.Sleep 50
    return List.ofSeq dispatched
}

let private game (appId: int) (inLibrary: bool) : SimilarGame =
    { Source = SteamStore
      SteamAppId = Some appId
      IgdbId = None
      Name = sprintf "Game %d" appId
      ShortDescription = Some "desc"
      ReleaseYear = Some 2020
      CoverUrl = None
      FallbackCoverUrl = None
      InLibrary =
        if inLibrary then
            Some { Slug = sprintf "lib-%d" appId; Name = "Lib"; CoverRef = None; Status = GameStatus.InFocus }
        else None }

let private noApi : IMediathecaApi = createObj [] |> unbox

let private loadedModel () =
    let m, _ = init "hades-2018"
    let (m: Model), _ = update noApi (Similar_loaded ("hades-2018", [ game 1 true; game 2 false; game 3 false ])) m
    m

let private previewOf (m: Model) = m.SimilarPreview |> Option.get

let similarGamesTests =
    testList "games-h4xqd: GameDetail Similar games rail" [

        testCase "a fresh page starts in the loading state with no preview" <| fun () ->
            let m, _ = init "hades-2018"
            Expect.equal m.SimilarGames SimilarLoading "loading"
            Expect.isNone m.SimilarPreview "no preview"

        testCaseAsync "Load_game requests getSimilarGames for the new slug and resets list and preview" <| async {
            let requested = ResizeArray<string>()
            let api : IMediathecaApi =
                createObj [
                    "getSimilarGames" ==> (fun (slug: string) -> requested.Add slug; async { return [ game 9 false ] })
                    "getGameDetail" ==> (fun (_: string) -> async { return None })
                    "getFriends" ==> (fun () -> async { return [] })
                    "getCatalogs" ==> (fun () -> async { return [] })
                    "getCatalogsForGame" ==> (fun (_: string) -> async { return [] })
                    "getGamePlaySessions" ==> (fun (_: string) -> async { return [] })
                ] |> unbox
            let old = { loadedModel () with SimilarPreview = Some { Game = game 2 false; IsAdding = false; Duplicate = None; Error = None } }
            let m, cmd = update api (Load_game "celeste-2018") old
            Expect.equal m.SimilarGames SimilarLoading "previous list discarded"
            Expect.isNone m.SimilarPreview "previous preview discarded"
            let! dispatched = runCmd cmd
            Expect.equal (List.ofSeq requested) [ "celeste-2018" ] "requested for the new slug"
            let loaded = dispatched |> List.exists (function Similar_loaded ("celeste-2018", [ g ]) -> g.SteamAppId = Some 9 | _ -> false)
            Expect.isTrue loaded "Similar_loaded carries the slug it was requested for"
        }

        testCase "Similar_loaded for the current slug stores the list in order" <| fun () ->
            match (loadedModel ()).SimilarGames with
            | SimilarLoaded gs -> Expect.equal (gs |> List.map (fun g -> g.SteamAppId)) [ Some 1; Some 2; Some 3 ] "order kept"
            | SimilarLoading -> failtest "expected loaded"

        testCase "Similar_loaded for a previous game's slug is ignored" <| fun () ->
            let m, _ = init "hades-2018"
            let m2, _ = update noApi (Similar_loaded ("other-game", [ game 1 false ])) m
            Expect.equal m2.SimilarGames SimilarLoading "stale response ignored"

        testCase "section: Overview + non-empty list shows the rail, in order" <| fun () ->
            match similarSection Overview (loadedModel ()).SimilarGames with
            | SectionRail gs -> Expect.equal (List.length gs) 3 "one card per entry"
            | _ -> failtest "expected rail"

        testCase "section: Notes tab never shows it" <| fun () ->
            Expect.equal (similarSection Journal (loadedModel ()).SimilarGames) SectionHidden "hidden on Notes"
            Expect.equal (similarSection Journal SimilarLoading) SectionHidden "hidden while loading on Notes"

        testCase "section: an empty list hides header and rail entirely" <| fun () ->
            Expect.equal (similarSection Overview (SimilarLoaded [])) SectionHidden "hidden"

        testCase "section: loading shows a placeholder, not hidden" <| fun () ->
            Expect.equal (similarSection Overview SimilarLoading) SectionPlaceholder "placeholder"

        testCase "Open_similar_preview opens the preview for a not-owned entry" <| fun () ->
            let m, _ = update noApi (Open_similar_preview 2) (loadedModel ())
            Expect.equal (previewOf m).Game.SteamAppId (Some 2) "preview for appId 2"

        testCase "Open_similar_preview ignores an in-library entry" <| fun () ->
            let m, _ = update noApi (Open_similar_preview 1) (loadedModel ())
            Expect.isNone m.SimilarPreview "in-library cards navigate, never preview"

        testCase "Close_similar_preview closes it" <| fun () ->
            let opened, _ = update noApi (Open_similar_preview 2) (loadedModel ())
            let m, _ = update noApi Close_similar_preview opened
            Expect.isNone m.SimilarPreview "closed"

        testCaseAsync "Add_similar_to_library calls addGameFromSteam with appId, name, year and no skip" <| async {
            let mutable captured : AddGameFromSteamRequest option = None
            let api : IMediathecaApi =
                createObj [
                    "addGameFromSteam" ==> (fun (r: AddGameFromSteamRequest) ->
                        captured <- Some r
                        async { return Ok (AddGameOutcome.Created "game-2-2020") })
                ] |> unbox
            let opened, _ = update api (Open_similar_preview 2) (loadedModel ())
            let m, cmd = update api (Add_similar_to_library false) opened
            Expect.isTrue (previewOf m).IsAdding "adding in flight"
            let! dispatched = runCmd cmd
            let r = captured.Value
            Expect.equal r.AppId 2 "appId"
            Expect.equal r.Name "Game 2" "name"
            Expect.equal r.Year (Some 2020) "year"
            Expect.isFalse r.SkipDuplicateCheck "first attempt checks duplicates"
            Expect.isTrue (dispatched |> List.exists (function Similar_add_completed (2, Ok (AddGameOutcome.Created "game-2-2020")) -> true | _ -> false)) "completion dispatched"
        }

        testCase "add success closes the overlay and renders the card as a Backlog library game" <| fun () ->
            let opened, _ = update noApi (Open_similar_preview 2) (loadedModel ())
            let m, _ = update noApi (Similar_add_completed (2, Ok (AddGameOutcome.Created "game-2-2020"))) opened
            Expect.isNone m.SimilarPreview "overlay closed"
            Expect.equal m.Slug "hades-2018" "route/slug unchanged"
            match m.SimilarGames with
            | SimilarLoaded gs ->
                let g = gs |> List.find (fun g -> g.SteamAppId = Some 2)
                match g.InLibrary with
                | Some lib ->
                    Expect.equal lib.Slug "game-2-2020" "links to the new game"
                    Expect.equal lib.Status GameStatus.Backlog "Backlog"
                | None -> failtest "expected in library"
                let other = gs |> List.find (fun g -> g.SteamAppId = Some 3)
                Expect.isNone other.InLibrary "other cards unchanged"
            | SimilarLoading -> failtest "expected loaded"

        testCase "Duplicate_found keeps the overlay open with the existing entry for the prompt" <| fun () ->
            let opened, _ = update noApi (Open_similar_preview 2) (loadedModel ())
            let m, _ = update noApi (Similar_add_completed (2, Ok (AddGameOutcome.Duplicate_found ("dup-slug", "Dup")))) opened
            Expect.equal (previewOf m).Duplicate (Some ("dup-slug", "Dup")) "prompt data"
            Expect.isFalse (previewOf m).IsAdding "not adding"

        testCaseAsync "force add after a duplicate resubmits with SkipDuplicateCheck = true" <| async {
            let mutable captured : AddGameFromSteamRequest option = None
            let api : IMediathecaApi =
                createObj [
                    "addGameFromSteam" ==> (fun (r: AddGameFromSteamRequest) ->
                        captured <- Some r
                        async { return Ok (AddGameOutcome.Created "x") })
                ] |> unbox
            let opened, _ = update api (Open_similar_preview 2) (loadedModel ())
            let dup, _ = update api (Similar_add_completed (2, Ok (AddGameOutcome.Duplicate_found ("d", "D")))) opened
            let m, cmd = update api (Add_similar_to_library true) dup
            let! _ = runCmd cmd
            Expect.isTrue captured.Value.SkipDuplicateCheck "skip flag set"
            Expect.isNone (previewOf m).Duplicate "prompt cleared while adding"
        }

        testCase "add failure shows an error in the overlay and leaves the card unchanged" <| fun () ->
            let opened, _ = update noApi (Open_similar_preview 2) (loadedModel ())
            let m, _ = update noApi (Similar_add_completed (2, Error "boom")) opened
            Expect.equal (previewOf m).Error (Some "boom") "error shown"
            Expect.isFalse (previewOf m).IsAdding "can retry"
            match m.SimilarGames with
            | SimilarLoaded gs ->
                Expect.isNone (gs |> List.find (fun g -> g.SteamAppId = Some 2)).InLibrary "card unchanged"
            | SimilarLoading -> failtest "expected loaded"

        testCase "card vm: in-library entry shows the library cover, status badge and links to /games/{slug}" <| fun () ->
            let g = { game 1 true with InLibrary = Some { Slug = "lib-1"; Name = "Lib"; CoverRef = Some "abc.jpg"; Status = GameStatus.Retired }
                                       CoverUrl = Some "https://steam/cover.jpg" }
            let vm = similarCardVm g
            Expect.equal vm.Cover (Some "/images/abc.jpg") "library cover, not the Steam one"
            Expect.equal vm.Status (Some GameStatus.Retired) "status badge status"
            Expect.equal vm.Href (Some "/games/lib-1") "href"
            Expect.equal vm.Title "Lib" "library name"
            Expect.isFalse vm.ShowNotInLibraryMarker "no marker"
            Expect.isNone vm.ClickMsg "navigates via href, no preview"

        testCase "card vm: in-library entry without a library cover falls back to the Steam cover" <| fun () ->
            let g = { game 1 true with CoverUrl = Some "https://steam/cover.jpg" }
            Expect.equal (similarCardVm g).Cover (Some "https://steam/cover.jpg") "steam cover"

        testCase "card vm: not-owned entry carries the marker, Steam cover, no badge/href, and opens the preview" <| fun () ->
            let g = { game 2 false with CoverUrl = Some "https://steam/c2.jpg"; FallbackCoverUrl = Some "https://steam/l2.jpg" }
            let vm = similarCardVm g
            Expect.isTrue vm.ShowNotInLibraryMarker "marker"
            Expect.equal vm.Cover (Some "https://steam/c2.jpg") "steam cover"
            Expect.equal vm.FallbackCover (Some "https://steam/l2.jpg") "landscape fallback"
            Expect.isNone vm.Status "no badge"
            Expect.isNone vm.Href "no link"
            Expect.equal vm.ClickMsg (Some (Open_similar_preview 2)) "click opens preview"

        testCase "preview vm: name, year, description, Steam URL, new tab" <| fun () ->
            let vm = similarPreviewVm { game 2 false with Name = "Hollow"; ReleaseYear = Some 2017; ShortDescription = Some "Bugs."; CoverUrl = Some "c.jpg"; FallbackCoverUrl = Some "l.jpg" }
            Expect.equal vm.Name "Hollow" "name"
            Expect.equal vm.Cover (Some "c.jpg") "cover"
            Expect.equal vm.FallbackCover (Some "l.jpg") "fallback cover"
            Expect.equal vm.YearText (Some "2017") "year"
            Expect.equal vm.Description (Some "Bugs.") "description"
            Expect.equal vm.SteamUrl (Some "https://store.steampowered.com/app/2/") "store url"
            Expect.equal vm.LinkTarget "_blank" "new tab"

        testCase "preview vm: missing year and blank description are omitted" <| fun () ->
            let vm = similarPreviewVm { game 2 false with ReleaseYear = None; ShortDescription = Some "  " }
            Expect.isNone vm.YearText "no year"
            Expect.isNone vm.Description "no description"

        testCase "games-wn573: preview action is Add to library with a Steam appId, Find in RAWG without" <| fun () ->
            Expect.equal (similarPreviewVm (game 2 false)).Action AddToLibrary "steam entry adds directly"
            let igdbOnly = { game 2 false with Source = Igdb; SteamAppId = None; IgdbId = Some 77 }
            Expect.equal (similarPreviewVm { igdbOnly with IgdbId = None }).Action FindInRawg "entry with no ids can only find in RAWG"
            Expect.equal (similarPreviewVm igdbOnly).Action AddToLibrary "games-ff2bb: igdb-only entry adds from IGDB"
            Expect.isTrue (similarPreviewVm igdbOnly).ShowFindInRawg "Find in RAWG kept as secondary"
            Expect.isFalse (similarPreviewVm (game 2 false)).ShowFindInRawg "steam entries have no secondary"
            Expect.isNone (similarPreviewVm igdbOnly).SteamUrl "no Steam link"

        testCase "games-wn573: an IGDB-only entry opens the preview by its negated IGDB id and shows its IGDB cover" <| fun () ->
            let igdbOnly = { game 2 false with Source = Igdb; SteamAppId = None; IgdbId = Some 77; CoverUrl = Some "https://images.igdb.com/t_cover_big/x.jpg" }
            let (m: Model), _ = update noApi (Similar_loaded ("hades-2018", [ igdbOnly ])) (fst (init "hades-2018"))
            let vm = similarCardVm igdbOnly
            Expect.equal vm.ClickMsg (Some (Open_similar_preview -77)) "click opens preview"
            Expect.equal vm.Cover igdbOnly.CoverUrl "IGDB cover"
            let opened, _ = update noApi (Open_similar_preview -77) m
            Expect.equal (previewOf opened).Game.IgdbId (Some 77) "preview opened"

        testCase "games-wn573: an in-library IGDB entry links to the library game" <| fun () ->
            let g = { game 2 true with Source = Igdb; SteamAppId = None; IgdbId = Some 77 }
            let vm = similarCardVm g
            Expect.equal vm.Href (Some "/games/lib-2") "href"
            Expect.isNone vm.ClickMsg "no preview"

        testCase "games-wn573: Find_similar_in_rawg closes the preview" <| fun () ->
            let igdbOnly = { game 2 false with Source = Igdb; SteamAppId = None; IgdbId = Some 77 }
            let (m: Model), _ = update noApi (Similar_loaded ("hades-2018", [ igdbOnly ])) (fst (init "hades-2018"))
            let opened, _ = update noApi (Open_similar_preview -77) m
            let closed, _ = update noApi (Find_similar_in_rawg igdbOnly.Name) opened
            Expect.isNone closed.SimilarPreview "preview closed"

        testCaseAsync "games-ff2bb: Add_similar_to_library on an IGDB-only entry calls addGameFromIgdb and flips the card on success" <| async {
            let mutable captured : AddGameFromIgdbRequest option = None
            let api : IMediathecaApi =
                createObj [
                    "addGameFromIgdb" ==> (fun (r: AddGameFromIgdbRequest) ->
                        captured <- Some r
                        async { return Ok (AddGameOutcome.Created "retro-1990") })
                ] |> unbox
            let igdbOnly = { game 2 false with Source = Igdb; SteamAppId = None; IgdbId = Some 77 }
            let (m0: Model), _ = update api (Similar_loaded ("hades-2018", [ igdbOnly ])) (fst (init "hades-2018"))
            let opened, _ = update api (Open_similar_preview -77) m0
            let m, cmd = update api (Add_similar_to_library false) opened
            Expect.isTrue (previewOf m).IsAdding "adding in flight"
            let! dispatched = runCmd cmd
            Expect.equal captured.Value.IgdbId 77 "igdb id"
            Expect.isFalse captured.Value.SkipDuplicateCheck "checks duplicates"
            Expect.isTrue (dispatched |> List.exists (function Similar_add_completed (-77, Ok (AddGameOutcome.Created "retro-1990")) -> true | _ -> false)) "completion keyed by rail key"
            let done_, _ = update api (Similar_add_completed (-77, Ok (AddGameOutcome.Created "retro-1990"))) m
            Expect.isNone done_.SimilarPreview "overlay closed"
            match done_.SimilarGames with
            | SimilarLoaded [ g ] -> Expect.equal (g.InLibrary |> Option.map (fun l -> l.Slug)) (Some "retro-1990") "card flipped"
            | _ -> failtest "expected loaded"
        }

        testCase "steamStoreUrl points at the store page" <| fun () ->
            Expect.equal (steamStoreUrl 1145360) "https://store.steampowered.com/app/1145360/" "url"
    ]

Mocha.runTests similarGamesTests |> ignore
