module TwitchEventSub.Types.Cheer

type ChannelCheer = {
    IsAnonymous: bool
    UserId: string option
    UserLogin: string option
    UserName: string option
    BroadcasterUserId: string
    BroadcasterUserLogin: string 
    BroadcasterUserName: string
    Message: string
    Bits: uint32
}

