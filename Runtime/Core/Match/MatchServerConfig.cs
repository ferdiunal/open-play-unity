using System;
using System.Collections.Generic;
using System.Globalization;
using OpenPlay.Support;

namespace OpenPlay.Match
{
    /// <summary>
    /// What a game server has to know about itself. Usually read from the environment variables of the machine with <see cref="FromEnvironment"/>.
    /// <see cref="ServerKey"/> is a secret of the operator: never put it into a build that players get.
    /// </summary>
    public sealed class MatchServerConfig
    {
        /// <summary>How many players fit unless the configuration says something else.</summary>
        public const int DefaultCapacity = 10;

        /// <summary>The address of Open Play (<c>CRX_API_URL</c>).</summary>
        public Uri BaseUrl { get; set; }

        /// <summary>The environment (<c>CRX_ENVIRONMENT_ID</c>).</summary>
        public Guid EnvironmentId { get; set; }

        /// <summary>The key of the server (<c>CRX_SERVER_KEY</c>). A secret.</summary>
        public string ServerKey { get; set; }

        /// <summary>
        /// The id of this server (<c>CRX_SERVER_ID</c>). <see cref="FromEnvironment"/> makes a new one when the variable is missing; set the variable to keep the id over a restart.
        /// </summary>
        public Guid ServerId { get; set; }

        /// <summary>The region (<c>CRX_REGION</c>), for example <c>eu</c>.</summary>
        public string Region { get; set; }

        /// <summary>The version of the game (<c>CRX_BUILD</c>).</summary>
        public string Build { get; set; }

        /// <summary>How many players fit, 1 to 128 (<c>CRX_CAPACITY</c>).</summary>
        public int Capacity { get; set; } = DefaultCapacity;

        /// <summary>Where desktop and mobile players connect (<c>CRX_ENDPOINT_ENET</c>), for example <c>203.0.113.7:7777</c>.</summary>
        public string EnetEndpoint { get; set; }

        /// <summary>Where players in a browser connect (<c>CRX_ENDPOINT_WSS</c>); <c>null</c> for nowhere.</summary>
        public string WebSocketEndpoint { get; set; }

        /// <summary>Reads the configuration from environment variables.</summary>
        /// <param name="read">Gives the value of a variable; <c>null</c> for <see cref="Environment.GetEnvironmentVariable(string)"/>.</param>
        /// <returns>The configuration.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Configuration"/>. The code names the first variable that is missing or wrong, for example <c>CRX_REGION</c>;
        /// <see cref="Problems"/> lists all of them. Values are never shown.</exception>
        public static MatchServerConfig FromEnvironment(Func<string, string> read = null)
        {
            read = read ?? Environment.GetEnvironmentVariable;
            var config = new MatchServerConfig
            {
                BaseUrl = Uri.TryCreate(read("CRX_API_URL") ?? string.Empty, UriKind.Absolute, out var url) ? url : null,
                EnvironmentId = MatchAnswer.TryParseId(read("CRX_ENVIRONMENT_ID"), out var environment) ? environment : Guid.Empty,
                ServerKey = read("CRX_SERVER_KEY"),
                Region = read("CRX_REGION"),
                Build = read("CRX_BUILD"),
                EnetEndpoint = read("CRX_ENDPOINT_ENET"),
                WebSocketEndpoint = NullIfEmpty(read("CRX_ENDPOINT_WSS")),
            };
            var id = NullIfEmpty(read("CRX_SERVER_ID"));
            config.ServerId = id == null ? Guid.NewGuid() : MatchAnswer.TryParseId(id, out var serverId) ? serverId : Guid.Empty;
            var capacity = NullIfEmpty(read("CRX_CAPACITY"));
            if (capacity != null) config.Capacity = int.TryParse(capacity, NumberStyles.None, CultureInfo.InvariantCulture, out var players) ? players : 0;
            config.Validate();
            return config;
        }

        /// <summary>Everything that is missing or wrong, by the name of its environment variable. Values are never shown.</summary>
        /// <returns>The names; empty when the configuration is complete.</returns>
        public IReadOnlyList<string> Problems()
        {
            var problems = new List<string>();
            if (BaseUrl == null || !BaseUrl.IsAbsoluteUri || (BaseUrl.Scheme != Uri.UriSchemeHttp && BaseUrl.Scheme != Uri.UriSchemeHttps)) problems.Add("CRX_API_URL");
            if (EnvironmentId == Guid.Empty) problems.Add("CRX_ENVIRONMENT_ID");
            if (!MatchRules.IsToken(ServerKey, 4096)) problems.Add("CRX_SERVER_KEY");
            if (!MatchRules.IsKey(Region)) problems.Add("CRX_REGION");
            if (!MatchRules.IsBuild(Build)) problems.Add("CRX_BUILD");
            if (!MatchRules.IsToken(EnetEndpoint, 256)) problems.Add("CRX_ENDPOINT_ENET");
            if (WebSocketEndpoint != null && !MatchRules.IsToken(WebSocketEndpoint, 200)) problems.Add("CRX_ENDPOINT_WSS");
            if (Capacity < 1 || Capacity > 128) problems.Add("CRX_CAPACITY");
            if (ServerId == Guid.Empty) problems.Add("CRX_SERVER_ID");
            return problems;
        }

        /// <summary>Text without the key.</summary>
        /// <returns>A text that can be logged.</returns>
        public override string ToString() => "MatchServerConfig(server=" + ServerId.ToString("D") + ", region=" + Region + ", build=" + Build + ")";

        internal void Validate()
        {
            var problems = Problems();
            if (problems.Count > 0) throw Guard.ConfigurationError(problems[0], "match.server.config");
        }

        private static string NullIfEmpty(string text) => string.IsNullOrEmpty(text) ? null : text;
    }
}
