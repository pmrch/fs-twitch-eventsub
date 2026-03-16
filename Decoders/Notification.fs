module TwitchEventSub.Decoders.Notification

open Thoth.Json.Net
open TwitchEventSub.Types.Notification
open TwitchEventSub.Decoders.Shared
open TwitchEventSub.Decoders.Chat
open TwitchEventSub.Decoders.Cheer

let notificationDecoder : Decoder<NotificationEvent> =
    Decode.field "subscription" subscriptionDecoder
    |> Decode.andThen (fun sub ->
        match sub.SubType with
        | "channel.chat.message" ->
            Decode.field "event" channelChatMessageDecoder
            |> Decode.map NotificationEvent.ChannelChatMessage
        | "channel.cheer" ->
            Decode.field "event" channelCheerDecoder
            |> Decode.map NotificationEvent.ChannelCheer
        | other -> Decode.succeed (Other other))

let deserializeNotificationPayload: Decoder<NotificationPayload> =
    Decode.field "subscription" subscriptionDecoder
    |> Decode.andThen (fun subscription ->
        let eventDecoder =
            match subscription.SubType with
            | "channel.chat.message" ->
                Decode.field "event" channelChatMessageDecoder
                |> Decode.map ChannelChatMessage
            | "channel.cheer" ->
                Decode.field "event" channelCheerDecoder
                |> Decode.map ChannelCheer
            | other ->
                Decode.succeed (Other other)
        
        eventDecoder
        |> Decode.map (fun event ->
            { Subscription = subscription
              Event = event }))