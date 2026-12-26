namespace OpenPlay.Match
{
    /// <summary>
    /// The reasons a game usually reacts to when Open Play refuses a match or room call. Use them with <see cref="OpenPlayException.IsRejection"/>.
    /// Open Play can send others too; <see cref="OpenPlayException.Reason"/> always has the text.
    /// </summary>
    public static class MatchReasons
    {
        /// <summary>No room fits the quick play search.</summary>
        public const string NoOpenRoom = "no_open_room";

        /// <summary>There is no such room (any more).</summary>
        public const string RoomNotFound = "room_not_found";

        /// <summary>All seats are taken.</summary>
        public const string RoomFull = "room_full";

        /// <summary>The environment has as many rooms as it allows.</summary>
        public const string RoomsFull = "rooms_full";

        /// <summary>The room was closed.</summary>
        public const string RoomClosed = "room_closed";

        /// <summary>The room was created by another version of the game.</summary>
        public const string RoomBuildMismatch = "room_build_mismatch";

        /// <summary>The password is wrong.</summary>
        public const string WrongPassword = "wrong_password";

        /// <summary>Too many wrong passwords; try again later.</summary>
        public const string PasswordRateLimited = "password_rate_limited";

        /// <summary>The player created too many rooms in a short time.</summary>
        public const string RoomCreateRateLimited = "room_create_rate_limited";

        /// <summary>The player is in another room.</summary>
        public const string InRoom = "in_room";

        /// <summary>The player is in a party; only its leader can take it into a room.</summary>
        public const string InParty = "in_party";

        /// <summary>The player is in the queue.</summary>
        public const string InQueue = "in_queue";

        /// <summary>Only the host may do this.</summary>
        public const string NotHost = "not_host";

        /// <summary>The player holds no seat in the room.</summary>
        public const string NotSeated = "not_seated";

        /// <summary>Only the leader of the party may do this.</summary>
        public const string NotPartyLeader = "not_party_leader";

        /// <summary>The party is busy with something else.</summary>
        public const string PartyBusy = "party_busy";

        /// <summary>A competitive ban is active.</summary>
        public const string CompetitiveBanned = "competitive_banned";

        /// <summary>A short penalty for declining or leaving is active.</summary>
        public const string PenaltyActive = "penalty_active";

        /// <summary>The players of the result are not the players of the room.</summary>
        public const string ResultRosterMismatch = "result_roster_mismatch";

        /// <summary>The <c>relay</c> plugin is switched off in this environment, so rooms cannot be created.</summary>
        public const string RelayUnavailable = "relay_unavailable";
    }
}
