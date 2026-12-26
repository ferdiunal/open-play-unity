namespace OpenPlay.Match
{
    /// <summary>What the player is doing in matchmaking.</summary>
    public enum MatchPlayerState
    {
        /// <summary>A state this version of the SDK does not know.</summary>
        Unknown,

        /// <summary>Not in a party, queue, match or room.</summary>
        Idle,

        /// <summary>In a party that is not searching.</summary>
        InParty,

        /// <summary>In the queue.</summary>
        Queued,

        /// <summary>A match was found and waits to be accepted.</summary>
        Accepting,

        /// <summary>In a match on a game server.</summary>
        InMatch,

        /// <summary>Holds a seat in a room.</summary>
        InRoom,
    }

    /// <summary>The state of a match on a game server.</summary>
    public enum MatchSessionState
    {
        /// <summary>No match, or a state this version of the SDK does not know.</summary>
        Unknown,

        /// <summary>Waits until every player accepted.</summary>
        Accepting,

        /// <summary>Looks for a game server.</summary>
        Allocating,

        /// <summary>A game server was found and loads the map.</summary>
        Allocated,

        /// <summary>The players can connect.</summary>
        Ready,

        /// <summary>The match runs.</summary>
        Live,

        /// <summary>The match is over and has a result.</summary>
        Finished,

        /// <summary>The match was cancelled.</summary>
        Cancelled,
    }

    /// <summary>What a game server reports about itself.</summary>
    public enum MatchServerState
    {
        /// <summary>Free; can take a match.</summary>
        Idle,

        /// <summary>Set by Open Play while a match is assigned. A server cannot report it.</summary>
        Reserved,

        /// <summary>Runs a match.</summary>
        Busy,

        /// <summary>Shuts down after the current match and takes no new one.</summary>
        Draining,
    }

    /// <summary>Why a match was cancelled.</summary>
    public enum MatchCancelReason
    {
        /// <summary>A player declined.</summary>
        Declined,

        /// <summary>Not everybody accepted in time.</summary>
        AcceptTimeout,

        /// <summary>No game server was free.</summary>
        NoServer,

        /// <summary>The game server did not get ready in time.</summary>
        ServerNotReady,

        /// <summary>Too few players connected.</summary>
        NoShow,

        /// <summary>The game server stopped answering.</summary>
        ServerLost,

        /// <summary>An operator cancelled it.</summary>
        Operator,

        /// <summary>The game server cancelled it.</summary>
        ServerCancelled,

        /// <summary>It ran longer than allowed.</summary>
        MaxDuration,

        /// <summary>A player was banned.</summary>
        PlayerBanned,
    }

    /// <summary>Why a player left a match.</summary>
    public enum MatchLeaveReason
    {
        /// <summary>The connection was lost.</summary>
        Disconnected,

        /// <summary>The player quit.</summary>
        Quit,

        /// <summary>The server removed the player.</summary>
        Kicked,

        /// <summary>The player did nothing for too long.</summary>
        Afk,
    }

    /// <summary>Who won.</summary>
    public enum MatchOutcome
    {
        /// <summary>A result this version of the SDK does not know. It cannot be submitted.</summary>
        Unknown,

        /// <summary>Team 0 won.</summary>
        Team0Win,

        /// <summary>Team 1 won.</summary>
        Team1Win,

        /// <summary>Nobody won.</summary>
        Draw,
    }

    /// <summary>What a match meant for the player.</summary>
    public enum MatchPlayerResult
    {
        /// <summary>A result this version of the SDK does not know.</summary>
        Unknown,

        /// <summary>Won.</summary>
        Win,

        /// <summary>Lost.</summary>
        Loss,

        /// <summary>Nobody won.</summary>
        Draw,

        /// <summary>The player left before the end.</summary>
        Abandoned,
    }

    /// <summary>What happened to a reward of a match.</summary>
    public enum MatchRewardStatus
    {
        /// <summary>A status this version of the SDK does not know.</summary>
        Unknown,

        /// <summary>There was no reward.</summary>
        None,

        /// <summary>The player got it.</summary>
        Granted,

        /// <summary>The module that gives it is switched off.</summary>
        ModuleDisabled,

        /// <summary>The module refused it.</summary>
        Refused,

        /// <summary>The player has no character to give it to.</summary>
        NoCharacter,
    }

    /// <summary>What a player is reported for.</summary>
    public enum MatchReportCategory
    {
        /// <summary>Cheating.</summary>
        Cheating,

        /// <summary>Playing against the own team.</summary>
        Griefing,

        /// <summary>Abusive chat.</summary>
        AbusiveChat,

        /// <summary>Doing nothing.</summary>
        Afk,

        /// <summary>Something else.</summary>
        Other,
    }

    /// <summary>The phase of a room.</summary>
    public enum RoomPhase
    {
        /// <summary>A phase this version of the SDK does not know. A host cannot report it.</summary>
        Unknown,

        /// <summary>The players gather.</summary>
        Lobby,

        /// <summary>The match runs.</summary>
        Live,

        /// <summary>The match has a result.</summary>
        Finished,

        /// <summary>The room is gone.</summary>
        Closed,
    }

    /// <summary>How well the bots of a room play.</summary>
    public enum BotDifficulty
    {
        /// <summary>A difficulty this version of the SDK does not know. A room cannot be created with it.</summary>
        Unknown,

        /// <summary>Easy.</summary>
        Easy,

        /// <summary>Medium.</summary>
        Medium,

        /// <summary>Hard.</summary>
        Hard,
    }

    /// <summary>What a game server saw that looks like cheating.</summary>
    public enum MatchCheatSignal
    {
        /// <summary>Moved too fast.</summary>
        Speed,

        /// <summary>Jumped to another place.</summary>
        Teleport,

        /// <summary>Fired too fast.</summary>
        FireRate,

        /// <summary>Hit something that cannot be hit.</summary>
        ImpossibleHit,

        /// <summary>Aimed faster than a person can.</summary>
        AimSnap,

        /// <summary>Sent inputs that the game cannot produce.</summary>
        InputTamper,

        /// <summary>Something else.</summary>
        Other,
    }

    /// <summary>What Open Play did with a cheat signal.</summary>
    public enum MatchSignalOutcome
    {
        /// <summary>An answer this version of the SDK does not know.</summary>
        Unknown,

        /// <summary>It started a new report.</summary>
        Created,

        /// <summary>It was added to the report of the same player and kind.</summary>
        Merged,

        /// <summary>It said nothing new and was not written.</summary>
        Deduplicated,
    }
}
