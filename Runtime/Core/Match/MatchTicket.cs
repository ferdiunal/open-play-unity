using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using OpenPlay.Json;

namespace OpenPlay.Match
{
    /// <summary>Why a ticket was refused.</summary>
    public enum MatchTicketFailure
    {
        /// <summary>It is not a ticket.</summary>
        Malformed,

        /// <summary>It was changed, or signed for another match.</summary>
        BadMac,

        /// <summary>Its version is not supported.</summary>
        BadVersion,

        /// <summary>It is for another environment.</summary>
        WrongEnvironment,

        /// <summary>It is for another game server.</summary>
        WrongServer,

        /// <summary>It is for another match.</summary>
        WrongSession,

        /// <summary>It is too old.</summary>
        Expired,

        /// <summary>This server accepted it already.</summary>
        Replayed,
    }

    /// <summary>What a valid ticket says.</summary>
    public sealed class MatchTicketClaims
    {
        internal MatchTicketClaims(Guid environmentId, Guid sessionId, Guid playerId, Guid serverId, string team, string nonce, long expiresAtMs)
        {
            EnvironmentId = environmentId;
            SessionId = sessionId;
            PlayerId = playerId;
            ServerId = serverId;
            Team = team;
            Nonce = nonce;
            ExpiresAtMs = expiresAtMs;
        }

        /// <summary>The environment.</summary>
        public Guid EnvironmentId { get; }

        /// <summary>The match.</summary>
        public Guid SessionId { get; }

        /// <summary>The player who shows it.</summary>
        public Guid PlayerId { get; }

        /// <summary>The game server it is for.</summary>
        public Guid ServerId { get; }

        /// <summary>The team, as text.</summary>
        public string Team { get; }

        /// <summary>What makes the ticket unique.</summary>
        public string Nonce { get; }

        /// <summary>Until when it works (Unix time in milliseconds).</summary>
        public long ExpiresAtMs { get; }
    }

    /// <summary>The verdict on a ticket: <see cref="Claims"/> or a <see cref="Failure"/>.</summary>
    public sealed class MatchTicketVerdict
    {
        private MatchTicketVerdict(MatchTicketClaims claims, MatchTicketFailure? failure)
        {
            Claims = claims;
            Failure = failure;
        }

        /// <summary>Whether the ticket is good.</summary>
        public bool IsValid => Claims != null;

        /// <summary>What it says; <c>null</c> when it was refused.</summary>
        public MatchTicketClaims Claims { get; }

        /// <summary>Why it was refused; <c>null</c> when it is good.</summary>
        public MatchTicketFailure? Failure { get; }

        /// <summary>The refusal as a short text that can be logged and sent to the player, for example <c>expired</c>; <c>null</c> when the ticket is good.</summary>
        public string FailureCode => Failure.HasValue && MatchWire.TicketFailure.TryWrite(Failure.Value, out var text) ? text : null;

        internal static MatchTicketVerdict Accept(MatchTicketClaims claims) => new MatchTicketVerdict(claims, null);

        internal static MatchTicketVerdict Refuse(MatchTicketFailure failure) => new MatchTicketVerdict(null, failure);
    }

    /// <summary>
    /// Checks the tickets players show to a game server, without asking Open Play. <see cref="MatchServer"/> has one built in; use this class only for a server that does not
    /// use <see cref="MatchServer"/>.
    ///
    /// <para>It knows the secrets of the matches the server runs and remembers which tickets it accepted, so every ticket works once. After a ticket was accepted here,
    /// redeem it at Open Play as well (<see cref="MatchServer.ConsumeTicketAsync"/> does both).</para>
    /// </summary>
    public sealed class MatchTicketVerifier
    {
        /// <summary>The length of a match secret in bytes.</summary>
        public const int SecretBytes = 32;

        private const string Prefix = "opmt1";
        private const string Version = "1";
        private const int NonceBytes = 16;
        private const int MaxPayloadBytes = 1024;
        private const int MaxTicketLength = 4096;
        private static readonly string[] Keys = { "v", "e", "m", "p", "s", "t", "n", "x" };

        private readonly object _gate = new object();
        private readonly Guid _serverId;
        private readonly Guid? _environmentId;
        private readonly Func<long> _nowMs;
        private readonly IJsonCodec _codec;
        private readonly Dictionary<Guid, Session> _sessions = new Dictionary<Guid, Session>();

        private sealed class Session
        {
            internal byte[] Secret;
            internal readonly HashSet<string> Seen = new HashSet<string>(StringComparer.Ordinal);
        }

        /// <summary>Creates a verifier for one game server.</summary>
        /// <param name="serverId">The id of the server; a ticket for another one is refused.</param>
        /// <param name="environmentId">The environment; <c>null</c> to accept every one.</param>
        /// <param name="unixTimeMs">The time in milliseconds since 1970; <c>null</c> for the clock of the machine, which then has to be right.</param>
        public MatchTicketVerifier(Guid serverId, Guid? environmentId = null, Func<long> unixTimeMs = null)
            : this(serverId, environmentId, unixTimeMs, NewtonsoftJsonCodec.Instance)
        {
        }

        internal MatchTicketVerifier(Guid serverId, Guid? environmentId, Func<long> unixTimeMs, IJsonCodec codec)
        {
            _serverId = serverId;
            _environmentId = environmentId;
            _nowMs = unixTimeMs ?? UnixTimeMs;
            _codec = codec;
        }

        /// <summary>Accepts tickets for a match from now on. What was known about that match before is forgotten.</summary>
        /// <param name="sessionId">The match.</param>
        /// <param name="matchSecret">Its secret, 32 bytes.</param>
        /// <exception cref="ArgumentException">The secret has another length.</exception>
        public void BeginSession(Guid sessionId, byte[] matchSecret)
        {
            if (matchSecret == null) throw new ArgumentNullException(nameof(matchSecret));
            if (matchSecret.Length != SecretBytes) throw new ArgumentException("A match secret has 32 bytes.", nameof(matchSecret));
            lock (_gate) _sessions[sessionId] = new Session { Secret = (byte[])matchSecret.Clone() };
        }

        /// <summary>Accepts no more tickets for a match and forgets its secret.</summary>
        /// <param name="sessionId">The match.</param>
        public void EndSession(Guid sessionId)
        {
            lock (_gate)
            {
                if (!_sessions.TryGetValue(sessionId, out var session)) return;
                Array.Clear(session.Secret, 0, session.Secret.Length);
                _sessions.Remove(sessionId);
            }
        }

        /// <summary>Whether tickets for a match are accepted.</summary>
        /// <param name="sessionId">The match.</param>
        /// <returns><c>true</c> between <see cref="BeginSession"/> and <see cref="EndSession"/>.</returns>
        public bool HasSession(Guid sessionId)
        {
            lock (_gate) return _sessions.ContainsKey(sessionId);
        }

        /// <summary>Checks a ticket. A good one is remembered: the same ticket is refused the next time, whatever happened to the player.</summary>
        /// <param name="ticket">The ticket text the player sent.</param>
        /// <param name="sessionId">The match the player wants to enter.</param>
        /// <returns>The verdict; this method does not throw for a bad ticket.</returns>
        public MatchTicketVerdict Verify(string ticket, Guid sessionId)
        {
            lock (_gate)
            {
                if (!_sessions.TryGetValue(sessionId, out var session)) return MatchTicketVerdict.Refuse(MatchTicketFailure.WrongSession);
                var verdict = Check(ticket, session.Secret, _serverId, sessionId, _environmentId, _nowMs(), _codec);
                if (verdict.IsValid && !session.Seen.Add(verdict.Claims.Nonce)) return MatchTicketVerdict.Refuse(MatchTicketFailure.Replayed);
                return verdict;
            }
        }

        /// <summary>Reads a match secret as an assignment carries it: 64 lower-case hexadecimal digits or 43 characters of base64url.</summary>
        /// <param name="text">The text.</param>
        /// <param name="secret">The 32 bytes; <c>null</c> when the text is something else.</param>
        /// <returns>Whether the text was a secret.</returns>
        public static bool TryReadSecret(string text, out byte[] secret)
        {
            secret = null;
            if (text == null) return false;
            if (text.Length == SecretBytes * 2)
            {
                var bytes = new byte[SecretBytes];
                for (var i = 0; i < bytes.Length; i++)
                {
                    var high = HexDigit(text[i * 2]);
                    var low = HexDigit(text[i * 2 + 1]);
                    if (high < 0 || low < 0) return false;
                    bytes[i] = (byte)((high << 4) | low);
                }
                secret = bytes;
                return true;
            }
            var decoded = DecodeBase64Url(text);
            if (decoded == null || decoded.Length != SecretBytes) return false;
            secret = decoded;
            return true;
        }

        /// <summary>The check without any memory. The order of the checks is part of the contract with the other SDKs.</summary>
        internal static MatchTicketVerdict Check(string ticket, byte[] secret, Guid serverId, Guid sessionId, Guid? environmentId, long nowMs, IJsonCodec codec)
        {
            if (ticket == null || ticket.Length > MaxTicketLength) return Malformed();
            var parts = ticket.Split('.');
            if (parts.Length != 3 || parts[0] != Prefix || parts[1].Length == 0 || parts[2].Length == 0) return Malformed();
            var payload = DecodeBase64Url(parts[1]);
            var mac = DecodeBase64Url(parts[2]);
            if (payload == null || mac == null || mac.Length != SecretBytes) return Malformed();
            byte[] expected;
            using (var hmac = new HMACSHA256(secret)) expected = hmac.ComputeHash(Encoding.ASCII.GetBytes(Prefix + "." + parts[1]));
            if (!SameBytes(expected, mac)) return MatchTicketVerdict.Refuse(MatchTicketFailure.BadMac);

            // The payload is trusted from here on; what follows only refuses what this version cannot read.
            if (payload.Length > MaxPayloadBytes) return Malformed();
            var fields = new Dictionary<string, string>(StringComparer.Ordinal);
            try
            {
                var document = codec.Parse(new UTF8Encoding(false, true).GetString(payload));
                if (document.Kind != JsonKind.Object) return Malformed();
                var strings = true;
                foreach (var field in document.Properties())
                {
                    if (field.Value.Kind == JsonKind.String) fields[field.Key] = field.Value.GetString();
                    else strings = false;
                }
                if (!fields.TryGetValue("v", out var version)) return Malformed();
                if (version != Version) return MatchTicketVerdict.Refuse(MatchTicketFailure.BadVersion);
                if (!strings) return Malformed();
            }
            catch (Exception)
            {
                return Malformed();
            }
            if (fields.Count != Keys.Length) return Malformed();
            foreach (var key in Keys)
            {
                if (!fields.ContainsKey(key)) return Malformed();
            }
            var nonce = DecodeBase64Url(fields["n"]);
            if (!MatchAnswer.TryParseLong(fields["x"], out var expiresAtMs) || nonce == null || nonce.Length != NonceBytes || fields["t"].Length == 0) return Malformed();
            if (!MatchAnswer.TryParseId(fields["p"], out var player) || !MatchAnswer.TryParseId(fields["e"], out var environment)
                || !MatchAnswer.TryParseId(fields["m"], out var session) || !MatchAnswer.TryParseId(fields["s"], out var server))
            {
                return Malformed();
            }
            if (environmentId.HasValue && environment != environmentId.Value) return MatchTicketVerdict.Refuse(MatchTicketFailure.WrongEnvironment);
            if (server != serverId) return MatchTicketVerdict.Refuse(MatchTicketFailure.WrongServer);
            if (session != sessionId) return MatchTicketVerdict.Refuse(MatchTicketFailure.WrongSession);
            if (nowMs >= expiresAtMs) return MatchTicketVerdict.Refuse(MatchTicketFailure.Expired);
            return MatchTicketVerdict.Accept(new MatchTicketClaims(environment, session, player, server, fields["t"], fields["n"], expiresAtMs));
        }

        internal static long UnixTimeMs() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        private static MatchTicketVerdict Malformed() => MatchTicketVerdict.Refuse(MatchTicketFailure.Malformed);

        /// <summary>Takes the same time wherever the first difference is, so the time says nothing about the right signature.</summary>
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static bool SameBytes(byte[] left, byte[] right)
        {
            if (left.Length != right.Length) return false;
            var difference = 0;
            for (var i = 0; i < left.Length; i++) difference |= left[i] ^ right[i];
            return difference == 0;
        }

        private static int HexDigit(char c)
        {
            if (c >= '0' && c <= '9') return c - '0';
            return c >= 'a' && c <= 'f' ? c - 'a' + 10 : -1;
        }

        /// <summary>base64url without padding and without stray bits at the end; <c>null</c> for anything else.</summary>
        private static byte[] DecodeBase64Url(string text)
        {
            if (text.Length == 0 || text.Length % 4 == 1) return null;
            foreach (var c in text)
            {
                if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-' || c == '_')) return null;
            }
            var standard = text.Replace('-', '+').Replace('_', '/').PadRight((text.Length + 3) / 4 * 4, '=');
            var bytes = Convert.FromBase64String(standard);
            return Convert.ToBase64String(bytes) == standard ? bytes : null;
        }
    }
}
