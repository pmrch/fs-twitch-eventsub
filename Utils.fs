module TwitchEventSub.Utils

open System
open TwitchEventSub.Types.Shared
open TwitchEventSub.Types.Notification

type UserConfig =
    { ClientId: string
      UserToken: string
      BroadcasterId: string
      UserId: string }

module UserConfig =
    let fromEnv () =
        DotNetEnv.Env.Load() |> ignore

        let get key =
            match Environment.GetEnvironmentVariable key with
            | null -> failwithf $"Missing environment variable: %s{key}"
            | value ->
                printfn $"%s{value}"
                value

        { ClientId = get "TWITCH_CLIENT_ID"
          UserToken = get "TWITCH_TOKEN"
          BroadcasterId = get "BROADCASTER_ID"
          UserId = get "USER_ID" }

module MetadataConverter =
    let toWelcomeMetadata (baseMeta: BaseMetadata) : WelcomeMetadata =
        { MessageId = baseMeta.MessageId
          MessageType = baseMeta.MessageType
          MessageTimestamp = baseMeta.MessageTimestamp }
    let toKeepaliveMetadata (baseMeta: BaseMetadata) : KeepaliveMetadata =
        { MessageId = baseMeta.MessageId
          MessageType = baseMeta.MessageType
          MessageTimestamp = baseMeta.MessageTimestamp }
    let toNotificationMetadata (baseMeta: BaseMetadata) : NotificationMetadata =
        { MessageId = baseMeta.MessageId
          MessageType = baseMeta.MessageType
          MessageTimestamp = baseMeta.MessageTimestamp
          SubscriptionType = 
              baseMeta.SubscriptionType 
              |> Option.defaultWith (fun () -> failwith "NotificationMetadata missing SubscriptionType")
          SubscriptionVersion = 
              baseMeta.SubscriptionVersion 
              |> Option.defaultWith (fun () -> failwith "NotificationMetadata missing SubscriptionVersion") }
    let toReconnectMetadata (baseMeta: BaseMetadata) : ReconnectMetadata =
        { MessageId = baseMeta.MessageId
          MessageType = baseMeta.MessageType
          MessageTimestamp = baseMeta.MessageTimestamp }
    let toRevocationMetadata (baseMeta: BaseMetadata) : RevocationMetadata =
        { MessageId = baseMeta.MessageId
          MessageType = baseMeta.MessageType
          MessageTimestamp = baseMeta.MessageTimestamp
          SubscriptionType =
              baseMeta.SubscriptionType
              |> Option.defaultWith (fun () -> failwith "RevocationMetadata missing SubscriptionType")
          SubscriptionVersion =
              baseMeta.SubscriptionVersion
              |> Option.defaultWith (fun () -> failwith "NotificationMetadata missing SubscriptionVersion")
        }