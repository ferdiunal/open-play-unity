using System.Collections.Generic;

namespace OpenPlay.Match
{
    /// <summary>One enum and its text on the wire: the only place where one becomes the other.</summary>
    internal sealed class WireEnum<T> where T : struct
    {
        private readonly Dictionary<T, string> _texts = new Dictionary<T, string>();
        private readonly Dictionary<string, T> _values = new Dictionary<string, T>(System.StringComparer.Ordinal);

        internal WireEnum(params (T Value, string Text)[] pairs)
        {
            foreach (var pair in pairs)
            {
                _texts.Add(pair.Value, pair.Text);
                _values.Add(pair.Text, pair.Value);
            }
        }

        /// <summary>The text, or <c>false</c> for a member that never goes on the wire (<c>Unknown</c>) and for a number that is no member.</summary>
        internal bool TryWrite(T value, out string text) => _texts.TryGetValue(value, out text);

        /// <summary>The member, or <paramref name="fallback"/> for text that no member has.</summary>
        internal T Read(string text, T fallback) => text != null && _values.TryGetValue(text, out var value) ? value : fallback;
    }

    /// <summary>The wire texts of the match plugin.</summary>
    internal static class MatchWire
    {
        internal static readonly WireEnum<MatchPlayerState> PlayerState = new WireEnum<MatchPlayerState>(
            (MatchPlayerState.Idle, "idle"), (MatchPlayerState.InParty, "in_party"), (MatchPlayerState.Queued, "queued"),
            (MatchPlayerState.Accepting, "accepting"), (MatchPlayerState.InMatch, "in_match"), (MatchPlayerState.InRoom, "in_room"));

        internal static readonly WireEnum<MatchSessionState> SessionState = new WireEnum<MatchSessionState>(
            (MatchSessionState.Accepting, "accepting"), (MatchSessionState.Allocating, "allocating"), (MatchSessionState.Allocated, "allocated"),
            (MatchSessionState.Ready, "ready"), (MatchSessionState.Live, "live"), (MatchSessionState.Finished, "finished"), (MatchSessionState.Cancelled, "cancelled"));

        internal static readonly WireEnum<MatchServerState> ServerState = new WireEnum<MatchServerState>(
            (MatchServerState.Idle, "idle"), (MatchServerState.Reserved, "reserved"), (MatchServerState.Busy, "busy"), (MatchServerState.Draining, "draining"));

        internal static readonly WireEnum<MatchCancelReason> CancelReason = new WireEnum<MatchCancelReason>(
            (MatchCancelReason.Declined, "declined"), (MatchCancelReason.AcceptTimeout, "accept_timeout"), (MatchCancelReason.NoServer, "no_server"),
            (MatchCancelReason.ServerNotReady, "server_not_ready"), (MatchCancelReason.NoShow, "no_show"), (MatchCancelReason.ServerLost, "server_lost"),
            (MatchCancelReason.Operator, "operator"), (MatchCancelReason.ServerCancelled, "server_cancelled"), (MatchCancelReason.MaxDuration, "max_duration"),
            (MatchCancelReason.PlayerBanned, "player_banned"));

        internal static readonly WireEnum<MatchLeaveReason> LeaveReason = new WireEnum<MatchLeaveReason>(
            (MatchLeaveReason.Disconnected, "disconnected"), (MatchLeaveReason.Quit, "quit"), (MatchLeaveReason.Kicked, "kicked"), (MatchLeaveReason.Afk, "afk"));

        internal static readonly WireEnum<MatchOutcome> Outcome = new WireEnum<MatchOutcome>(
            (MatchOutcome.Team0Win, "team0_win"), (MatchOutcome.Team1Win, "team1_win"), (MatchOutcome.Draw, "draw"));

        internal static readonly WireEnum<MatchPlayerResult> PlayerResult = new WireEnum<MatchPlayerResult>(
            (MatchPlayerResult.Win, "win"), (MatchPlayerResult.Loss, "loss"), (MatchPlayerResult.Draw, "draw"), (MatchPlayerResult.Abandoned, "abandoned"));

        internal static readonly WireEnum<MatchRewardStatus> RewardStatus = new WireEnum<MatchRewardStatus>(
            (MatchRewardStatus.None, "none"), (MatchRewardStatus.Granted, "granted"), (MatchRewardStatus.ModuleDisabled, "module_disabled"),
            (MatchRewardStatus.Refused, "refused"), (MatchRewardStatus.NoCharacter, "no_character"));

        internal static readonly WireEnum<MatchReportCategory> ReportCategory = new WireEnum<MatchReportCategory>(
            (MatchReportCategory.Cheating, "cheating"), (MatchReportCategory.Griefing, "griefing"), (MatchReportCategory.AbusiveChat, "abusive_chat"),
            (MatchReportCategory.Afk, "afk"), (MatchReportCategory.Other, "other"));

        internal static readonly WireEnum<RoomPhase> Phase = new WireEnum<RoomPhase>(
            (RoomPhase.Lobby, "lobby"), (RoomPhase.Live, "live"), (RoomPhase.Finished, "finished"), (RoomPhase.Closed, "closed"));

        internal static readonly WireEnum<BotDifficulty> Difficulty = new WireEnum<BotDifficulty>(
            (BotDifficulty.Easy, "easy"), (BotDifficulty.Medium, "medium"), (BotDifficulty.Hard, "hard"));

        internal static readonly WireEnum<MatchCheatSignal> CheatSignal = new WireEnum<MatchCheatSignal>(
            (MatchCheatSignal.Speed, "speed"), (MatchCheatSignal.Teleport, "teleport"), (MatchCheatSignal.FireRate, "fire_rate"),
            (MatchCheatSignal.ImpossibleHit, "impossible_hit"), (MatchCheatSignal.AimSnap, "aim_snap"), (MatchCheatSignal.InputTamper, "input_tamper"),
            (MatchCheatSignal.Other, "other"));

        internal static readonly WireEnum<MatchSignalOutcome> SignalOutcome = new WireEnum<MatchSignalOutcome>(
            (MatchSignalOutcome.Created, "created"), (MatchSignalOutcome.Merged, "merged"), (MatchSignalOutcome.Deduplicated, "deduplicated"));

        internal static readonly WireEnum<MatchTicketFailure> TicketFailure = new WireEnum<MatchTicketFailure>(
            (MatchTicketFailure.Malformed, "malformed"), (MatchTicketFailure.BadMac, "bad_mac"), (MatchTicketFailure.BadVersion, "bad_version"),
            (MatchTicketFailure.WrongEnvironment, "wrong_environment"), (MatchTicketFailure.WrongServer, "wrong_server"),
            (MatchTicketFailure.WrongSession, "wrong_session"), (MatchTicketFailure.Expired, "expired"), (MatchTicketFailure.Replayed, "replayed"));

        /// <summary>The messages of the plugin; the text is the message id without <c>.input</c> / <c>.output</c>.</summary>
        internal static readonly WireEnum<MatchMessage> Message = new WireEnum<MatchMessage>(
            (MatchMessage.PlayerStateGet, "match.player.state.get"),
            (MatchMessage.PartyCreate, "match.party.create"), (MatchMessage.PartyJoin, "match.party.join"),
            (MatchMessage.PartyLeave, "match.party.leave"), (MatchMessage.PartyKick, "match.party.kick"),
            (MatchMessage.QueueJoin, "match.queue.join"), (MatchMessage.QueueLeave, "match.queue.leave"),
            (MatchMessage.SessionAccept, "match.session.accept"), (MatchMessage.SessionDecline, "match.session.decline"),
            (MatchMessage.SessionCurrentGet, "match.session.current.get"), (MatchMessage.SessionTicketGet, "match.session.ticket.get"),
            (MatchMessage.HistoryList, "match.history.list"), (MatchMessage.RatingGet, "match.rating.get"),
            (MatchMessage.LadderList, "match.ladder.list"), (MatchMessage.ReportCreate, "match.report.create"),
            (MatchMessage.RoomList, "match.room.list"), (MatchMessage.RoomCreate, "match.room.create"), (MatchMessage.RoomJoin, "match.room.join"),
            (MatchMessage.RoomQuickJoin, "match.room.quick_join"), (MatchMessage.RoomLeave, "match.room.leave"), (MatchMessage.RoomGet, "match.room.get"),
            (MatchMessage.RoomHeartbeat, "match.room.heartbeat"), (MatchMessage.RoomKick, "match.room.kick"),
            (MatchMessage.RoomFinish, "match.room.finish"), (MatchMessage.RoomClose, "match.room.close"),
            (MatchMessage.ServerRegister, "match.server.register"), (MatchMessage.ServerDeregister, "match.server.deregister"),
            (MatchMessage.ServerHeartbeat, "match.server.heartbeat"), (MatchMessage.ServerReady, "match.server.ready"),
            (MatchMessage.SessionConsume, "match.session.consume"), (MatchMessage.SessionStart, "match.session.start"),
            (MatchMessage.SessionCancel, "match.session.cancel"), (MatchMessage.SessionPlayerLeft, "match.session.player_left"),
            (MatchMessage.ResultsSubmit, "match.results.submit"), (MatchMessage.ReportSignal, "match.report.signal"));
    }

    internal enum MatchMessage
    {
        PlayerStateGet,
        PartyCreate,
        PartyJoin,
        PartyLeave,
        PartyKick,
        QueueJoin,
        QueueLeave,
        SessionAccept,
        SessionDecline,
        SessionCurrentGet,
        SessionTicketGet,
        HistoryList,
        RatingGet,
        LadderList,
        ReportCreate,
        RoomList,
        RoomCreate,
        RoomJoin,
        RoomQuickJoin,
        RoomLeave,
        RoomGet,
        RoomHeartbeat,
        RoomKick,
        RoomFinish,
        RoomClose,
        ServerRegister,
        ServerDeregister,
        ServerHeartbeat,
        ServerReady,
        SessionConsume,
        SessionStart,
        SessionCancel,
        SessionPlayerLeft,
        ResultsSubmit,
        ReportSignal,
    }
}
