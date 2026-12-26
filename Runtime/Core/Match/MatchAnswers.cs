using System;
using System.Collections.Generic;
using OpenPlay.Json;

namespace OpenPlay.Match
{
    /// <summary>Where a game server listens.</summary>
    public sealed class MatchEndpoint
    {
        private MatchEndpoint(string enet, string webSocket)
        {
            Enet = enet;
            WebSocket = webSocket;
        }

        /// <summary>The address for desktop and mobile players, for example <c>203.0.113.7:7777</c>.</summary>
        public string Enet { get; }

        /// <summary>The <c>wss</c> address for players in a browser; <c>null</c> when the server has none.</summary>
        public string WebSocket { get; }

        internal static MatchEndpoint Read(MatchAnswer answer) => new MatchEndpoint(answer.Text("enet"), answer.TryText("wss"));
    }

    /// <summary>What one poll of the player's matchmaking state said.</summary>
    public sealed class MatchSnapshot
    {
        internal MatchSnapshot(MatchAnswer answer)
        {
            Raw = answer.Raw;
            State = answer.Enum("state", MatchWire.PlayerState, MatchPlayerState.Unknown);
            PenaltyUntilMs = answer.Long("penaltyUntilMs");
            BanUntilMs = answer.Long("banUntilMs");
            ServerNowMs = answer.Long("serverNowMs");
            if (State == MatchPlayerState.InRoom) RoomId = answer.TryId("roomId");
            Mode = string.Empty;
            Map = string.Empty;
            var session = answer.Child("session");
            if (session.HasValue)
            {
                SessionId = session.Value.TryId("sessionId");
                SessionState = session.Value.Enum("state", MatchWire.SessionState, MatchSessionState.Unknown);
                Mode = session.Value.Text("mode");
                Map = session.Value.Text("map");
                AcceptDeadlineMs = session.Value.Long("acceptDeadlineMs");
                Accepted = session.Value.Flag("accepted");
                AcceptedCount = session.Value.Int("acceptedCount");
                PlayerCount = session.Value.Int("playerCount");
            }
            var party = answer.Child("party");
            if (party.HasValue) Party = MatchParty.Read(party.Value);
            var queue = answer.Child("queue");
            if (queue.HasValue)
            {
                QueueWaitMs = queue.Value.Long("waitMs");
                if (Mode.Length == 0) Mode = queue.Value.Text("mode");
            }
        }

        /// <summary>What the player is doing.</summary>
        public MatchPlayerState State { get; }

        /// <summary>The match the player belongs to; <c>null</c> without one.</summary>
        public Guid? SessionId { get; }

        /// <summary>The state of that match; <see cref="MatchSessionState.Unknown"/> without one.</summary>
        public MatchSessionState SessionState { get; }

        /// <summary>The mode of the match, or of the queue while searching; empty without either.</summary>
        public string Mode { get; }

        /// <summary>The map of the match; empty without one.</summary>
        public string Map { get; }

        /// <summary>Until when the match can be accepted (Unix time in milliseconds); 0 without one.</summary>
        public long AcceptDeadlineMs { get; }

        /// <summary>Whether this player accepted already.</summary>
        public bool Accepted { get; }

        /// <summary>How many players accepted.</summary>
        public int AcceptedCount { get; }

        /// <summary>How many players the match has.</summary>
        public int PlayerCount { get; }

        /// <summary>Until when the player may not join the queue (Unix time in milliseconds); 0 without a penalty.</summary>
        public long PenaltyUntilMs { get; }

        /// <summary>Until when the player is banned from matches (Unix time in milliseconds); 0 without a ban.</summary>
        public long BanUntilMs { get; }

        /// <summary>The time of the server when it answered (Unix time in milliseconds). Compare the other times with this one, not with the clock of the device.</summary>
        public long ServerNowMs { get; }

        /// <summary>The room the player holds a seat in; <c>null</c> without one.</summary>
        public Guid? RoomId { get; }

        /// <summary>The party of the player; <c>null</c> without one.</summary>
        public MatchParty Party { get; }

        /// <summary>How long the player has been searching, in milliseconds.</summary>
        public long QueueWaitMs { get; }

        /// <summary>The whole answer, for fields this version of the SDK does not know.</summary>
        public JsonValue Raw { get; }

        internal bool SessionIsReady => SessionState == MatchSessionState.Ready || SessionState == MatchSessionState.Live;

        /// <summary>Nothing changes soon, so polling can stop.</summary>
        internal bool IsResting => State == MatchPlayerState.Idle || SessionIsReady || SessionState == MatchSessionState.Finished || SessionState == MatchSessionState.Cancelled;

        internal bool LooksLike(MatchSnapshot other)
        {
            return other != null && State == other.State && SessionId == other.SessionId && SessionState == other.SessionState && RoomId == other.RoomId;
        }
    }

    /// <summary>A party.</summary>
    public sealed class MatchParty
    {
        private MatchParty(MatchAnswer answer)
        {
            PartyId = answer.Id("partyId");
            Code = answer.Text("code");
            LeaderId = answer.Id("leaderId");
            Mode = answer.Text("mode");
            Capacity = answer.Int("capacity");
            Members = answer.Ids("members");
        }

        /// <summary>The party.</summary>
        public Guid PartyId { get; }

        /// <summary>The code others join with.</summary>
        public string Code { get; }

        /// <summary>Who leads the party.</summary>
        public Guid LeaderId { get; }

        /// <summary>The mode the party is for.</summary>
        public string Mode { get; }

        /// <summary>How many players fit.</summary>
        public int Capacity { get; }

        /// <summary>The players in the party.</summary>
        public IReadOnlyList<Guid> Members { get; }

        internal static MatchParty Read(MatchAnswer answer) => new MatchParty(answer);
    }

    /// <summary>The player is in the queue.</summary>
    public sealed class MatchQueueEntry
    {
        internal MatchQueueEntry(MatchAnswer answer)
        {
            Mode = answer.Text("mode");
            Region = answer.Text("region");
            EnqueuedAtMs = answer.Long("enqueuedAtMs");
            Players = answer.Int("players");
        }

        /// <summary>The mode that is searched.</summary>
        public string Mode { get; }

        /// <summary>The region that is searched first.</summary>
        public string Region { get; }

        /// <summary>When the search began (Unix time in milliseconds).</summary>
        public long EnqueuedAtMs { get; }

        /// <summary>How many players search together (the party).</summary>
        public int Players { get; }
    }

    /// <summary>What accepting or declining a match led to.</summary>
    public sealed class MatchAcceptance
    {
        internal MatchAcceptance(MatchAnswer answer)
        {
            State = answer.Enum("state", MatchWire.SessionState, MatchSessionState.Unknown);
            AcceptedCount = answer.Int("acceptedCount");
            PlayerCount = answer.Int("playerCount");
        }

        /// <summary>The state of the match.</summary>
        public MatchSessionState State { get; }

        /// <summary>How many players accepted.</summary>
        public int AcceptedCount { get; }

        /// <summary>How many players the match has.</summary>
        public int PlayerCount { get; }
    }

    /// <summary>A player of a match.</summary>
    public sealed class MatchRosterPlayer
    {
        private MatchRosterPlayer(MatchAnswer answer)
        {
            PlayerId = answer.Id("playerId");
            DisplayName = answer.Text("displayName");
            Team = answer.Int("team");
            Slot = answer.Int("slot");
            Connected = answer.Flag("connected");
        }

        /// <summary>The player.</summary>
        public Guid PlayerId { get; }

        /// <summary>The name to show; empty in the roster a game server gets.</summary>
        public string DisplayName { get; }

        /// <summary>The team, 0 or 1.</summary>
        public int Team { get; }

        /// <summary>The place in the team.</summary>
        public int Slot { get; }

        /// <summary>Whether the player reached the game server.</summary>
        public bool Connected { get; }

        internal static MatchRosterPlayer Read(MatchAnswer answer) => new MatchRosterPlayer(answer);
    }

    /// <summary>The current match of the player.</summary>
    public sealed class MatchSession
    {
        private MatchSession(MatchAnswer answer)
        {
            SessionId = answer.RequireId("sessionId");
            State = answer.Enum("state", MatchWire.SessionState, MatchSessionState.Unknown);
            Mode = answer.Text("mode");
            Map = answer.Text("map");
            Team = answer.Int("team");
            Slot = answer.Int("slot");
            AcceptDeadlineMs = answer.Long("acceptDeadlineMs");
            ConnectDeadlineMs = answer.TryLong("connectDeadlineMs");
            StartedAtMs = answer.TryLong("startedAtMs");
            Roster = answer.List("roster", MatchRosterPlayer.Read);
            var server = answer.Child("server");
            if (server.HasValue) Server = MatchEndpoint.Read(server.Value);
        }

        /// <summary>The match.</summary>
        public Guid SessionId { get; }

        /// <summary>Its state.</summary>
        public MatchSessionState State { get; }

        /// <summary>The mode.</summary>
        public string Mode { get; }

        /// <summary>The map.</summary>
        public string Map { get; }

        /// <summary>The team of this player.</summary>
        public int Team { get; }

        /// <summary>The place of this player in the team.</summary>
        public int Slot { get; }

        /// <summary>Until when the match can be accepted (Unix time in milliseconds).</summary>
        public long AcceptDeadlineMs { get; }

        /// <summary>Until when the players have to connect; <c>null</c> before the server is ready.</summary>
        public long? ConnectDeadlineMs { get; }

        /// <summary>When the match started; <c>null</c> before.</summary>
        public long? StartedAtMs { get; }

        /// <summary>The players of the match.</summary>
        public IReadOnlyList<MatchRosterPlayer> Roster { get; }

        /// <summary>The game server; <c>null</c> before one is ready.</summary>
        public MatchEndpoint Server { get; }

        /// <summary>Reads the answer; <c>null</c> when the player is in no match.</summary>
        internal static MatchSession Read(MatchAnswer answer)
        {
            var session = answer.Child("session");
            return session.HasValue ? new MatchSession(session.Value) : null;
        }
    }

    /// <summary>The ticket a player shows to the game server. It works once and only for a short time; ask for a new one for every attempt to connect.</summary>
    public sealed class MatchEntryTicket
    {
        internal MatchEntryTicket(MatchAnswer answer)
        {
            var ticket = answer.TryText("ticket");
            if (string.IsNullOrEmpty(ticket)) throw new OpenPlayException(ErrorKind.Contract, null, 1, "no_ticket", "match.ticket");
            Ticket = ticket;
            var endpoint = answer.Child("endpoint");
            if (endpoint.HasValue) Endpoint = MatchEndpoint.Read(endpoint.Value);
            ExpiresAtMs = answer.Long("expiresAtMs");
        }

        /// <summary>The ticket text. Do not log it.</summary>
        public string Ticket { get; }

        /// <summary>The game server to connect to; <c>null</c> if the answer had none.</summary>
        public MatchEndpoint Endpoint { get; }

        /// <summary>Until when it works (Unix time in milliseconds).</summary>
        public long ExpiresAtMs { get; }

        /// <summary>Text without the ticket.</summary>
        /// <returns>A text that can be logged.</returns>
        public override string ToString() => "MatchEntryTicket";
    }

    /// <summary>The score of a team.</summary>
    public sealed class MatchTeamScore
    {
        /// <summary>Creates the score.</summary>
        /// <param name="team">The team, 0 or 1.</param>
        /// <param name="score">Its score.</param>
        public MatchTeamScore(int team, int score)
        {
            Team = team;
            Score = score;
        }

        /// <summary>The team, 0 or 1.</summary>
        public int Team { get; }

        /// <summary>Its score.</summary>
        public int Score { get; }

        internal static MatchTeamScore Read(MatchAnswer answer) => new MatchTeamScore(answer.Int("team"), answer.Int("score"));
    }

    /// <summary>One match the player finished.</summary>
    public sealed class MatchHistoryEntry
    {
        private MatchHistoryEntry(MatchAnswer answer)
        {
            SessionId = answer.Id("sessionId");
            Mode = answer.Text("mode");
            Map = answer.Text("map");
            Season = answer.Text("season");
            EndedAtMs = answer.Long("endedAtMs");
            DurationMs = answer.Long("durationMs");
            Team = answer.Int("team");
            Outcome = answer.Enum("outcome", MatchWire.Outcome, MatchOutcome.Unknown);
            PlayerResult = answer.Enum("result", MatchWire.PlayerResult, MatchPlayerResult.Unknown);
            var stats = answer.Child("stats");
            if (stats.HasValue)
            {
                Kills = stats.Value.Int("kills");
                Deaths = stats.Value.Int("deaths");
                Assists = stats.Value.Int("assists");
                Score = stats.Value.Int("score");
            }
            Teams = answer.List("teams", MatchTeamScore.Read);
            Rated = answer.Flag("rated");
            RatingBefore = answer.Long("ratingBefore");
            RatingDelta = answer.Int("ratingDelta");
            RatingAfter = answer.Long("ratingAfter");
            var reward = answer.Child("reward");
            if (reward.HasValue) Reward = MatchReward.Read(reward.Value);
        }

        /// <summary>The match.</summary>
        public Guid SessionId { get; }

        /// <summary>The mode.</summary>
        public string Mode { get; }

        /// <summary>The map.</summary>
        public string Map { get; }

        /// <summary>The season it counted for.</summary>
        public string Season { get; }

        /// <summary>When it ended (Unix time in milliseconds).</summary>
        public long EndedAtMs { get; }

        /// <summary>How long it took, in milliseconds.</summary>
        public long DurationMs { get; }

        /// <summary>The team of the player.</summary>
        public int Team { get; }

        /// <summary>Who won.</summary>
        public MatchOutcome Outcome { get; }

        /// <summary>What that meant for the player.</summary>
        public MatchPlayerResult PlayerResult { get; }

        /// <summary>Kills of the player.</summary>
        public int Kills { get; }

        /// <summary>Deaths of the player.</summary>
        public int Deaths { get; }

        /// <summary>Assists of the player.</summary>
        public int Assists { get; }

        /// <summary>Score of the player.</summary>
        public int Score { get; }

        /// <summary>The scores of the teams.</summary>
        public IReadOnlyList<MatchTeamScore> Teams { get; }

        /// <summary>Whether the match changed the rating.</summary>
        public bool Rated { get; }

        /// <summary>The rating before the match.</summary>
        public long RatingBefore { get; }

        /// <summary>How much the rating changed.</summary>
        public int RatingDelta { get; }

        /// <summary>The rating after the match.</summary>
        public long RatingAfter { get; }

        /// <summary>What the player got for it; <c>null</c> if the answer had nothing about it.</summary>
        public MatchReward Reward { get; }

        internal static MatchHistoryEntry Read(MatchAnswer answer) => new MatchHistoryEntry(answer);
    }

    /// <summary>The reward of a match.</summary>
    public sealed class MatchReward
    {
        private MatchReward(MatchAnswer answer)
        {
            Currency = answer.Text("currency");
            AmountMinor = answer.Long("amountMinor");
            Xp = answer.Long("xp");
            Wallet = answer.Enum("wallet", MatchWire.RewardStatus, MatchRewardStatus.Unknown);
            XpStatus = answer.Enum("xpStatus", MatchWire.RewardStatus, MatchRewardStatus.Unknown);
        }

        /// <summary>The currency.</summary>
        public string Currency { get; }

        /// <summary>The amount in the smallest unit of the currency.</summary>
        public long AmountMinor { get; }

        /// <summary>The experience points.</summary>
        public long Xp { get; }

        /// <summary>What happened to the currency.</summary>
        public MatchRewardStatus Wallet { get; }

        /// <summary>What happened to the experience points.</summary>
        public MatchRewardStatus XpStatus { get; }

        internal static MatchReward Read(MatchAnswer answer) => new MatchReward(answer);
    }

    /// <summary>A page of finished matches, the newest first.</summary>
    public sealed class MatchHistoryPage
    {
        internal MatchHistoryPage(MatchAnswer answer)
        {
            Items = answer.List("items", MatchHistoryEntry.Read);
            NextBefore = answer.TryLong("nextBefore");
        }

        /// <summary>The matches.</summary>
        public IReadOnlyList<MatchHistoryEntry> Items { get; }

        /// <summary>What to ask for to get the next page; <c>null</c> on the last one.</summary>
        public long? NextBefore { get; }
    }

    /// <summary>The rating of the player in one mode.</summary>
    public sealed class MatchRating
    {
        internal MatchRating(MatchAnswer answer)
        {
            Mode = answer.Text("mode");
            Season = answer.Text("season");
            Rated = answer.Flag("rated");
            Rating = answer.Long("rating");
            Matches = answer.Int("matches");
            Wins = answer.Int("wins");
            Draws = answer.Int("draws");
            Losses = answer.Int("losses");
        }

        /// <summary>The mode.</summary>
        public string Mode { get; }

        /// <summary>The season.</summary>
        public string Season { get; }

        /// <summary>Whether matches of this mode change a rating.</summary>
        public bool Rated { get; }

        /// <summary>The rating.</summary>
        public long Rating { get; }

        /// <summary>Matches this season.</summary>
        public int Matches { get; }

        /// <summary>Matches won.</summary>
        public int Wins { get; }

        /// <summary>Matches without a winner.</summary>
        public int Draws { get; }

        /// <summary>Matches lost.</summary>
        public int Losses { get; }
    }

    /// <summary>One line of the ladder.</summary>
    public sealed class MatchLadderEntry
    {
        private MatchLadderEntry(MatchAnswer answer)
        {
            Rank = answer.Int("rank");
            PlayerId = answer.Id("playerId");
            DisplayName = answer.Text("displayName");
            Rating = answer.Long("rating");
            Matches = answer.Int("matches");
            Wins = answer.Int("wins");
        }

        /// <summary>The place, starting at 1.</summary>
        public int Rank { get; }

        /// <summary>The player.</summary>
        public Guid PlayerId { get; }

        /// <summary>The name to show.</summary>
        public string DisplayName { get; }

        /// <summary>The rating.</summary>
        public long Rating { get; }

        /// <summary>Matches this season.</summary>
        public int Matches { get; }

        /// <summary>Matches won.</summary>
        public int Wins { get; }

        internal static MatchLadderEntry Read(MatchAnswer answer) => new MatchLadderEntry(answer);
    }

    /// <summary>The best players of a mode.</summary>
    public sealed class MatchLadder
    {
        internal MatchLadder(MatchAnswer answer)
        {
            Mode = answer.Text("mode");
            Season = answer.Text("season");
            Rated = answer.Flag("rated");
            Entries = answer.List("entries", MatchLadderEntry.Read);
        }

        /// <summary>The mode.</summary>
        public string Mode { get; }

        /// <summary>The season.</summary>
        public string Season { get; }

        /// <summary>Whether matches of this mode change a rating.</summary>
        public bool Rated { get; }

        /// <summary>The lines, the best player first.</summary>
        public IReadOnlyList<MatchLadderEntry> Entries { get; }
    }

    /// <summary>The line of one player in a result. Every player of the match needs exactly one.</summary>
    public sealed class MatchPlayerReport
    {
        /// <summary>Creates the line.</summary>
        /// <param name="playerId">The player.</param>
        /// <param name="team">The team the player played for, 0 or 1.</param>
        /// <param name="kills">Kills.</param>
        /// <param name="deaths">Deaths.</param>
        /// <param name="assists">Assists.</param>
        /// <param name="score">Score.</param>
        public MatchPlayerReport(Guid playerId, int team, int kills, int deaths, int assists, int score)
        {
            PlayerId = playerId;
            Team = team;
            Kills = kills;
            Deaths = deaths;
            Assists = assists;
            Score = score;
        }

        /// <summary>The player.</summary>
        public Guid PlayerId { get; }

        /// <summary>The team, 0 or 1.</summary>
        public int Team { get; }

        /// <summary>Kills.</summary>
        public int Kills { get; }

        /// <summary>Deaths.</summary>
        public int Deaths { get; }

        /// <summary>Assists.</summary>
        public int Assists { get; }

        /// <summary>Score.</summary>
        public int Score { get; }
    }

    /// <summary>The result of a match: who won, how long it took, one score per team and one line per player.</summary>
    public sealed class MatchResult
    {
        /// <summary>Creates the result.</summary>
        /// <param name="outcome">Who won.</param>
        /// <param name="durationMs">How long it took, in milliseconds: 0 to 24 hours.</param>
        /// <param name="teams">One score for each of the two teams.</param>
        /// <param name="players">One line for each player.</param>
        public MatchResult(MatchOutcome outcome, long durationMs, IEnumerable<MatchTeamScore> teams, IEnumerable<MatchPlayerReport> players)
        {
            Outcome = outcome;
            DurationMs = durationMs;
            Teams = new List<MatchTeamScore>(teams ?? throw new ArgumentNullException(nameof(teams)));
            Players = new List<MatchPlayerReport>(players ?? throw new ArgumentNullException(nameof(players)));
        }

        /// <summary>Who won.</summary>
        public MatchOutcome Outcome { get; }

        /// <summary>How long it took, in milliseconds.</summary>
        public long DurationMs { get; }

        /// <summary>The scores of the teams.</summary>
        public IReadOnlyList<MatchTeamScore> Teams { get; }

        /// <summary>The lines of the players.</summary>
        public IReadOnlyList<MatchPlayerReport> Players { get; }
    }
}
