using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace ChuanYue.App
{
    /// <summary>服务器地址配置。
    /// 注意：后端实际跑在 3000 端口（server/src/config.js 默认 PORT=3000），
    /// 默认地址是 http://127.0.0.1:3000（WS 为 ws://127.0.0.1:3000/ws）。
    /// 生产部署时把 PlayerPrefs "cy_server_url" 改成公网地址
    ///（如 https://域名），WS 会自动由 http→ws / https→wss 推导。</summary>
    public static class ServerConfig
    {
        public const string DefaultBaseUrl = "http://127.0.0.1:3000";
        public const string ServerUrlKey = "cy_server_url";
        public const string TokenKey = "cy_token";
        public const string DeviceKey = "cy_device_id";

        public static string BaseUrl
        {
            get
            {
                string u = PlayerPrefs.GetString(ServerUrlKey, "");
                if (string.IsNullOrEmpty(u)) u = DefaultBaseUrl;
                return u.TrimEnd('/');
            }
        }

        public static string WsUrl
        {
            get
            {
                string b = BaseUrl;
                if (b.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                    b = "wss://" + b.Substring(8);
                else if (b.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                    b = "ws://" + b.Substring(7);
                return b + "/ws";
            }
        }

        public static string DeviceId
        {
            get
            {
                string d = PlayerPrefs.GetString(DeviceKey, "");
                if (string.IsNullOrEmpty(d))
                {
                    d = SystemInfo.deviceUniqueIdentifier;
                    if (string.IsNullOrEmpty(d)) d = "dev_" + Guid.NewGuid().ToString("N").Substring(0, 12);
                    PlayerPrefs.SetString(DeviceKey, d);
                    PlayerPrefs.Save();
                }
                return d;
            }
        }

        public static string Token
        {
            get { return PlayerPrefs.GetString(TokenKey, ""); }
            set
            {
                PlayerPrefs.SetString(TokenKey, value ?? "");
                PlayerPrefs.Save();
            }
        }
    }

    /// <summary>对局模式。Local = 原有纯本地逻辑（GameManager 自己发牌算分）；
    /// Online = 联网模式（ServerGame 发操作、服务器算牌算分）。
    /// 默认 Online；只有服务器连得上且鉴权通过时才真正走 Online，
    /// 否则自动回落 Local（见 EffectiveMode），绝不卡死。</summary>
    public enum GameMode { Local, Online }

    public static class GameModeManager
    {
        public const string ModeKey = "cy_game_mode";

        /// <summary>目标模式（大厅选的）。默认 Online。</summary>
        public static GameMode TargetMode { get; set; } = GameMode.Online;

        /// <summary>从 PlayerPrefs 恢复目标模式（场景加载时调用一次）。</summary>
        public static void RestoreTargetMode()
        {
            TargetMode = PlayerPrefs.GetString(ModeKey, "online") == "local"
                ? GameMode.Local : GameMode.Online;
        }

        public static void SetTargetMode(GameMode m)
        {
            TargetMode = m;
            PlayerPrefs.SetString(ModeKey, m == GameMode.Local ? "local" : "online");
            PlayerPrefs.Save();
        }

        /// <summary>实际生效模式：Online 仅在已连接且已鉴权时成立。</summary>
        public static GameMode EffectiveMode
        {
            get
            {
                if (TargetMode == GameMode.Online)
                {
                    var nc = NetworkClient.Instance;
                    if (nc != null && nc.IsAuthed) return GameMode.Online;
                }
                return GameMode.Local;
            }
        }

        public static bool IsOnline { get { return EffectiveMode == GameMode.Online; } }
    }

    /// <summary>REST 客户端（UnityWebRequest 封装，JSON + Bearer token）。
    /// 所有回调都在主线程执行。token 失效（401）时自动重新登录一次后重试。
    /// 注意：JsonUtility 只能解析与 DTO 字段名一致的 JSON，字段名必须与服务端一致。</summary>
    public static class ApiClient
    {
        public delegate void RawHandler(bool ok, string jsonOrError);

        private static string AuthHeader()
        {
            string t = ServerConfig.Token;
            return string.IsNullOrEmpty(t) ? null : "Bearer " + t;
        }

        public static void Get(string path, RawHandler cb)
        {
            Request("GET", path, null, cb, false);
        }

        public static void Post(string path, string jsonBody, RawHandler cb)
        {
            Request("POST", path, jsonBody, cb, false);
        }

        private static void Request(string method, string path, string jsonBody, RawHandler cb, bool retried)
        {
            PaymentCoroutineHost.Instance.StartCoroutine(RequestCo(method, path, jsonBody, cb, retried));
        }

        private static IEnumerator RequestCo(string method, string path, string jsonBody, RawHandler cb, bool retried)
        {
            string url = ServerConfig.BaseUrl + path;
            using (var req = new UnityWebRequest(url, method))
            {
                if (jsonBody != null)
                {
                    byte[] body = Encoding.UTF8.GetBytes(jsonBody);
                    req.uploadHandler = new UploadHandlerRaw(body);
                    req.SetRequestHeader("Content-Type", "application/json; charset=utf-8");
                }
                req.downloadHandler = new DownloadHandlerBuffer();
                string auth = AuthHeader();
                if (auth != null) req.SetRequestHeader("Authorization", auth);
                req.timeout = 15;
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success)
                {
                    cb(true, req.downloadHandler.text);
                    yield break;
                }
                // 401：token 失效，重新登录一次后重试（只重试一次）。
                if (req.responseCode == 401 && !retried && !string.IsNullOrEmpty(ServerConfig.Token))
                {
                    ServerConfig.Token = "";
                    bool loginDone = false;
                    bool relogged = false;
                    Login((ok, json) => { loginDone = true; relogged = ok; });
                    float waited = 0f;
                    while (!loginDone && waited < 10f) { waited += Time.deltaTime; yield return null; }
                    if (relogged)
                    {
                        Request(method, path, jsonBody, cb, true);
                        yield break;
                    }
                }
                string err = ExtractError(req.downloadHandler != null ? req.downloadHandler.text : "");
                if (string.IsNullOrEmpty(err)) err = "http_" + req.responseCode;
                cb(false, err);
            }
        }

        private static string ExtractError(string json)
        {
            if (string.IsNullOrEmpty(json)) return "";
            try
            {
                var e = JsonUtility.FromJson<ErrorDto>(json);
                return e != null ? e.error ?? "" : "";
            }
            catch { return ""; }
        }

        private static string Esc(string s)
        {
            return (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        // ---------- 账号 ----------

        public static void Register(string nickname, Action<bool, AuthDto> cb)
        {
            string body = "{\"deviceId\":\"" + Esc(ServerConfig.DeviceId) + "\",\"nickname\":\"" + Esc(nickname) + "\"}";
            Post("/api/auth/register", body, (ok, json) =>
            {
                if (!ok) { cb(false, null); return; }
                var d = JsonUtility.FromJson<AuthDto>(json);
                if (d != null && d.ok && !string.IsNullOrEmpty(d.token)) ServerConfig.Token = d.token;
                cb(d != null && d.ok, d);
            });
        }

        public static void Login(Action<bool, AuthDto> cb)
        {
            string body = "{\"deviceId\":\"" + Esc(ServerConfig.DeviceId) + "\"}";
            Post("/api/auth/login", body, (ok, json) =>
            {
                if (!ok) { cb(false, null); return; }
                var d = JsonUtility.FromJson<AuthDto>(json);
                if (d != null && d.ok && !string.IsNullOrEmpty(d.token)) ServerConfig.Token = d.token;
                cb(d != null && d.ok, d);
            });
        }

        /// <summary>有 token 先登录换 token；无 token 或登录失败则注册。
        /// 保证调用后（成功时）一定有可用 token。</summary>
        public static void EnsureLogin(Action<bool, AuthDto> cb)
        {
            if (!string.IsNullOrEmpty(ServerConfig.Token))
            {
                Login((ok, d) =>
                {
                    if (ok) { cb(true, d); return; }
                    Register("", cb);
                });
            }
            else Register("", cb);
        }

        // ---------- 资料 / 商城 / 广告 / 任务 / 邮件 / 排行 ----------

        public static void GetProfile(Action<bool, ProfileDto> cb)
        {
            Get("/api/profile", (ok, json) =>
            {
                if (!ok) { cb(false, null); return; }
                var d = JsonUtility.FromJson<ProfileDto>(json);
                cb(d != null && d.ok, d);
            });
        }

        public static void ShopCatalog(Action<bool, CatalogDto> cb)
        {
            Get("/api/shop/catalog", (ok, json) =>
            {
                if (!ok) { cb(false, null); return; }
                var d = JsonUtility.FromJson<CatalogDto>(json);
                cb(d != null && d.ok, d);
            });
        }

        public static void ShopExchange(string productId, Action<bool, ExchangeDto> cb)
        {
            string body = "{\"productId\":\"" + Esc(productId) + "\"}";
            Post("/api/shop/exchange", body, (ok, json) =>
            {
                if (!ok) { cb(false, null); return; }
                var d = JsonUtility.FromJson<ExchangeDto>(json);
                cb(d != null && d.ok, d);
            });
        }

        public static void ShopVerify(string channel, string productId, string receipt, string transactionId, Action<bool, VerifyDto> cb)
        {
            string body = "{\"channel\":\"" + Esc(channel) + "\",\"productId\":\"" + Esc(productId) +
                "\",\"receipt\":\"" + Esc(receipt) + "\",\"transactionId\":\"" + Esc(transactionId) + "\"}";
            Post("/api/shop/verify", body, (ok, json) =>
            {
                if (!ok) { cb(false, null); return; }
                var d = JsonUtility.FromJson<VerifyDto>(json);
                cb(d != null && d.ok, d);
            });
        }

        public static void AdsStart(Action<bool, AdsStartDto> cb)
        {
            Post("/api/ads/start", "{}", (ok, json) =>
            {
                if (!ok) { cb(false, null); return; }
                var d = JsonUtility.FromJson<AdsStartDto>(json);
                cb(d != null && d.ok, d);
            });
        }

        public static void AdsComplete(string adToken, Action<bool, AdsCompleteDto> cb)
        {
            string body = "{\"adToken\":\"" + Esc(adToken) + "\"}";
            Post("/api/ads/complete", body, (ok, json) =>
            {
                if (!ok) { cb(false, null); return; }
                var d = JsonUtility.FromJson<AdsCompleteDto>(json);
                cb(d != null && d.ok, d);
            });
        }

        public static void GetTasks(Action<bool, string> cb)
        {
            Get("/api/tasks", (ok, json) => cb(ok, json));
        }

        public static void ClaimTask(string taskId, Action<bool, string> cb)
        {
            Post("/api/tasks/claim", "{\"taskId\":\"" + Esc(taskId) + "\"}", (ok, json) => cb(ok, json));
        }

        public static void GetMail(Action<bool, string> cb)
        {
            Get("/api/mail", (ok, json) => cb(ok, json));
        }

        public static void ClaimMail(string mailId, Action<bool, string> cb)
        {
            Post("/api/mail/claim", "{\"mailId\":\"" + Esc(mailId) + "\"}", (ok, json) => cb(ok, json));
        }

        public static void GetRankings(string by, Action<bool, string> cb)
        {
            Get("/api/rankings?by=" + (by == "wins" ? "wins" : "beans"), (ok, json) => cb(ok, json));
        }
    }

    public enum ConnectionState { Disconnected, Connecting, Connected, Reconnecting }

    /// <summary>WebSocket 客户端（System.Net.WebSockets.ClientWebSocket，Unity 内置，
    /// 不引新包；WebGL 不支持 ClientWebSocket，本游戏面向 iOS/Android，无影响）。
    /// 职责：连接、断线重连（指数退避，最多 5 次）、心跳、消息收发。
    /// 所有 Unity 回调（OnMessage / OnConnectionChanged / OnError）都在主线程触发：
    /// 收到的消息先进 ConcurrentQueue，在 Update() 里排空分发，绝不在后台线程碰 Unity API。
    /// 鉴权由上层在连接成功后发 {type:'auth'}；收到 'authed' 后 IsAuthed=true。</summary>
    public class NetworkClient : MonoBehaviour
    {
        private static NetworkClient _instance;
        public static NetworkClient Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = new GameObject("NetworkClient");
                    _instance = go.AddComponent<NetworkClient>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        public ConnectionState State { get; private set; } = ConnectionState.Disconnected;
        public bool IsConnected { get { return State == ConnectionState.Connected && _ws != null && _ws.State == WebSocketState.Open; } }
        public bool IsAuthed { get; private set; }
        public string RoomId { get; private set; }
        public UserDto LastProfile { get; private set; }

        public event Action<ConnectionState> OnConnectionChanged;
        public event Action<string> OnMessage;
        public event Action<string> OnError;
        /// <summary>鉴权成功时触发（收到服务端 'authed'）。连接回调只在鉴权成功后才报成功，
        /// 避免“socket 通了但 auth 还没回”这个竞态导致上层误判未在线。</summary>
        public event Action OnAuthed;

        private ClientWebSocket _ws;
        private CancellationTokenSource _cts;
        private readonly ConcurrentQueue<string> _inbox = new ConcurrentQueue<string>();
        private bool _wantConnection;
        private int _reconnectAttempts;
        private const int MaxReconnectAttempts = 5;
        private float _lastPingTime;
        private float _lastPongTime;
        private bool _reconnectScheduled;

        void Update()
        {
            // 排空收到的消息（主线程分发）。
            string msg;
            while (_inbox.TryDequeue(out msg)) Dispatch(msg);
            // 心跳：每 20 秒 ping 一次；60 秒无 pong 视为掉线，重连。
            if (IsConnected)
            {
                if (Time.time - _lastPingTime >= 20f)
                {
                    _lastPingTime = Time.time;
                    SendRaw("{\"type\":\"ping\"}");
                }
                if (Time.time - _lastPongTime > 60f && _lastPongTime > 0f)
                {
                    Debug.LogWarning("[Net] 心跳超时，重连");
                    CloseSocket();
                    ScheduleReconnect();
                }
            }
        }

        void OnDestroy()
        {
            _wantConnection = false;
            CloseSocket();
        }

        /// <summary>确保连接并鉴权：已有连接且已鉴权直接回调成功；
        /// 否则先登录拿 token，再连 WS、发 auth。回调在主线程执行。</summary>
        public void EnsureConnectedAndLogin(Action<bool, string> cb)
        {
            // 已鉴权且 socket 还通着才算在线：只看 IsAuthed 会漏掉“socket 已死、
            // 断线回调还没跑”的窗口，那时发 join 会直接丢消息。
            if (IsAuthed && IsConnected) { cb(true, "已在线"); return; }
            ApiClient.EnsureLogin((ok, auth) =>
            {
                if (!ok) { cb(false, "登录服务器失败，请检查网络"); return; }
                if (auth != null && auth.user != null) LastProfile = auth.user;
                _wantConnection = true;
                ConnectInternal((connected) =>
                {
                    if (!connected) cb(false, "连接服务器失败");
                    else cb(true, "已在线");
                });
            });
        }

        /// <summary>只建 WS 连接并鉴权（调用前需已有 token）。</summary>
        public void Connect(Action<bool> cb)
        {
            _wantConnection = true;
            ConnectInternal(cb);
        }

        /// <summary>断线后全新重连（清掉旧房间号，用于“再来一局”：服务端旧房间
        /// 30 秒后才回收，同一条连接直接 join 会报 already_in_room）。</summary>
        public void ReconnectFresh(Action<bool> cb)
        {
            RoomId = null;
            IsAuthed = false;
            CloseSocket();
            _wantConnection = true;
            _reconnectAttempts = 0;
            ConnectInternal(cb);
        }

        public void Disconnect()
        {
            _wantConnection = false;
            IsAuthed = false;
            RoomId = null;
            CloseSocket();
            SetState(ConnectionState.Disconnected);
        }

        public void SetRoomId(string roomId) { RoomId = roomId; }

        public void SendRaw(string json)
        {
            if (!IsConnected || string.IsNullOrEmpty(json)) return;
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                // fire-and-forget：发送失败由心跳/重连兜底。
                _ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, CancellationToken.None);
            }
            catch (Exception e) { Debug.LogWarning("[Net] 发送失败：" + e.Message); }
        }

        public void SendAuth()
        {
            string token = ServerConfig.Token;
            if (string.IsNullOrEmpty(token)) return;
            string json = "{\"type\":\"auth\",\"token\":\"" + token + "\"";
            if (!string.IsNullOrEmpty(RoomId)) json += ",\"roomId\":\"" + RoomId + "\"";
            json += "}";
            SendRaw(json);
        }

        private void SetState(ConnectionState s)
        {
            if (State == s) return;
            State = s;
            try { OnConnectionChanged?.Invoke(s); } catch (Exception e) { Debug.LogWarning("[Net] 状态回调异常：" + e.Message); }
        }

        private void ConnectInternal(Action<bool> cb)
        {
            if (IsConnected)
            {
                // 已连接：已鉴权直接成功；未鉴权则重发 auth 并等回包。
                if (IsAuthed) { cb(true); return; }
                SendAuth();
                WaitForAuth(cb, 5f);
                return;
            }
            SetState(_reconnectAttempts > 0 ? ConnectionState.Reconnecting : ConnectionState.Connecting);
            ConnectAsync(cb);
        }

        /// <summary>等服务端 'authed' 回包（超时 5 秒报失败）。
        /// 连接回调只在鉴权成功后才报成功，杜绝 socket 通了、auth 未回的竞态。</summary>
        private void WaitForAuth(Action<bool> cb, float timeoutSec)
        {
            StartCoroutine(WaitForAuthCo(cb, timeoutSec));
        }

        private IEnumerator WaitForAuthCo(Action<bool> cb, float timeoutSec)
        {
            bool done = false;
            bool ok = false;
            Action onAuthed = null;
            onAuthed = () => { done = true; ok = true; };
            OnAuthed += onAuthed;
            float waited = 0f;
            while (!done && waited < timeoutSec)
            {
                if (IsAuthed) { done = true; ok = true; break; }
                waited += Time.deltaTime;
                yield return null;
            }
            OnAuthed -= onAuthed;
            cb(ok);
        }

        private async void ConnectAsync(Action<bool> cb)
        {
            CloseSocket();
            _cts = new CancellationTokenSource();
            var ws = new ClientWebSocket();
            ws.Options.KeepAliveInterval = TimeSpan.FromSeconds(20);
            try
            {
                await ws.ConnectAsync(new Uri(ServerConfig.WsUrl), _cts.Token);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Net] 连接失败：" + e.Message);
                SetState(ConnectionState.Disconnected);
                cb(false);
                if (_wantConnection) ScheduleReconnect();
                return;
            }
            _ws = ws;
            _reconnectAttempts = 0;
            _lastPingTime = Time.time;
            _lastPongTime = Time.time;
            SetState(ConnectionState.Connected);
            SendAuth();
            _ = ReceiveLoopAsync();
            // 注意：这里不等 auth 回包就调 cb 是错的——调用方会立即查 IsAuthed；
            // 必须等 'authed' 到了再报成功。
            WaitForAuth(cb, 5f);
        }

        private async Task ReceiveLoopAsync()
        {
            var ws = _ws;
            var buf = new byte[8192];
            var sb = new StringBuilder();
            try
            {
                while (ws != null && ws.State == WebSocketState.Open)
                {
                    sb.Length = 0;
                    WebSocketReceiveResult r;
                    do
                    {
                        r = await ws.ReceiveAsync(new ArraySegment<byte>(buf), CancellationToken.None);
                        if (r.MessageType == WebSocketMessageType.Close)
                        {
                            OnSocketClosed();
                            return;
                        }
                        sb.Append(Encoding.UTF8.GetString(buf, 0, r.Count));
                    } while (!r.EndOfMessage);
                    _inbox.Enqueue(sb.ToString());
                }
            }
            catch (Exception)
            {
                // 异常断开：走重连（OnSocketClosed 里判断）。
            }
            if (ws != null && ws.State != WebSocketState.Open) OnSocketClosed();
        }

        private void OnSocketClosed()
        {
            IsAuthed = false;
            if (State == ConnectionState.Connected || State == ConnectionState.Reconnecting)
                SetState(ConnectionState.Disconnected);
            // 牌局中掉线：服务端保留房间 120 秒，重连后自动恢复。
            if (_wantConnection) ScheduleReconnect();
        }

        private void ScheduleReconnect()
        {
            if (!_wantConnection || _reconnectScheduled) return;
            if (_reconnectAttempts >= MaxReconnectAttempts)
            {
                _reconnectAttempts = 0;
                try { OnError?.Invoke("服务器连接失败，已切换本地模式"); } catch { }
                return;
            }
            _reconnectScheduled = true;
            StartCoroutine(ReconnectCo());
        }

        private IEnumerator ReconnectCo()
        {
            // 指数退避：1s / 2s / 4s / 8s / 16s。
            float wait = (float)Math.Pow(2, _reconnectAttempts);
            _reconnectAttempts++;
            SetState(ConnectionState.Reconnecting);
            yield return new WaitForSeconds(wait);
            _reconnectScheduled = false;
            if (!_wantConnection) yield break;
            ConnectInternal((ok) =>
            {
                if (!ok && _wantConnection) ScheduleReconnect();
            });
        }

        private void CloseSocket()
        {
            try { _cts?.Cancel(); } catch { }
            try { _cts?.Dispose(); } catch { }
            _cts = null;
            var ws = _ws;
            _ws = null;
            if (ws == null) return;
            try
            {
                if (ws.State == WebSocketState.Open || ws.State == WebSocketState.CloseReceived)
                    ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
            }
            catch { }
            try { ws.Dispose(); } catch { }
        }

        /// <summary>消息分发（主线程）：先解析 type 做连接层处理，
        /// 再把原始 JSON 交给订阅者（ServerGame 等）。</summary>
        private void Dispatch(string json)
        {
            if (string.IsNullOrEmpty(json)) return;
            try
            {
                var head = JsonUtility.FromJson<MsgTypeDto>(json);
                if (head == null || string.IsNullOrEmpty(head.type)) return;
                switch (head.type)
                {
                    case "authed":
                        IsAuthed = true;
                        try
                        {
                            var a = JsonUtility.FromJson<AuthedDto>(json);
                            if (a != null && a.user != null) LastProfile = a.user;
                        }
                        catch { }
                        try { OnAuthed?.Invoke(); } catch { }
                        break;
                    case "joined":
                        try
                        {
                            var j = JsonUtility.FromJson<JoinedDto>(json);
                            if (j != null && !string.IsNullOrEmpty(j.roomId)) RoomId = j.roomId;
                        }
                        catch { }
                        break;
                    case "pong":
                        _lastPongTime = Time.time;
                        break;
                }
            }
            catch (Exception e) { Debug.LogWarning("[Net] 消息解析失败：" + e.Message); }
            try { OnMessage?.Invoke(json); } catch (Exception e) { Debug.LogWarning("[Net] 消息回调异常：" + e.Message); }
        }
    }
}
