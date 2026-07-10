module TwitchEventSub.Library

open TwitchEventSub.Utils
open TwitchEventSub.Controller.TwitchController

/// Creates a TwitchController and connects to the WebSocket endpoint
/// Panics if environment variables are missing
let createTwitchController () = async {
    let config: UserConfig = UserConfig.fromEnv()
    printfn "Created controller, you can add handlers with .RegisterCallback()"
    return TwitchController config
}