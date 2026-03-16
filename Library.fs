module TwitchEventSub.Library

open System
open System.Net.WebSockets
open System.Threading
open TwitchEventSub.Utils
open TwitchEventSub.Controller.TwitchController

/// Creates a TwitchController and connects to the WebSocket endpoint
/// Panics if environment variables are missing
let createTwitchController () =
    async {
        let config = UserConfig.fromEnv()
        let ws = new ClientWebSocket()
        
        do! ws.ConnectAsync(Uri("wss://eventsub.wss.twitch.tv/ws"), CancellationToken.None)
            |> Async.AwaitTask

        printfn "Created controller, you can add handlers with .RegisterCallback()"
        return TwitchController(config, ws)
    }