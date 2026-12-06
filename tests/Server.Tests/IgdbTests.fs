module Mediatheca.Tests.IgdbTests

/// integration-trwd7: the Twitch token provider + IGDB request helper,
/// exercised through a stubbed HTTP handler. Credentials are obviously fake.

open System
open System.Net
open System.Net.Http
open System.Threading
open System.Threading.Tasks
open Expecto
open Mediatheca.Server

type private StubHandler(respond: HttpRequestMessage -> HttpResponseMessage) =
    inherit HttpMessageHandler()
    member val Requests = ResizeArray<HttpRequestMessage>() with get
    override this.SendAsync(request: HttpRequestMessage, _ct: CancellationToken) =
        this.Requests.Add request
        Task.FromResult<HttpResponseMessage>(respond request)

let private json (status: HttpStatusCode) (body: string) =
    let r = new HttpResponseMessage(status)
    r.Content <- new StringContent(body, Text.Encoding.UTF8, "application/json")
    r

let private config : Igdb.IgdbConfig = { ClientId = "test-client-id"; ClientSecret = "test-client-secret" }
let private isToken (r: HttpRequestMessage) = r.RequestUri.Host = "id.twitch.tv"

let private tokenJson (token: string) (expiresIn: int) =
    json HttpStatusCode.OK $"""{{"access_token":"{token}","expires_in":{expiresIn},"token_type":"bearer"}}"""

[<Tests>]
let igdbTests =
    testList "IGDB token provider and request helper (integration-trwd7)" [

        testCase "no credential: nothing is called" <| fun _ ->
            let h = new StubHandler(fun _ -> json HttpStatusCode.OK "[]")
            let http = new HttpClient(h)
            let cache = Igdb.createTokenCache ()
            let blank : Igdb.IgdbConfig = { ClientId = ""; ClientSecret = "" }
            let r = Igdb.post http cache blank "games" "fields name;" |> Async.RunSynchronously
            Expect.equal r (Error Igdb.NotConfigured) "not configured"
            let t = Igdb.testConnection http cache blank |> Async.RunSynchronously
            Expect.equal t (Error Igdb.NotConfigured) "test not configured"
            Expect.equal h.Requests.Count 0 "no HTTP request at all"

        testCase "token is reused until expiry, then refreshed" <| fun _ ->
            let mutable now = DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
            let mutable n = 0
            let h =
                new StubHandler(fun r ->
                    if isToken r then
                        n <- n + 1
                        tokenJson $"tok{n}" 86400
                    else json HttpStatusCode.OK "[]")
            let http = new HttpClient(h)
            let cache = Igdb.createTokenCacheWithClock (fun () -> now)
            Igdb.post http cache config "games" "x" |> Async.RunSynchronously |> ignore
            Igdb.post http cache config "games" "x" |> Async.RunSynchronously |> ignore
            Expect.equal n 1 "one token fetch for two calls"
            now <- now.AddDays 2.0
            Igdb.post http cache config "games" "x" |> Async.RunSynchronously |> ignore
            Expect.equal n 2 "refreshed after expiry"
            let api = h.Requests |> Seq.filter (fun r -> not (isToken r)) |> Seq.last
            Expect.equal (api.Headers.GetValues("Client-ID") |> Seq.head) "test-client-id" "Client-ID header"
            Expect.equal (api.Headers.GetValues("Authorization") |> Seq.head) "Bearer tok2" "bearer header"

        testCase "401 refreshes once and retries once" <| fun _ ->
            let mutable n = 0
            let h =
                new StubHandler(fun r ->
                    if isToken r then
                        n <- n + 1
                        tokenJson $"tok{n}" 5000000
                    else
                        let auth = r.Headers.GetValues("Authorization") |> Seq.head
                        if auth = "Bearer tok1" then json HttpStatusCode.Unauthorized "{}"
                        else json HttpStatusCode.OK "[1]")
            let http = new HttpClient(h)
            let cache = Igdb.createTokenCache ()
            let r = Igdb.post http cache config "games" "x" |> Async.RunSynchronously
            Expect.equal r (Ok "[1]") "retry succeeds"
            Expect.equal n 2 "exactly one refresh"

        testCase "second 401 surfaces as a failure, no third attempt" <| fun _ ->
            let h =
                new StubHandler(fun r ->
                    if isToken r then tokenJson "tok" 5000000 else json HttpStatusCode.Unauthorized "{}")
            let http = new HttpClient(h)
            let cache = Igdb.createTokenCache ()
            let r = Igdb.post http cache config "games" "x" |> Async.RunSynchronously
            match r with
            | Error (Igdb.IgdbHttpError (401, _)) -> ()
            | other -> failtestf "expected 401 failure, got %A" other
            let igdbCalls = h.Requests |> Seq.filter (fun r -> not (isToken r)) |> Seq.length
            Expect.equal igdbCalls 2 "one call plus one retry"

        testCase "test connection: success" <| fun _ ->
            let h = new StubHandler(fun r -> if isToken r then tokenJson "tok" 5000000 else json HttpStatusCode.OK "[{\"id\":1}]")
            let r = Igdb.testConnection (new HttpClient(h)) (Igdb.createTokenCache ()) config |> Async.RunSynchronously
            Expect.isOk r "ok"

        testCase "test connection: bad credentials, IGDB error, network error are named" <| fun _ ->
            let bad = new StubHandler(fun _ -> json HttpStatusCode.BadRequest """{"message":"invalid client"}""")
            match Igdb.testConnection (new HttpClient(bad)) (Igdb.createTokenCache ()) config |> Async.RunSynchronously with
            | Error (Igdb.BadCredentials _) -> ()
            | other -> failtestf "expected BadCredentials, got %A" other
            let igdbDown = new StubHandler(fun r -> if isToken r then tokenJson "t" 5000000 else json HttpStatusCode.InternalServerError "{}")
            match Igdb.testConnection (new HttpClient(igdbDown)) (Igdb.createTokenCache ()) config |> Async.RunSynchronously with
            | Error (Igdb.IgdbHttpError (500, _)) -> ()
            | other -> failtestf "expected IgdbHttpError 500, got %A" other
            let net = new StubHandler(fun _ -> raise (HttpRequestException "boom"))
            match Igdb.testConnection (new HttpClient(net)) (Igdb.createTokenCache ()) config |> Async.RunSynchronously with
            | Error (Igdb.NetworkError _) -> ()
            | other -> failtestf "expected NetworkError, got %A" other
    ]
