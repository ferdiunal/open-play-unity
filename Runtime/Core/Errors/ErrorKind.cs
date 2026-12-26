namespace OpenPlay
{
    /// <summary>
    /// The category of an SDK error (the same 17 values as the TypeScript <c>ErrorKind</c>).
    ///
    /// <para>Application code decides on <see cref="OpenPlayException.Kind"/> without reading the message; the category is fixed, never free text.
    /// Adding a value makes incomplete <c>switch</c> statements produce a compiler warning.</para>
    /// </summary>
    public enum ErrorKind
    {
        /// <summary>An API error status (HTTP 4xx or 5xx).</summary>
        Http,

        /// <summary>The connection dropped; the mutation may have been applied.</summary>
        Network,

        /// <summary>The total time limit elapsed.</summary>
        Timeout,

        /// <summary>The caller cancelled with a <c>CancellationToken</c>.</summary>
        Cancelled,

        /// <summary>The input or the response does not match the pinned contract.</summary>
        Contract,

        /// <summary>Unsafe or invalid configuration (for example plain <c>http</c> transport or a non-loopback address).</summary>
        Configuration,

        /// <summary>A cursor loop or the page limit was exceeded.</summary>
        Pagination,

        /// <summary>A pin, generation or file rejection.</summary>
        Codegen,

        /// <summary>The player session needs to be authenticated again.</summary>
        Auth,

        /// <summary>The server may have applied the operation before the reply was lost; look it up with the same key.</summary>
        UnknownOutcome,

        /// <summary>The secret store or local storage is unavailable.</summary>
        Storage,

        /// <summary>A realtime socket or protocol lifecycle error.</summary>
        Realtime,

        /// <summary>A queue or buffer is full; nothing was dropped silently.</summary>
        Backpressure,

        /// <summary>The plugin schema or protocol pin does not match the client.</summary>
        UpgradeRequired,

        /// <summary>The feature is not available on this platform or in this SDK version.</summary>
        CapabilityUnavailable,

        /// <summary>The client was disposed; no new work can start.</summary>
        Disposed,

        /// <summary>The scope or the session generation changed; the stale work was fenced off.</summary>
        ScopeChanged,
    }
}
