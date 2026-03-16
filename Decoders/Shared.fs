module TwitchEventSub.Decoders.Shared

open System
open Thoth.Json.Net
open TwitchEventSub.Types.ChatMessage
open TwitchEventSub.Types.Shared

let transportDecoder : Decoder<Transport> =
    Decode.object (fun get -> {
        Method = get.Required.Field "method" Decode.string
        SessionId = get.Required.Field "session_id" Decode.string
    })

let subscriptionDecoder : Decoder<Subscription> =
    Decode.object (fun get -> {
        Id = get.Required.Field "id" Decode.string
        Status = get.Required.Field "status" Decode.string
        SubType = get.Required.Field "type" Decode.string
        Version = get.Required.Field "version" Decode.string
        Cost = get.Required.Field "cost" Decode.uint32
        Condition = get.Required.Field "condition" Decode.value
        Transport = get.Required.Field "transport" transportDecoder
        CreatedAt = get.Required.Field "created_at" Decode.datetimeOffset
    })

let messageIdDecoder : Decoder<MessageId> =
    Decode.string
    |> Decode.map (fun s ->
        match Guid.TryParse(s) with
        | true, guid -> UuidId guid
        | false, _ -> StringId s
    )
    
let messageTypeDecoder : Decoder<MessageType> =
    Decode.string
    |> Decode.map (fun s ->
        let str = s.Replace("_", "").ToLower()
        match str with
        | "text" -> Text
        | "userintro" -> UserIntro
        | "powerupsmessageeffect" -> PowerUpsMessageEffect
        | "powerupsgigantifiedemote" -> PowerUpsGigantifiedEmote
        | "channelpointssubonly" -> ChannelPointsSubOnly
        | "channelpointshighlighted" -> ChannelPointsHighlighted
        | _ -> failwithf $"You STUPID piece of shit, invalid MessageType received: %s{s}"
    )
    
let baseMetadataDecoder : Decoder<BaseMetadata> =
    Decode.object (fun get -> {
        MessageId = get.Required.Field "message_id" messageIdDecoder
        MessageType = get.Required.Field "message_type" Decode.string
        MessageTimestamp = get.Required.Field "message_timestamp" Decode.datetimeOffset
        SubscriptionType = get.Optional.Field "subscription_type" Decode.string
        SubscriptionVersion = get.Optional.Field "subscription_version" Decode.string
    })
    
let baseEventMessageDecoder: Decoder<BaseEventMessage<JsonValue>> =
    Decode.object (fun get -> {
        Metadata = get.Required.Field "metadata" baseMetadataDecoder
        Payload = get.Required.Field "payload" Decode.value
    })
    
let welcomeSessionDecoder : Decoder<WelcomeSession> =
    Decode.object (fun get -> {
        ConnectedAt = get.Required.Field "connected_at" Decode.datetimeOffset
        Id = get.Required.Field "id" Decode.string
        KeepaliveTimeoutSeconds = get.Required.Field "keepalive_timeout_seconds" Decode.uint32
        ReconnectUrl = get.Optional.Field "reconnect_url" Decode.string
        RecoveryUrl = get.Optional.Field "recovery_url" Decode.string
        Status = get.Required.Field "status" Decode.string
    })

let welcomePayloadDecoder : Decoder<WelcomePayload> =
    Decode.object (fun get -> {
        Session = get.Optional.Field "session" welcomeSessionDecoder
    })
    
let reconnectSessionDecoder : Decoder<ReconnectSession> =
   Decode.object (fun get -> {
       Id = get.Required.Field "id" Decode.string
       Status = get.Required.Field "status" Decode.string
       KeepaliveTimeoutSeconds = get.Optional.Field "keepalive_timeout_seconds" Decode.uint32
       ReconnectUrl = get.Required.Field "reconnect_url" Decode.string
       ConnectedAt = get.Required.Field "connected_at" Decode.datetimeOffset
   })
   
let reconnectPayloadDecoder : Decoder<ReconnectPayload> =
    Decode.object (fun get -> {
        Session = get.Required.Field "session" reconnectSessionDecoder
    })
    
let revocationPayloadDecoder : Decoder<RevocationPayload> =
    Decode.object (fun get -> {
        Subscription = get.Required.Field "subscription" subscriptionDecoder
    })