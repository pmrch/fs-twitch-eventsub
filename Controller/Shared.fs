module TwitchEventSub.Controller.Shared

open System

open TwitchEventSub.Utils
open TwitchEventSub.Types.Notification

type EventType =
    | ChatMessage
    | Subscription
    | Bits

type CallbackHandler = NotificationEvent -> DateTimeOffset -> Async<unit>
type CallbackMap = Map<EventType, CallbackHandler>

type ControllerState = { 
    SessionId: string Option
    WsEndpoint: Uri
    HttpEndpoint: Uri
    IsReconnect: bool
    Callbacks: CallbackMap
    Config: UserConfig
}