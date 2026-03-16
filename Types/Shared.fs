module TwitchEventSub.Types.Shared

open System
open Thoth.Json.Net

// This is an enum
type MessageId =
    | StringId of string
    | UuidId of Guid


type Transport = { Method: string; SessionId: string }
type Subscription = {
    Id: string
    Status: string
    SubType: string
    Version: string
    Cost: uint32
    Condition: JsonValue
    Transport: Transport
    CreatedAt: DateTimeOffset
}

// Metadatas
type BaseMetadata = {
    MessageId: MessageId
    MessageType: string
    MessageTimestamp: DateTimeOffset
    SubscriptionType: string option
    SubscriptionVersion: string option
}

type WelcomeMetadata = {
    MessageId: MessageId
    MessageType: string
    MessageTimestamp: DateTimeOffset
}

type RevocationMetadata = {
    MessageId: MessageId
    MessageType: string
    MessageTimestamp: DateTimeOffset
    SubscriptionType: string
    SubscriptionVersion: string
}

type ReconnectMetadata = {
    MessageId: MessageId
    MessageType: string
    MessageTimestamp: DateTimeOffset
}

type KeepaliveMetadata = {
    MessageId: MessageId
    MessageType: string
    MessageTimestamp: DateTimeOffset
}

// Sessions
type WelcomeSession = {
    ConnectedAt: DateTimeOffset
    Id: string
    KeepaliveTimeoutSeconds: uint32
    ReconnectUrl: string option
    RecoveryUrl: string option
    Status: string
}

type ReconnectSession = {
    Id: string
    Status: string
    KeepaliveTimeoutSeconds: uint32 option
    ReconnectUrl: string
    ConnectedAt: DateTimeOffset
}

type KeepaliveSession = KeepaliveSession

// Payloads
type WelcomePayload = {
    Session: WelcomeSession option
}

type RevocationPayload = {
    Subscription: Subscription
}

type ReconnectPayload = {
    Session: ReconnectSession
}

type KeepalivePayload = {
    Session: unit option
}

// Messages
type BaseEventMessage<'T> = { Metadata: BaseMetadata; Payload: 'T }
type WelcomeMessage = {
    Metadata: WelcomeMetadata
    Payload: WelcomePayload
}

type RevocationMessage = {
    Metadata: RevocationMetadata
    Payload: RevocationPayload
}

type ReconnectMessage = {
    Metadata: ReconnectMetadata
    Payload: ReconnectPayload
}

type KeepaliveMessage = {
    Metadata: KeepaliveMetadata
    Payload: KeepalivePayload
}