module TwitchEventSub.Types.ChatMessage

open TwitchEventSub.Types.Shared

// This is an enum
type MessageType =
    | Text
    | ChannelPointsHighlighted
    | ChannelPointsSubOnly
    | UserIntro
    | PowerUpsMessageEffect
    | PowerUpsGigantifiedEmote

// This is a struct
type Badge =
    { SetId: string
      Id: string
      Info: string }

// This is a struct
type Cheermote =
    { Prefix: string
      Bits: uint32
      Tier: uint32 }

// This is a struct
type Emote =
    { Id: string
      SetId: string
      OwnerId: string
      Format: List<string> }

// This is a struct
type Mention =
    { Id: string
      Name: string
      Login: string }

// This is a struct
type Fragment =
    { Type: string
      Text: string
      Cheermote: Cheermote option
      Emote: Emote option
      Mention: Mention option }

// This is a struct
type ChatMessage =
    { Text: string
      Fragments: List<Fragment> }

// This is a struct
type Reply =
    { ParentMessageId: string
      ParentMessageBody: string
      ParentUserId: string
      ParentUserName: string
      ParentUserLogin: string
      ThreadMessageId: string
      ThreadUserId: string
      ThreadUserName: string
      ThreadUserLogin: string }

// This is a struct
type ChannelChatMessage =
    { BroadcasterUserId: string
      BroadcasterUserName: string
      BroadcasterUserLogin: string
      ChatterUserId: string
      ChatterUserName: string
      ChatterUserLogin: string
      MessageId: MessageId
      Message: ChatMessage
      MessageType: MessageType
      Badges: Badge list
      Reply: Reply option
      ChannelPointsCustomRewardId: string option
      SourceBroadcasterUserId: string option
      SourceBroadcasterUserName: string option
      SourceBroadcasterUserLogin: string option
      SourceMessageId: string option
      SourceBadges: Badge list option
      IsSourceOnly: bool option }
