using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenPlay.Match;
using OpenPlay.Net;
using OpenPlay.Session;
using OpenPlay.Unity;
using UnityEngine;

namespace OpenPlay.Samples
{
    /// <summary>
    /// A match without a game server: one player hosts, the others join, and everybody moves a cube.
    ///
    /// <para>Put this component on an empty object, fill in the fields and start the game twice. The first player opens a room and becomes the host, the second one finds it.
    /// Guests send the direction they want to go; the host moves all cubes and sends their positions twenty times a second; guests draw them a moment later and in between, so
    /// the picture stays smooth on a bad line.</para>
    /// </summary>
    public sealed class RoomMatch : MonoBehaviour
    {
        private const float Speed = 4f;
        private const double SendIntervalMs = 50;

        [SerializeField] private string baseUrl = "https://api.example.com";
        [SerializeField] private string environmentId = "";
        [SerializeField] private bool allowInsecureTransport = false;
        [Tooltip("Tells apart two players on one computer. Leave it empty in a real game.")]
        [SerializeField] private string profile = "";
        [Tooltip("Only players with the same version meet.")]
        [SerializeField] private string build = "1.0.0";
        [SerializeField] private string mode = "duel";
        [SerializeField] private string map = "arena";

        private readonly Dictionary<string, Vector2> _directions = new Dictionary<string, Vector2>();
        private readonly Dictionary<string, Vector2> _positions = new Dictionary<string, Vector2>();
        private readonly Dictionary<string, Transform> _cubes = new Dictionary<string, Transform>();
        private readonly List<MatchState> _states = new List<MatchState>();
        private readonly NetClock _clock = new NetClock(SendIntervalMs);
        private OpenPlayClient _client;
        private RoomEntry _room;
        private RelayRoom _relay;
        private Vector2 _wanted;
        private double _nextSendMs;
        private string _message = "connecting";

        [Serializable]
        private sealed class Move
        {
            public Vector2 direction;
        }

        [Serializable]
        private sealed class Cube
        {
            public string player;
            public Vector2 position;
        }

        [Serializable]
        private sealed class MatchState
        {
            public double at;
            public List<Cube> cubes = new List<Cube>();
        }

        private static double NowMs => Time.unscaledTimeAsDouble * 1000;

        private string Self => _client.Session.State.PlayerId.ToString();

        private async void Start()
        {
            try
            {
                await PlayAsync();
            }
            catch (OpenPlayException error)
            {
                _message = "Open Play: " + (error.Reason ?? error.Code ?? error.Kind.ToString());
            }
            catch (FormatException)
            {
                _message = "baseUrl or environmentId is not valid";
            }
        }

        private async Task PlayAsync()
        {
            var options = OpenPlayUnity.Options(new Uri(baseUrl), Guid.Parse(environmentId));
            options.AllowInsecureTransport = allowInsecureTransport;
            options.Profile = profile;
            _client = OpenPlayClient.Create(options);
            var session = await _client.Session.RestoreAsync();
            if (session.Status != SessionStatus.Authenticated) await _client.Session.SignInGuestAsync();

            var room = await _client.Rooms.QuickJoinOrCreateAsync(new RoomOptions { Name = "Cubes", Mode = mode, Map = map, Build = build });
            var relay = _client.CreateRelayRoom();
            relay.GuestInput += (player, body) => _directions[player.ToString()] = Vector2.ClampMagnitude(JsonUtility.FromJson<Move>(body).direction, 1);
            relay.HostState += OnHostState;
            relay.RoomLost += error => End("the connection to the room was lost");
            _room = room;
            await relay.JoinAsync(room);
            _relay = relay;

            if (relay.IsHost)
            {
                // The room lives as long as the host says so, and the answers bring the players who came and went.
                _client.Rooms.SeatsChanged += seats => RemoveAllExcept(seats.Select(seat => seat.PlayerId.ToString()));
                _client.Rooms.HeartbeatFailed += error =>
                {
                    if (!_client.Rooms.IsHeartbeating) End("the room is gone");
                };
                _client.Rooms.StartHeartbeat(room.RoomId, () => RoomPhase.Live, relay);
            }
            else
            {
                _client.Rooms.SeatLost += lost => End("you lost your seat");
                _client.Rooms.RoomLost += (lost, reason) => End("the host closed the room");
                _client.Rooms.StartSeatWatch(room.RoomId);
            }
            _message = relay.IsHost ? "you are the host" : "you are a guest";
        }

        private void OnHostState(string body)
        {
            var state = JsonUtility.FromJson<MatchState>(body);
            if (_clock.Observe(state.at, NowMs)) _states.Add(state);
        }

        private void Update()
        {
            if (_relay == null) return;
            var send = NowMs >= _nextSendMs;
            if (send) _nextSendMs = NowMs + SendIntervalMs;
            if (_relay.IsHost) UpdateHost(send);
            else UpdateGuest(send);
        }

        private void UpdateHost(bool send)
        {
            _directions[Self] = _wanted;
            foreach (var pair in _directions)
            {
                _positions.TryGetValue(pair.Key, out var position);
                _positions[pair.Key] = position + pair.Value * (Speed * Time.deltaTime);
                Draw(pair.Key, _positions[pair.Key]);
            }
            if (!send) return;
            var state = new MatchState { at = NowMs };
            foreach (var pair in _positions) state.cubes.Add(new Cube { player = pair.Key, position = pair.Value });
            _relay.PublishState(JsonUtility.ToJson(state));
        }

        private void UpdateGuest(bool send)
        {
            if (send) _relay.PublishInput(JsonUtility.ToJson(new Move { direction = _wanted }));
            var shown = _clock.Advance(Time.unscaledDeltaTime * 1000);
            // Draw between the last state that is due and the one after it.
            while (_states.Count > 2 && _states[1].at <= shown) _states.RemoveAt(0);
            if (_states.Count < 2) return;
            var share = (float)((shown - _states[0].at) / (_states[1].at - _states[0].at));
            foreach (var next in _states[1].cubes)
            {
                var before = _states[0].cubes.Find(cube => cube.player == next.player) ?? next;
                Draw(next.player, Vector2.Lerp(before.position, next.position, share));
            }
            RemoveAllExcept(_states[1].cubes.Select(cube => cube.player));
        }

        private void Draw(string player, Vector2 position)
        {
            if (!_cubes.TryGetValue(player, out var cube))
            {
                cube = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
                cube.SetParent(transform);
                _cubes[player] = cube;
            }
            cube.localPosition = position;
        }

        private void RemoveAllExcept(IEnumerable<string> players)
        {
            var stay = new HashSet<string>(players);
            foreach (var player in _cubes.Keys.Where(id => !stay.Contains(id) && id != Self).ToList())
            {
                Destroy(_cubes[player].gameObject);
                _cubes.Remove(player);
                _directions.Remove(player);
                _positions.Remove(player);
            }
        }

        private void OnGUI()
        {
            GUILayout.Label(_message);
            if (_relay == null) return;
            var link = _client.Realtime.LinkMeter;
            GUILayout.Label("connection: " + link.Quality + ", " + Math.Round(link.RttMs) + " ms");
            var left = GUILayout.RepeatButton("left");
            var right = GUILayout.RepeatButton("right");
            var up = GUILayout.RepeatButton("up");
            var down = GUILayout.RepeatButton("down");
            if (Event.current.type == EventType.Repaint) _wanted = new Vector2((right ? 1 : 0) - (left ? 1 : 0), (up ? 1 : 0) - (down ? 1 : 0));
        }

        private void End(string message)
        {
            _message = message;
            if (_relay != null) _relay.Leave();
            _relay = null;
            _room = null;
        }

        private async void OnDestroy()
        {
            if (_client == null) return;
            var room = _room;
            var host = _relay != null && _relay.IsHost;
            End("");
            try
            {
                if (room != null) await (host ? _client.Rooms.CloseAsync(room.RoomId) : _client.Rooms.LeaveAsync(room.RoomId));
            }
            catch (OpenPlayException)
            {
                // The server frees the seat by itself when it hears nothing more.
            }
            await _client.DisposeAsync();
        }
    }
}
