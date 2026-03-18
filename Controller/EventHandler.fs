module TwitchEventSub.Controller.EventHandler

open TwitchEventSub.Types.Shared
open TwitchEventSub.Types.Notification

type EventType =
    | ChatMessage
    | Subscription
    | Bits

type EventMessage =
    | Welcome of WelcomeMessage
    | Keepalive of KeepaliveMessage
    | Notification of NotificationMessage
    | Reconnect of ReconnectMessage
    | Revocation of RevocationMessage
    | None
