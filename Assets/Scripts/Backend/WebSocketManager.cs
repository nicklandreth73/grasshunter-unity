using System;
using UnityEngine;
using NativeWebSocket;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

namespace GrassHunter.Backend
{
    /// <summary>
    /// WebSocket manager for real-time updates from the backend
    /// </summary>
    public class WebSocketManager : MonoBehaviour
    {
        public static WebSocketManager Instance { get; private set; }

        [Header("Configuration")]
        [SerializeField] private string webSocketUrl = "ws://localhost:3001/ws";

        private WebSocket webSocket;
        private bool isConnecting = false;

        // Events
        public event Action OnConnected;
        public event Action OnDisconnected;
        public event Action<string> OnMessageReceived;
        public event Action<string> OnError;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SetUrl(string url)
        {
            webSocketUrl = url;
        }

        public async UniTask Connect()
        {
            if (webSocket != null && webSocket.State == WebSocketState.Open)
            {
                Debug.Log("[WebSocket] Already connected");
                return;
            }

            if (isConnecting)
            {
                Debug.Log("[WebSocket] Connection already in progress");
                return;
            }

            isConnecting = true;

            try
            {
                webSocket = new WebSocket(webSocketUrl);

                webSocket.OnOpen += () =>
                {
                    Debug.Log("[WebSocket] Connected");
                    OnConnected?.Invoke();
                };

                webSocket.OnClose += (code) =>
                {
                    Debug.Log($"[WebSocket] Disconnected: {code}");
                    OnDisconnected?.Invoke();
                };

                webSocket.OnMessage += (bytes) =>
                {
                    string message = System.Text.Encoding.UTF8.GetString(bytes);
                    Debug.Log($"[WebSocket] Message: {message}");
                    OnMessageReceived?.Invoke(message);
                };

                webSocket.OnError += (error) =>
                {
                    Debug.LogError($"[WebSocket] Error: {error}");
                    OnError?.Invoke(error);
                };

                await webSocket.Connect();
            }
            catch (Exception e)
            {
                Debug.LogError($"[WebSocket] Connection failed: {e.Message}");
                OnError?.Invoke(e.Message);
            }
            finally
            {
                isConnecting = false;
            }
        }

        public async UniTask Disconnect()
        {
            if (webSocket != null && webSocket.State == WebSocketState.Open)
            {
                await webSocket.Close();
            }
        }

        public async UniTask Send(string message)
        {
            if (webSocket != null && webSocket.State == WebSocketState.Open)
            {
                await webSocket.SendText(message);
            }
            else
            {
                Debug.LogWarning("[WebSocket] Cannot send - not connected");
            }
        }

        public async UniTask SendJson(object data)
        {
            string json = JsonConvert.SerializeObject(data);
            await Send(json);
        }

        private void Update()
        {
            #if !UNITY_WEBGL || UNITY_EDITOR
            webSocket?.DispatchMessageQueue();
            #endif
        }

        private async void OnApplicationQuit()
        {
            await Disconnect();
        }

        private void OnDestroy()
        {
            webSocket?.Close();
        }
    }
}
