using System;
using System.Globalization;

namespace OpenPlay.Session
{
    /// <summary>
    /// A snapshot of the player session without secrets.
    ///
    /// <para>The UI reads the session status and identity from this object. Session and refresh tokens, the bootstrap secret and passwords NEVER enter it;
    /// <see cref="ToString"/> writes only the status and the generation (no personal data, email included).
    /// While no session is open the identity and profile fields are <c>null</c> (the profile is forgotten).</para>
    /// </summary>
    public sealed class SessionState
    {
        internal SessionState(
            SessionStatus status,
            Guid environmentId,
            long generation,
            Guid? playerId = null,
            Guid? sessionId = null,
            bool? isGuest = null,
            string displayName = null,
            string email = null)
        {
            Status = status;
            EnvironmentId = environmentId;
            Generation = generation;
            PlayerId = playerId;
            SessionId = sessionId;
            IsGuest = isGuest;
            DisplayName = displayName;
            Email = email;
        }

        /// <summary>The state machine value.</summary>
        public SessionStatus Status { get; }

        /// <summary>The environment id the client is bound to.</summary>
        public Guid EnvironmentId { get; }

        /// <summary>The scope generation: it increases every time a session is established, ended or renewed, and fences off stale operations.</summary>
        public long Generation { get; }

        /// <summary>The player id; set only while <see cref="SessionStatus.Authenticated"/>.</summary>
        public Guid? PlayerId { get; }

        /// <summary>The server session id; set only while <see cref="SessionStatus.Authenticated"/>.</summary>
        public Guid? SessionId { get; }

        /// <summary>Whether the session is a guest session (<c>null</c>: the server did not say, or there is no session).</summary>
        public bool? IsGuest { get; }

        /// <summary>The display name (<c>null</c> when there is no profile read or it is invalid).</summary>
        public string DisplayName { get; }

        /// <summary>The email address (<c>null</c> for guests and for sessions without an email).</summary>
        public string Email { get; }

        /// <summary>Only the status and the generation; tokens, email and name are not written.</summary>
        /// <returns>A summary without secrets.</returns>
        public override string ToString()
        {
            return "SessionState(status=" + Status + ", generation=" + Generation.ToString(CultureInfo.InvariantCulture) + ")";
        }
    }
}
