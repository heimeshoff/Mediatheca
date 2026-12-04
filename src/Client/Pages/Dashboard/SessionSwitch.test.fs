/// series-rb4nx: the dashboard series card's session switch is a pure,
/// view-only update. `State.update` is driven with an api stand-in that has
/// NO members -- if selecting a session ever touched the server, the call
/// would throw -- and the displayed values come from `SessionSwitch.apply`.
module Mediatheca.Client.Pages.Dashboard.SessionSwitchTests

open Fable.Core.JsInterop
open Fable.Mocha
open Mediatheca.Shared
open Mediatheca.Client.Pages.Dashboard.Types
open Mediatheca.Client.Pages.Dashboard.State

let private fakeApi : IMediathecaApi = createObj [] |> unbox

let private session (sid: string) (isDefault: bool) (nextEp: int) (watched: bool list) : DashboardSessionView =
    { RewatchId = sid
      SessionName = Some sid
      IsDefault = isDefault
      Friends = []
      EpisodeStillRef = None
      EpisodeOverview = None
      NextUpSeason = 1
      NextUpEpisode = nextEp
      NextUpTitle = $"Title {nextEp}"
      JellyfinEpisodeId = Some $"jf-{sid}"
      WatchedEpisodeCount = List.length (List.filter (fun w -> w) watched)
      CurrentSeasonNumber = 1
      CurrentSeasonWatched = watched
      SeasonsTouched = [ true ]
      ActiveSeasonIndex = Some 0
      CurrentSeasonNextUpIndex = Some (nextEp - 1) }

let private item : DashboardSeriesNextUp =
    let def = session "default" true 2 [ true; false; false ]
    let bob = session "with-bob" false 4 [ true; true; true; false ]
    { Sessions = [ def; bob ]
      Slug = "show"
      Name = "Show"
      PosterRef = None
      BackdropRef = None
      EpisodeStillRef = def.EpisodeStillRef
      EpisodeOverview = None
      NextUpSeason = def.NextUpSeason
      NextUpEpisode = def.NextUpEpisode
      NextUpTitle = def.NextUpTitle
      WatchWithFriends = []
      InFocus = false
      IsFinished = false
      IsAbandoned = false
      LastWatchedDate = None
      JellyfinEpisodeId = def.JellyfinEpisodeId
      EpisodeCount = 4
      WatchedEpisodeCount = def.WatchedEpisodeCount
      AverageRuntimeMinutes = None
      CurrentSeasonNumber = def.CurrentSeasonNumber
      CurrentSeasonWatched = def.CurrentSeasonWatched
      SeasonsTouched = def.SeasonsTouched
      ActiveSeasonIndex = def.ActiveSeasonIndex
      CurrentSeasonNextUpIndex = def.CurrentSeasonNextUpIndex }

let sessionSwitchTests =
    testList "series-rb4nx: dashboard series card session switch" [

        testCase "initial state displays the default session" <| fun () ->
            let model, _ = init ()
            let shown = SessionSwitch.apply model.SelectedSessions item
            Expect.equal shown.NextUpEpisode 2 "default Next Up"
            Expect.equal shown.CurrentSeasonWatched [ true; false; false ] "default dots"

        testCase "selecting another session changes the rendered progress props and Next Up label" <| fun () ->
            let model, _ = init ()
            let model', _ = update fakeApi (SelectSeriesSession ("show", "with-bob")) model
            let shown = SessionSwitch.apply model'.SelectedSessions item
            Expect.equal shown.NextUpEpisode 4 "bob's Next Up"
            Expect.equal shown.NextUpTitle "Title 4" "bob's label"
            Expect.equal shown.CurrentSeasonWatched [ true; true; true; false ] "bob's dots"
            Expect.equal shown.JellyfinEpisodeId (Some "jf-with-bob") "bob's Play target"
            Expect.equal shown.WatchedEpisodeCount 3 "bob's count"

        testCase "selection is view-only: no command is returned and other series are unaffected" <| fun () ->
            let model, _ = init ()
            let model', cmd = update fakeApi (SelectSeriesSession ("show", "with-bob")) model
            Expect.isEmpty cmd "no command (nothing sent to the server)"
            Expect.equal (Map.count model'.SelectedSessions) 1 "one view-state entry"
            let other = { item with Slug = "other" }
            Expect.equal (SessionSwitch.apply model'.SelectedSessions other).NextUpEpisode 2 "another series stays on its default"

        testCase "a solo session yields exactly one non-linking \"You\" avatar" <| fun () ->
            match SessionSwitch.avatarsOf [] with
            | [ you ] ->
                Expect.equal you.Name "You" "placeholder name"
                Expect.isNone you.Href "no link"
                Expect.isNone you.ImageRef "no image"
            | other -> failwithf "expected exactly one avatar, got %d" (List.length other)

        testCase "a session with friends yields one linking avatar per friend" <| fun () ->
            let friends : FriendRef list =
                [ { Slug = "bob"; Name = "Bob"; ImageRef = Some "b.jpg" }
                  { Slug = "dana"; Name = "Dana"; ImageRef = None } ]
            let avatars = SessionSwitch.avatarsOf friends
            Expect.equal (avatars |> List.map (fun a -> a.Name)) [ "Bob"; "Dana" ] "friends in order, no placeholder"
            Expect.isTrue (avatars |> List.forall (fun a -> a.Href.IsSome)) "each links to the friend page"
            Expect.equal avatars.Head.ImageRef (Some "b.jpg") "image carried over"

        testCase "a stale selection falls back to the default session" <| fun () ->
            let shown = SessionSwitch.apply (Map.ofList [ "show", "gone" ]) item
            Expect.equal shown.NextUpEpisode 2 "falls back to default"
    ]

Mocha.runTests sessionSwitchTests |> ignore
