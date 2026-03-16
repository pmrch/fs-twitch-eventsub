module TwitchEventSub.Interop.Controller

open System
open System.Threading.Tasks
open TwitchEventSub.Library
open TwitchEventSub.Types.Notification
open TwitchEventSub.Controller.EventHandler
open TwitchEventSub.Controller.TwitchController

type TwitchControllerInterop(controller: TwitchController) =
    static member CreateAsync() : Task<TwitchControllerInterop> =
        async {
            let! controller = createTwitchController()
            return TwitchControllerInterop(controller)
        }
        |> Async.StartAsTask
    
    member _.RegisterCallback(eventType: EventType, callback: Func<NotificationEvent, DateTimeOffset, Task>) =
        controller.RegisterCallback(eventType, fun evt ts ->
            callback.Invoke(evt, ts) |> Async.AwaitTask
        )
        
    member _.Start() =
        controller.Start() |> Async.StartAsTask :> Task
        
    member _.SetDevMode(httpEndpoint: string, wsEndpoint: string) : Task =
        controller.SetDevMode(httpEndpoint, wsEndpoint)
        |> Async.StartAsTask :> Task