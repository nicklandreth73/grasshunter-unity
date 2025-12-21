using System;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

namespace GrassHunter.Backend
{
    /// <summary>
    /// REST API client for communicating with the GrassHunter backend
    /// </summary>
    public class ApiClient : MonoBehaviour
    {
        public static ApiClient Instance { get; private set; }

        [Header("Configuration")]
        [SerializeField] private string baseUrl = "http://localhost:3001/api";

        private string authToken;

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

        public void SetAuthToken(string token)
        {
            authToken = token;
            Debug.Log("[ApiClient] Auth token set");
        }

        public void SetBaseUrl(string url)
        {
            baseUrl = url;
            Debug.Log($"[ApiClient] Base URL set to: {url}");
        }

        /// <summary>
        /// GET request
        /// </summary>
        public async UniTask<T> Get<T>(string endpoint)
        {
            string url = $"{baseUrl}{endpoint}";

            using var request = UnityWebRequest.Get(url);
            AddAuthHeader(request);

            await request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"[ApiClient] GET {endpoint} failed: {request.error}");
                throw new Exception(request.error);
            }

            return JsonConvert.DeserializeObject<T>(request.downloadHandler.text);
        }

        /// <summary>
        /// POST request with JSON body
        /// </summary>
        public async UniTask<T> Post<T>(string endpoint, object data)
        {
            string url = $"{baseUrl}{endpoint}";
            string jsonData = JsonConvert.SerializeObject(data);

            using var request = new UnityWebRequest(url, "POST");
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            AddAuthHeader(request);

            await request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"[ApiClient] POST {endpoint} failed: {request.error}");
                throw new Exception(request.error);
            }

            return JsonConvert.DeserializeObject<T>(request.downloadHandler.text);
        }

        /// <summary>
        /// PUT request with JSON body
        /// </summary>
        public async UniTask<T> Put<T>(string endpoint, object data)
        {
            string url = $"{baseUrl}{endpoint}";
            string jsonData = JsonConvert.SerializeObject(data);

            using var request = new UnityWebRequest(url, "PUT");
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            AddAuthHeader(request);

            await request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"[ApiClient] PUT {endpoint} failed: {request.error}");
                throw new Exception(request.error);
            }

            return JsonConvert.DeserializeObject<T>(request.downloadHandler.text);
        }

        /// <summary>
        /// DELETE request
        /// </summary>
        public async UniTask<T> Delete<T>(string endpoint)
        {
            string url = $"{baseUrl}{endpoint}";

            using var request = UnityWebRequest.Delete(url);
            request.downloadHandler = new DownloadHandlerBuffer();
            AddAuthHeader(request);

            await request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"[ApiClient] DELETE {endpoint} failed: {request.error}");
                throw new Exception(request.error);
            }

            return JsonConvert.DeserializeObject<T>(request.downloadHandler.text);
        }

        private void AddAuthHeader(UnityWebRequest request)
        {
            if (!string.IsNullOrEmpty(authToken))
            {
                request.SetRequestHeader("Authorization", $"Bearer {authToken}");
            }
        }
    }
}
