module TwitchEventSub.Decoders.Cheer

open Thoth.Json.Net
open TwitchEventSub.Types.Cheer

let channelCheerDecoder : Decoder<ChannelCheer> =
    Decode.object (fun get -> {
        IsAnonymous = get.Required.Field "is_anonymous" Decode.bool
        UserId = get.Optional.Field "user_id" Decode.string
        UserName = get.Optional.Field "user_name" Decode.string
        UserLogin = get.Optional.Field "user_login" Decode.string
        BroadcasterUserId = get.Required.Field "broadcaster_user_id" Decode.string
        BroadcasterUserName = get.Required.Field "broadcaster_user_name" Decode.string
        BroadcasterUserLogin = get.Required.Field "broadcaster_user_login" Decode.string
        Message = get.Required.Field "message" Decode.string
        Bits = get.Required.Field "bits" Decode.uint32
    })