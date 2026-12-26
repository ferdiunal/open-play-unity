using System;
using System.Collections.Generic;

namespace OpenPlay.Match
{
    /// <summary>Which rooms to list. What is <c>null</c> does not filter.</summary>
    public sealed class RoomFilter
    {
        /// <summary><see cref="RoomPage.NextBefore"/> of the page before; <c>null</c> for the first page.</summary>
        public long? Before { get; set; }

        /// <summary>Only rooms of this version of the game.</summary>
        public string Build { get; set; }

        /// <summary>Only rooms with this mode.</summary>
        public string Mode { get; set; }

        /// <summary>Only rooms with this map.</summary>
        public string Map { get; set; }

        /// <summary>Only rooms with at least this many free seats, 1 to 10.</summary>
        public int? FreeSeats { get; set; }

        /// <summary><c>true</c> for only rooms without a password.</summary>
        public bool WithoutPassword { get; set; }
    }

    /// <summary>The room to create.</summary>
    public sealed class RoomOptions
    {
        /// <summary>The name others see: 1 to 32 characters.</summary>
        public string Name { get; set; }

        /// <summary>The map.</summary>
        public string Map { get; set; }

        /// <summary>The mode.</summary>
        public string Mode { get; set; }

        /// <summary>How many bots fill empty places, 0 to 9.</summary>
        public int Bots { get; set; }

        /// <summary>How well they play.</summary>
        public BotDifficulty BotDifficulty { get; set; } = BotDifficulty.Medium;

        /// <summary>A password of 4 to 32 characters; <c>null</c> for none.</summary>
        public string Password { get; set; }

        /// <summary>The version of the game, for example <c>1.4.0</c>. Players with another version cannot join. Needs a server with match plugin 1.2 or newer.</summary>
        public string Build { get; set; }

        /// <summary><c>true</c> to take the whole party into the room (its leader only). Needs a server with match plugin 1.2 or newer.</summary>
        public bool WithParty { get; set; }
    }

    /// <summary>How to join a room.</summary>
    public sealed class RoomJoinOptions
    {
        /// <summary>The password; <c>null</c> for a room without one.</summary>
        public string Password { get; set; }

        /// <summary>The version of the game. A room of another version refuses with <see cref="MatchReasons.RoomBuildMismatch"/>. Needs match plugin 1.2 or newer.</summary>
        public string Build { get; set; }

        /// <summary><c>true</c> to take the whole party into the room (its leader only). Needs match plugin 1.2 or newer.</summary>
        public bool WithParty { get; set; }
    }

    /// <summary>Which room quick play looks for. What is <c>null</c> does not matter.</summary>
    public sealed class QuickJoinOptions
    {
        /// <summary>The mode.</summary>
        public string Mode { get; set; }

        /// <summary>The map.</summary>
        public string Map { get; set; }

        /// <summary>The version of the game.</summary>
        public string Build { get; set; }

        /// <summary><c>true</c> to take the whole party into the room (its leader only).</summary>
        public bool WithParty { get; set; }
    }

    /// <summary>A player who holds a seat in a room.</summary>
    public sealed class RoomSeat
    {
        private RoomSeat(Guid playerId, MatchAnswer answer)
        {
            PlayerId = playerId;
            DisplayName = answer.Text("displayName");
            JoinedAtMs = answer.Long("joinedAtMs");
        }

        /// <summary>The player.</summary>
        public Guid PlayerId { get; }

        /// <summary>The name to show.</summary>
        public string DisplayName { get; }

        /// <summary>When the player sat down (Unix time in milliseconds).</summary>
        public long JoinedAtMs { get; }

        internal static RoomSeat Read(MatchAnswer answer)
        {
            var id = answer.TryId("playerId");
            return id.HasValue ? new RoomSeat(id.Value, answer) : null;
        }
    }

    /// <summary>A room as the list shows it.</summary>
    public sealed class RoomSummary
    {
        private RoomSummary(Guid roomId, MatchAnswer answer)
        {
            RoomId = roomId;
            Name = answer.Text("name");
            Map = answer.Text("map");
            Mode = answer.Text("mode");
            SeatCount = answer.Int("seatCount");
            Capacity = answer.Int("capacity");
            Bots = answer.Int("bots");
            BotDifficulty = answer.Enum("botDifficulty", MatchWire.Difficulty, BotDifficulty.Unknown);
            HasPassword = answer.Flag("hasPassword");
            HostPlayerId = answer.Id("hostPlayerId");
            HostDisplayName = answer.Text("hostDisplayName");
            Phase = answer.Enum("phase", MatchWire.Phase, RoomPhase.Unknown);
            CreatedAtMs = answer.Long("createdAtMs");
        }

        /// <summary>The room.</summary>
        public Guid RoomId { get; }

        /// <summary>Its name.</summary>
        public string Name { get; }

        /// <summary>The map.</summary>
        public string Map { get; }

        /// <summary>The mode.</summary>
        public string Mode { get; }

        /// <summary>How many seats are taken.</summary>
        public int SeatCount { get; }

        /// <summary>How many players fit.</summary>
        public int Capacity { get; }

        /// <summary>How many bots fill empty places.</summary>
        public int Bots { get; }

        /// <summary>How well they play.</summary>
        public BotDifficulty BotDifficulty { get; }

        /// <summary>Whether a password is needed.</summary>
        public bool HasPassword { get; }

        /// <summary>The host.</summary>
        public Guid HostPlayerId { get; }

        /// <summary>The name of the host.</summary>
        public string HostDisplayName { get; }

        /// <summary>The phase.</summary>
        public RoomPhase Phase { get; }

        /// <summary>When the room was created (Unix time in milliseconds).</summary>
        public long CreatedAtMs { get; }

        internal static RoomSummary Read(MatchAnswer answer)
        {
            var id = answer.TryId("roomId");
            return id.HasValue ? new RoomSummary(id.Value, answer) : null;
        }
    }

    /// <summary>A page of rooms, the newest first.</summary>
    public sealed class RoomPage
    {
        internal RoomPage(MatchAnswer answer)
        {
            Rooms = answer.List("rooms", RoomSummary.Read);
            NextBefore = answer.TryLong("nextBefore");
        }

        /// <summary>The rooms.</summary>
        public IReadOnlyList<RoomSummary> Rooms { get; }

        /// <summary>What to set as <see cref="RoomFilter.Before"/> for the next page; <c>null</c> on the last one. It can be negative.</summary>
        public long? NextBefore { get; }
    }

    /// <summary>The player holds a seat: everything <see cref="RelayRoom.JoinAsync(RoomEntry, System.Threading.CancellationToken)"/> needs.</summary>
    public sealed class RoomEntry
    {
        internal RoomEntry(Guid roomId, Guid hostPlayerId, bool created, MatchAnswer answer)
        {
            RoomId = roomId;
            HostPlayerId = hostPlayerId;
            Created = created;
            HostSceneId = answer.RequireId("hostSceneId");
            GuestSceneId = answer.RequireId("guestSceneId");
            Seats = answer.List("seats", RoomSeat.Read);
            SeatRevision = answer.TryLong("seatRev");
        }

        /// <summary>The room.</summary>
        public Guid RoomId { get; }

        /// <summary>The host: the player who created the room.</summary>
        public Guid HostPlayerId { get; }

        /// <summary><c>true</c> when this call created the room, so this player is the host.</summary>
        public bool Created { get; }

        /// <summary>The scene the host writes to.</summary>
        public Guid HostSceneId { get; }

        /// <summary>The scene the guests write to.</summary>
        public Guid GuestSceneId { get; }

        /// <summary>The players in the room; empty right after creating it (the first heartbeat answers with the host).</summary>
        public IReadOnlyList<RoomSeat> Seats { get; }

        /// <summary>The number of this seat list: a higher one is newer. <c>null</c> when the server did not send it.</summary>
        public long? SeatRevision { get; }
    }

    /// <summary>A room with its seats, for a player who holds one of them.</summary>
    public sealed class RoomDetail
    {
        internal RoomDetail(MatchAnswer answer)
        {
            var room = answer.Child("room");
            Room = room.HasValue ? RoomSummary.Read(room.Value) : null;
            HostSceneId = answer.TryId("hostSceneId") ?? Guid.Empty;
            GuestSceneId = answer.TryId("guestSceneId") ?? Guid.Empty;
            Seats = answer.List("seats", RoomSeat.Read);
            SeatRevision = answer.TryLong("seatRev");
        }

        /// <summary>The room; <c>null</c> if the answer had nothing usable about it.</summary>
        public RoomSummary Room { get; }

        /// <summary>The scene the host writes to.</summary>
        public Guid HostSceneId { get; }

        /// <summary>The scene the guests write to.</summary>
        public Guid GuestSceneId { get; }

        /// <summary>The players in the room.</summary>
        public IReadOnlyList<RoomSeat> Seats { get; }

        /// <summary>The number of this seat list: a higher one is newer. <c>null</c> when the server did not send it.</summary>
        public long? SeatRevision { get; }
    }
}
