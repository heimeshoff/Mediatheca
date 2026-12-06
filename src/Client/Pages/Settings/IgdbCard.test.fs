/// integration-trwd7: the IGDB Settings card reducer -- settings load shows
/// the id and only a "secret configured" flag; a successful save clears the
/// typed secret so it is never retained client-side.
module Mediatheca.Client.Pages.Settings.IgdbCardTests

open Fable.Mocha
open Mediatheca.Shared
open Mediatheca.Client.Pages.Settings.Types
open Mediatheca.Client.Pages.Settings.State

let private fakeApi : IMediathecaApi = Unchecked.defaultof<IMediathecaApi>
let private fakeAdminApi : IAdminApi = Unchecked.defaultof<IAdminApi>

let igdbCardTests =
    testList "integration-trwd7: Settings.State IGDB card" [
        testCase "settings load shows the id and the configured flag, never a secret" <| fun () ->
            let model, _ = init ()
            let updated, _ =
                update fakeApi fakeAdminApi (Igdb_settings_loaded { ClientId = "test-client-id"; SecretConfigured = true }) model
            Expect.equal updated.IgdbClientIdInput "test-client-id" "id shown"
            Expect.isTrue updated.IgdbSecretConfigured "configured flag"
            Expect.equal updated.IgdbSecretInput "" "secret input stays empty"

        testCase "a successful save clears the typed secret; a failed save keeps it" <| fun () ->
            let model, _ = init ()
            let typed = { model with IgdbSecretInput = "test-secret"; IsSavingIgdb = true }
            let ok, _ = update fakeApi fakeAdminApi (Igdb_save_result (Ok ())) typed
            Expect.equal ok.IgdbSecretInput "" "cleared"
            Expect.isFalse ok.IsSavingIgdb "spinner stops"
            let failed, _ = update fakeApi fakeAdminApi (Igdb_save_result (Error "nope")) typed
            Expect.equal failed.IgdbSecretInput "test-secret" "kept for retry"

        testCase "test result is recorded and the spinner stops" <| fun () ->
            let model, _ = init ()
            let updated, _ =
                update fakeApi fakeAdminApi (Igdb_test_result (Error "Bad credentials: x")) { model with IsTestingIgdb = true }
            Expect.isFalse updated.IsTestingIgdb "spinner stops"
            Expect.equal updated.IgdbTestResult (Some (Error "Bad credentials: x")) "recorded"
    ]

Mocha.runTests igdbCardTests |> ignore
