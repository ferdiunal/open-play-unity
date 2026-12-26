using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using OpenPlay.Diagnostics;
using OpenPlay.Http;
using OpenPlay.Match;
using OpenPlay.Plugins;
using OpenPlay.Realtime;
using OpenPlay.Session;
using OpenPlay.Support;

namespace OpenPlay
{
    /// <summary>
    /// The entry point of the Open Play SDK: validates the options, picks the defaults and builds the session surface.
    ///
    /// <para>Game code works with a single object (<see cref="Create"/>); the transport, scheduler, secret store and JSON codec come from the options.
    /// The <see cref="Session"/>, <see cref="Plugin"/>, <see cref="Realtime"/>, <see cref="Match"/> and <see cref="Rooms"/> surfaces are collected here.
    /// <see cref="DisposeAsync"/> closes the session and the HTTP pipeline; pending operations fail with <see cref="ErrorKind.Disposed"/>.</para>
    /// </summary>
    public sealed class OpenPlayClient : IAsyncDisposable
    {
        private readonly object _gate = new object();
        private readonly List<PluginClient> _plugins = new List<PluginClient>();
        private readonly IRandomSource _random;
        private readonly SynchronizationContext _events;
        private int _disposed;

        private OpenPlayClient(OpenPlayOptions options, HttpPipeline pipeline, PlayerSession session, RealtimeClient realtime, IRandomSource random, SynchronizationContext events)
        {
            Options = options;
            Pipeline = pipeline;
            Session = session;
            Realtime = realtime;
            _random = random;
            _events = events;
            var match = new PluginClient(PlayerMatchCaller.Binding(), session, pipeline, random);
            _plugins.Add(match);
            var caller = new PlayerMatchCaller(match, pipeline);
            Match = new MatchClient(caller, session, options.Scheduler, events);
            Rooms = new RoomClient(caller, session, options.Scheduler, events);
        }

        /// <summary>The player session: guest and email sign-in, restore, refresh and sign-out.</summary>
        public PlayerSession Session { get; }

        /// <summary>The realtime (WebSocket) client: ticket, connection, reconnection and heartbeat.</summary>
        public RealtimeClient Realtime { get; }

        /// <summary>Matchmaking: party, queue, matches on game servers, history and rating (the <c>match</c> plugin).</summary>
        public MatchClient Match { get; }

        /// <summary>Rooms that a player hosts (the <c>match</c> plugin). The players talk through a <see cref="CreateRelayRoom"/>.</summary>
        public RoomClient Rooms { get; }

        /// <summary>
        /// The JSON codec the client uses: <see cref="OpenPlayOptions.JsonCodec"/> or the default Newtonsoft implementation.
        /// Generated typed surfaces (<c>OpenPlay.PackageRide</c>) build their input with the same codec so no second Newtonsoft instance appears.
        /// </summary>
        public Json.IJsonCodec JsonCodec => Options.ResolveJsonCodec();

        internal OpenPlayOptions Options { get; }

        internal HttpPipeline Pipeline { get; }

        /// <summary>
        /// Creates the client. The options are validated (<see cref="OpenPlayOptions.Validate"/>); <see cref="OpenPlayOptions.Scheduler"/> is required
        /// (the core scheduler creates no threads; the Unity glue supplies one through <c>OpenPlayUnity.Options</c>). When <see cref="OpenPlayOptions.SecretStore"/>
        /// is omitted a NON-persistent in-memory store is used, and when <see cref="OpenPlayOptions.EventContext"/> is omitted the
        /// <see cref="SynchronizationContext.Current"/> at <c>Create</c> time is used (events run inline if there is none).
        /// </summary>
        /// <param name="options">The options; they are not copied but never modified.</param>
        /// <returns>The created client.</returns>
        /// <exception cref="ArgumentNullException">when <paramref name="options"/> is <c>null</c>.</exception>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Configuration"/>: the first invalid option, or there is no scheduler.</exception>
        public static OpenPlayClient Create(OpenPlayOptions options)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));
            options.Validate();
            if (options.Scheduler == null) throw Guard.ConfigurationError("scheduler_required", "client.create");
            var codec = options.ResolveJsonCodec();
            var store = options.SecretStore ?? new MemorySecretStore();
            var random = options.Random ?? new SystemRandomSource();
            var events = options.EventContext ?? SynchronizationContext.Current;
            var diagnostics = options.Diagnostics == null ? DiagnosticHub.Silent : new DiagnosticHub(options.Diagnostics, events);
            var pipeline = new HttpPipeline(options, options.Scheduler, codec, OpenPlaySdk.DefaultUserAgent, diagnostics);
            var session = new PlayerSession(options, pipeline, options.Scheduler, store, random, codec, events);
            var realtime = new RealtimeClient(options, session, options.Scheduler, random, codec, events, diagnostics);
            return new OpenPlayClient(options, pipeline, session, realtime, random, events);
        }

        /// <summary>
        /// Creates the generic plugin client for a plugin binding. When <paramref name="expected"/> is given the binding's pin must EXACTLY equal it
        /// (schema digest, protocol, codec profile and, if given, version); otherwise <see cref="ErrorKind.UpgradeRequired"/> is thrown before any request.
        /// </summary>
        /// <param name="binding">The plugin binding.</param>
        /// <param name="expected">The pin the game accepts; when <c>null</c> only the shape of the binding is checked.</param>
        /// <returns>A plugin client that closes when this client closes.</returns>
        /// <exception cref="ArgumentNullException">when <paramref name="binding"/> is <c>null</c>.</exception>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.UpgradeRequired"/>, <see cref="ErrorKind.Disposed"/>.</exception>
        public PluginClient Plugin(PluginBinding binding, PluginPin expected = null)
        {
            if (binding == null) throw new ArgumentNullException(nameof(binding));
            if (Volatile.Read(ref _disposed) == 1) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, "client.plugin");
            if (expected != null) binding.AssertCompatible(expected);
            else if (!binding.Pin.IsWellFormed()) throw PluginPin.Mismatch("plugin.binding");
            var client = new PluginClient(binding, Session, Pipeline, _random);
            lock (_gate)
            {
                if (Volatile.Read(ref _disposed) == 1) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, "client.plugin");
                _plugins.Add(client);
            }
            return client;
        }

        /// <summary>Creates the channel between the players of a room. One per match; call <see cref="RelayRoom.Leave"/> when it is over.</summary>
        /// <returns>A channel that is not joined yet.</returns>
        /// <exception cref="OpenPlayException"><see cref="ErrorKind.Disposed"/>.</exception>
        public RelayRoom CreateRelayRoom()
        {
            if (Volatile.Read(ref _disposed) == 1) throw new OpenPlayException(ErrorKind.Disposed, null, 0, null, "client.relay");
            return new RelayRoom(Realtime, Session, Options.Scheduler, Options.ResolveJsonCodec(), _events);
        }

        /// <summary>Closes the session and the HTTP pipeline; a second call is harmless. Persistent tokens are not deleted.</summary>
        /// <returns>A completed task.</returns>
        public async ValueTask DisposeAsync()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 1) return;
            lock (_gate)
            {
                foreach (var plugin in _plugins) plugin.Dispose();
                _plugins.Clear();
            }
            Match.Close();
            Rooms.Close();
            await Realtime.DisposeAsync();
            await Session.DisposeAsync();
            Pipeline.Dispose();
        }
    }
}
