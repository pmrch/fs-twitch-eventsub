module TwitchEventSub.Types.Notification

open System
open TwitchEventSub.Types.ChatMessage
open TwitchEventSub.Types.Cheer
open TwitchEventSub.Types.Shared

type NotificationEvent =
    | ChannelChatMessage of ChannelChatMessage
    | ChannelCheer of ChannelCheer
    | Other of string

type NotificationMetadata =
    { MessageId: MessageId
      MessageType: string
      MessageTimestamp: DateTimeOffset
      SubscriptionType: string
      SubscriptionVersion: string }

type NotificationPayload =
    { Subscription: Subscription
      Event: NotificationEvent }

type NotificationMessage =
    { Metadata: NotificationMetadata
      Payload: NotificationPayload }
