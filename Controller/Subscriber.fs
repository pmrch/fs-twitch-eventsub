module TwitchEventSub.Controller.Subscriber

open System
open Flurl.Http
open TwitchEventSub.Utils

let subscribeToChat (sessionId: string) (config: UserConfig) (url: Uri) =
    async {
        let body =
            {| ``type`` = "channel.chat.message"
               version = "1"
               condition =
                {| broadcaster_user_id = config.BroadcasterId
                   user_id = config.UserId |}
               transport =
                {| method = "websocket"
                   session_id = sessionId |} |}

        try
            let! response =
                url
                    .AllowAnyHttpStatus()
                    .WithHeader("Authorization", $"Bearer {config.UserToken}")
                    .WithHeader("Client-Id", config.ClientId)
                    .WithHeader("Content-Type", "application/json")
                    .PostJsonAsync
                    body
                |> Async.AwaitTask

            if response.StatusCode >= 200 && response.StatusCode < 300 then
                printfn "✅ Subscribed to channel.chat.message!"
            else
                printfn "❌ Subscription failed to chat (On dev mode it is expected to fail)"
        with ex ->
            printfn $"Chat subscription failed: {ex.Message}"

    }

let subscribeToBits (sessionId: string) (config: UserConfig) (url: Uri) =
    async {
        let body =
            {| ``type`` = "channel.cheer"
               version = "1"
               condition =
                {| broadcaster_user_id = config.BroadcasterId
                   user_id = config.UserId |}
               transport =
                {| method = "websocket"
                   session_id = sessionId |} |}

        try
            let! response =
                url
                    .AllowAnyHttpStatus()
                    .WithHeader("Authorization", $"Bearer {config.UserToken}")
                    .WithHeader("Client-Id", config.ClientId)
                    .WithHeader("Content-Type", "application/json")
                    .PostJsonAsync
                    body
                |> Async.AwaitTask

            if response.StatusCode >= 200 && response.StatusCode < 300 then
                printfn "✅ Subscribed to channel.cheer!"
            else
                printfn "❌ Subscription failed to cheer"
        with ex ->
            printfn $"Bits subscription failed: {ex.Message}"
    }
