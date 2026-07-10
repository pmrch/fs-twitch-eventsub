module TwitchEventSub.Controller.EventHandler


open System
open FsToolkit.ErrorHandling
open Thoth.Json.Net

open TwitchEventSub.Utils
open TwitchEventSub.Decoders.Shared
open TwitchEventSub.Decoders.Notification
open TwitchEventSub.Types.Shared
open TwitchEventSub.Types.Notification
open TwitchEventSub.Controller.Shared
open TwitchEventSub.Controller.Subscriber

type EventMessage =
    | Welcome of WelcomeMessage
    | Keepalive of KeepaliveMessage
    | Notification of NotificationMessage
    | Reconnect of ReconnectMessage
    | Revocation of RevocationMessage
    | Unknown of string

let handleEvent (state: ControllerState) (raw: string) : Async<Result<ControllerState * EventMessage, string>> = asyncResult {
    let! peek: BaseEventMessage<JsonValue> = Decode.fromString baseEventMessageDecoder raw |> Result.mapError id

    match peek.Metadata.MessageType with
    | "session_welcome" ->
        let! payload: WelcomePayload =
            Decode.fromString welcomePayloadDecoder (peek.Payload.ToString())
            |> Result.mapError id

        let newState: ControllerState = {
            state with SessionId = payload.Session |> Option.map _.Id 
        }

        if not state.IsReconnect then
            match newState.SessionId with
            | Some (sid: string) ->
                let (failmsg1: string), (failmsg2: string) = 
                    "Subscription failed to chat (On dev mode it is expected to fail)", 
                    "Subscription failed to cheer"
                
                do! subscribeTo "channel.chat.message" sid newState.Config newState.HttpEndpoint failmsg1
                do! subscribeTo "channel.cheer" sid newState.Config newState.HttpEndpoint failmsg2
            | None -> return! Error "Welcome recevied but session ID was None" |> async.Return

        return newState, Welcome { 
            Metadata = MetadataConverter.toWelcomeMetadata peek.Metadata
            Payload = payload 
        }

    | "session_keepalive" ->
        return state, Keepalive { 
            Metadata = MetadataConverter.toKeepaliveMetadata peek.Metadata
            Payload = { Session = None } 
        }

    | "session_reconnect" -> 
        let! payload: ReconnectPayload = 
            Decode.fromString reconnectPayloadDecoder (peek.Payload.ToString())
            |> Result.mapError id

        let newState: ControllerState = { state with WsEndpoint = Uri payload.Session.ReconnectUrl }
        return newState, Reconnect {
            Metadata = MetadataConverter.toReconnectMetadata peek.Metadata
            Payload = payload
        }

    | "notification" -> 
        let! payload: NotificationPayload = 
            Decode.fromString deserializeNotificationPayload (peek.Payload.ToString())
            |> Result.mapError id

        return state, Notification {
            Metadata = MetadataConverter.toNotificationMetadata peek.Metadata
            Payload = payload
        }

    | "revocation" ->
        let! payload: RevocationPayload = 
            Decode.fromString revocationPayloadDecoder (peek.Payload.ToString())
            |> Result.mapError id

        return state, Revocation {
            Metadata = MetadataConverter.toRevocationMetadata peek.Metadata
            Payload = payload
        }

    | (unknown: string) -> 
        printfn $"Unhandled message type: {unknown}"
        return state, Unknown unknown
}