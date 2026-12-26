namespace OpenPlay.Session
{
    /// <summary>
    /// The values of the player session state machine (the same nine states as the TypeScript <c>SessionState.status</c>).
    ///
    /// <para>A game UI tells "signed in, refreshing, needs a new sign-in, banned" apart from this single enum; there is no text comparison.</para>
    /// </summary>
    public enum SessionStatus
    {
        /// <summary>There is no session; call <c>SignInGuestAsync</c>, an email sign-in or <c>RestoreAsync</c>.</summary>
        SignedOut,

        /// <summary>A sign-in or restore call is in progress.</summary>
        Authenticating,

        /// <summary>The session is open and verified; <see cref="SessionState.PlayerId"/> and the profile fields are set.</summary>
        Authenticated,

        /// <summary>The session is being refreshed with the refresh token.</summary>
        Refreshing,

        /// <summary>The session was lost or could not be refreshed; sign in again (or call <c>RestoreAsync</c>).</summary>
        ReauthRequired,

        /// <summary>A sign-out request is in progress.</summary>
        SigningOut,

        /// <summary>The outcome of the sign-out is uncertain; the server session may still be open, and <c>LogoutAsync</c> may be retried.</summary>
        LogoutUncertain,

        /// <summary>The account is banned (<c>account_banned</c>); this is terminal and only <c>LogoutAsync</c> leaves it.</summary>
        Banned,

        /// <summary>The client was disposed; no call is accepted.</summary>
        Disposed,
    }
}
