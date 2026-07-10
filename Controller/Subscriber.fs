module TwitchEventSub.Controller.Subscriber

open System
open Flurl.Http
open TwitchEventSub.Utils

let subscribeTo (eventType: string) (sessionId: string) (config: UserConfig) (url: Uri) (failMsg: string) =
    async {
        let body =
            {| ``type`` = eventType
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
                    .PostJsonAsync body
                |> Async.AwaitTask

            if response.StatusCode >= 200 && response.StatusCode < 300 then
                printfn $"✅ Subscribed to {eventType}!"
            else
                printfn $"❌ {failMsg}"
        with ex ->
            printfn $"Subscription to {eventType} failed: {ex.Message}"
    }