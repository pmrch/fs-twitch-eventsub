module TwitchEventSub.Decoders.Chat

open Thoth.Json.Net
open TwitchEventSub.Decoders.Shared
open TwitchEventSub.Types.ChatMessage

let badgeDecoder : Decoder<Badge> =
    Decode.object (fun get -> {
        SetId = get.Required.Field "set_id" Decode.string
        Id = get.Required.Field "id" Decode.string
        Info = get.Required.Field "info" Decode.string
    })

let cheermoteDecoder: Decoder<Cheermote> =
    Decode.object (fun get -> {
        Prefix = get.Required.Field "prefix" Decode.string
        Bits = get.Required.Field "bits" Decode.uint32
        Tier = get.Required.Field "tier" Decode.uint32
    })

let emoteDecoder : Decoder<Emote> =
    Decode.object (fun get -> {
        Id = get.Required.Field "id" Decode.string
        SetId = get.Required.Field "emote_set_id" Decode.string
        OwnerId = get.Required.Field "owner_id" Decode.string
        Format = get.Required.Field "format" (Decode.list Decode.string)
    })
    
let mentionDecoder : Decoder<Mention> =
    Decode.object (fun get -> {
        Id = get.Required.Field "user_id" Decode.string
        Name = get.Required.Field "user_name" Decode.string
        Login = get.Required.Field "user_login" Decode.string
    })

let fragmentDecoder : Decoder<Fragment> =
    Decode.object (fun get -> {
        Type = get.Required.Field "type" Decode.string
        Text = get.Required.Field "text" Decode.string
        Cheermote = get.Optional.Field "cheermote" cheermoteDecoder
        Emote = get.Optional.Field "emote" emoteDecoder
        Mention = get.Optional.Field "mention" mentionDecoder
    })

let chatMessageDecoder : Decoder<ChatMessage> =
    Decode.object (fun get -> {
        Text = get.Required.Field "text" Decode.string
        Fragments = get.Required.Field "fragments" (Decode.list fragmentDecoder)
    })
    
let replyDecoder : Decoder<Reply> =
    Decode.object (fun get -> {
        ParentMessageId = get.Required.Field "parent_message_id" Decode.string
        ParentMessageBody = get.Required.Field "parent_message_body" Decode.string
        ParentUserId = get.Required.Field "parent_user_id" Decode.string
        ParentUserName = get.Required.Field "parent_user_name" Decode.string
        ParentUserLogin = get.Required.Field "parent_user_login" Decode.string
        ThreadMessageId = get.Required.Field "thread_message_id" Decode.string
        ThreadUserId = get.Required.Field "thread_user_id" Decode.string
        ThreadUserName = get.Required.Field "thread_user_name" Decode.string
        ThreadUserLogin = get.Required.Field "thread_user_login" Decode.string
    })
    
let channelChatMessageDecoder : Decoder<ChannelChatMessage> =
    Decode.object (fun get -> {
        BroadcasterUserId = get.Required.Field "broadcaster_user_id" Decode.string
        BroadcasterUserName = get.Required.Field "broadcaster_user_name" Decode.string
        BroadcasterUserLogin = get.Required.Field "broadcaster_user_login" Decode.string
        ChatterUserId = get.Required.Field "chatter_user_id" Decode.string
        ChatterUserName = get.Required.Field "chatter_user_name" Decode.string
        ChatterUserLogin = get.Required.Field "chatter_user_login" Decode.string
        MessageId = get.Required.Field "message_id" messageIdDecoder
        Message = get.Required.Field "message" chatMessageDecoder
        MessageType = get.Required.Field "message_type" messageTypeDecoder
        Badges = get.Required.Field "badges" (Decode.list badgeDecoder)
        Reply = get.Optional.Field "reply" replyDecoder
        ChannelPointsCustomRewardId = get.Optional.Field "channel_points_custom_reward_id" Decode.string
        SourceBroadcasterUserId = get.Optional.Field "source_broadcaster_user_id" Decode.string
        SourceBroadcasterUserName = get.Optional.Field "source_broadcaster_user_name" Decode.string
        SourceBroadcasterUserLogin = get.Optional.Field "source_broadcaster_user_login" Decode.string
        SourceMessageId = get.Optional.Field "source_message_id" Decode.string
        SourceBadges = get.Optional.Field "source_badges" (Decode.list badgeDecoder)
        IsSourceOnly = get.Optional.Field "is_source_only" Decode.bool
    })