module TwitchEventSub.Controller.TwitchController

open System
open System.Net.WebSockets
open System.Threading
open System.Threading.Tasks
open System.Runtime.ExceptionServices
open FSharp.Control.Websockets
open FSharp.Control.Websockets.ThreadSafeWebSocket
open FsToolkit.ErrorHandling  // CHANGED: added for asyncResult computation expression

open TwitchEventSub.Types.Notification
open TwitchEventSub.Controller.EventHandler
open TwitchEventSub.Types.Shared
open TwitchEventSub.Utils
open TwitchEventSub.Controller.Shared

let initialState (config: UserConfig) = { 
    SessionId = None
    WsEndpoint = Uri "wss://eventsub.wss.twitch.tv/ws"
    HttpEndpoint = Uri "https://api.twitch.tv/helix/eventsub/subscriptions"
    IsReconnect = false
    Callbacks = Map.empty
    Config = config 
}

let registerCallback (state: ControllerState) (eventType: EventType) (handler: CallbackHandler) = { 
    state with Callbacks = state.Callbacks |> Map.add eventType handler 
}

let setDevMode (state: ControllerState) (wsEndpoint: string) (httpEndpoint: string) = { 
    state with
        WsEndpoint = Uri wsEndpoint
        HttpEndpoint = Uri httpEndpoint
        IsReconnect = false 
}

let private handleNotification (state: ControllerState) (event: NotificationEvent) (ts: DateTimeOffset) = async {
    let eventType: EventType option = 
        match event with 
        | ChannelChatMessage _ -> Some ChatMessage
        | ChannelCheer _ -> Some Bits
        | Other _ -> None

    match eventType |> Option.bind (fun t -> state.Callbacks |> Map.tryFind t) with
    | Some callback -> do! callback event ts
    | None -> printfn $"No callback registered for event: {event.GetType().Name}"
}

let rec private handleMessage (state: ControllerState) (msg: EventMessage) = async {
    match msg with 
    | Notification (ntfMsg: NotificationMessage) -> 
        do! handleNotification state ntfMsg.Payload.Event DateTimeOffset.UtcNow
        return state

    | Revocation (revMsg: RevocationMessage) -> 
        printfn $"Subscription revoked - type: {revMsg.Metadata.SubscriptionType}"
        return state

    | Welcome (welcMsg: WelcomeMessage) ->
        match welcMsg.Payload.Session with 
        | Some (session: WelcomeSession) -> 
            printfn $"Session ID confirmed: {session.Id}"
        | None -> ()
        return state

    | Reconnect (recMsg: ReconnectMessage) -> 
        printfn $"Reconnecting to {recMsg.Payload.Session.ReconnectUrl}..."
        // CHANGED: reconnect returns new state instead of mutating wsEndpoint
        let newState: ControllerState = { state with WsEndpoint = Uri recMsg.Payload.Session.ReconnectUrl; IsReconnect = true }
        return! reconnect newState

    | Keepalive _ ->
        //printfn "Keepalive received"
        return state

    | Unknown (raw: string) ->
        printfn $"Unknown message type: {raw}"
        return state
}

and private reconnect (state: ControllerState) : Async<ControllerState> =
    let rec attempt (n: int) =
        async {
            if n > 5 then
                failwith "All 5 reconnect attempts failed"
                return state
            else
                try
                    let newWs: ClientWebSocket = new ClientWebSocket()
                    do! newWs.ConnectAsync(state.WsEndpoint, CancellationToken.None) |> Async.AwaitTask
                    printfn $"Reconnected on attempt {n}"
                    // Restart loop with new socket and updated state
                    return! loop state (createFromWebSocket newWs)
                with (ex: exn) ->
                    let delay: float = pown 2 n |> float
                    printfn $"Attempt {n}/5 failed: {ex.Message}, retrying in {delay}s"
                    do! Async.Sleep(int delay * 1000)
                    return! attempt (n + 1)
        }
    attempt 1

and private loop (state: ControllerState) (ws: ThreadSafeWebSocket) : Async<ControllerState> = async {
    if ws.State <> WebSocketState.Open then
        return state
    else
        try
            let! result: Result<WebSocket.ReceiveUTF8Result, ExceptionDispatchInfo> = ws |> receiveMessageAsUTF8
            match result with 
            | Ok (WebSocket.ReceiveUTF8Result.String (raw: string)) -> 
                let! eventResult: Result<(ControllerState * EventMessage),string> = handleEvent state raw
                match eventResult with
                | Error err -> 
                    printfn $"Decode error: {err}"
                    return! loop state ws  // same state, keep going
                | Ok (newState: ControllerState, msg: EventMessage) -> 
                    let! finalState: ControllerState = handleMessage newState msg
                    return! loop finalState ws
            | Ok (WebSocket.ReceiveUTF8Result.Closed _) ->
                printfn "WebSocket closed cleanly"
                return state
            | Error ex -> 
                printfn $"WebSocket error: {ex}"
                return! loop state ws
        with ex -> 
            printfn $"Exception in loop: {ex.Message}"
            return! loop state ws
}

let start (state: ControllerState) = async {
    let! ws: ThreadSafeWebSocket = async {
        let client: ClientWebSocket = new ClientWebSocket()
        do! client.ConnectAsync(state.WsEndpoint, CancellationToken.None) |> Async.AwaitTask
        return createFromWebSocket client
    }

    return! loop state ws
}

type TwitchController(config: UserConfig) = 
    let mutable state: ControllerState = initialState config

    member _.RegisterCallback(eventType: EventType, callback: CallbackHandler) =
        state <- registerCallback state eventType callback

    member _.SetDevMode(newHttpEndpoint: string, newWsEndpoint: string) = 
        state <- setDevMode state newWsEndpoint newHttpEndpoint
        Task.CompletedTask

    member _.Start() = async {
        let! finalState = start state
        return finalState
    }
