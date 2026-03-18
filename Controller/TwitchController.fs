module TwitchEventSub.Controller.TwitchController

open System
open System.Collections.Generic
open System.Threading
open System.Threading.Tasks
open Thoth.Json.Net
open System.Net.WebSockets
open FSharp.Control.Websockets

open TwitchEventSub.Decoders.Notification
open TwitchEventSub.Types.Notification
open TwitchEventSub.Decoders.Shared
open TwitchEventSub.Controller.EventHandler
open TwitchEventSub.Controller.Subscriber
open TwitchEventSub.Types.Shared
open TwitchEventSub.Utils

type CallbackHandler = NotificationEvent -> DateTimeOffset -> Async<unit>
type CallbackMap = Dictionary<EventType, CallbackHandler>

type TwitchController(config: UserConfig, ws: ClientWebSocket) =
    let mutable ws: ClientWebSocket = ws
    let mutable sessionId: string option = Option.None
    let mutable wsEndpoint: Uri = Uri "wss://eventsub.wss.twitch.tv/ws"

    let mutable httpEndpoint: Uri =
        Uri "https://api.twitch.tv/helix/eventsub/subscriptions"

    let mutable isReconnect: bool = false

    let callbacks: Dictionary<EventType, CallbackHandler> =
        Dictionary<EventType, CallbackHandler>()

    member _.RegisterCallback(eventType: EventType, callback: CallbackHandler) = callbacks.[eventType] <- callback

    member _.SetDevMode(newHttpEndpoint: string, newWsEndpoint: string) =
        wsEndpoint <- Uri newWsEndpoint
        httpEndpoint <- Uri newHttpEndpoint
        isReconnect <- false // explicitly not a reconnect
        Task.CompletedTask

    member private _.HandleEvent(raw: string) =
        async {
            match Decode.fromString baseEventMessageDecoder raw with
            | Error e -> return Error e // Ensure consistent Result return type
            | Ok peek ->
                match peek.Metadata.MessageType with
                | "session_welcome" ->
                    // Don't start a new async { } block here unless you use return!
                    match Decode.fromString welcomePayloadDecoder (peek.Payload.ToString()) with
                    | Error e ->
                        printfn $"Failed to parse welcome: %s{e}"
                        return Error e
                    | Ok payload ->
                        // Extract session id and save it
                        match payload.Session with
                        | Some session -> sessionId <- Some session.Id
                        | Option.None -> ()

                        // Subscribe if not a reconnect
                        if not isReconnect then
                            match sessionId with
                            | Some sid ->
                                // Use do! to execute async operations within the block
                                do! subscribeToChat sid config httpEndpoint
                                do! subscribeToBits sid config httpEndpoint
                            | Option.None -> failwith "Tried to read None session ID"
                        else
                            printfn "Reconnect welcome received, skipping subscription"

                        return
                            Ok(
                                Welcome
                                    { Metadata = MetadataConverter.toWelcomeMetadata peek.Metadata
                                      Payload = payload }
                            )
                | "session_keepalive" ->
                    return
                        Ok(
                            Keepalive
                                { Metadata = MetadataConverter.toKeepaliveMetadata peek.Metadata
                                  Payload = { Session = Option.None } }
                        )
                | "session_reconnect" ->
                    match Decode.fromString reconnectPayloadDecoder (peek.Payload.ToString()) with
                    | Error e ->
                        printfn $"Failed to parse reconnect: %s{e}"
                        return Error e
                    | Ok payload ->
                        return
                            Ok(
                                Reconnect
                                    { Metadata = MetadataConverter.toReconnectMetadata peek.Metadata
                                      Payload = payload }
                            )
                | "notification" ->
                    match Decode.fromString deserializeNotificationPayload (peek.Payload.ToString()) with
                    | Error e ->
                        printfn $"Failed to parse notification %s{e}"
                        return Error e
                    | Ok payload ->
                        let notificationMessage: NotificationMessage =
                            { Metadata = MetadataConverter.toNotificationMetadata peek.Metadata
                              Payload = payload }

                        return Ok(Notification notificationMessage)
                | "revocation" ->
                    match Decode.fromString revocationPayloadDecoder (peek.Payload.ToString()) with
                    | Error e ->
                        printfn $"Failed to parse revocation: %s{e}"
                        return Error e
                    | Ok payload ->
                        return
                            Ok(
                                Revocation
                                    { Metadata = MetadataConverter.toRevocationMetadata peek.Metadata
                                      Payload = payload }
                            )
                | _ ->
                    printfn $"Unhandled message type: {peek.Metadata.MessageType}"
                    return Ok None
        }

    member private _.HandleNotification(notificationEvent: NotificationEvent) =
        async {
            match notificationEvent with
            | ChannelChatMessage ccm ->
                if callbacks.ContainsKey ChatMessage then
                    let handler = callbacks[ChatMessage]
                    do! handler (ChannelChatMessage ccm) DateTimeOffset.UtcNow
                    return Ok()
                else
                    printfn "No callback registered for ChannelChatMessage"
                    return Ok()
            | ChannelCheer cheer ->
                if callbacks.ContainsKey Bits then
                    let handler = callbacks[Bits]
                    do! handler (ChannelCheer cheer) DateTimeOffset.UtcNow
                    return Ok()
                else
                    printfn "No callback registered for ChannelCheer"
                    return Ok()
            | Other _ -> return Ok()
        }

    member private this.HandleMessage(msg: EventMessage) =
        async {
            match msg with
            | Notification ntfMsg ->
                let! _ = this.HandleNotification ntfMsg.Payload.Event
                ()
            | Revocation revMsg ->
                printfn
                    $"Subscription event revoked - type: %s{revMsg.Metadata.SubscriptionType},
                    version: %s{revMsg.Metadata.SubscriptionVersion}"
            | Welcome welcMsg ->
                match welcMsg.Payload.Session with
                | Some session -> printfn $"Successfully saved current Session ID: %s{session.Id}"
                | Option.None -> ()
            | Reconnect recMsg ->
                let url = recMsg.Payload.Session.ReconnectUrl
                wsEndpoint <- Uri url
                printfn $"Received reconnect message, reconnecting to %s{url}..."
                do! this.Reconnect wsEndpoint
            | _ -> ()
        }

    member this.Start() =
        async {
            do! ws.ConnectAsync(wsEndpoint, CancellationToken.None) |> Async.AwaitTask
            let threadSafeWs = ThreadSafeWebSocket.createFromWebSocket ws

            while threadSafeWs.State = WebSocketState.Open do
                try
                    let! result = threadSafeWs |> ThreadSafeWebSocket.receiveMessageAsUTF8

                    match result with
                    | Ok(WebSocket.ReceiveUTF8Result.String raw) ->
                        let! eventResult = this.HandleEvent raw

                        match eventResult with
                        | Ok eventMessage -> do! this.HandleMessage eventMessage
                        | Error(err: string) -> printfn $"Decode error: %s{err}"
                    | Ok(WebSocket.ReceiveUTF8Result.Closed _) -> ()
                    | Error ex -> printfn $"WebSocket error: %A{ex}"
                with (ex: exn) ->
                    printfn $"Exception: %s{ex.Message}"
        }

    member this.Reconnect(url: Uri) =
        async {
            isReconnect <- true

            let maxRetries = 5
            let mutable attempt = 0
            let mutable success = false

            while not success && attempt < maxRetries do
                attempt <- attempt + 1
                printfn $"Reconnect aempt {attempt}/{maxRetries} to {url}"

                try
                    // Repalce old socket
                    let newWs: ClientWebSocket = new ClientWebSocket()
                    wsEndpoint <- url
                    do! newWs.ConnectAsync(wsEndpoint, CancellationToken.None) |> Async.AwaitTask

                    let oldWs = ws
                    ws <- newWs

                    if oldWs.State = WebSocketState.Open then
                        do!
                            oldWs.CloseAsync(WebSocketCloseStatus.NormalClosure, "Migrating", CancellationToken.None)
                            |> Async.AwaitTask

                    oldWs.Dispose()

                    // Restart the listener loop on new socket
                    success <- true
                    printfn $"Reconnected successfully on attempt {attempt}"

                with (ex: exn) ->
                    let delay = pown 2 attempt |> float
                    printfn $"Attempt {attempt} failed: {ex.Message}, retrying in {delay}s"
                    do! Async.Sleep(int delay * 1000)

            isReconnect <- false

            if not success then
                failwith $"All {maxRetries} reconnect attempts failed"

            return! this.Start()
        }
