namespace OpenPlay
{
    /// <summary>Facts about this copy of the SDK.</summary>
    public static class OpenPlaySdk
    {
        /// <summary>The version of the package (the same text as in <c>package.json</c>).</summary>
        public const string Version = "0.2.0";

        /// <summary>The <c>User-Agent</c> the client sends when the game sets none. Never sent from a browser.</summary>
        internal const string DefaultUserAgent = "OpenPlay-Unity/" + Version;
    }
}
